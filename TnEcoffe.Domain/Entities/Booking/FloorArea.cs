using TnEcoffe.Domain.Common;
using TnEcoffe.Domain.Common.Errors;

namespace TnEcoffe.Domain.Entities.Booking;

public sealed class FloorArea : AuditableEntity
{
    public string Name { get; private set; } = default!;

    public string? Description { get; private set; }

    public int OnlineCapacity { get; private set; }

    public bool IsActive { get; private set; } = true;

    public int SortOrder { get; private set; }

    public int BookingCount { get; private set; }

    private FloorArea() { }

    public FloorArea(string name, string? description, int onlineCapacity, int sortOrder)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException(ErrorCodes.Booking.AreaNameRequired, "Tên khu vực không được trống.");

        if (onlineCapacity < 0)
            throw new DomainException(ErrorCodes.Booking.CapacityInvalid, "Sức chứa không được âm.");

        Name = name.Trim();
        Description = description?.Trim();
        OnlineCapacity = onlineCapacity;
        SortOrder = sortOrder;
    }

    public void RegisterBooking() => BookingCount++;
}
