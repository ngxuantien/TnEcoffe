using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Common;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Dtos.Booking;
using TnEcoffe.Application.Dtos.Common;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Entities.Booking;
using TnEcoffe.Domain.Enums.Booking;

namespace TnEcoffe.Application.Services;

internal sealed class ReservationService(
    ISettingsService settings,
    IRepository<FloorArea> areas,
    IRepository<Reservation> reservations,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IReservationService
{
    private const string CodePrefix = "DB";
    private const int MaxDaysAhead = 7;
    private const int DurationMinutes = 90;
    private const int LeadMinutes = 30;
    private const int LastArrivalBeforeClose = 60;

    private static readonly ReservationStatus[] HoldingStatuses =
        [ReservationStatus.Pending, ReservationStatus.Confirmed, ReservationStatus.Seated];

    private sealed record Occupancy(Guid AreaId, DateTime StartAt, DateTime EndAt, int Guests);

    public async Task<AvailabilityDto> GetAvailabilityAsync(DateOnly? date, CancellationToken ct = default)
    {
        var day = date ?? DateOnly.FromDateTime(VietnamTime.Now(clock));

        var activeAreas = await areas.Query().AsNoTracking()
            .Where(a => a.IsActive && a.OnlineCapacity > 0)
            .OrderBy(a => a.SortOrder)
            .Select(a => new BookingAreaDto(a.Id, a.Name, a.Description, a.OnlineCapacity))
            .ToListAsync(ct);

        var times = await GetSlotsAsync(day, ct);
        if (times.Count == 0)
            return new AvailabilityDto(day, MaxDaysAhead, DurationMinutes, activeAreas, []);

        var from = VietnamTime.ToUtc(day, times[0]);
        var to = VietnamTime.ToUtc(day, times[^1]).AddMinutes(DurationMinutes);
        var occupied = await reservations.Query().AsNoTracking()
            .Where(r => HoldingStatuses.Contains(r.Status) && r.StartAt < to && r.EndAt > from)
            .Select(r => new Occupancy(r.AreaId, r.StartAt, r.EndAt, r.Guests))
            .ToListAsync(ct);

        var slots = times
            .Select(time =>
            {
                var start = VietnamTime.ToUtc(day, time);
                var end = start.AddMinutes(DurationMinutes);
                var seats = activeAreas
                    .Select(a => new AreaSeatsDto(a.Id, Math.Max(0, a.Capacity - occupied
                        .Where(o => o.AreaId == a.Id && o.StartAt < end && o.EndAt > start)
                        .Sum(o => o.Guests))))
                    .ToList();

                return new BookingSlotDto(time.ToString("HH:mm"), seats);
            })
            .ToList();

        return new AvailabilityDto(day, MaxDaysAhead, DurationMinutes, activeAreas, slots);
    }

    public Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken ct = default)
        => unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            VietnamTime.TryParseTime(request.Time, out var time);

            if (!(await GetSlotsAsync(request.Date, token)).Contains(time))
                throw new BadRequestException(
                    "Khung giờ này không nhận đặt bàn, vui lòng chọn giờ khác.", ErrorCodes.Booking.TimeInvalid);

            var area = await areas.Query().FirstOrDefaultAsync(a => a.Id == request.AreaId && a.IsActive, token)
                ?? throw new NotFoundException("Không tìm thấy khu vực này.");

            var start = VietnamTime.ToUtc(request.Date, time);
            var end = start.AddMinutes(DurationMinutes);
            var occupied = await reservations.Query()
                .Where(r => r.AreaId == area.Id && HoldingStatuses.Contains(r.Status) && r.StartAt < end && r.EndAt > start)
                .SumAsync(r => r.Guests, token);

            if (occupied + request.Guests > area.OnlineCapacity)
                throw new ConflictException(
                    $"{area.Name} không đủ chỗ cho {request.Guests} người lúc {request.Time}. Vui lòng chọn khu vực hoặc giờ khác.",
                    ErrorCodes.Booking.AreaFull);

            area.RegisterBooking();

            var reservation = new Reservation(
                await CreateCodeAsync(token), area, request.CustomerName, PhoneNumber.Normalize(request.Phone),
                request.Guests, start, end, request.Note);

            await reservations.AddAsync(reservation, token);
            await unitOfWork.SaveChangesAsync(token);

            return ToDto(reservation);
        }, ct);

    public async Task<ReservationDto> LookupAsync(LookupRequest request, CancellationToken ct = default)
        => ToDto(await FindAsync(request, ct));

    public async Task<ReservationDto> CancelAsync(LookupRequest request, CancellationToken ct = default)
    {
        var reservation = await FindAsync(request, ct);
        reservation.CancelByCustomer(clock.GetUtcNow().UtcDateTime);
        await unitOfWork.SaveChangesAsync(ct);

        return ToDto(reservation);
    }

    private async Task<IReadOnlyList<TimeOnly>> GetSlotsAsync(DateOnly date, CancellationToken ct)
    {
        var now = VietnamTime.Now(clock);
        var today = DateOnly.FromDateTime(now);

        if (date < today || date > today.AddDays(MaxDaysAhead))
            return [];

        var hours = await settings.GetDayHoursAsync(date, ct);
        return hours is null
            ? []
            : TimeSlots.Build(hours.Open, hours.Close, LastArrivalBeforeClose, date, now.AddMinutes(LeadMinutes));
    }

    private async Task<string> CreateCodeAsync(CancellationToken ct)
    {
        while (true)
        {
            var code = PublicCode.Create(CodePrefix);
            if (!await reservations.Query().AnyAsync(r => r.Code == code, ct))
                return code;
        }
    }

    private async Task<Reservation> FindAsync(LookupRequest request, CancellationToken ct)
    {
        var code = PublicCode.Normalize(request.Code);
        var phone = PhoneNumber.Normalize(request.Phone);

        return await reservations.Query().Include(r => r.Area)
                .FirstOrDefaultAsync(r => r.Code == code && r.Phone == phone, ct)
            ?? throw new NotFoundException("Không tìm thấy lượt đặt bàn. Bạn kiểm tra lại mã và số điện thoại nhé.");
    }

    private ReservationDto ToDto(Reservation reservation) => new(
        reservation.Code,
        reservation.Status,
        reservation.Area.Name,
        reservation.StartAt,
        reservation.EndAt,
        reservation.Guests,
        reservation.CustomerName,
        reservation.Phone,
        reservation.Note,
        reservation.CanCustomerCancel(clock.GetUtcNow().UtcDateTime));
}
