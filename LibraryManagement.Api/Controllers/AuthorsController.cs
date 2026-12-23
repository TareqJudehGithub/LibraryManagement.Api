using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Authors;
using LibraryManagement.Api.Entities;
using LibraryManagement.Api.Mapping;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
  private readonly LibraryDbContext _dbContext;
  private readonly AuthorMappingProfile _autoMapper;
  public AuthorsController(
    LibraryDbContext dbContext,
    AuthorMappingProfile autoMapper)
  {
    _dbContext = dbContext;
    _autoMapper = autoMapper;
  }

  [HttpGet]
  public async Task<ActionResult<List<ReadAuthorDto>>> GetAllAuthors()
  {
    var authors = await _dbContext.Authors.ToListAsync();
    // Also works 
    // var readDto = authors
    // .Select(author => _autoMapper
    // .ToReadDto(source: author))
    // .ToList();

    var readDto = authors.Select(_autoMapper.ToReadDto).ToList();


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
    var readDto = _autoMapper.ToReadDto(source: author);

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

    if (string.IsNullOrWhiteSpace(createDto.FirstName) ||
        string.IsNullOrWhiteSpace(createDto.LastName))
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
    var author = _autoMapper.ToAuthor(source: createDto);

    _dbContext.Authors.Add(author);
    await _dbContext.SaveChangesAsync();

    // Map back to DTO
    var readDto = _autoMapper.ToReadDto(source: author);
    return CreatedAtAction(
      actionName: nameof(GetAuthorById),
      routeValues: new { id = readDto.Id },
      value: readDto
    );
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<ReadAuthorDto>> UpdateAuthor(
    int id, UpdateAuthorDto updateDto)
  {
    if (string.IsNullOrWhiteSpace(updateDto.FirstName) ||
        string.IsNullOrWhiteSpace(updateDto.LastName))
    {
      return Problem(
        title: "Bad Request",
        detail: "FirstName or LastName should not be empty.",
        statusCode: StatusCodes.Status400BadRequest
      );
    }
    var existingAuthor = await _dbContext.Authors.FindAsync(id);

    if (existingAuthor is null)
    {
      return Problem(
       title: "Not Found",
       detail: $"No author with Id: {id} was found.",
       statusCode: StatusCodes.Status404NotFound
     );
    }

    if (await _dbContext.Authors
    .AnyAsync(q =>
      q.Id != id &&
      q.FirstName == updateDto.FirstName &&
      q.LastName == updateDto.LastName
      ))
    {
      return Problem(
      title: "Conflict",
      detail: $"{updateDto.FirstName} {updateDto.LastName} already exists.",
      statusCode: StatusCodes.Status409Conflict
      );
    }

    // Update existing author with new values from DTO without creating a new entity  
    _autoMapper.UpdateEntity(source: updateDto, target: existingAuthor);

    await _dbContext.SaveChangesAsync();
    // Map back to Dto 
    var readDto = _autoMapper.ToReadDto(source: existingAuthor);
    return Ok(readDto);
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


