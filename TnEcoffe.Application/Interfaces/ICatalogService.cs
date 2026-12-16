using TnEcoffe.Application.Dtos.Catalog;
using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Application.Interfaces;

public interface ICatalogService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(ProductKind kind, CancellationToken ct = default);

    Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync(ProductListQuery query, CancellationToken ct = default);

    Task<ProductDetailDto> GetProductAsync(string slug, CancellationToken ct = default);

    Task<int> CountProductsAsync(ProductKind kind, CancellationToken ct = default);
}