using SoundStudioApi.Models;

namespace SoundStudioApi.Data
{
    public static class SeedData
    {
        public static void Initialize(SoundStudioContext context)
        {
            var random = new Random();

            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Id = 1, Name = "Customer" },
                    new Role { Id = 2, Name = "Admin" },
                    new Role { Id = 3, Name = "Manager" },
                    new Role { Id = 4, Name = "Producer" }
                );
                context.SaveChanges();
            }

            if (!context.BookingStatuses.Any())
            {
                context.BookingStatuses.AddRange(
                    new BookingStatus { Id = 1, Name = "Pending" },
                    new BookingStatus { Id = 2, Name = "Confirmed" },
                    new BookingStatus { Id = 3, Name = "Cancelled" }
                );
                context.SaveChanges();
            }

            var customerRole = context.Roles.First(r => r.Name == "Customer");
            var managerRole = context.Roles.First(r => r.Name == "Manager");
            var producerRole = context.Roles.First(r => r.Name == "Producer");
            var pendingStatus = context.BookingStatuses.First(s => s.Name == "Pending");

            if (!context.Users.Any())
            {
                var customers = new[]
                {
                    new User { Fullname = "Иванов Иван Иванович", Email = "ivanov@example.com", PasswordHash = "123", RoleId = customerRole.Id },
                    new User { Fullname = "Петров Петр Петрович", Email = "petrov@example.com", PasswordHash = "123", RoleId = customerRole.Id },
                    new User { Fullname = "Сидоров Сидор Сидорович", Email = "sidorov@example.com", PasswordHash = "123", RoleId = customerRole.Id }
                };

                var managers = new[]
                {
                    new User { Fullname = "Менеджер Андрей", Email = "manager1@example.com", PasswordHash = "123", RoleId = managerRole.Id },
                    new User { Fullname = "Менеджер Борис", Email = "manager2@example.com", PasswordHash = "123", RoleId = managerRole.Id }
                };

                var producers = new[]
                {
                    new User { Fullname = "Продюсер Алексей", Email = "producer1@example.com", PasswordHash = "123", RoleId = producerRole.Id },
                    new User { Fullname = "Продюсер Виктор", Email = "producer2@example.com", PasswordHash = "123", RoleId = producerRole.Id }
                };

                context.Users.AddRange(customers);
                context.Users.AddRange(managers);
                context.Users.AddRange(producers);
                context.SaveChanges();
            }

            if (!context.Studios.Any())
            {
                context.Studios.AddRange(
                    new Studio { Name = "Studio A", Address = "ул. Пушкина, 10", Phone = "+7 900 000 00 01" },
                    new Studio { Name = "Studio B", Address = "ул. Лермонтова, 15", Phone = "+7 900 000 00 02" },
                    new Studio { Name = "Studio C", Address = "ул. Чехова, 20", Phone = "+7 900 000 00 03" }
                );
                context.SaveChanges();
            }

            if (!context.Services.Any())
            {
                context.Services.AddRange(
                    new Service { Name = "Запись вокала", Description = "Вокальные сессии", Price = 1000, IsHourly = true },
                    new Service { Name = "Сведение трека", Description = "Сведение и мастеринг", Price = 1500, IsHourly = false },
                    new Service { Name = "Аранжировка", Description = "Создание аранжировки", Price = 1200, IsHourly = true }
                );
                context.SaveChanges();
            }

            if (!context.BookingStatuses.Any())
            {
                context.BookingStatuses.AddRange(
                    new BookingStatus { Name = "Pending" },
                    new BookingStatus { Name = "Confirmed" },
                    new BookingStatus { Name = "Completed" },
                    new BookingStatus { Name = "Cancelled" }
                );
                context.SaveChanges();
            }


            if (!context.Bookings.Any())
            {
                var services = context.Services.ToList();
                var studios = context.Studios.ToList();
                var customers = context.Users.Where(u => u.RoleId == customerRole.Id).ToList();
                var managers = context.Users.Where(u => u.RoleId == managerRole.Id).ToList();
                var producers = context.Users.Where(u => u.RoleId == producerRole.Id).ToList();

                for (int i = 0; i < 5; i++)
                {
                    var service = services[random.Next(services.Count)];
                    var studio = studios[random.Next(studios.Count)];
                    var customer = customers[random.Next(customers.Count)];
                    var manager = managers[random.Next(managers.Count)];
                    var producer = producers[random.Next(producers.Count)];
                    var durationHours = service.IsHourly ? random.Next(1, 4) : 1;

                    context.Bookings.Add(new Booking
                    {
                        ServiceId = service.Id,
                        StudioId = studio.Id,
                        CustomerId = customer.Id,
                        ManagerId = manager.Id,
                        ProducerId = producer.Id,
                        ScheduledAt = DateTime.UtcNow.AddDays(random.Next(1, 10)),
                        Duration = TimeSpan.FromHours(durationHours),
                        Price = service.IsHourly ? service.Price * durationHours : service.Price,
                        BookingStatusId = pendingStatus.Id
                    });
                }

                context.SaveChanges();
            }
        }
    }
}
