using InvoiceFlow.Models.DTOs;
using InvoiceFlow.Models.Entities;

namespace InvoiceFlow.Services;

/// <summary>
/// Authentication service interface
/// Handles user registration, login, and JWT token generation
/// </summary>
public interface IAuthService
{
 Task<AuthResponse> RegisterAsync(RegisterRequest request);
 Task<AuthResponse> LoginAsync(LoginRequest request);
 string GenerateJwtToken(User user);
}
