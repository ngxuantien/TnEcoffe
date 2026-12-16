using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Content;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/contact")]
public sealed class ContactController(IContentService content) : ControllerBase
{
    [HttpPost]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse> Send(SendContactRequest request, CancellationToken ct)
    {
        await content.SendContactAsync(request, ct);
        return BaseResponse.Ok("Quán đã nhận được lời nhắn và sẽ liên hệ lại với bạn.");
    }
}
