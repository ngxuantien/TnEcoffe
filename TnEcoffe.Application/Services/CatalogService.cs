using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Dtos.Catalog;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Entities.Catalog;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Application.Services;

internal sealed class CatalogService(
    IReadRepository<Product> products,
    IReadRepository<Category> categories) : ICatalogService
{
    private const int MaxLimit = 48;

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(ProductKind kind, CancellationToken ct = default)
        => await categories.Query()
            .Where(c => c.Kind == kind && c.IsVisible)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync(
        ProductListQuery query, CancellationToken ct = default)
    {
        var q = Visible().Where(p => p.Kind == query.Kind);

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var slug = query.Category.Trim().ToLowerInvariant();
            q = q.Where(p => p.Category.Slug == slug);
        }

        if (query.Featured)
            q = q.Where(p => p.IsFeatured);

        q = query.Featured
            ? q.OrderBy(p => p.FeaturedOrder).ThenBy(p => p.Name)
            : q.OrderBy(p => p.Category.SortOrder).ThenBy(p => p.Name);

        return await ToSummary(q.Take(Math.Clamp(query.Limit, 1, MaxLimit))).ToListAsync(ct);
    }

    public Task<int> CountProductsAsync(ProductKind kind, CancellationToken ct = default)
        => Visible().CountAsync(p => p.Kind == kind, ct);

    private IQueryable<Product> Visible()
        => products.Query().Where(p => p.IsActive && p.Category.IsVisible);

    private static IQueryable<ProductSummaryDto> ToSummary(IQueryable<Product> query)
        => query.Select(p => new ProductSummaryDto(
            p.Id,
            p.Kind,
            p.Name,
            p.Slug,
            p.ShortDescription,
            p.Category.Name,
            p.Category.Slug,
            p.Images.Where(i => i.IsPrimary).Select(i => i.Url).FirstOrDefault(),
            p.Variants.Where(v => v.IsActive).Min(v => (long?)v.Price) ?? 0,
            p.Variants.Where(v => v.IsActive).Select(v => v.Price).Distinct().Count() > 1,
            p.Variants.Where(v => v.IsActive).OrderBy(v => v.SortOrder).Select(v => v.Name).ToList(),
            p.IsAvailable,
            p.IsNew));
}