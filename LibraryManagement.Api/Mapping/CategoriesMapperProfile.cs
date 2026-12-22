using System;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.DTOs.Categories;
using LibraryManagement.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManagement.Api.Mapping;

[Mapper]
public partial class CategoriesMapperProfile
{
  // ReadAuthorDto
  public partial ReadCategoryDto ToReadDto(Category source);

  // CreateDto to Category
  [MapperIgnoreTarget(nameof(Category.Id))]
  public partial Category ToCategory(CreateCategoryDto source);

  // UpdateDto
  [MapperIgnoreSource(nameof(Category.Id))]
  public partial UpdateCategoryDto ToUpdateDto(Category source);

  // Update existing
  [MapperIgnoreTarget(nameof(Category.Id))]
  public partial void UpdateCategoryEntity(UpdateCategoryDto source, Category target);

  //
}
