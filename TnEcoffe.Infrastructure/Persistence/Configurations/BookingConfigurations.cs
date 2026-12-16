using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TnEcoffe.Domain.Entities.Booking;

namespace TnEcoffe.Infrastructure.Persistence.Configurations;

internal sealed class FloorAreaConfiguration : IEntityTypeConfiguration<FloorArea>
{
    public void Configure(EntityTypeBuilder<FloorArea> b)
    {
        b.ToTable("floor_areas", "booking", t => t.HasCheckConstraint("ck_floor_areas_capacity", "online_capacity >= 0"));

        b.Property(x => x.Name).HasMaxLength(50);
        b.Property(x => x.Description).HasMaxLength(150);
    }
}

internal sealed class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> b)
    {
        b.ToTable("reservations", "booking", t =>
        {
            t.HasCheckConstraint("ck_reservations_guests", "guests > 0");
            t.HasCheckConstraint("ck_reservations_time", "end_at > start_at");
        });

        b.Property(x => x.Code).HasMaxLength(12);
        b.Property(x => x.CustomerName).HasMaxLength(100);
        b.Property(x => x.Phone).HasMaxLength(15);
        b.Property(x => x.Note).HasMaxLength(300);

        b.HasOne(x => x.Area).WithMany().HasForeignKey(x => x.AreaId).OnDelete(DeleteBehavior.Restrict);

        b.HasIndex(x => x.Code).IsUnique();
        b.HasIndex(x => new { x.AreaId, x.StartAt });
    }
}
