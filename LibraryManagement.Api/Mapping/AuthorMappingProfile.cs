using System;
using LibraryManagement.Api.DTOs.Authors;
using LibraryManagement.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.Api.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class AuthorMappingProfile
{
  public partial ReadAuthorDto ReadAuthorsDto(Author source);
  // Author => ReadAuthorDetailsDto
  [MapProperty(source: nameof(Author.Books), target: nameof(ReadAuthorDetailsDto.Books))]
  public partial ReadAuthorDetailsDto ToReadAuthorDetailsDto(Author source);

  // CreateAuthorDto => Author
  [MapperIgnoreTarget(nameof(Author.Id))]
  [MapperIgnoreTarget(nameof(Author.Books))]
  public partial Author ToAuthor(CreateAuthorDto source);

  // UpdateAuthorDto => Author (updates existing entity)
  [MapperIgnoreTarget(nameof(Author.Id))]
  [MapperIgnoreTarget(nameof(Author.Books))]
  public partial void UpdateEntity(UpdateAuthorDto source, Author target);
}
