namespace TnEcoffe.Application.Common;

public static class PlainText
{
    public static bool IsSingleLine(string? value) => value is null || !value.Any(char.IsControl);

    public static bool IsMultiLine(string? value)
        => value is null || !value.Any(c => char.IsControl(c) && c is not ('\r' or '\n' or '\t'));
}
