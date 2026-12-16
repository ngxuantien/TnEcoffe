using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Common;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Dtos.Content;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Entities.Content;
using TnEcoffe.Domain.Enums.Content;

namespace TnEcoffe.Application.Services;

internal sealed class ContentService(
    IReadRepository<GalleryImage> gallery,
    IReadRepository<Page> pages,
    IRepository<ContactMessage> contactMessages,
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

    public async Task<IReadOnlyList<PageLinkDto>> GetPagesAsync(PageKind kind, CancellationToken ct = default)
        => await pages.Query()
            .Where(x => x.Kind == kind && x.IsPublished)
            .OrderBy(x => x.SortOrder).ThenBy(x => x.Title)
            .Select(x => new PageLinkDto(x.Slug, x.Title))
            .ToListAsync(ct);

    public async Task<PageDto> GetPageAsync(string slug, CancellationToken ct = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        return await pages.Query()
            .Where(x => x.Slug == normalizedSlug && x.IsPublished)
            .Select(x => new PageDto(x.Slug, x.Title, x.Summary, x.Content, x.UpdatedAt ?? x.CreatedAt))
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Không tìm thấy trang này.");
    }

    public async Task SendContactAsync(SendContactRequest request, CancellationToken ct = default)
    {
        await contactMessages.AddAsync(new ContactMessage(
            request.Name, PhoneNumber.Normalize(request.Phone), request.Email, request.Topic, request.Message), ct);

        await unitOfWork.SaveChangesAsync(ct);
    }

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