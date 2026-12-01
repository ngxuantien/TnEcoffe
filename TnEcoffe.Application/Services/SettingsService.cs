using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Common.Exceptions;
using TnEcoffe.Application.Dtos.Settings;
using TnEcoffe.Application.Interfaces;
using TnEcoffe.Domain.Entities.Settings;

namespace TnEcoffe.Application.Services;

internal sealed class SettingsService(
    IReadRepository<StoreSetting> settings,
    IReadRepository<OpeningHour> openingHours,
    IReadRepository<SpecialDay> specialDays,
    TimeProvider clock) : ISettingsService
{
    private const string StoreInfoKey = "store_info";

    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private static readonly TimeZoneInfo VietnamTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");

    public async Task<StoreOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        var info = await GetStoreInfoAsync(ct);
        var week = await openingHours.Query().ToListAsync(ct);

        var now = TimeZoneInfo.ConvertTime(clock.GetUtcNow(), VietnamTimeZone);
        var today = DateOnly.FromDateTime(now.DateTime);
        var currentTime = TimeOnly.FromDateTime(now.DateTime);

        var special = await specialDays.Query().FirstOrDefaultAsync(x => x.Date == today, ct);
        var regular = week.FirstOrDefault(x => x.DayOfWeek == now.DayOfWeek);

        var todayDto = special is not null
            ? BuildToday(today, !special.IsClosed, special.OpenTime, special.CloseTime, special.Note, currentTime)
            : BuildToday(today, regular?.IsOpen ?? false, regular?.OpenTime, regular?.CloseTime, null, currentTime);

        var weekDto = week
            .OrderBy(x => ((int)x.DayOfWeek + 6) % 7)
            .Select(x => new OpeningHourDto(
                (int)x.DayOfWeek,
                x.IsOpen,
                x.OpenTime?.ToString("HH:mm"),
                x.CloseTime?.ToString("HH:mm")))
            .ToList();

        return new StoreOverviewDto(info, weekDto, todayDto);
    }

    private async Task<StoreInfoDto> GetStoreInfoAsync(CancellationToken ct)
    {
        var json = await settings.Query()
            .Where(x => x.Key == StoreInfoKey)
            .Select(x => x.Value)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Chưa cấu hình thông tin quán.");

        return JsonSerializer.Deserialize<StoreInfoDto>(json, JsonOptions)!;
    }

    private static TodayHoursDto BuildToday(
        DateOnly date, bool isOpen, TimeOnly? open, TimeOnly? close, string? note, TimeOnly now)
        => new(
            date,
            isOpen,
            isOpen ? open?.ToString("HH:mm") : null,
            isOpen ? close?.ToString("HH:mm") : null,
            isOpen && now >= open && now < close,
            note);
}