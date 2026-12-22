using System;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.DTOs.Categories;
using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;


namespace LibraryManagement.Api.Endpoints;

public static class CategoriesEndpoints
{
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
  private static async Task<Ok<List<ReadCategoryDto>>> GetAll(LibraryDbContext dbContext)
  {
    var categories = await dbContext.Categories.ToListAsync();
    var readDto = categories
    .Select(category => new ReadCategoryDto
    {
      Id = category.Id,
      Name = category.Name
    }).ToList();
    return TypedResults.Ok(readDto);
  }
  private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> GetById(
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
    var ReadDto = new ReadCategoryDto
    {
      Id = category.Id,
      Name = category.Name
    };
    return TypedResults.Ok(ReadDto);
  }
  private static async Task<Results<CreatedAtRoute<ReadCategoryDto>, ProblemHttpResult>>
  CreateCategory(CreateCategoryDto createDto, LibraryDbContext dbContext)
  {
    if (string.IsNullOrWhiteSpace(createDto.Name))
    {
      return TypedResults.Problem(
        title: "Bad Request",
        detail: "Category Name cannot be null",
        statusCode: StatusCodes.Status400BadRequest
      );
    }

    // Check if Name already exists
    if (await dbContext.Categories
    .AnyAsync(existingCategory => existingCategory.Name == createDto.Name))
    {
      return TypedResults.Problem(
        title: "Item Conflict",
        detail: $"A category with item {createDto.Name} already exists.",
        statusCode: StatusCodes.Status409Conflict
      );
    }

    // Create new category - mapping from DTO to entity
    var category = new Category
    {
      Name = createDto.Name
    };

    dbContext.Categories.Add(category);
    await dbContext.SaveChangesAsync();

    var readDto = new ReadCategoryDto
    {
      Id = category.Id,
      Name = category.Name
    };

    return TypedResults.CreatedAtRoute(
    readDto,
    "GetCategoryById",
    new { id = readDto.Id }
    );
  }

  private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>>
  UpdateCategory(int id,
  UpdateCategoryDto updateDto,
  LibraryDbContext dbContext)
  {
    if (string.IsNullOrWhiteSpace(updateDto.Name))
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
    .AnyAsync(category => category.Id != id && category.Name == updateDto.Name))
    {
      return TypedResults.Problem(
        title: "Item name Conflict",
        detail: $"Item name: {updateDto.Name} already exists.",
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
    // Map DTO to Domain Model

    existingCategory!.Name = updateDto.Name;
    await dbContext.SaveChangesAsync();

    // Map back to DTO
    var readDto = new ReadCategoryDto
    {
      Id = existingCategory.Id,
      Name = existingCategory.Name
    };
    return TypedResults.Ok(readDto);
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

