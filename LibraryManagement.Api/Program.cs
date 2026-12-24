using System;
using FluentValidation;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.DTOs.Categories;
using LibraryManagement.Api.Endpoints;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.Validator.Categories;
using Microsoft.EntityFrameworkCore;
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

// Db Context
var connectionString = builder.Configuration.GetConnectionString("LibraryDb");
builder.Services.AddDbContext<LibraryDbContext>(options =>
options.UseNpgsql(connectionString)
);

// Mapperly
builder.Services.AddSingleton<AuthorMappingProfile>();
builder.Services.AddSingleton<CategoriesMapperProfile>();

// Fluent Validation
builder.Services.AddValidatorsFromAssemblyContaining<CreateCategoryDtoValidator>();
//builder.Services.AddValidatorsFromAssemblyContaining<UpdateCategoryDtoValidator>();

//builder.Services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryDtoValidator>();
//builder.Services.AddScoped<IValidator<UpdateCategoryDto>, UpdateCategoryDtoValidator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    await DataSeeder.SeedAsync(app.Services);
}

app.UseHttpsRedirection();

// Map controller routes
app.MapControllers();

// Register and configure Minimal APIs routes
app.MapCategoryEndpoints();

app.Run();

