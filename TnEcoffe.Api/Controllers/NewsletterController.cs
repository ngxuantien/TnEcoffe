using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Content;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/newsletter")]
public sealed class NewsletterController(IContentService content) : ControllerBase
{
    [HttpPost("subscriptions")]
    [EnableRateLimiting(RateLimits.PublicWrite)]
    public async Task<BaseResponse> Subscribe(SubscribeNewsletterRequest request, CancellationToken ct)
    {
        await content.SubscribeNewsletterAsync(request, ct);
        return BaseResponse.Ok("Cảm ơn bạn đã đăng ký nhận tin.");
    }
}