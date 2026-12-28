namespace LibraryManagement.Api.DTOs.Authors;

public record class ReadAuthorDto
{
  public int Id { get; set; }
  public required string FirstName { get; set; } = string.Empty;
  public required string LastName { get; set; } = string.Empty;
  public int YearOfBirth { get; set; }
}
