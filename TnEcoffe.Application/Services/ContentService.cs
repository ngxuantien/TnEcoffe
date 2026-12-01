using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Dtos.Content;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Entities.Content;

namespace TnEcoffe.Application.Services;

internal sealed class ContentService(
    IReadRepository<GalleryImage> gallery,
    IRepository<NewsletterSubscriber> subscribers,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IContentService
{
    private static readonly HashSet<string> AllowedSources = ["footer", "contact", "checkout"];

    public async Task<IReadOnlyList<GalleryImageDto>> GetGalleryAsync(int limit, CancellationToken ct = default)
        => await gallery.Query()
            .Where(x => x.IsActive)
            .OrderBy(x => x.SortOrder)
            .Take(limit)
            .Select(x => new GalleryImageDto(x.Url, x.Caption))
            .ToListAsync(ct);

    public async Task SubscribeNewsletterAsync(SubscribeNewsletterRequest request, CancellationToken ct = default)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var source = request.Source is not null && AllowedSources.Contains(request.Source) ? request.Source : "footer";
        var now = clock.GetUtcNow().UtcDateTime;

        var existing = await subscribers.Query().FirstOrDefaultAsync(x => x.Email == email, ct);

        if (existing is null)
            await subscribers.AddAsync(new NewsletterSubscriber(email, source, now), ct);
        else if (existing.UnsubscribedAt is not null)
            existing.Resubscribe(now);
        else
            return;

        await unitOfWork.SaveChangesAsync(ct);
    }
}