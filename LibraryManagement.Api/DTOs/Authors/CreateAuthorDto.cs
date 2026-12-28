using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Api.DTOs.Authors;

public record CreateAuthorDto
{
  [Required]
  [MinLength(3)]
  [MaxLength(50)]
  public required string FirstName { get; set; } = string.Empty;

  [Required]
  [MinLength(3)]
  [MaxLength(50)]
  public required string LastName { get; set; } = string.Empty;

  [Range(-2000, 2026)]
  public int? YearOfBirth { get; set; }
}
