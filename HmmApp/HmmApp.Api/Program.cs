using System.Text.Json;
using System.Text.Json.Serialization;
using HmmApp.Api.Adapters;
using HmmApp.Api.Auth;
using HmmApp.Api.Endpoints;
using HmmApp.Api.Errors;
using HmmApp.Api.Hubs;
using HmmApp.Api.Services;
using HmmApp.Application;
using HmmApp.Application.Common.Interfaces;
using HmmApp.Infrastructure;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

var webRootPath = string.IsNullOrWhiteSpace(builder.Environment.WebRootPath)
    ? Path.Combine(builder.Environment.ContentRootPath, "wwwroot")
    : builder.Environment.WebRootPath;
Directory.CreateDirectory(webRootPath);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddOpenApi();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, webRootPath);

builder.Services.AddSignalR();
builder.Services.AddSingleton<INotificationPresenceTracker, NotificationPresenceTracker>();
builder.Services.AddScoped<IRealtimeNotificationService, RealtimeNotificationService>();

builder.Services.AddSingleton<IPasswordHasher, PasswordHasherAdapter>();
builder.Services.AddSingleton<IJwtTokenService, JwtTokenServiceAdapter>();
builder.Services.AddSingleton<IAvatarStorageService, AvatarStorageServiceAdapter>();
builder.Services.AddScoped<ICurrentUserAccessor, HttpCurrentUserAccessor>();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? ["http://localhost:4200", "http://127.0.0.1:4200"];

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services
    .AddAuthentication(JwtTokenAuthenticationHandler.SchemeName)
    .AddScheme<AuthenticationSchemeOptions, JwtTokenAuthenticationHandler>(
        JwtTokenAuthenticationHandler.SchemeName,
        _ => { });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseExceptionHandler();
app.UseCors();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(webRootPath)
});

app.UseAuthentication();
app.UseAuthorization();

var api = app.MapGroup("/api");
api.MapAuthEndpoints();
api.MapProfileEndpoints();
api.MapDashboardEndpoints();
api.MapHomeEndpoints();
api.MapEconomyEndpoints();
api.MapKitchenEndpoints();
api.MapPushEndpoints();

app.MapHub<NotificationHub>("/hubs/notifications");

app.Run();
