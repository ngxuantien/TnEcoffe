using TnEcoffe.Domain.Common;
using TnEcoffe.Domain.Common.Errors;

namespace TnEcoffe.Domain.Entities.Sales;

public sealed class OrderItem : BaseEntity
{
    public Guid OrderId { get; private set; }

    public Guid ProductId { get; private set; }

    public Guid VariantId { get; private set; }

    public string ProductName { get; private set; } = default!;

    public string VariantName { get; private set; } = default!;

    public long UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public long LineTotal { get; private set; }

    public string? Note { get; private set; }

    public int SortOrder { get; private set; }

    private OrderItem() { }

    internal OrderItem(Guid orderId, Guid productId, Guid variantId, string productName, string variantName,
        long unitPrice, int quantity, string? note, int sortOrder)
    {
        if (quantity <= 0)
            throw new DomainException(ErrorCodes.Order.QuantityInvalid, "Số lượng phải lớn hơn 0.");

        OrderId = orderId;
        ProductId = productId;
        VariantId = variantId;
        ProductName = productName;
        VariantName = variantName;
        UnitPrice = unitPrice;
        Quantity = quantity;
        LineTotal = unitPrice * quantity;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        SortOrder = sortOrder;
    }
}
