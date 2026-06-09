using Microsoft.EntityFrameworkCore;
using BaratrumApi.Models;

namespace BaratrumApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Passenger> Passengers { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<Trip> Trips { get; set; }
        public DbSet<BookingRequest> BookingRequests { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Admin> Admins { get; set; }
        public DbSet<AdminAction> AdminActions { get; set; }
        public DbSet<Auto> Autos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Driver)
                .WithMany(d => d.Trips)
                .HasForeignKey(t => t.DriverId);

            modelBuilder.Entity<Trip>()
                .HasOne(t => t.Auto)
                .WithMany()
                .HasForeignKey(t => t.AutoId);

            modelBuilder.Entity<BookingRequest>()
                .HasOne(br => br.Passenger)
                .WithMany(p => p.BookingRequests)
                .HasForeignKey(br => br.PassengerId);

            modelBuilder.Entity<BookingRequest>()
                .HasOne(br => br.Trip)
                .WithMany(t => t.BookingRequests)
                .HasForeignKey(br => br.TripId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Passenger)
                .WithMany(p => p.Reviews)
                .HasForeignKey(r => r.PassengerId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Driver)
                .WithMany(d => d.Reviews)
                .HasForeignKey(r => r.DriverId);

            modelBuilder.Entity<Review>()
                .HasOne(r => r.Trip)
                .WithMany(t => t.Reviews)
                .HasForeignKey(r => r.TripId);

            modelBuilder.Entity<AdminAction>()
                .HasOne(a => a.Admin)
                .WithMany(ad => ad.AdminActions)
                .HasForeignKey(a => a.AdminId);

            modelBuilder.Entity<Auto>()
                .HasOne(a => a.Driver)
                .WithMany(d => d.Autos)
                .HasForeignKey(a => a.DriverId);
        }
    }
}