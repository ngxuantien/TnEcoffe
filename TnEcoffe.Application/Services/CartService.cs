using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Dtos.Cart;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Entities.Catalog;

namespace TnEcoffe.Application.Services;

internal sealed class CartService(IReadRepository<Product> products) : ICartService
{
    private sealed record VariantInfo(Guid Id, long Price, int? StockQuantity, bool IsAvailable);

    public async Task<CartQuoteDto> QuoteAsync(CartQuoteRequest request, CancellationToken ct = default)
    {
        var quantities = request.Items
            .GroupBy(i => i.VariantId)
            .ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));

        var variantIds = quantities.Keys.ToList();

        var variants = await products.Query()
            .Where(p => p.IsActive && p.Category.IsVisible)
            .SelectMany(p => p.Variants
                .Where(v => v.IsActive && variantIds.Contains(v.Id))
                .Select(v => new VariantInfo(v.Id, v.Price, v.StockQuantity, p.IsAvailable)))
            .ToDictionaryAsync(v => v.Id, ct);

        var lines = request.Items
            .Select(i => ToLine(i, variants.GetValueOrDefault(i.VariantId), quantities[i.VariantId]))
            .ToList();

        return new CartQuoteDto(lines, lines.Sum(l => l.LineTotal));
    }

    private static CartQuoteLineDto ToLine(CartItemRequest item, VariantInfo? variant, int totalQuantity)
    {
        var status = GetStatus(variant, totalQuantity);
        var unitPrice = variant?.Price ?? 0;
        var lineTotal = status == CartLineStatus.Available ? unitPrice * item.Quantity : 0;

        return new CartQuoteLineDto(
            item.VariantId, item.Quantity, unitPrice, lineTotal, variant?.StockQuantity, status);
    }

    private static CartLineStatus GetStatus(VariantInfo? variant, int totalQuantity) => variant switch
    {
        null => CartLineStatus.Discontinued,
        { IsAvailable: false } or { StockQuantity: 0 } => CartLineStatus.SoldOut,
        { StockQuantity: { } stock } when stock < totalQuantity => CartLineStatus.NotEnoughStock,
        _ => CartLineStatus.Available,
    };
}
