using TnEcoffe.Domain.Enums.Booking;

namespace TnEcoffe.Application.Dtos.Booking;

public sealed record BookingAreaDto(Guid Id, string Name, string? Description, int Capacity);

public sealed record AreaSeatsDto(Guid AreaId, int Remaining);

public sealed record BookingSlotDto(string Time, IReadOnlyList<AreaSeatsDto> Areas);

public sealed record AvailabilityDto(
    DateOnly Date,
    int MaxDaysAhead,
    int DurationMinutes,
    IReadOnlyList<BookingAreaDto> Areas,
    IReadOnlyList<BookingSlotDto> Slots);

public sealed record CreateReservationRequest(
    DateOnly Date,
    string Time,
    int Guests,
    Guid AreaId,
    string CustomerName,
    string Phone,
    string? Note);

public sealed record PhoneLookupRequest(string Phone);

public sealed record CancelReservationRequest(string Code, string Phone);

public sealed record ReservationSummaryDto(
    string CodeEnding,
    ReservationStatus Status,
    string AreaName,
    DateTime StartAt,
    int Guests,
    bool CanCancel);

public sealed record ReservationDto(
    string Code,
    ReservationStatus Status,
    string AreaName,
    DateTime StartAt,
    DateTime EndAt,
    int Guests,
    string CustomerName,
    string Phone,
    string? Note,
    bool CanCancel);
