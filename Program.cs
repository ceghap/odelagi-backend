using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Data;
using Odelagi.Backend.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITenantProvider, TenantProvider>();

builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<Odelagi.Backend.Middleware.TenantResolverMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.MapGet("/", () => "Odelagi Backend API is running!");

app.Run();
