using System;
using LibraryManagement.Api.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();

    // app.MapScalarApiReference(options =>
    // options.WithOpenApiRoutePattern("/swagger/{documentName}/swagger.json")
    // );
}

app.UseHttpsRedirection();

// Map category endpoints handler - Configures routing to the MapCategoryEndpoints
app.MapCategoryEndpoints();
app.MapOrderEndpoints();

app.Run();

