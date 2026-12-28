using System;

using FluentValidation;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.Endpoints;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.Middleware;
using LibraryManagement.Api.Validator.Categories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddRouting(options =>
options.LowercaseUrls = true
);
// Db Context
var connectionString = builder.Configuration.GetConnectionString("LibraryDb");
builder.Services.AddDbContext<LibraryDbContext>(options =>
options.UseNpgsql(connectionString)
);
builder.Services.AddSingleton<AuthorMappingProfile>();
builder.Services.AddSingleton<CategoriesMapperProfile>();
builder.Services.AddSingleton<BookMappingProfile>();

builder.Services.
AddValidatorsFromAssemblyContaining<CreateCategoryDtoValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

//builder.Services.AddScoped<LogActionFilter>();

var app = builder.Build();

// Use middleware group
app.UseExceptionHandler();
app.UseHttpsRedirection();
//app.UseMiddleware<RequestTimingMiddleware>();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await DataSeeder.SeedAsync(app.Services);
}
// Map middleware group
app.MapControllers();
app.MapCategoryEndpoints();

app.Run();

