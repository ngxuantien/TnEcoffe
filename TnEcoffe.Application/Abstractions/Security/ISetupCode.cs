namespace TnEcoffe.Application.Abstractions.Security;

public interface ISetupCode
{
    bool Matches(string? code);
}
