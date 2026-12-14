using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Catalog;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Enums.Catalog;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(ICatalogService catalog) : ControllerBase
{
    [HttpGet]
    public async Task<BaseResponse<IReadOnlyList<CategoryDto>>> List([FromQuery] ProductKind kind, CancellationToken ct)
        => BaseResponse<IReadOnlyList<CategoryDto>>.Ok(await catalog.GetCategoriesAsync(kind, ct));
}
