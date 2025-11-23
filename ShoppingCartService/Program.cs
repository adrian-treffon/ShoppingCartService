using Microsoft.EntityFrameworkCore;
using ShoppingCartService.Features.Cart.Services;
using ShoppingCartService.Infrastructure.Database;
using ShoppingCartService.Infrastructure.Database.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Pobierz connection string i zwaliduj
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'DefaultConnection' is not configured. " +
        "Please add it to appsettings.json or user secrets.");
}

// Add services to the container.
builder.Services.AddDbContext<ShoppingCartContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddHttpClient();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Automatyczne tworzenie bazy danych przy starcie
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ShoppingCartContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
