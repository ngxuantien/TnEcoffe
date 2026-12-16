using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Content;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Enums.Content;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/pages")]
public sealed class PagesController(IContentService content) : ControllerBase
{
    [HttpGet]
    public async Task<BaseResponse<IReadOnlyList<PageLinkDto>>> List([FromQuery] PageKind kind, CancellationToken ct)
        => BaseResponse<IReadOnlyList<PageLinkDto>>.Ok(await content.GetPagesAsync(kind, ct));

    [HttpGet("{slug}")]
    public async Task<BaseResponse<PageDto>> Get(string slug, CancellationToken ct)
        => BaseResponse<PageDto>.Ok(await content.GetPageAsync(slug, ct));
}
