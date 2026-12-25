namespace TnEcoffe.Application.Common;

public static class TimeSlots
{
    private const int StepMinutes = 30;

    public static IReadOnlyList<TimeOnly> Build(
        TimeOnly open, TimeOnly close, int minutesBeforeClose, DateOnly date, DateTime earliest)
    {
        var slots = new List<TimeOnly>();
        var last = ToMinutes(close) - minutesBeforeClose;

        for (var minute = ToMinutes(open); minute <= last; minute += StepMinutes)
        {
            var slot = new TimeOnly(minute / 60, minute % 60);
            if (date.ToDateTime(slot) >= earliest)
                slots.Add(slot);
        }

        return slots;
    }

    private static int ToMinutes(TimeOnly time) => time.Hour * 60 + time.Minute;
}
