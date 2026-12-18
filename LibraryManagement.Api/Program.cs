using System;
using LibraryManagement.Api.Endpoints;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add controller services to the container
builder.Services.AddControllers();
// Generate all URLs in lowercase letters
builder.Services.AddRouting(options =>
options.LowercaseUrls = true
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

// Map controller routes
app.MapControllers();

// Register and configure Minimal APIs routes
app.MapCategoryEndpoints();
app.MapOrderEndpoints();

app.Run();

