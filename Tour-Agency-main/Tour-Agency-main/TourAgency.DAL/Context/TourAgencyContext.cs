using System.Data.Entity;
using TourAgency.DAL.Entities;

namespace TourAgency.DAL.Context
{
    public class TourAgencyContext : DbContext
    {
        static TourAgencyContext()
        {
            Database.SetInitializer<TourAgencyContext>(null);
        }

        public TourAgencyContext() : base("TourAgencyContext")
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Tour> Tours { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<TransportHotelBooking> TransportHotelBookings { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Tour>()
                .Property(t => t.Price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Booking>()
                .Property(b => b.TotalPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TransportHotelBooking>()
                .Property(b => b.Price)
                .HasPrecision(18, 2);

            base.OnModelCreating(modelBuilder);
        }
    }
}