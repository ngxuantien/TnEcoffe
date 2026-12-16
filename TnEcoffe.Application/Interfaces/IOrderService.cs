using TnEcoffe.Application.Dtos.Common;
using TnEcoffe.Application.Dtos.Sales;

namespace TnEcoffe.Application.Interfaces;

public interface IOrderService
{
    Task<PickupSlotsDto> GetPickupSlotsAsync(DateOnly? date, CancellationToken ct = default);

    Task<OrderDto> CreateAsync(CreateOrderRequest request, CancellationToken ct = default);

    Task<OrderDto> LookupAsync(LookupRequest request, CancellationToken ct = default);

    Task<OrderDto> CancelAsync(LookupRequest request, CancellationToken ct = default);
}
