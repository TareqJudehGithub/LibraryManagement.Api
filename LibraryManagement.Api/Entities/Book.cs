using System;

namespace LibraryManagement.Api.Entities;

public class Book
{
  public int Id { get; set; }
  public required string Title { get; set; } = string.Empty;
  public int AvailableCopies { get; set; }
  public int TotalCopies { get; set; }

  // Each book belong to a single Category - Reference navigation property
  public Category? Category { get; set; }
  public int CategoryId { get; set; }

  // Each book can have multiple author
  public ICollection<Author> Authors { get; set; } = [];
}
