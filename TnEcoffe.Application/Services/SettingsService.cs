using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TnEcoffe.Application.Abstractions.Repositories;
using TnEcoffe.Application.Common;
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

    public async Task<StoreOverviewDto> GetOverviewAsync(CancellationToken ct = default)
    {
        var info = await GetStoreInfoAsync(ct);
        var week = await openingHours.Query().ToListAsync(ct);

        var now = VietnamTime.Now(clock);
        var today = DateOnly.FromDateTime(now);
        var currentTime = TimeOnly.FromDateTime(now);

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

    public async Task<DayHours?> GetDayHoursAsync(DateOnly date, CancellationToken ct = default)
    {
        var special = await specialDays.Query().FirstOrDefaultAsync(x => x.Date == date, ct);
        if (special is not null)
            return ToDayHours(!special.IsClosed, special.OpenTime, special.CloseTime);

        var regular = await openingHours.Query().FirstOrDefaultAsync(x => x.DayOfWeek == date.DayOfWeek, ct);
        return ToDayHours(regular?.IsOpen ?? false, regular?.OpenTime, regular?.CloseTime);
    }

    private static DayHours? ToDayHours(bool isOpen, TimeOnly? open, TimeOnly? close)
        => isOpen && open is not null && close is not null ? new DayHours(open.Value, close.Value) : null;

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