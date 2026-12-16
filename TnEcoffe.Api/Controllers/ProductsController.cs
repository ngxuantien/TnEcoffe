using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Catalog;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController(ICatalogService catalog) : ControllerBase
{
    [HttpGet]
    public async Task<BaseResponse<IReadOnlyList<ProductSummaryDto>>> List([FromQuery] ProductListQuery query, CancellationToken ct)
        => BaseResponse<IReadOnlyList<ProductSummaryDto>>.Ok(await catalog.GetProductsAsync(query, ct));

    [HttpGet("{slug}")]
    public async Task<BaseResponse<ProductDetailDto>> Get(string slug, CancellationToken ct)
        => BaseResponse<ProductDetailDto>.Ok(await catalog.GetProductAsync(slug, ct));
}