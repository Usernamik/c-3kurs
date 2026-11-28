using System.Reflection;
using Domain.Amenities;
using Domain.Apartments;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<Apartment> Apartments { get; init; }
    public DbSet<Amenity> Amenities { get; init; }
    public DbSet<ApartmentImage> ApartmentImages { get; init; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        base.OnModelCreating(modelBuilder);
    }
}
