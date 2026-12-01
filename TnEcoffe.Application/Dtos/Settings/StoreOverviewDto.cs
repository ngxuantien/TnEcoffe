namespace TnEcoffe.Application.Dtos.Settings;

public sealed record StoreOverviewDto(
    StoreInfoDto Info,
    IReadOnlyList<OpeningHourDto> OpeningHours,
    TodayHoursDto Today);

public sealed record TodayHoursDto(
    DateOnly Date,
    bool IsOpenToday,
    string? OpenTime,
    string? CloseTime,
    bool IsOpenNow,
    string? Note);