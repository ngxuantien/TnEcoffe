using TnEcoffe.Domain.Common;
using TnEcoffe.Domain.Common.Errors;
using TnEcoffe.Domain.Enums.Booking;

namespace TnEcoffe.Domain.Entities.Booking;

public sealed class Reservation : AuditableEntity
{
    public string Code { get; private set; } = default!;

    public Guid AreaId { get; private set; }

    public FloorArea Area { get; private set; } = default!;

    public string CustomerName { get; private set; } = default!;

    public string Phone { get; private set; } = default!;

    public int Guests { get; private set; }

    public DateTime StartAt { get; private set; }

    public DateTime EndAt { get; private set; }

    public string? Note { get; private set; }

    public ReservationStatus Status { get; private set; } = ReservationStatus.Pending;

    private Reservation() { }

    public Reservation(string code, FloorArea area, string customerName, string phone, int guests,
        DateTime startAt, DateTime endAt, string? note)
    {
        if (guests <= 0)
            throw new DomainException(ErrorCodes.Booking.GuestsInvalid, "Số người phải lớn hơn 0.");

        if (endAt <= startAt)
            throw new DomainException(ErrorCodes.Booking.TimeInvalid, "Thời gian đặt bàn không hợp lệ.");

        Code = code;
        AreaId = area.Id;
        Area = area;
        CustomerName = customerName.Trim();
        Phone = phone;
        Guests = guests;
        StartAt = startAt;
        EndAt = endAt;
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
    }

    public bool CanCustomerCancel(DateTime now)
        => Status is ReservationStatus.Pending or ReservationStatus.Confirmed && now < StartAt;

    public void CancelByCustomer(DateTime now)
    {
        if (Status == ReservationStatus.Cancelled)
            throw new DomainException(ErrorCodes.Booking.CannotCancel, "Lượt đặt bàn này đã được hủy trước đó.");

        if (!CanCustomerCancel(now))
            throw new DomainException(ErrorCodes.Booking.CannotCancel, "Lượt đặt bàn này không hủy được nữa. Vui lòng gọi cho quán.");

        Status = ReservationStatus.Cancelled;
    }
}
