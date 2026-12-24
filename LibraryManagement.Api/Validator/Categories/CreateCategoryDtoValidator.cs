using System;
using FluentValidation;
using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.DTOs.Categories;

namespace LibraryManagement.Api.Validator.Categories;

public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
{
  public CreateCategoryDtoValidator()
  {
    RuleFor(createDto => createDto.Name)
      .NotEmpty()
      .MinimumLength(3)
      .MaximumLength(50);
  }
}
