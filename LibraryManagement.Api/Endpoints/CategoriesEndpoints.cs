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
    // Map endpoints for categories API creating a route group
    var group = app
    .MapGroup("/api/categories")
    .WithTags("Categories");

    // Registered endpoints
    group.MapGet("/", GetAll);

    group
    .MapGet("/{id:int}", GetById)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .WithName("GetCategoryById");

    group
    .MapPost("/", CreateCategory)
    .Produces<Category>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status409Conflict);

    group.MapPut("/{id:int}", UpdateCategory)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict)
    .ProducesProblem(StatusCodes.Status400BadRequest);

    group.MapDelete("/{id:int}", RemoveCategory)
    .Produces(StatusCodes.Status204NoContent)
    .Produces(StatusCodes.Status404NotFound);

  }
  private static async Task<Ok<List<Category>>> GetAll()
  {
    var categories = _categories;
    return TypedResults.Ok(categories);
  }
  private static async Task<Results<Ok<Category>, ProblemHttpResult>> GetById(int id)
  {
    var category = _categories.FirstOrDefault(q => q.Id == id);
    if (category == null)
    {
      return TypedResults.Problem(
      title: "Not Found",
      detail: $"Item with Id: {id} is not found",
      statusCode: StatusCodes.Status404NotFound
      );
    }
    return TypedResults.Ok(category);
  }
  private static async Task<Results<CreatedAtRoute<Category>, ProblemHttpResult>>
  CreateCategory(Category category)
  {
    if (category.Id == 0)
    {
      return TypedResults.Problem(
        title: "Bad Request",
        detail: $"Category Id cannot be null",
        statusCode: StatusCodes.Status400BadRequest
      );
    }

    if (string.IsNullOrWhiteSpace(category.Name))
    {
      return TypedResults.Problem(
        title: "Bad Request",
        detail: "Category Name cannot be null",
        statusCode: StatusCodes.Status400BadRequest
      );
    }
    // Check if Id already exists
    if (_categories.Any(existingCategory => existingCategory.Id == category.Id))
    {
      return TypedResults.Problem(
        title: "Id Conflict",
        detail: $"A category with Id: {category.Id} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }
    // Check if Name already exists
    if (_categories.Any(existingCategory => existingCategory.Name == category.Name))
    {
      return TypedResults.Problem(
        title: "Item Conflict",
        detail: $"A category with item {category.Name} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }
    _categories.Add(category);

    return TypedResults.CreatedAtRoute(
    category,
    "GetCategoryById",
    new { id = category.Id }
    );
  }

  private static async Task<Results<Ok<Category>, ProblemHttpResult>>
  UpdateCategory(int id, Category updatedCategory)
  {
    if (string.IsNullOrWhiteSpace(updatedCategory.Name))
    {
      TypedResults.Problem(
        title: "Bad Request",
        detail: $"Item name cannot be empty.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }

    var existingCategory = _categories.FirstOrDefault(q => q.Id == id);

    if (existingCategory is null)
    {
      return TypedResults.Problem(
         title: "Bad Request",
         detail: $"A category with Id: {id} does not exist.",
         statusCode: StatusCodes.Status400BadRequest
       );
    }

    // Check for name duplication
    if (_categories
    .Any(category => category.Id != id && category.Name == updatedCategory.Name))
    {
      return TypedResults.Problem(
        title: "Item name Conflict",
        detail: $"Item name: {updatedCategory.Name} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }

    if (existingCategory is not null && id != existingCategory.Id)
    {
      return TypedResults.Problem(
        title: "Not Found",
        detail: $"Item with Id {id} was not found",
        statusCode: StatusCodes.Status404NotFound
      );
    }

    existingCategory!.Name = updatedCategory.Name;

    return TypedResults.Ok(existingCategory);
  }
  private static async Task<Results<NoContent, ProblemHttpResult>> RemoveCategory(int id)
  {
    var category = _categories.FirstOrDefault(q => q.Id == id);

    if (category is null)
    {
      return TypedResults.Problem(
        title: "Not Found",
        detail: $"Id {id} is invalid",
        statusCode: StatusCodes.Status404NotFound
      );
    }
    _categories.Remove(category);

    return TypedResults.NoContent();
  }
}

