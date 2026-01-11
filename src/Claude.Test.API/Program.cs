using Claude.Test.API.Application;
using Claude.Test.API.Infrastructure;
using FastEndpoints;
using FastEndpoints.Swagger;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add layer dependencies
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

// Add FastEndpoints
builder.Services.AddFastEndpoints();

// Add OpenAPI/Swagger
builder.Services.SwaggerDocument(o =>
{
    o.DocumentSettings = s =>
    {
        s.Title = "Claude Test API";
        s.Version = "v1";
        s.Description = "A modern ASP.NET Core API with FastEndpoints and Clean Architecture";
    };
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // Use FastEndpoints Swagger generation
    app.UseSwaggerGen();

    // Configure Scalar to use FastEndpoints' generated OpenAPI document
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Claude Test API")
               .WithTheme(ScalarTheme.Purple)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient)
               .WithOpenApiRoutePattern("/swagger/v1/swagger.json");
    });
}

app.UseHttpsRedirection();

// Use FastEndpoints
app.UseFastEndpoints();

app.Run();

// Make the implicit Program class public so test projects can access it
public partial class Program { }
