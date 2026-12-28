namespace LibraryManagement.Api.DTOs.Categories;

public record ReadCategoryDto
{
  public int Id { get; set; }
  public required string Name { get; set; } = string.Empty;
}
