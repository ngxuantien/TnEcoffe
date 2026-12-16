using TnEcoffe.Application.Dtos.Content;
using TnEcoffe.Domain.Enums.Content;

namespace TnEcoffe.Application.Interfaces;

public interface IContentService
{
    Task<IReadOnlyList<GalleryImageDto>> GetGalleryAsync(int limit, CancellationToken ct = default);

    Task<IReadOnlyList<PageLinkDto>> GetPagesAsync(PageKind kind, CancellationToken ct = default);

    Task<PageDto> GetPageAsync(string slug, CancellationToken ct = default);

    Task SendContactAsync(SendContactRequest request, CancellationToken ct = default);

    Task SubscribeNewsletterAsync(SubscribeNewsletterRequest request, CancellationToken ct = default);
}