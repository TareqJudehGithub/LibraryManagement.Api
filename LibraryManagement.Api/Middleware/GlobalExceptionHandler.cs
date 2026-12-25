using System;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Api.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
  private readonly ILogger _logger;
  public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
  {
    _logger = logger;
  }
  public async ValueTask<bool> TryHandleAsync(
    HttpContext httpContext,
    Exception exception,
    CancellationToken cancellationToken)
  {
    _logger.LogError(exception, "An unhandled exception has occurred");
    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

    await httpContext.Response.WriteAsJsonAsync(
      new ProblemDetails
      {
        Title = "Internal Server Error",
        Detail = "An unhandled exception has occurred. Please try again later",
        Status = StatusCodes.Status500InternalServerError
      },
      cancellationToken
    );
    return true;
  }
}
