using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Home;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/home")]
public sealed class HomeController(IHomeService home) : ControllerBase
{
    [HttpGet]
    public async Task<BaseResponse<HomeDto>> Get(CancellationToken ct)
        => BaseResponse<HomeDto>.Ok(await home.GetHomeAsync(ct));
}