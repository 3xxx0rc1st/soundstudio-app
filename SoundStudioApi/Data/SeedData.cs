using SoundStudioApi.Models;

namespace SoundStudioApi.Data {
    public static class SeedData
    {
        public static void Initialize(SoundStudioContext context)
        {
            var random = new Random();

            if (!context.Users.Any())
            {
                var customers = new[]
                {
                    new User { Fullname = "Иванов Иван Иванович", Email = "ivanov@example.com", PasswordHash = "123", Role = Role.Customer },
                    new User { Fullname = "Петров Петр Петрович", Email = "petrov@example.com", PasswordHash = "123", Role = Role.Customer },
                    new User { Fullname = "Сидоров Сидор Сидорович", Email = "sidorov@example.com", PasswordHash = "123", Role = Role.Customer }
                };

                var managers = new[]
                {
                    new User { Fullname = "Менеджер Андрей", Email = "manager1@example.com", PasswordHash = "123", Role = Role.Manager },
                    new User { Fullname = "Менеджер Борис", Email = "manager2@example.com", PasswordHash = "123", Role = Role.Manager }
                };

                var producers = new[]
                {
                    new User { Fullname = "Продюсер Алексей", Email = "producer1@example.com", PasswordHash = "123", Role = Role.Producer },
                    new User { Fullname = "Продюсер Виктор", Email = "producer2@example.com", PasswordHash = "123", Role = Role.Producer }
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

            if (!context.Bookings.Any())
            {
                var services = context.Services.ToList();
                var studios = context.Studios.ToList();
                var customers = context.Users.Where(u => u.Role == Role.Customer).ToList();
                var managers = context.Users.Where(u => u.Role == Role.Manager).ToList();
                var producers = context.Users.Where(u => u.Role == Role.Producer).ToList();

                // Создаём несколько бронирований, рандомно распределяя пользователей и студии
                for (int i = 0; i < 5; i++)
                {
                    var service = services[random.Next(services.Count)];
                    var studio = studios[random.Next(studios.Count)];
                    var customer = customers[random.Next(customers.Count)];
                    var manager = managers[random.Next(managers.Count)];
                    var producer = producers[random.Next(producers.Count)];
                    var durationHours = service.IsHourly ? random.Next(1, 4) : 1; // если почасовая, до 3 часов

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
                        Status = "Pending"
                    });
                }

                context.SaveChanges();
            }
        }
    }
}
