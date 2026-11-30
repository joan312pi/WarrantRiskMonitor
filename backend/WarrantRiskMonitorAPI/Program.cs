using Microsoft.EntityFrameworkCore;
using WarrantRiskMonitor.API.Data;
using WarrantRiskMonitor.API.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 註冊 DbContext
builder.Services.AddDbContext<WarrantDbContext>(options =>
    options.UseSqlServer(
    builder.Configuration.GetConnectionString("WarrantDB")
    )
);
builder.Services.AddScoped<WarrantCalculationService>();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();

public partial class Program { }