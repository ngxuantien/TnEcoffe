using System.ComponentModel.DataAnnotations;

namespace TnEcoffe.Application.Dtos.Content;

public sealed record GalleryImageDto(string Url, string? Caption);

public sealed class SubscribeNewsletterRequest
{
    [Required(ErrorMessage = "Vui lòng nhập email.")]
    [EmailAddress(ErrorMessage = "Email không hợp lệ.")]
    [MaxLength(254)]
    public string Email { get; init; } = "";

    [MaxLength(30)]
    public string? Source { get; init; }
}