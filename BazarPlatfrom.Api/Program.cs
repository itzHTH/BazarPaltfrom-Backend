using System.Reflection;
using System.Text.Json.Serialization;
using BazarPlatform.Application.Extensions;
using BazarPlatform.Application.Interfaces.Common;
using BazarPlatform.Core.Entities;
using BazarPlatform.Infrastructure.Data.Seeders;
using BazarPlatform.Infrastructure.Extensions;
using BazarPlatfrom.Api.Extensions;
using BazarPlatfrom.Api.Filters;
using BazarPlatfrom.Api.Json;
using BazarPlatfrom.Api.Middlewares;
using BazarPlatfrom.Api.Services;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
}).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;
}).AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    options.JsonSerializerOptions.Converters.Add(
        new OptionalJsonConverterFactory());
});

builder.Services.AddOpenApi(
    options =>
    {
        options.AddDocumentTransformer<OpenApiExtension>();
        options.AddSchemaTransformer<OptionalOpenApiSchemaTransformer>();
    });
builder.Services.AddAppAuthorization();
builder.Services.AddAuthorizationResponses();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddCustomRateLimit();
builder.Services.AddHttpContextAccessor();
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    
        await AdminSeeder.SeedAdminAccountAsync(userManager, roleManager, configuration);
    }
    catch (Exception e)
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        logger.LogError(e, "error while seeding admin account");
    }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options => options.Title = "BazarPlatfrom Api");
}

app.UseStaticFiles();

app.UseExceptionHandler();

app.UseHttpsRedirection();

app.UseAuthentication();

app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();

app.Run();