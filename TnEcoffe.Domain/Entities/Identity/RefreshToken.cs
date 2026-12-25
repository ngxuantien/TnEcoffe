using TnEcoffe.Domain.Common;

namespace TnEcoffe.Domain.Entities.Identity;

public sealed class RefreshToken : BaseEntity
{
    public Guid UserId { get; private set; }

    public string TokenHash { get; private set; } = default!;

    public Guid FamilyId { get; private set; }

    public bool IsPersistent { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public DateTime ExpiresAt { get; private set; }

    public DateTime? RevokedAt { get; private set; }

    public Guid? ReplacedById { get; private set; }

    private RefreshToken() { }

    public RefreshToken(Guid userId, string tokenHash, Guid familyId, bool isPersistent, DateTime now, TimeSpan lifetime)
    {
        UserId = userId;
        TokenHash = tokenHash;
        FamilyId = familyId;
        IsPersistent = isPersistent;
        CreatedAt = now;
        ExpiresAt = now.Add(lifetime);
    }

    public bool IsActive(DateTime now) => RevokedAt is null && ExpiresAt > now;

    public void Revoke(DateTime now, Guid? replacedById = null)
    {
        if (RevokedAt is not null)
            return;

        RevokedAt = now;
        ReplacedById = replacedById;
    }
}