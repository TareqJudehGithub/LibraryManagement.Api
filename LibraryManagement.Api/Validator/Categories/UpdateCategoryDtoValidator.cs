using System;
using FluentValidation;
using LibraryManagement.Api.DTOs.Categories;

namespace LibraryManagement.Api.Validator.Categories;

public class UpdateCategoryDtoValidator : AbstractValidator<UpdateCategoryDto>
{
  public UpdateCategoryDtoValidator()
  {
    RuleFor(updateDto => updateDto.Name)
    .NotEmpty()
    .MinimumLength(3)
    .MaximumLength(50);
  }
}
