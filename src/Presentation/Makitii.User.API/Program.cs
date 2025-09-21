using Carter;
using Makitii.Application;
using Makitii.Application.Common.Configuration;
using Makitii.Application.Common.Extensions;
using Makitii.Application.Common.Interfaces;
using Makitii.Infrastructure;
using Makitii.Infrastructure.Extensions;
using Makitii.Infrastructure.Middleware;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.FileProviders;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCarter();

builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(namingPolicy: null)
    );
});

// Add CORS configuration from appsettings
var corsSettings = builder.Configuration.GetSection(CorsSettings.SectionName).Get<CorsSettings>() ?? new CorsSettings();
builder.Services.Configure<CorsSettings>(builder.Configuration.GetSection(CorsSettings.SectionName));

builder.Services.AddCors(options =>
{
    options.AddPolicy(corsSettings.PolicyName, policy =>
    {
        if (corsSettings.AllowedOrigins.Length > 0)
        {
            policy.WithOrigins(corsSettings.AllowedOrigins);
        }
        else
        {
            policy.AllowAnyOrigin();
        }

        if (corsSettings.AllowedMethods.Length > 0)
        {
            policy.WithMethods(corsSettings.AllowedMethods);
        }
        else
        {
            policy.AllowAnyMethod();
        }

        if (corsSettings.AllowedHeaders.Length > 0 && corsSettings.AllowedHeaders[0] != "*")
        {
            policy.WithHeaders(corsSettings.AllowedHeaders);
        }
        else
        {
            policy.AllowAnyHeader();
        }

        if (corsSettings.AllowCredentials)
        {
            policy.AllowCredentials();
        }
    });
});

// Add memory cache for recommendations
builder.Services.AddMemoryCache();

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddKeycloakAuthentication(builder.Configuration);
builder.Services.AddKeycloakAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Makitii User API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

// Enable CORS - must be before authentication/authorization
app.UseCors(corsSettings.PolicyName);

// Enable serving static files for uploaded images
app.UseStaticFiles(new StaticFileOptions
{
    OnPrepareResponse = context =>
    {
        // Set proper MIME types for images and enable caching
        var path = context.File.Name.ToLowerInvariant();
        if (path.EndsWith(".jpg") || path.EndsWith(".jpeg"))
            context.Context.Response.ContentType = "image/jpeg";
        else if (path.EndsWith(".png"))
            context.Context.Response.ContentType = "image/png";
        else if (path.EndsWith(".webp"))
            context.Context.Response.ContentType = "image/webp";
        
        // Enable caching for images
        context.Context.Response.Headers.CacheControl = "public,max-age=3600";
    }
});

//app.UseMiddleware<JwtDebugMiddleware>();
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();

app.UseAuthentication();
app.UseUserValidation();
app.UseAuthorization();

app.MapGet("/api/health", () => "User API is healthy")
    .WithName("UserHealthCheck")
    .AllowAnonymous();

app.MapCarter();

app.Run();
