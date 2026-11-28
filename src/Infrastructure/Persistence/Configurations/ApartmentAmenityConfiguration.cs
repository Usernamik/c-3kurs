using Domain.Amenities;
using Domain.Apartments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public class ApartmentAmenityConfiguration : IEntityTypeConfiguration<ApartmentAmenity>
{
    public void Configure(EntityTypeBuilder<ApartmentAmenity> builder)
    {
        builder.HasKey(x => new { x.ApartmentId, x.AmenityId });

        builder.Property(x => x.ApartmentId)
            .HasConversion(x => x.Value, x => new ApartmentId(x));

        builder.Property(x => x.AmenityId)
            .HasConversion(x => x.Value, x => new AmenityId(x));

        builder.HasOne(x => x.Amenity)
            .WithMany()
            .HasForeignKey(x => x.AmenityId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
