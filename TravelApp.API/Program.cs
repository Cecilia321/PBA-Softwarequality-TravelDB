using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// OpenAPI and Scalar (Development only)
if (app.Environment.IsDevelopment())
{
    // Generate and expose OpenAPI documentation.
    app.MapOpenApi();

    // Configure Scalar with automatic JWT handling.
    app.MapScalarApiReference(options =>
    {
        //options.WithJavaScriptConfiguration("/scalar/config.js");
    });
}

app.UseAuthorization();

app.MapControllers();

app.Run();
