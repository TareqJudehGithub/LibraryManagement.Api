using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
  private readonly LibraryDbContext _dbContext;
  public AuthorsController(LibraryDbContext dbContext)
  {
    _dbContext = dbContext;
  }

  //   private static List<Author> _authors = [
  // new Author {Id = 1, FirstName = "Charles", LastName = "Dickens", YearOfBirth = 1812 },
  // new Author {Id = 2, FirstName = "Oscar", LastName = "Wilde", YearOfBirth = 1854},
  // new Author {Id = 3, FirstName = "Agatha", LastName = "Christie", YearOfBirth = 1890}
  //   ];

  [HttpGet]
  public async Task<ActionResult<List<Author>>> GetAllAuthors()
  {
    var authors = await _dbContext.Authors.ToListAsync();
    return Ok(authors);
  }
  [HttpGet("{Id:int}")]
  public async Task<ActionResult<Author>> GetAuthorById(int id)
  {
    var author = await _dbContext.Authors.FindAsync(id);

    if (author is null)
    {
      return Problem(
      title: "Not Found",
      detail: $"Author not found",
      statusCode: StatusCodes.Status404NotFound
      );
    }
    return Ok(author);
  }

  [HttpPost]
  public async Task<ActionResult> CreateAuthor([FromBody] Author author)
  {
    if (author is null)
    {
      return Problem(
      title: "Bad request",
      detail: $"Author was not found",
      statusCode: StatusCodes.Status400BadRequest
     );
    }

    if (await _dbContext.Authors.AnyAsync(q => q.Id == author.Id))
    {
      return Problem(
     title: "Conflict",
     detail: $"ID: {author.Id} already exists.",
     statusCode: StatusCodes.Status409Conflict
     );
    }
    if (string.IsNullOrEmpty(author.LastName) ||
        string.IsNullOrEmpty(author.LastName))
    {
      return Problem(
      title: "Bad request",
      detail: $"Author FirstName or LastName cannot be empty",
      statusCode: StatusCodes.Status400BadRequest
      );
    }
    // FirstName LastName conflict check
    if (await _dbContext.Authors.AnyAsync(q => q.FirstName == author.FirstName &&
     q.LastName == author.LastName))
    {
      return Problem(
      title: "Conflict",
      detail: $"{author.FirstName} {author.LastName} already exists.",
      statusCode: StatusCodes.Status409Conflict
      );
    }
    _dbContext.Authors.Add(author);
    await _dbContext.SaveChangesAsync();

    return CreatedAtAction(
      actionName: nameof(GetAuthorById),
      routeValues: new { id = author.Id },
      value: author
    );
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<Author>> UpdateAuthor(int id, Author updatedAuthor)
  {
    var existingAuthor = await _dbContext.Authors.FindAsync(id);

    if (existingAuthor is null)
    {
      return Problem(
       title: "Bad Request",
       detail: $"An order with Id: {id} does not exist.",
       statusCode: StatusCodes.Status400BadRequest
     );
    }

    if (await _dbContext.Authors.AnyAsync(q => q.FirstName == updatedAuthor.FirstName &&
     q.LastName == existingAuthor.LastName))
    {
      return Problem(
      title: "Conflict",
      detail: $"{existingAuthor.FirstName} {updatedAuthor.LastName} already exists.",
      statusCode: StatusCodes.Status409Conflict
      );
    }

    existingAuthor.FirstName = updatedAuthor.FirstName;
    existingAuthor.LastName = updatedAuthor.LastName;
    existingAuthor.YearOfBirth = updatedAuthor.YearOfBirth;

    await _dbContext.SaveChangesAsync();

    return Ok(updatedAuthor);
  }

  [HttpDelete("{id:int}")]
  public async Task<ActionResult> DeleteAuthor(int id)
  {
    var author = await _dbContext.Authors.FindAsync(id);

    if (author is null)
    {
      return Problem(
      title: "Not Found",
      detail: $"Author with Id: {id} was not found.",
      statusCode: StatusCodes.Status404NotFound
      );
    }
    _dbContext.Authors.Remove(author);
    await _dbContext.SaveChangesAsync();

    return NoContent();
  }
}


