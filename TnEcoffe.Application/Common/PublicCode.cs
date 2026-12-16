using System.Security.Cryptography;

namespace TnEcoffe.Application.Common;

public static class PublicCode
{
    private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";

    public static string Create(string prefix) => prefix + RandomNumberGenerator.GetString(Alphabet, 7);

    public static string Normalize(string? value) => (value ?? "").Trim().TrimStart('#').ToUpperInvariant();
}
