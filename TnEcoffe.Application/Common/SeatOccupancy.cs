namespace TnEcoffe.Application.Common;

public sealed record SeatOccupancy(Guid AreaId, DateTime StartAt, DateTime EndAt, int Guests)
{
    public static int Peak(IEnumerable<SeatOccupancy> bookings, DateTime start, DateTime end)
    {
        var overlapping = bookings.Where(b => b.StartAt < end && b.EndAt > start).ToList();

        return overlapping
            .Select(b => b.StartAt > start ? b.StartAt : start)
            .Distinct()
            .Select(moment => overlapping.Where(b => b.StartAt <= moment && b.EndAt > moment).Sum(b => b.Guests))
            .DefaultIfEmpty(0)
            .Max();
    }
}
