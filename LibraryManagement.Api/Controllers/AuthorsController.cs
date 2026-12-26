using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Authors;
using LibraryManagement.Api.Entities;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.Mapping;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api;

[ServiceFilter(typeof(LogActionFilter))]
[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
  private readonly LibraryDbContext _dbContext;
  private readonly AuthorMappingProfile _mapper;

  public AuthorsController(
    LibraryDbContext dbContext,
    AuthorMappingProfile autoMapper)
  {
    _dbContext = dbContext;
    _mapper = autoMapper;
  }

  [HttpGet]
  public async Task<ActionResult<List<ReadAuthorDto>>> GetAllAuthors()
  {
    var authors = await _dbContext.Authors.ToListAsync();
    var readDto = authors.Select(_mapper.ToReadDto).ToList();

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
    var readDto = _mapper.ToReadDto(source: author);

    return Ok(readDto);
  }

  [HttpPost]
  public async Task<ActionResult<ReadAuthorDto>> CreateAuthor([FromBody] CreateAuthorDto createDto)
  {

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
    var author = _mapper.ToAuthor(source: createDto);

    _dbContext.Authors.Add(author);
    await _dbContext.SaveChangesAsync();

    // Map back to DTO
    var readDto = _mapper.ToReadDto(source: author);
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

    var existingAuthor = await _dbContext.Authors.FindAsync(id);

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
    _mapper.UpdateEntity(source: updateDto, target: existingAuthor!);

    await _dbContext.SaveChangesAsync();
    // Map back to Dto 
    var readDto = _mapper.ToReadDto(source: existingAuthor!);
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


