using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Authors;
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

  [HttpGet]
  public async Task<ActionResult<List<ReadAuthorDto>>> GetAllAuthors()
  {
    var authors = await _dbContext.Authors.ToListAsync();

    var readDto = authors
    .Select(author => new ReadAuthorDto
    {
      Id = author.Id,
      FirstName = author.FirstName,
      LastName = author.LastName,
      YearOfBirth = author.YearOfBirth
    }).ToList();

    return Ok(readDto);
  }
  [HttpGet("{Id:int}")]
  public async Task<ActionResult<ReadAuthorDto>> GetAuthorById(int id)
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
    var readDto = new ReadAuthorDto
    {
      Id = author.Id,
      FirstName = author.LastName,
      LastName = author.LastName,
      YearOfBirth = author.YearOfBirth
    };

    return Ok(readDto);
  }

  [HttpPost]
  public async Task<ActionResult<ReadAuthorDto>> CreateAuthor([FromBody] CreateAuthorDto createDto)
  {
    if (createDto is null)
    {
      return Problem(
      title: "Bad request",
      detail: $"Author was not found",
      statusCode: StatusCodes.Status400BadRequest
     );
    }

    if (string.IsNullOrEmpty(createDto.LastName) ||
        string.IsNullOrEmpty(createDto.LastName))
    {
      return Problem(
      title: "Bad request",
      detail: $"Author FirstName or LastName cannot be empty",
      statusCode: StatusCodes.Status400BadRequest
      );
    }
    // FirstName LastName conflict check
    if (await _dbContext.Authors.AnyAsync(q => q.FirstName == createDto.FirstName &&
     q.LastName == createDto.LastName))
    {
      return Problem(
      title: "Conflict",
      detail: $"{createDto.FirstName} {createDto.LastName} already exists.",
      statusCode: StatusCodes.Status409Conflict
      );
    }

    // Map DTO => Domain Model
    var author = new Author
    {
      FirstName = createDto.FirstName,
      LastName = createDto.LastName,
      YearOfBirth = createDto.YearOfBirth
    };

    _dbContext.Authors.Add(author);
    await _dbContext.SaveChangesAsync();

    // Map back to DTO
    var readDto = new ReadAuthorDto
    {
      Id = author.Id,
      FirstName = author.FirstName,
      LastName = author.LastName
    };
    return CreatedAtAction(
      actionName: nameof(GetAuthorById),
      routeValues: new { id = readDto.Id },
      value: readDto
    );
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<UpdateAuthorDto>> UpdateAuthor(
    int id, UpdateAuthorDto updateDto)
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

    if (await _dbContext.Authors.AnyAsync(q => q.FirstName == updateDto.FirstName &&
     q.LastName == existingAuthor.LastName))
    {
      return Problem(
      title: "Conflict",
      detail: $"{existingAuthor.FirstName} {updateDto.LastName} already exists.",
      statusCode: StatusCodes.Status409Conflict
      );
    }
    existingAuthor.FirstName = updateDto.FirstName;
    existingAuthor.LastName = updateDto.LastName;
    existingAuthor.YearOfBirth = updateDto.YearOfBirth;

    await _dbContext.SaveChangesAsync();
    // Map to Dto 
    var updatedDto = new UpdateAuthorDto
    {
      FirstName = existingAuthor.FirstName,
      LastName = existingAuthor.LastName,
      YearOfBirth = existingAuthor.YearOfBirth
    };

    return Ok(updatedDto);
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


