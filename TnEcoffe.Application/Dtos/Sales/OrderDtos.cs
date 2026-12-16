using TnEcoffe.Domain.Enums.Sales;

namespace TnEcoffe.Application.Dtos.Sales;

public sealed record PickupSlotsDto(DateOnly Date, bool CanPickupNow, IReadOnlyList<string> Slots);

public sealed record OrderItemRequest(Guid VariantId, int Quantity, string? Note);

public sealed record CreateOrderRequest(
    string CustomerName,
    string Phone,
    string? Note,
    DateOnly? PickupDate,
    string? PickupTime,
    long ExpectedTotal,
    IReadOnlyList<OrderItemRequest> Items);

public sealed record OrderItemDto(
    string ProductName,
    string VariantName,
    long UnitPrice,
    int Quantity,
    long LineTotal,
    string? Note);

public sealed record OrderDto(
    string Code,
    OrderStatus Status,
    string CustomerName,
    string Phone,
    string? Note,
    DateTime? PickupAt,
    DateTime CreatedAt,
    long Total,
    bool CanCancel,
    IReadOnlyList<OrderItemDto> Items);
