using Microsoft.AspNetCore.Mvc;
using TnEcoffe.Api.Common;
using TnEcoffe.Application.Dtos.Cart;
using TnEcoffe.Application.Interfaces;

namespace TnEcoffe.Api.Controllers;

[ApiController]
[Route("api/cart")]
public sealed class CartController(ICartService cart) : ControllerBase
{
    [HttpPost("quote")]
    public async Task<BaseResponse<CartQuoteDto>> Quote(CartQuoteRequest request, CancellationToken ct)
        => BaseResponse<CartQuoteDto>.Ok(await cart.QuoteAsync(request, ct));
}
