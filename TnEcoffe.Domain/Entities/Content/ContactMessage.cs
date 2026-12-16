using TnEcoffe.Domain.Common;
using TnEcoffe.Domain.Enums.Content;

namespace TnEcoffe.Domain.Entities.Content;

public sealed class ContactMessage : AuditableEntity
{
    public string Name { get; private set; } = default!;

    public string Phone { get; private set; } = default!;

    public string? Email { get; private set; }

    public ContactTopic Topic { get; private set; }

    public string Message { get; private set; } = default!;

    public bool IsHandled { get; private set; }

    private ContactMessage() { }

    public ContactMessage(string name, string phone, string? email, ContactTopic topic, string message)
    {
        Name = name.Trim();
        Phone = phone;
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        Topic = topic;
        Message = message.Trim();
    }
}
