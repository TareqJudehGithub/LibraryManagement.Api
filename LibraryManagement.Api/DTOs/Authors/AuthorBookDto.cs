using System;

namespace LibraryManagement.Api.DTOs.Authors;

public class AuthorBookDto
{
  public int Id { get; set; }
  public required string Title { get; set; } = string.Empty;
}
