using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using SmartInventoryManagementSystem.Api.Auth;
using SmartInventoryManagementSystem.Database.AppDbContextModels;
using SmartInventoryManagementSystem.Domain.Features.Alerts;
using SmartInventoryManagementSystem.Domain.Features.Auth;
using SmartInventoryManagementSystem.Domain.Features.Dashboard;
using SmartInventoryManagementSystem.Domain.Features.Locations;
using SmartInventoryManagementSystem.Domain.Features.MasterData;
using SmartInventoryManagementSystem.Domain.Features.Products;
using SmartInventoryManagementSystem.Domain.Features.Reports;
using SmartInventoryManagementSystem.Domain.Features.Settings;
using SmartInventoryManagementSystem.Domain.Features.Staff;

var builder = WebApplication.CreateBuilder(args);

var connStr = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("ConnectionStrings:DefaultConnection is missing.");

builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(connStr));

var signingKey = builder.Configuration["Auth:SigningKey"]
    ?? throw new InvalidOperationException("Auth:SigningKey is missing.");
var lifetimeHours = builder.Configuration.GetValue("Auth:TokenLifetimeHours", 12);
builder.Services.AddSingleton(new AdminTokenService(signingKey, lifetimeHours));

builder.Services.AddSingleton(new AlertDefaults(
    builder.Configuration["Alerts:DefaultTelegramBotToken"] ?? string.Empty,
    builder.Configuration["Alerts:DefaultSmtpHost"] ?? "smtp.gmail.com",
    builder.Configuration.GetValue("Alerts:DefaultSmtpPort", 587),
    builder.Configuration["Alerts:DefaultSenderGmail"] ?? string.Empty,
    builder.Configuration["Alerts:DefaultAppPassword"] ?? string.Empty));

builder.Services.AddHttpClient<AlertNotificationService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<SettingsService>();
builder.Services.AddScoped<DashboardService>();
builder.Services.AddScoped<LocationsService>();
builder.Services.AddScoped<StaffService>();
builder.Services.AddScoped<MasterDataService>();
builder.Services.AddScoped<ProductsService>();
builder.Services.AddScoped<AlertsService>();
builder.Services.AddScoped<ReportsService>();

builder.Services.AddAuthentication(AdminTokenService.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, AdminTokenAuthHandler>(AdminTokenService.SchemeName, null);
builder.Services.AddAuthorization();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:5198", "https://localhost:7038"];
builder.Services.AddCors(opt => opt.AddPolicy("AdminWeb", p =>
    p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AdminWeb");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
