using System.Text.RegularExpressions;

namespace TnEcoffe.Application.Common;

public static partial class PhoneNumber
{
    public static string Normalize(string? value)
    {
        var compact = SeparatorRegex().Replace(value ?? "", "");
        return compact.StartsWith("+84") ? "0" + compact[3..] : compact;
    }

    public static bool IsValid(string? value) => PhoneRegex().IsMatch(Normalize(value));

    [GeneratedRegex(@"[\s.\-()]")]
    private static partial Regex SeparatorRegex();

    [GeneratedRegex(@"^0[0-9]{9}\z")]
    private static partial Regex PhoneRegex();
}
