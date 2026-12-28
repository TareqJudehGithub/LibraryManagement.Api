
namespace LibraryManagement.Api.DTOs.Books;

public record class ReadBookDto
{
  public int Id { get; set; }
  public required string Title { get; set; } = string.Empty;
  public int AvailableCopies { get; set; }
  public int TotalCopies { get; set; }
  public int CategoryId { get; set; }
  public required string CategoryName { get; set; } = string.Empty;
  public ICollection<BookAuthorDto> Authors { get; set; } = [];

}
