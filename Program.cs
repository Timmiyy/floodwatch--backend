using FloodWatch_Backend.Data;
using FloodWatch_Backend.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
//builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddDbContext<FloodWatchDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.UseSwagger();
    //app.UseSwaggerUI();
}

app.UseStaticFiles();
app.UseCors("AllowFrontend");
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<FloodWatchDbContext>();
    db.Database.EnsureCreated();

    if (!db.FloodReports.Any())
    {
        db.FloodReports.AddRange(
            new FloodReport
            {
                Latitude = 6.5244,
                Longitude = 3.3792,
                Description = "Water pooling near the main road junction.",
                ImageUrl = "",
                Severity = Severity.Difficult,
                ConfirmationCount = 2,
                ReportedAt = DateTime.UtcNow.AddMinutes(-20),
                IsCurrentLocation = true
            },
            new FloodReport
            {
                Latitude = 6.5351,
                Longitude = 3.3898,
                Description = "Road partially blocked near the market.",
                ImageUrl = "",
                Severity = Severity.RoadBlocked,
                ConfirmationCount = 5,
                ReportedAt = DateTime.UtcNow.AddMinutes(-10),
                IsCurrentLocation = false
            });

        db.SaveChanges();
    }
}

app.Run();
