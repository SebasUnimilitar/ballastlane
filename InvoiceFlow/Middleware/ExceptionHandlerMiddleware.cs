namespace InvoiceFlow.Middleware;

/// <summary>
/// Exception handler middleware for centralized error handling
/// Catches all unhandled exceptions and returns appropriate HTTP responses
/// </summary>
public class ExceptionHandlerMiddleware
{
 private readonly RequestDelegate _next;
 private readonly ILogger<ExceptionHandlerMiddleware> _logger;

 public ExceptionHandlerMiddleware(RequestDelegate next, ILogger<ExceptionHandlerMiddleware> logger)
 {
  _next = next;
  _logger = logger;
 }

 public async Task InvokeAsync(HttpContext context)
 {
  try
  {
   await _next(context);
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "An unhandled exception has occurred while executing the request.");
   await HandleExceptionAsync(context, ex);
  }
 }

 private static Task HandleExceptionAsync(HttpContext context, Exception exception)
 {
  context.Response.ContentType = "application/json";

  var response = new
  {
   message = "An error occurred processing your request.",
   details = exception.Message,
   timestamp = DateTime.UtcNow
  };

  context.Response.StatusCode = exception switch
  {
   ArgumentException => StatusCodes.Status400BadRequest,
   InvalidOperationException => StatusCodes.Status400BadRequest,
   _ => StatusCodes.Status500InternalServerError
  };

  return context.Response.WriteAsJsonAsync(response);
 }
}
