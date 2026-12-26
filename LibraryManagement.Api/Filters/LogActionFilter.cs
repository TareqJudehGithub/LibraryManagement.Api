using System;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LibraryManagement.Api.Filters;

public class LogActionFilter : IActionFilter
{
  private readonly ILogger<LogActionFilter> _logger;
  public LogActionFilter(ILogger<LogActionFilter> logger)
  {
    _logger = logger;
  }

  // Before the action
  public void OnActionExecuting(ActionExecutingContext context)
  {
    var actionName = context.ActionDescriptor.DisplayName;
    _logger.LogInformation("Executing action: {ActionName}", actionName);

    foreach (var argument in context.ActionArguments)
    {
      _logger.LogInformation(
        " Arguments: {Name} = {Value}", argument.Key, argument.Value
      );
    }
  }
  // After the action
  public void OnActionExecuted(ActionExecutedContext context)
  {
    // Action name
    var actionName = context.ActionDescriptor.DisplayName;
    var statusCode = context.HttpContext.Response.StatusCode;
    _logger.LogInformation("Executed action: {ActionName}, Status: {statusCode}", actionName, statusCode);
  }
}
