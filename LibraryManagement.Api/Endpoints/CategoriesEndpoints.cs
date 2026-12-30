using System;
using FluentValidation;
using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.DTOs.Books;
using LibraryManagement.Api.DTOs.Categories;
using LibraryManagement.Api.Entities;
using LibraryManagement.Api.Extensions;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.RequestParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace LibraryManagement.Api.Endpoints;

public static class CategoriesEndpoints
{
  public static void MapCategoryEndpoints(
    this IEndpointRouteBuilder app)
  {
    // Map endpoints for categories API creating a route group along with their meta data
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
    .MapGet("/{id:int}/books", GetBooksByCategory)
    .ProducesProblem(StatusCodes.Status404NotFound);
    group
    .MapPost("/", CreateCategory)
    .AddEndpointFilter<ValidationFilter<CreateCategoryDto>>()
    .Produces<ReadCategoryDto>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest)
    .ProducesProblem(StatusCodes.Status409Conflict);

    group.MapPut("/{id:int}", UpdateCategory)
    .AddEndpointFilter<ValidationFilter<UpdateCategoryDto>>()
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict)
    .ProducesProblem(StatusCodes.Status400BadRequest);

    group.MapDelete("/{id:int}", RemoveCategory)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict);
  }
  private static async Task<Ok<List<ReadCategoryDto>>> GetAll(
    LibraryDbContext dbContext,
    CategoriesMapperProfile _mapper
    )
  {
    var categories = await dbContext.Categories.ToListAsync();

    var readDto = categories.Select(_mapper.ToReadDto).ToList();
    return TypedResults.Ok(readDto);
  }
  private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> GetById(
    int id, LibraryDbContext dbContext, CategoriesMapperProfile _mapper)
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

    var readDto = _mapper.ToReadDto(category);
    return TypedResults.Ok(readDto);
  }

  private static async Task<Results<CreatedAtRoute<ReadCategoryDto>, ProblemHttpResult>>
  CreateCategory(
    CreateCategoryDto createDto,
    LibraryDbContext dbContext,
    CategoriesMapperProfile mapper
    )
  {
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

    // Map DTO to Domain Model
    var category = mapper.ToCategory(createDto);
    dbContext.Categories.Add(category);
    await dbContext.SaveChangesAsync();

    var readDto = mapper.ToReadDto(category);
    return TypedResults.CreatedAtRoute(
    readDto,
    "GetCategoryById",
    new { id = readDto.Id }
    );
  }

  private static async Task<Results<Ok<List<ReadBookDto>>, ProblemHttpResult>>
  GetBooksByCategory(
    int id,
    LibraryDbContext dbContext,
    [AsParameters] PaginationParameters pagination,
    HttpContext httpContext,
    BookMappingProfile mapper
    )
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

    var query = dbContext.Books
        .Include(book => book.Category)
        .Include(book => book.Authors)
        .Where(book => book.CategoryId == id)
        .AsQueryable();

    // Total pages calculation (optional)
    var totalBooks = await query.CountAsync();
    var totalPages = (int)Math.Ceiling((double)totalBooks / pagination.PageSize);

    var books = await query
    .OrderBy(book => book.Id)
    .Skip((pagination.PageNumber - 1) * pagination.PageSize)
    .Take(pagination.PageSize)
    .ToListAsync();

    var readDto = books.Select(mapper.ToReadDto).ToList();
    // Set pagination headers in the response
    httpContext.Response.Headers.Append("X-Total-Count", totalBooks.ToString());
    httpContext.Response.Headers.Append("X-Total-Pages", totalPages.ToString());

    return TypedResults.Ok(readDto);
  }

  private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>>
  UpdateCategory(int id,
  UpdateCategoryDto updateDto,
  LibraryDbContext dbContext,
  CategoriesMapperProfile mapper)
  {
    var existingCategory = await dbContext.Categories.FindAsync(id);

    if (existingCategory is null)
    {
      return TypedResults.Problem(
      title: "Not Found",
      detail: $"Category with ID {id} was not found.",
      statusCode: StatusCodes.Status404NotFound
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

    // Map DTO to Domain Model
    mapper.UpdateCategoryEntity(source: updateDto, target: existingCategory);
    await dbContext.SaveChangesAsync();

    // var updatedDto = _mapper.ToUpdateDto(existingCategory!);
    var readDto = mapper.ToReadDto(existingCategory);
    return TypedResults.Ok(readDto);
  }
  private static async Task<Results<NoContent, ProblemHttpResult>> RemoveCategory(
    int id,
    LibraryDbContext dbContext)
  {
    var category = await dbContext.Categories
    .FindAsync(id);

    if (category is null)
    {
      return TypedResults.Problem(
        title: "Not Found",
        detail: $"Id {id} is invalid",
        statusCode: StatusCodes.Status404NotFound
      );
    }

    // Check if any book is related to this category
    var hasBooks = await dbContext.Books
      .AnyAsync(book => book.CategoryId == category.Id);

    if (hasBooks)
    {
      return TypedResults.Problem(
        title: "Conflict Error",
        detail: $"Cannot delete a category with books related to it. Remove all related books to {category.Name} first.",
        statusCode: StatusCodes.Status409Conflict
      );
    }

    dbContext.Categories.Remove(category);
    await dbContext.SaveChangesAsync();

    return TypedResults.NoContent();
  }
}

