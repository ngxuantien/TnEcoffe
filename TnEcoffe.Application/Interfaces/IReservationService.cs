using TnEcoffe.Application.Dtos.Booking;
using TnEcoffe.Application.Dtos.Common;

namespace TnEcoffe.Application.Interfaces;

public interface IReservationService
{
    Task<AvailabilityDto> GetAvailabilityAsync(DateOnly? date, CancellationToken ct = default);

    Task<ReservationDto> CreateAsync(CreateReservationRequest request, CancellationToken ct = default);

    Task<ReservationDto> LookupAsync(LookupRequest request, CancellationToken ct = default);

    Task<ReservationDto> CancelAsync(LookupRequest request, CancellationToken ct = default);
}
