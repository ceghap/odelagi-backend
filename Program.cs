using Microsoft.EntityFrameworkCore;
using Odelagi.Backend.Data;
using Odelagi.Backend.Data;
using Odelagi.Backend.Services;
using Odelagi.Backend.Workers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITenantProvider, TenantProvider>();
builder.Services.AddScoped<IPlanEnforcer, PlanEnforcer>();

// Background Worker & Comms DI
builder.Services.AddSingleton<BroadcastQueue>();
builder.Services.AddHostedService<BroadcastWorker>();
builder.Services.AddScoped<IWhatsAppClient, MockWhatsAppService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "http://localhost:5174", "http://127.0.0.1:5173", "http://127.0.0.1:5174")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // Required for SignalR WebSockets
    });
});

builder.Services.AddSignalR();
builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<Odelagi.Backend.Middleware.TenantResolverMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowFrontend");

app.MapControllers();
app.MapHub<Odelagi.Backend.Hubs.StaffHub>("/hubs/staff");

app.MapGet("/", () => "Odelagi Backend API is running!");

app.Run();
