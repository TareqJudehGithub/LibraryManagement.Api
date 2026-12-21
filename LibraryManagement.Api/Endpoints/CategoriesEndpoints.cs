using System;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;


namespace LibraryManagement.Api.Endpoints;

public static class CategoriesEndpoints
{
  // private static List<Category> _categories = [
  // new Category {Id = 1, Name = "Biography"},
  // new Category {Id = 2, Name = "History"},
  // new Category {Id = 3, Name = "Sci Fi"},
  // new Category {Id = 4, Name = "Novels"}
  // ];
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
  private static async Task<Ok<List<Category>>> GetAll(LibraryDbContext dbContext)
  {
    var categories = await dbContext.Categories.ToListAsync();
    return TypedResults.Ok(categories);
  }
  private static async Task<Results<Ok<Category>, ProblemHttpResult>> GetById(
    int id, LibraryDbContext dbContext)
  {
    var category = await dbContext.Categories.FindAsync(id);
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
  CreateCategory(Category category, LibraryDbContext dbContext)
  {

    if (string.IsNullOrWhiteSpace(category.Name))
    {
      return TypedResults.Problem(
        title: "Bad Request",
        detail: "Category Name cannot be null",
        statusCode: StatusCodes.Status400BadRequest
      );
    }

    // Check if Name already exists
    if (await dbContext.Categories
    .AnyAsync(existingCategory => existingCategory.Name == category.Name))
    {
      return TypedResults.Problem(
        title: "Item Conflict",
        detail: $"A category with item {category.Name} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }
    dbContext.Categories.Add(category);
    await dbContext.SaveChangesAsync();

    return TypedResults.CreatedAtRoute(
    category,
    "GetCategoryById",
    new { id = category.Id }
    );
  }

  private static async Task<Results<Ok<Category>, ProblemHttpResult>>
  UpdateCategory(int id, Category updatedCategory, LibraryDbContext dbContext)
  {
    if (string.IsNullOrWhiteSpace(updatedCategory.Name))
    {
      TypedResults.Problem(
        title: "Bad Request",
        detail: $"Item name cannot be empty.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }

    var existingCategory = await dbContext.Categories.FindAsync(id);

    if (existingCategory is null)
    {
      return TypedResults.Problem(
         title: "Bad Request",
         detail: $"A category with Id: {id} does not exist.",
         statusCode: StatusCodes.Status400BadRequest
       );
    }

    // Check for name duplication
    if (await dbContext.Categories
    .AnyAsync(category => category.Id != id && category.Name == updatedCategory.Name))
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
    await dbContext.SaveChangesAsync();
    return TypedResults.Ok(existingCategory);
  }
  private static async Task<Results<NoContent, ProblemHttpResult>> RemoveCategory(
    int id,
    LibraryDbContext dbContext)
  {
    var category = await dbContext.Categories.FindAsync(id);

    if (category is null)
    {
      return TypedResults.Problem(
        title: "Not Found",
        detail: $"Id {id} is invalid",
        statusCode: StatusCodes.Status404NotFound
      );
    }
    dbContext.Categories.Remove(category);
    await dbContext.SaveChangesAsync();

    return TypedResults.NoContent();
  }
}

