using TnEcoffe.Application.Dtos.Catalog;
using TnEcoffe.Application.Dtos.Home;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Application.Services;

internal sealed class HomeService(ICatalogService catalog, IContentService content) : IHomeService
{
    public async Task<HomeDto> GetHomeAsync(CancellationToken ct = default)
    {
        var drinkCategories = await catalog.GetCategoriesAsync(ProductKind.Drink, ct);
        var featuredDrinks = await catalog.GetProductsAsync(
            new ProductListQuery { Kind = ProductKind.Drink, Featured = true, Limit = 4 }, ct);
        var featuredRetail = await catalog.GetProductsAsync(
            new ProductListQuery { Kind = ProductKind.Retail, Featured = true, Limit = 4 }, ct);
        var gallery = await content.GetGalleryAsync(5, ct);
        var drinkCount = await catalog.CountProductsAsync(ProductKind.Drink, ct);

        return new HomeDto(drinkCategories, featuredDrinks, featuredRetail, gallery, drinkCount);
    }
}