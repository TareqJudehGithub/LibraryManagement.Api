using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.DTOs.Authors;

public record UpdateAuthorDto
{
  [Required]
  [MinLength(3)]
  [MaxLength(50)]
  public required string FirstName { get; set; }

  [Required]
  [MinLength(3)]
  [MaxLength(50)]
  public required string LastName { get; set; }

  [Range(-2000, 2026)]
  public int? YearOfBirth { get; set; }
}
