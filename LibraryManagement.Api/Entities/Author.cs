using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.Entities;

public class Author
{
  public int Id { get; set; }
  public required string FirstName { get; set; } = string.Empty;
  public required string LastName { get; set; } = string.Empty;
  public int YearOfBirth { get; set; }

  // Reference navigation property
  // Each author can have/write multiple book(s)
  public ICollection<Book> Books { get; set; } = [];
}





















