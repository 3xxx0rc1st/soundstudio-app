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

builder.Services.AddDbContext<SoundStudioContext>(options =>
    options.UseNpgsql(Environment.GetEnvironmentVariable("CONNECTION_STRING")));

builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IStudioService, StudioService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<BookingStatusUpdater>();

builder.Services.AddControllers();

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

// Automatic migrations and seeding
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<SoundStudioContext>();

    context.Database.Migrate();
    SeedData.Initialize(context);
}

app.Run();
