using Microsoft.EntityFrameworkCore;
using AvanceDevise.Core.Interfaces;
using AvanceDevise.Infrastructure.Data;
using AvanceDevise.Infrastructure.Services;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. DB Context (InMemory for Demo, change to UseSqlServer/UseOracle for Prod)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("AvanceDeviseDb"));

// 2. DI Registration
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ICalculationService, CalculationService>();

// 3. Controllers
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Handle Enum as String in API
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

// 4. Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseStaticFiles(); // Serve wwwroot
app.MapControllers(); // Map API Controllers
app.MapFallbackToFile("index.html"); // Fallback for SPA-like behavior if needed

// Seed Data (Optional, for easy testing)
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    context.Database.EnsureCreated();
    // Add seed data if needed here
}

app.Run();
