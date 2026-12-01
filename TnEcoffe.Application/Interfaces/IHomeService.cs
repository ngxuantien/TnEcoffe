using TnEcoffe.Application.Dtos.Home;

namespace TnEcoffe.Application.Interfaces;

public interface IHomeService
{
    Task<HomeDto> GetHomeAsync(CancellationToken ct = default);
}