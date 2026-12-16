using TnEcoffe.Application.Dtos.Settings;

namespace TnEcoffe.Application.Interfaces;

public interface ISettingsService
{
    Task<StoreOverviewDto> GetOverviewAsync(CancellationToken ct = default);

    Task<DayHours?> GetDayHoursAsync(DateOnly date, CancellationToken ct = default);
}