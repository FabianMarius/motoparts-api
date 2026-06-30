using Microsoft.EntityFrameworkCore;
using MotoPartsApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Citim connection string-ul din appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Inregistram AppDbContext si ii spunem sa foloseasca SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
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

app.MapControllers();

app.Run();
