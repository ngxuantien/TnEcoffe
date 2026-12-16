using System;
using System.Collections.Generic;
using System.Text;

namespace TnEcoffe.Application.Dtos.Cart;

public sealed record CartItemRequest(Guid VariantId, int Quantity);

public sealed record CartQuoteRequest(IReadOnlyList<CartItemRequest> Items);

public enum CartLineStatus
{
    Available,
    SoldOut,
    NotEnoughStock,
    Discontinued
}

public sealed record CartQuoteLineDto(
    Guid VariantId,
    int Quantity,
    long UnitPrice,
    long LineTotal,
    int? StockQuantity,
    CartLineStatus Status);

public sealed record CartQuoteDto(IReadOnlyList<CartQuoteLineDto> Lines, long Subtotal);
