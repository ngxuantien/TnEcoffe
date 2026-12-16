namespace TnEcoffe.Application.Dtos.Content;

public sealed record PageLinkDto(string Slug, string Title);

public sealed record PageDto(string Slug, string Title, string? Summary, string Content, DateTime UpdatedAt);
