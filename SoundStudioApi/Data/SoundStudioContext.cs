using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Models;

namespace SoundStudioApi.Data
{
    public class SoundStudioContext(DbContextOptions<SoundStudioContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Studio> Studios => Set<Studio>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<Booking> Bookings => Set<Booking>();
        public DbSet<Role> Roles => Set<Role>();
        public DbSet<BookingStatus> BookingStatuses => Set<BookingStatus>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany()
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Manager)
                .WithMany()
                .HasForeignKey(b => b.ManagerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Producer)
                .WithMany()
                .HasForeignKey(b => b.ProducerId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Service)
                .WithMany()
                .HasForeignKey(b => b.ServiceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Studio)
                .WithMany()
                .HasForeignKey(b => b.StudioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Status)
                .WithMany(s => s.Bookings)
                .HasForeignKey(b => b.BookingStatusId)
                .OnDelete(DeleteBehavior.Restrict);


            // Индексы
            // По пользователям
            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.CustomerId)
                .HasDatabaseName("idx_booking_customer");

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.ProducerId)
                .HasDatabaseName("idx_booking_manager");

            modelBuilder.Entity<Booking>()
                .HasIndex(b => b.ProducerId)
                .HasDatabaseName("idx_booking_producer");

            // По студии и времени
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.StudioId, b.ScheduledAt })
                .HasDatabaseName("idx_booking_studio_scheduled");

            // Для проверки пересечений
            modelBuilder.Entity<Booking>()
                .HasIndex(b => new { b.StudioId, b.ScheduledAt, b.Duration })
                .HasDatabaseName("idx_booking_studio_time");

            // UTC-конвертер
            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(DateTime)))
            {
                property.SetValueConverter(new DateTimeUtcConverter());
            }
            
            // Соглашение по неймингу
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName()!.ToLower());

                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.GetColumnName().ToLower());
                }

                foreach (var key in entity.GetKeys())
                {
                    key.SetName(key.GetName()!.ToLower());
                }

                foreach (var fk in entity.GetForeignKeys())
                {
                    fk.SetConstraintName(fk.GetConstraintName()!.ToLower());
                }

                foreach (var index in entity.GetIndexes())
                {
                    index.SetDatabaseName(index.GetDatabaseName()!.ToLower());
                }
            }
        }
    }
}
