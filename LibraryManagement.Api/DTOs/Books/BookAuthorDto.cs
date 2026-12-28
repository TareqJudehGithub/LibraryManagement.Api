using System;

namespace LibraryManagement.Api.DTOs.Books;

public class BookAuthorDto
{
  public int Id { get; set; }
  public required string FirstName { get; set; } = string.Empty;
  public required string LastName { get; set; } = string.Empty;
}
