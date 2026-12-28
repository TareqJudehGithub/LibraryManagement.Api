namespace LibraryManagement.Api.DTOs;

public record CreateCategoryDto
{
  public required string Name { get; set; } = string.Empty;
}
