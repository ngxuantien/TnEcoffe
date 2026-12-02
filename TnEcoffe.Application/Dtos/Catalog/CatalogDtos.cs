using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Application.Dtos.Catalog;

public sealed record CategoryDto(Guid Id, string Name, string Slug);

public sealed record ProductSummaryDto(
    Guid Id,
    ProductKind Kind,
    string Name,
    string Slug,
    string? ShortDescription,
    string CategoryName,
    string CategorySlug,
    string? ImageUrl,
    long PriceFrom,
    bool HasMultiplePrices,
    IReadOnlyList<string> VariantNames,
    bool IsAvailable,
    bool IsNew);

public sealed class ProductListQuery
{
    public ProductKind Kind { get; init; } = ProductKind.Drink;

    public string? Category { get; init; }

    public bool Featured { get; init; }

    public int Limit { get; init; } = 12;
}