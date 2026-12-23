using System.Security.Cryptography;

namespace TnEcoffe.Application.Common.Security;

public static class TemporaryPassword
{
    private const string Alphabet = "abcdefghjkmnpqrstuvwxyz23456789";
    private const int GroupLength = 4;
    private const int GroupCount = 3;

    public static string Create()
        => string.Join('-', Enumerable.Range(0, GroupCount)
            .Select(_ => RandomNumberGenerator.GetString(Alphabet, GroupLength)));
}
