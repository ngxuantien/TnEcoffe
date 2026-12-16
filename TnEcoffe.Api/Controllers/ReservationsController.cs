using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Booking;
using TnEcoffe.Application.Dtos.Common;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/reservations")]
public sealed class ReservationsController(IReservationService reservations) : ControllerBase
{
    [HttpGet("availability")]
    public async Task<BaseResponse<AvailabilityDto>> Availability([FromQuery] DateOnly? date, CancellationToken ct)
        => BaseResponse<AvailabilityDto>.Ok(await reservations.GetAvailabilityAsync(date, ct));

    [HttpPost]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse<ReservationDto>> Create(CreateReservationRequest request, CancellationToken ct)
        => BaseResponse<ReservationDto>.Ok(await reservations.CreateAsync(request, ct));

    [HttpPost("lookup")]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse<ReservationDto>> Lookup(LookupRequest request, CancellationToken ct)
        => BaseResponse<ReservationDto>.Ok(await reservations.LookupAsync(request, ct));

    [HttpPost("cancel")]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse<ReservationDto>> Cancel(LookupRequest request, CancellationToken ct)
        => BaseResponse<ReservationDto>.Ok(await reservations.CancelAsync(request, ct));
}
