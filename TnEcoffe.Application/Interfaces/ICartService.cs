using System;
using System.Collections.Generic;
using System.Text;
using TnEcoffe.Application.Dtos.Cart;

namespace TnEcoffe.Application.Interfaces;

public interface ICartService
{
    Task<CartQuoteDto> QuoteAsync(CartQuoteRequest request, CancellationToken ct = default);
}
