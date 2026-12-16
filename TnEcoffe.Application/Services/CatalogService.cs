using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TnEcoffe.Application.Abstractions;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Common.Exceptions;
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
    private const int RelatedCount = 4;

    private static readonly Expression<Func<Product, long>> PriceFrom = p => p.Variants.Where(v => v.IsActive).Min(v => (long?)v.Price) ?? 0;

    public async Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync(ProductKind kind, CancellationToken ct = default)
        => await categories.Query()
            .Where(c => c.Kind == kind && c.IsVisible)
            .OrderBy(c => c.SortOrder).ThenBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Slug))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<ProductSummaryDto>> GetProductsAsync(ProductListQuery query, CancellationToken ct = default)
    {
        var q = Visible().Where(p => p.Kind == query.Kind);

        if (!string.IsNullOrWhiteSpace(query.Category))
        {
            var slug = query.Category.Trim().ToLowerInvariant();
            q = q.Where(p => p.Category.Slug == slug);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            q = q.Where(p =>
                SqlFunctions.Unaccent(p.Name + " " + (p.ShortDescription ?? "")).ToLower()
                    .Contains(SqlFunctions.Unaccent(term).ToLower()));
        }

        if (query.Featured)
            q = q.Where(p => p.IsFeatured);

        if (query.IsNew)
            q = q.Where(p => p.IsNew);

        q = query.Sort switch
        {
            ProductSort.PriceAsc => q.OrderBy(PriceFrom).ThenBy(p => p.Name),
            ProductSort.PriceDesc => q.OrderByDescending(PriceFrom).ThenBy(p => p.Name),
            _ when query.Featured => q.OrderBy(p => p.FeaturedOrder).ThenBy(p => p.Name),
            _ => q.OrderBy(p => p.Category.SortOrder).ThenBy(p => p.Name),
        };

        return await ToSummary(q.Take(Math.Clamp(query.Limit, 1, MaxLimit))).ToListAsync(ct);
    }

    public async Task<ProductDetailDto> GetProductAsync(string slug, CancellationToken ct = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        var current = Visible().Where(p => p.Slug == normalizedSlug);

        var product = await ToSummary(current).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy sản phẩm.");

        var extra = await current
            .Select(p => new
            {
                p.Description,
                Images = p.Images
                    .OrderByDescending(i => i.IsPrimary).ThenBy(i => i.SortOrder)
                    .Select(i => new ProductImageDto(i.Url, i.AltText))
                    .ToList(),
            })
            .FirstAsync(ct);

        var related = await ToSummary(Visible()
                .Where(p => p.Kind == product.Kind && p.Id != product.Id)
                .OrderByDescending(p => p.Category.Slug == product.CategorySlug)
                .ThenByDescending(p => p.IsFeatured).ThenBy(p => p.Name)
                .Take(RelatedCount))
            .ToListAsync(ct);

        return new ProductDetailDto(product, extra.Description, extra.Images, related);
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
            p.Variants.Where(v => v.IsActive).OrderBy(v => v.SortOrder).Select(v => new ProductVariantDto(v.Id, v.Name, v.Price, v.IsDefault, v.StockQuantity)).ToList(),
            p.IsAvailable,
            p.IsNew));
}