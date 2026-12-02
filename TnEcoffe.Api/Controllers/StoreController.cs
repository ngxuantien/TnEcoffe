using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Settings;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/store")]
public sealed class StoreController(ISettingsService settings) : ControllerBase
{
    [HttpGet]
    public async Task<BaseResponse<StoreOverviewDto>> Get(CancellationToken ct)
        => BaseResponse<StoreOverviewDto>.Ok(await settings.GetOverviewAsync(ct));
}