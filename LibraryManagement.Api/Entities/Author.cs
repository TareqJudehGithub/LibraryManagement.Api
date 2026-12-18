using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.Entities;

public class Author
{
  [Required]
  public int Id { get; set; }

  [MinLength(3)]
  public required string FirstName { get; set; }

  [MinLength(3)]
  public required string LastName { get; set; }

  [Required]
  public int YearOfBirth { get; set; }
}





















