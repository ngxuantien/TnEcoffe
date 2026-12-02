using TnEcoffe.Application.Dtos.Content;

namespace TnEcoffe.Application.Interfaces;

public interface IContentService
{
    Task<IReadOnlyList<GalleryImageDto>> GetGalleryAsync(int limit, CancellationToken ct = default);

    Task SubscribeNewsletterAsync(SubscribeNewsletterRequest request, CancellationToken ct = default);
}