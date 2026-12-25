using TnEcoffe.Application.Dtos.Booking;

namespace TnEcoffe.Application.Interfaces;

public interface IReservationService
{
    Task<AvailabilityDto> GetAvailabilityAsync(DateOnly? date, CancellationToken ct = default);

    Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ReservationSummaryDto>> LookupAsync(PhoneLookupRequest request, CancellationToken ct = default);

    Task<ReservationDto> CancelAsync(CancelReservationRequest request, CancellationToken ct = default);
}
