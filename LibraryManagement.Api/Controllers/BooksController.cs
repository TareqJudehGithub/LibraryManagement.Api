using LibraryManagement.Api.DataAccess;
using LibraryManagement.Api.DTOs.Books;
using LibraryManagement.Api.Entities;
using LibraryManagement.Api.Mapping;
using LibraryManagement.Api.RequestParameters;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _dbContext;
    private readonly BookMappingProfile _mapper;

    public BooksController(
        LibraryDbContext dbContext,
        BookMappingProfile mapper
    )
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    // GetAllBooks
    [HttpGet]
    public async Task<ActionResult<List<ReadBookDto>>> GetAllBooks(
    [FromQuery] PaginationParameters pagination)
    {
        var books = await _dbContext.Books
        .Include(book => book.Category)
        .Include(book => book.Authors)
        .OrderBy(book => book.Id)
        .Skip((pagination.PageNumber - 1) * pagination.PageSize)
        .Take(pagination.PageSize)
        .ToListAsync();

        // Total pages calculation (optional)
        var totalBooks = await _dbContext.Books.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalBooks / pagination.PageSize);
        // Set pagination headers in the response
        Response.Headers.Append("X-Total-Count", totalBooks.ToString());
        Response.Headers.Append("X-Total-Pages", totalPages.ToString());

        var readDto = books.Select(_mapper.ToReadDto).ToList();
        return Ok(readDto);
    }
    // GetBookById
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ReadBookDto>> GetBookById(int id)
    {
        var book = await _dbContext.Books
        .Include(book => book.Category)
        .Include(book => book.Authors)
        .FirstOrDefaultAsync(q => q.Id == id);

        if (book is null)
        {
            return Problem(
            title: "Not Found",
            detail: $"Book with Id: {id} was not found",
            statusCode: StatusCodes.Status404NotFound
            );
        }
        var toReadDto = _mapper.ToReadDto(source: book);

        return Ok(toReadDto);
    }

    // CreateBook
    [HttpPost]
    public async Task<ActionResult<ReadBookDto>> CreateBook([FromBody] CreateBookDto createDto)
    {
        var category = await _dbContext.Categories
        .FirstOrDefaultAsync(category => category.Id == createDto.CategoryId);

        // Check if Category exists
        if (category is null)
        {
            return Problem(
                title: "Not Found",
                detail: $"Category with Id: {createDto.CategoryId} does not exist.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        // Check for book name conflict
        if (await _dbContext.Books.AnyAsync(book => book.Title == createDto.Title))
        {
            return Problem(
             title: "Book title conflict",
             detail: $"Book with title: {createDto.Title} already exists",
             statusCode: StatusCodes.Status409Conflict
             );
        }

        // Make sure that for every ID the API user provided, a matching author actually exists in the database.
        var authorsId = createDto.AuthorIds.Distinct().ToList();
        var authors = await _dbContext.Authors
        .Where(author => authorsId.Contains(author.Id))
        .ToListAsync();

        if (authors.Count != createDto.AuthorIds.Count)
        {
            return Problem(
             title: "Invalid input",
             detail: "Author IDs must be unique and must all exist.",
             statusCode: StatusCodes.Status400BadRequest
             );
        }

        // readDto => Book domain model
        var book = _mapper.ToEntity(source: createDto);
        book.AvailableCopies = book.TotalCopies;
        book.Category = category;
        book.Authors = authors;

        _dbContext.Books.Add(book);
        await _dbContext.SaveChangesAsync();

        // Book domain model => readDto
        var readDto = _mapper.ToReadDto(source: book);

        return CreatedAtAction(
            actionName: nameof(GetBookById),
            routeValues: new { id = readDto.Id },
            value: readDto
        );
    }
    // UpdateBook
    [HttpPut("{id:int}")]
    public async Task<ActionResult<ReadBookDto>> UpdateBook(int id, [FromBody] UpdateBookDto updateDto)
    {
        // Fetch existing book
        var existingBook = await _dbContext.Books
        .Include(book => book.Category)
        .Include(book => book.Authors)
        .FirstOrDefaultAsync(book => book.Id == id);

        if (existingBook is null)
        {
            return Problem(
                title: "Not Found",
                detail: $"Book with Id: {id} does not exist.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        // Check for new book title duplication with other existing books
        if (await _dbContext.Books
        .AnyAsync(book => book.Title == updateDto.Title && book.Id != id))
        {
            return Problem(
            title: "Conflict",
            detail: $"{updateDto.Title}  already exists.",
            statusCode: StatusCodes.Status409Conflict
            );
        }

        // Check if category exists
        var category = await _dbContext.Categories
        .FirstOrDefaultAsync(category => category.Id == updateDto.CategoryId);

        if (category is null)
        {
            return Problem(
                title: "Not Found",
                detail: $"Category with Id: {updateDto.CategoryId} does not exist.",
                statusCode: StatusCodes.Status404NotFound
            );
        }
        // if author(s) exists
        var authorsId = updateDto.AuthorIds.Distinct().ToList();
        var authors = await _dbContext.Authors
        .Where(author => authorsId.Contains(author.Id)).ToListAsync();

        if (authors.Count != updateDto.AuthorIds.Count)
        {
            return Problem(
             title: "Invalid input",
             detail: "Author IDs must be unique and must all exist.",
             statusCode: StatusCodes.Status400BadRequest
             );
        }

        // calculate TotalCopies
        var totalCopesBeforeEntityUpdate = existingBook.TotalCopies;

        UpdateAvailableCopies(
            totalCopesBeforeEntityUpdate,
            updateDto.TotalCopies,
            existingBook);

        // Map Dto => Domain model
        _mapper.UpdateEntity(source: updateDto, target: existingBook);

        // Update category and author(s)
        existingBook.Category = category;
        existingBook.Authors.Clear();
        foreach (var author in authors)
        {
            existingBook.Authors.Add(author);
        }

        // Save
        await _dbContext.SaveChangesAsync();
        // Map domain model => readDtoDto
        var readDto = _mapper.ToReadDto(source: existingBook);
        // return readDto
        return Ok(readDto);
    }

    // DeleteBook
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteBook(int id)
    {
        var book = await _dbContext.Books.FindAsync(id);

        if (book is null)
        {
            return Problem(
            title: "Not Found",
            detail: $"Book with Id: {id} was not found.",
            statusCode: StatusCodes.Status404NotFound
            );
        }
        _dbContext.Books.Remove(book);

        await _dbContext.SaveChangesAsync();

        return NoContent();
    }

    private static void UpdateAvailableCopies(
        int oldTotalCopies,
        int newTotalCopies,
        Book existingBook)
    {
        // calculate TotalCopies   
        var totalCopiesDelta = newTotalCopies - oldTotalCopies;

        if (totalCopiesDelta > 0)
        {
            existingBook.AvailableCopies += totalCopiesDelta;
        }
        else if (totalCopiesDelta < 0)
        {
            // TODO: Once loans are implemented later, add a check here
            // to ensure that TotalCopies cannot be reduced below the number of active loans.
            existingBook.AvailableCopies += totalCopiesDelta;
        }
    }
}

