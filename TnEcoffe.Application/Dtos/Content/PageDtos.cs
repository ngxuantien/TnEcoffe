using TnEcoffe.Domain.Enums.Content;

namespace TnEcoffe.Application.Dtos.Content;

public sealed record PageLinkDto(string Slug, string Title);

public sealed record PageDto(string Slug, string Title, string? Summary, string Content, DateTime UpdatedAt);

public sealed record SendContactRequest(string Name, string Phone, string? Email, ContactTopic Topic, string Message);
