using System;
using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;


namespace LibraryManagement.Api.Endpoints;

public static class CategoriesEndpoints
{
  private static List<Category> _categories = [
  new Category {Id = 1, Name = "Biography"},
  new Category {Id = 2, Name = "History"},
  new Category {Id = 3, Name = "Sci Fi"},
  new Category {Id = 4, Name = "Novels"}
  ];
  public static void MapCategoryEndpoints(
    this IEndpointRouteBuilder app)
  {
    // Map endpoints for categories API
    var group = app
    .MapGroup("/api/categories")
    .WithTags("Categories");

    // Get all categories
    group.MapGet("/", GetAll);

    // Get category by id
    group.MapGet("/{id}", GetById);
    group.MapPost("/", CreateCategory);
  }
  private static async Task<IResult> GetAll()
  {
    var categories = _categories;
    return Results.Ok(categories);
  }
  private static async Task<IResult> GetById(int id)
  {
    var category = _categories.FirstOrDefault(q => q.Id == id);
    if (category == null)
    {
      return Results.NotFound();
    }
    return Results.Ok(category);
  }
  private static async Task<IResult> CreateCategory(Category category)
  {
    _categories.Add(category);
    return Results.Ok(category);
  }
}

