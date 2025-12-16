using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Models;

namespace SoundStudioApi.Data
{
    public class SoundStudioContext : DbContext
    {
        public SoundStudioContext(DbContextOptions<SoundStudioContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Studio> Studios => Set<Studio>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Booking> Bookings => Set<Booking>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Booking -> Customer
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(u => u.CustomerBookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> Manager
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Manager)
                .WithMany(u => u.ManagerBookings)
                .HasForeignKey(b => b.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Booking -> Producer
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Producer)
                .WithMany(u => u.ProducerBookings)
                .HasForeignKey(b => b.ProducerId)
                .OnDelete(DeleteBehavior.SetNull);

            // Booking -> Service
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Service)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.Cascade);

            // Booking -> Studio
            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Studio)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.StudioId)
                .OnDelete(DeleteBehavior.Cascade);

            // Индексы
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.CustomerId);
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.ProducerId);
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.StudioId);

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(DateTime)))
            {
                property.SetValueConverter(new DateTimeUtcConverter());
            }
        }
    }
}
