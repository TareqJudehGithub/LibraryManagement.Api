using System;
using System.Diagnostics;

namespace LibraryManagement.Api.Middleware;

public class RequestTimingMiddleware
{
  private readonly RequestDelegate _next;
  public RequestTimingMiddleware(RequestDelegate next)
  {
    _next = next;
  }

  public async Task InvokeAsync(HttpContext context)
  {
    // Start 
    var stopwatch = Stopwatch.StartNew();
    // Register a callback
    context.Response.OnStarting(() =>
    {
      stopwatch.Stop();
      context.Response.Headers["X-Response-Time-Ms"] = stopwatch.ElapsedMilliseconds.ToString();
      return Task.CompletedTask;
    });

    // To the next request pipeline
    await _next(context);
  }
}
