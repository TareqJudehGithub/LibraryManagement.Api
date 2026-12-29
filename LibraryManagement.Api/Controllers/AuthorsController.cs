using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Authors;
using LibraryManagement.Api.Entities;
using LibraryManagement.Api.Filters;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.RequestParameters;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api;

//[ServiceFilter(typeof(LogActionFilter))]
[ApiController]
[Route("api/[controller]")]
public class AuthorsController : ControllerBase
{
  private readonly LibraryDbContext _dbContext;
  private readonly AuthorMappingProfile _mapper;

  public AuthorsController(
    LibraryDbContext dbContext,
    AuthorMappingProfile mapper)
  {
    _dbContext = dbContext;
    _mapper = mapper;
  }

  [HttpGet]
  public async Task<ActionResult<List<ReadAuthorDto>>> GetAllAuthors(
[FromQuery] PaginationParameters pagination)
  {
    var authors = await _dbContext.Authors
    .OrderBy(author => author.Id)
    .Skip((pagination.PageNumber - 1) * pagination.PageSize)
    .Take(pagination.PageSize)
    .ToListAsync();

    // Pagination Metadata
    var totalAuthors = await _dbContext.Authors.CountAsync();
    var TotalPages = (int)Math.Ceiling((double)totalAuthors / pagination.PageSize);

    Response.Headers.Append("X-Total-Count", totalAuthors.ToString());
    Response.Headers.Append("X-Total-Pages", TotalPages.ToString());


    var readDto = authors.Select(_mapper.ReadAuthorsDto).ToList();

    return Ok(readDto);
  }
  [HttpGet("{Id:int}")]
  public async Task<ActionResult<ReadAuthorDetailsDto>> GetAuthorById(int id)
  {

    var author = await _dbContext.Authors
          .Include(author => author.Books)
          .FirstOrDefaultAsync(author => author.Id == id);
    if (author is null)
    {
      return Problem(
      title: "Not Found",
      detail: $"Author not found",
      statusCode: StatusCodes.Status404NotFound
      );
    }
    var readDto = _mapper.ToReadAuthorDetailsDto(source: author);

    return Ok(readDto);
  }

  [HttpPost]
  public async Task<ActionResult<ReadAuthorDetailsDto>> CreateAuthor([FromBody] CreateAuthorDto createDto)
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
    var readDto = _mapper.ToReadAuthorDetailsDto(source: author);
    return CreatedAtAction(
      actionName: nameof(GetAuthorById),
      routeValues: new { id = readDto.Id },
      value: readDto
    );
  }

  [HttpPut("{id:int}")]
  public async Task<ActionResult<ReadAuthorDetailsDto>> UpdateAuthor(
    int id, UpdateAuthorDto updateDto)
  {

    var existingAuthor = await _dbContext.Authors
    .Include(author => author.Books)
    .FirstOrDefaultAsync(q => q.Id == id);
    if (existingAuthor is null)
    {
      return Problem(
          title: "Not Found",
          detail: $"Author with Id: {id} does not exist.",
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
    _mapper.UpdateEntity(source: updateDto, target: existingAuthor);

    await _dbContext.SaveChangesAsync();
    // Map back to Dto 
    var readDto = _mapper.ToReadAuthorDetailsDto(source: existingAuthor);
    return Ok(readDto);
  }

  [HttpDelete("{id:int}")]
  public async Task<ActionResult> DeleteAuthor(int id)
  {
    var author = await _dbContext.Authors
      .Include(author => author.Books)
    .FirstOrDefaultAsync(q => q.Id == id);

    if (author is null)
    {
      return Problem(
      title: "Not Found",
      detail: $"Author with Id: {id} was not found.",
      statusCode: StatusCodes.Status404NotFound
      );
    }

    // Check if author has books related
    if (author.Books.Count() > 0)
    {
      return Problem(
      title: "Conflict Error",
      detail: $"Cannot delete an author with books related. Remove all related books to {author.FirstName} {author.LastName} first.",
      statusCode: StatusCodes.Status409Conflict
      );
    }
    _dbContext.Authors.Remove(author);
    await _dbContext.SaveChangesAsync();

    return NoContent();
  }
}


