using System;
using LibraryManagement.Api.DTOs.Authors;
using LibraryManagement.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.Api.Mapping;

[Mapper]
public partial class AuthorMappingProfile
{
  // Author => ReadAuthorDto
  // In case the property name in source we're trying to map in the target is different
  [MapProperty(nameof(Author.LastName), nameof(ReadAuthorDto.LastName))]
  public partial ReadAuthorDto ToReadDto(Author source);

  // CreateAuthorDto => Author
  [MapperIgnoreTarget(nameof(Author.Id))]
  public partial Author ToAuthor(CreateAuthorDto source);

  // Author => UpdateAuthorDto (maps entity to DTO)
  [MapperIgnoreSource(nameof(Author.Id))]
  public partial UpdateAuthorDto ToUpdateDto(Author source);

  // UpdateAuthorDto => Author (updates existing entity)
  [MapperIgnoreTarget(nameof(Author.Id))]
  public partial void UpdateEntity(UpdateAuthorDto source, Author target);
}
