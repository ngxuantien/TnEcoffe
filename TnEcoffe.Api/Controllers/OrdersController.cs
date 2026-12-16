using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Common;
using TnEcoffe.Application.Dtos.Sales;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/orders")]
public sealed class OrdersController(IOrderService orders) : ControllerBase
{
    [HttpGet("pickup-slots")]
    public async Task<BaseResponse<PickupSlotsDto>> PickupSlots([FromQuery] DateOnly? date, CancellationToken ct)
        => BaseResponse<PickupSlotsDto>.Ok(await orders.GetPickupSlotsAsync(date, ct));

    [HttpPost]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse<OrderDto>> Create(CreateOrderRequest request, CancellationToken ct)
        => BaseResponse<OrderDto>.Ok(await orders.CreateAsync(request, ct));

    [HttpPost("lookup")]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse<OrderDto>> Lookup(LookupRequest request, CancellationToken ct)
        => BaseResponse<OrderDto>.Ok(await orders.LookupAsync(request, ct));

    [HttpPost("cancel")]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse<OrderDto>> Cancel(LookupRequest request, CancellationToken ct)
        => BaseResponse<OrderDto>.Ok(await orders.CancelAsync(request, ct));
}
