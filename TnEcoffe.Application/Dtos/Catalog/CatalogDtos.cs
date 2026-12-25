using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Application.Dtos.Catalog;

public sealed record CategoryDto(Guid Id, string Name, string Slug);

public sealed record ProductVariantDto(Guid Id, string Name, long Price, bool IsDefault, int? StockQuantity);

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
    IReadOnlyList<ProductVariantDto> Variants,
    bool IsAvailable,
    bool IsNew);

public sealed record ProductImageDto(string Url, string? AltText);

public sealed record ProductDetailDto(
    ProductSummaryDto Product,
    string? Description,
    IReadOnlyList<ProductImageDto> Images,
    IReadOnlyList<ProductSummaryDto> Related);

public enum ProductSort
{
    Default,
    PriceAsc,
    PriceDesc
}

public sealed class ProductListQuery
{
    public ProductKind Kind { get; init; } = ProductKind.Drink;

    public string? Category { get; init; }

    public bool Featured { get; init; }

    public int Limit { get; init; } = 12;

    public string? Search { get; init; }

    public bool IsNew { get; init; }

    public ProductSort Sort { get; init; } = ProductSort.Default;
}