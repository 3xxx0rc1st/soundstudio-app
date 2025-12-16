using Microsoft.EntityFrameworkCore;
using SoundStudioApi.Data;
using SoundStudioApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRouting(options =>
{
    options.LowercaseUrls = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Sound Studio API", 
        Version = "v1",
        Description = "API для управления звукозаписывающей студией"
    });
});

builder.Services.AddControllers();

builder.Services.AddDbContext<SoundStudioContext>(options =>
    options.UseNpgsql(Environment.GetEnvironmentVariable("CONNECTION_STRING")));

builder.Services.AddScoped<BookingService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Sound Studio API v1");
        c.RoutePrefix = "swagger";
    });
}

app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SoundStudioContext>();
    context.Database.Migrate();
    SeedData.Initialize(context); 
}

// Автоматические миграции и сидирование
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SoundStudioContext>();

    var retries = 10; // сколько раз проверять БД
    while (retries > 0)
    {
        try
        {
            context.Database.Migrate();   // применяем миграции
            SeedData.Initialize(context); // заполняем тестовыми данными
            break;
        }
        catch
        {
            retries--;
            Thread.Sleep(2000);           // ждём 2 секунды
        }
    }
}

app.Run();
