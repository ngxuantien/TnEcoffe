using TnEcoffe.Application.Dtos.Catalog;
using TnEcoffe.Application.Dtos.Content;

namespace TnEcoffe.Application.Dtos.Home;

public sealed record HomeDto(
    IReadOnlyList<CategoryDto> DrinkCategories,
    IReadOnlyList<ProductSummaryDto> FeaturedDrinks,
    IReadOnlyList<ProductSummaryDto> FeaturedRetail,
    IReadOnlyList<GalleryImageDto> Gallery,
    int DrinkCount);