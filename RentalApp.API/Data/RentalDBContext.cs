namespace RentalApp.API.Data;

using Microsoft.EntityFrameworkCore;
using RentalApp.API.Models;

public class RentalDBContext: DbContext
{
    public RentalDBContext(DbContextOptions<RentalDBContext> options) : base(options)
    {
    }

    public DbSet<Rental> Rentals { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Rental>(entity =>
        {
            entity.HasKey(r => r.Id);
            entity.Property(r => r.RegistrationNumber).IsRequired().HasMaxLength(6);
            entity.Property(r => r.BookingNumber).IsRequired();
            entity.HasIndex(r => r.BookingNumber).IsUnique();
            entity.Property(r => r.SocialSecurityNumber).IsRequired().HasMaxLength(12);
            entity.Property(r => r.Category).IsRequired().HasConversion<int>();
            entity.Property(r => r.PickupDate).IsRequired();
            entity.Property(r => r.PickupMeterReading).IsRequired();
            entity.Property(r => r.ReturnDate);
            entity.Property(r => r.ReturnMeterReading);
            entity.Property(r => r.TotalPrice).HasColumnType("decimal(18,2)").IsRequired(false);
        });
           
    }
}   
