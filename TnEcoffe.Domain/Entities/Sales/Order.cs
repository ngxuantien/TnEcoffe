using TnEcoffe.Domain.Common;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Enums.Sales;

namespace TnEcoffe.Domain.Entities.Sales;

public sealed class Order : AuditableEntity
{
    private readonly List<OrderItem> _items = [];

    public string Code { get; private set; } = default!;

    public string CustomerName { get; private set; } = default!;

    public string Phone { get; private set; } = default!;

    public string? Note { get; private set; }

    public DateTime? PickupAt { get; private set; }

    public OrderStatus Status { get; private set; } = OrderStatus.Pending;

    public long Total { get; private set; }

    public IReadOnlyCollection<OrderItem> Items => _items;

    private Order() { }

    public Order(string code, string customerName, string phone, string? note, DateTime? pickupAt)
    {
        Code = code;
        CustomerName = customerName.Trim();
        Phone = phone;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        PickupAt = pickupAt;
    }

    public bool CanCustomerCancel => Status == OrderStatus.Pending;

    public void AddItem(Guid productId, Guid variantId, string productName, string variantName, long unitPrice,
        int quantity, string? note)
    {
        var item = new OrderItem(Id, productId, variantId, productName, variantName, unitPrice, quantity, note, _items.Count);
        _items.Add(item);
        Total += item.LineTotal;
    }

    public void CancelByCustomer()
    {
        if (Status == OrderStatus.Cancelled)
            throw new DomainException(ErrorCodes.Order.CannotCancel, "Đơn này đã được hủy trước đó.");

        if (!CanCustomerCancel)
            throw new DomainException(ErrorCodes.Order.CannotCancel, "Quán đã nhận đơn nên không hủy được nữa. Vui lòng gọi cho quán.");

        Status = OrderStatus.Cancelled;
    }
}
