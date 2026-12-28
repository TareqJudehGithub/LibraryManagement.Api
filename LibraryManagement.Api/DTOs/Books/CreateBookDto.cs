using System.ComponentModel.DataAnnotations;
using Humanizer;

namespace LibraryManagement.Api.DTOs.Books;

public record class CreateBookDto
{
  [Required]
  [MinLength(2)]
  [MaxLength(200)]
  public required string Title { get; set; } = string.Empty;

  [Required]
  [Range(0, int.MaxValue)]
  public int TotalCopies { get; set; }

  [Required]
  [Range(1, int.MaxValue)]
  public required int CategoryId { get; set; }

  [MinLength(1)]
  public required ICollection<int> AuthorIds { get; set; }
}
