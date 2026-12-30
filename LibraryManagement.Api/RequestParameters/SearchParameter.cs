using LibraryManagement.Api.RequestParameters.Enums;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.RequestParameters;

public record SearchParameter
(
  [property: FromQuery(Name = "searchTitle")] string? searchTitle
);
