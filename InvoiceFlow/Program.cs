using InvoiceFlow.Database;
using InvoiceFlow.DataAccess.Interfaces;
using InvoiceFlow.DataAccess.Repositories;
using InvoiceFlow.Extensions;
using InvoiceFlow.Middleware;
using InvoiceFlow.Models;
using InvoiceFlow.Models.DTOs;
using InvoiceFlow.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
  options.AddPolicy("AllowFrontend", policy =>
  {
    policy.WithOrigins("http://localhost:5173")
    .AllowAnyMethod()
    .AllowAnyHeader()
    .AllowCredentials();
  });
});

builder.Services.AddLogging(config =>
{
  config.ClearProviders();
  config.AddConsole();
  config.SetMinimumLevel(LogLevel.Information);
});

builder.Services.AddEndpointsApiExplorer();

// Register services
builder.Services.AddScoped<IApprovalService, ApprovalService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();

// Register repositories
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<InvoiceRepository>();

// Add JWT authentication
builder.Services.AddJwtAuthentication(builder.Configuration);

// Add Swagger with JWT authentication
builder.Services.AddSwaggerWithAuth();

var app = builder.Build();

// Initialize database on startup
var logger = app.Services.GetRequiredService<ILogger<Program>>();
await DatabaseInitializer.InitializeDatabaseAsync(app.Configuration, logger);

// Use centralized exception handling middleware
app.UseMiddleware<ExceptionHandlerMiddleware>();

app.UseCors("AllowFrontend");

// Add authentication and authorization middleware
app.UseAuthentication();
app.UseAuthorization();

app.UseSwagger();
app.UseSwaggerUI();

// ==================== AUTH ENDPOINTS ====================

// POST /api/auth/register
app.MapPost("/api/auth/register", async (RegisterRequest request, IAuthService authService) =>
{
  try
  {
    var response = await authService.RegisterAsync(request);
    return Results.Ok(response);
  }
  catch (InvalidOperationException ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
  catch (ArgumentException ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
})
.WithName("Register")
.Produces<AuthResponse>(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest);

// POST /api/auth/login
app.MapPost("/api/auth/login", async (LoginRequest request, IAuthService authService) =>
{
  try
  {
    var response = await authService.LoginAsync(request);
    return Results.Ok(response);
  }
  catch (UnauthorizedAccessException)
  {
    return Results.Unauthorized();
  }
  catch (ArgumentException ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
})
.WithName("Login")
.Produces(StatusCodes.Status401Unauthorized);

// ==================== PROTECTED ENDPOINTS ====================

// ==================== APPROVAL ENDPOINTS ====================

app.MapPost("/api/invoices/determine-approvers", (InvoiceRequest request, IApprovalService approvalService) =>
{
  var approvers = approvalService.DetermineApprovers(request);
  return Results.Ok(new { approvers });
})
.RequireAuthorization()
.WithName("DetermineApprovers")
.Produces(StatusCodes.Status200OK);

// ==================== INVOICE CRUD ENDPOINTS ====================

// GET /api/invoices - List all invoices (no user filter)
app.MapGet("/api/invoices", async (IInvoiceService invoiceService) =>
{
  // Get all invoices without filtering by user
  var invoices = await invoiceService.GetAllInvoicesAsync();
  return Results.Ok(invoices);
})
.RequireAuthorization()
.WithName("GetUserInvoices")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized);

// GET /api/invoices/{id} - Get invoice detail (no ownership check)
app.MapGet("/api/invoices/{id}", async (int id, IInvoiceService invoiceService) =>
{
  try
  {
    var invoice = await invoiceService.GetInvoiceAsync(id);
    if (invoice == null)
      return Results.NotFound(new { message = "Invoice not found." });

    return Results.Ok(invoice);
  }
  catch (Exception ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
})
.RequireAuthorization()
.WithName("GetInvoice")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status403Forbidden)
.Produces(StatusCodes.Status404NotFound);

// POST /api/invoices - Create new invoice
app.MapPost("/api/invoices", async (CreateInvoiceRequest request, HttpContext httpContext, IInvoiceService invoiceService) =>
{
  try
  {
    var userIdClaim = httpContext.User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
    if (!int.TryParse(userIdClaim, out var userId))
      return Results.Unauthorized();

    var invoice = await invoiceService.CreateInvoiceAsync(request, userId);
    return Results.Created($"/api/invoices/{invoice.Id}", invoice);
  }
  catch (ArgumentException ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
  catch (Exception ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
})
.RequireAuthorization()
.WithName("CreateInvoice")
.Produces(StatusCodes.Status201Created)
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status401Unauthorized);

// PUT /api/invoices/{id} - Update invoice (no ownership check)
app.MapPut("/api/invoices/{id}", async (int id, UpdateInvoiceRequest request, IInvoiceService invoiceService) =>
{
  try
  {
    var invoice = await invoiceService.UpdateInvoiceAsync(id, request);
    return Results.Ok(invoice);
  }
  catch (InvalidOperationException ex)
  {
    return Results.NotFound(new { message = ex.Message });
  }
  catch (UnauthorizedAccessException)
  {
    return Results.Forbid();
  }
  catch (ArgumentException ex)
  {
    return Results.BadRequest(new { message = ex.Message });
  }
})
.RequireAuthorization()
.WithName("UpdateInvoice")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status400BadRequest)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status403Forbidden)
.Produces(StatusCodes.Status404NotFound);

// DELETE /api/invoices/{id} - Delete invoice (no ownership check)
app.MapDelete("/api/invoices/{id}", async (int id, IInvoiceService invoiceService) =>
{
  try
  {
    await invoiceService.DeleteInvoiceAsync(id);
    return Results.NoContent();
  }
  catch (InvalidOperationException ex)
  {
    return Results.NotFound(new { message = ex.Message });
  }
  catch (UnauthorizedAccessException)
  {
    return Results.Forbid();
  }
})
.RequireAuthorization()
.WithName("DeleteInvoice")
.Produces(StatusCodes.Status204NoContent)
.Produces(StatusCodes.Status401Unauthorized)
.Produces(StatusCodes.Status403Forbidden)
.Produces(StatusCodes.Status404NotFound);

// POST /api/invoices/{id}/approve - REMOVED
// GET /api/invoices/{id}/history - REMOVED

// DEBUG ENDPOINT - Test Authentication
app.MapGet("/api/test/auth", (HttpContext context) =>
{
  var user = context.User;
  logger.LogInformation("🔍 TEST AUTH ENDPOINT - Is Authenticated: {Authenticated}", user.Identity?.IsAuthenticated);
  if (user.Identity?.IsAuthenticated == true)
  {
    var email = user.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? "N/A";
    var role = user.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "N/A";
    var nameid = user.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "N/A";
    logger.LogInformation("✓ User authenticated - Email: {Email}, Role: {Role}, ID: {Id}", email, role, nameid);
    return Results.Ok(new
    {
      authenticated = true,
      email = email,
      role = role,
      userId = nameid,
      claims = user.Claims.Select(c => new { c.Type, c.Value }).ToList()
    });
  }
  logger.LogWarning("❌ User not authenticated");
  return Results.Unauthorized();
})
.RequireAuthorization()
.WithName("TestAuth")
.Produces(StatusCodes.Status200OK)
.Produces(StatusCodes.Status401Unauthorized);

app.Run();

public partial class Program { }
