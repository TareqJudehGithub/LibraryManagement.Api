using System;
using LibraryManagement.Api.DTOs.Books;
using LibraryManagement.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.Api.Mapping;

[Mapper(RequiredMappingStrategy = RequiredMappingStrategy.Target)]
public partial class BookMappingProfile
{
  // ReadBookDto
  [MapProperty(source: nameof(Book.Category.Name), target: nameof(ReadBookDto.CategoryName))]
  public partial ReadBookDto ToReadDto(Book source);

  // CreateBookDto
  [MapperIgnoreTarget(nameof(Book.Id))]
  [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
  [MapperIgnoreTarget(nameof(Book.Category))]
  [MapperIgnoreTarget(nameof(Book.Authors))]
  public partial Book ToEntity(CreateBookDto source);

  // UpdateBookDto
  [MapperIgnoreTarget(nameof(Book.Id))]
  [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
  [MapperIgnoreTarget(nameof(Book.Category))]
  [MapperIgnoreTarget(nameof(Book.Authors))]
  public partial void UpdateEntity(UpdateBookDto source, Book target);
}
