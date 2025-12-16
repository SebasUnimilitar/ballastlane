using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using InvoiceFlow.DataAccess.Interfaces;
using InvoiceFlow.Models.DTOs;
using InvoiceFlow.Models.Entities;
using Microsoft.IdentityModel.Tokens;

namespace InvoiceFlow.Services;

/// <summary>
/// Authentication service implementation
/// Provides user registration, login, and JWT token generation
/// </summary>
public class AuthService : IAuthService
{
 private readonly IUserRepository _userRepository;
 private readonly IConfiguration _configuration;
 private readonly ILogger<AuthService> _logger;

 public AuthService(IUserRepository userRepository, IConfiguration configuration, ILogger<AuthService> logger)
 {
  _userRepository = userRepository;
  _configuration = configuration;
  _logger = logger;
 }

 public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
 {
  // Validate input
  if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
   throw new ArgumentException("Email and password are required.");

  // Check if email already exists
  var existingUser = await _userRepository.GetByEmailAsync(request.Email);
  if (existingUser != null)
  {
   _logger.LogWarning("Registration attempted with existing email: {Email}", request.Email);
   throw new InvalidOperationException("Email already registered.");
  }

  // Hash password
  var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

  var user = new User
  {
   Email = request.Email,
   PasswordHash = passwordHash,
   FirstName = request.FirstName,
   LastName = request.LastName,
   Role = "User"
  };

  try
  {
   await _userRepository.CreateAsync(user);
   _logger.LogInformation("User registered successfully: {Email}", user.Email);

   var token = GenerateJwtToken(user);
   return new AuthResponse
   {
    Token = token,
    Email = user.Email,
    Role = user.Role,
    ExpiresAt = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60"))
   };
  }
  catch (InvalidOperationException ex)
  {
   _logger.LogWarning("Registration failed - duplicate email: {Email}", request.Email);
   throw new InvalidOperationException("Email already registered.", ex);
  }
 }

 public async Task<AuthResponse> LoginAsync(LoginRequest request)
 {
  // Validate input
  if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
   throw new ArgumentException("Email and password are required.");

  _logger.LogInformation("🔐 LOGIN ATTEMPT - Email: {Email}", request.Email);

  var user = await _userRepository.GetByEmailAsync(request.Email);
  if (user == null)
  {
   _logger.LogWarning("❌ LOGIN FAILED - User not found: {Email}", request.Email);
   throw new UnauthorizedAccessException("Invalid credentials.");
  }

  _logger.LogInformation("✓ USER FOUND - ID: {UserId}, Role: {Role}", user.Id, user.Role);

  // Verify password
  _logger.LogInformation("🔏 PASSWORD VERIFICATION - Comparing password against hash in database");
  _logger.LogInformation("📄 Password received (plain): {Password}", request.Password);
  _logger.LogInformation("🔐 Hash in database: {DatabaseHash}", user.PasswordHash);

  // Generate hash of incoming password to see what it should be
  var generatedHash = BCrypt.Net.BCrypt.HashPassword(request.Password, 11);
  _logger.LogInformation("🔑 Hash generated from incoming password: {GeneratedHash}", generatedHash);

  bool isPasswordValid = BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash);

  _logger.LogInformation("⏳ BCrypt.Verify result: {VerifyResult}", isPasswordValid);

  if (!isPasswordValid)
  {
   _logger.LogWarning("❌ LOGIN FAILED - Invalid password for: {Email}", request.Email);
   throw new UnauthorizedAccessException("Invalid credentials.");
  }

  _logger.LogInformation("✓ PASSWORD VERIFIED");

  _logger.LogInformation("✅ LOGIN SUCCESSFUL - Email: {Email}, Role: {Role}", request.Email, user.Role);

  var token = GenerateJwtToken(user);
  return new AuthResponse
  {
   Token = token,
   Email = user.Email,
   Role = user.Role,
   ExpiresAt = DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60"))
  };
 }

 public string GenerateJwtToken(User user)
 {
  var jwtSettings = _configuration.GetSection("Jwt");
  var secretKey = Encoding.UTF8.GetBytes(jwtSettings["SecretKey"]
      ?? throw new InvalidOperationException("JWT secret key not configured."));

  var tokenHandler = new JwtSecurityTokenHandler();
  var tokenDescriptor = new SecurityTokenDescriptor
  {
   Subject = new ClaimsIdentity(new[]
      {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
                new Claim(ClaimTypes.Role, user.Role)
            }),
   Expires = DateTime.UtcNow.AddMinutes(int.Parse(jwtSettings["ExpirationMinutes"] ?? "60")),
   Issuer = jwtSettings["Issuer"],
   Audience = jwtSettings["Audience"],
   SigningCredentials = new SigningCredentials(
          new SymmetricSecurityKey(secretKey),
          SecurityAlgorithms.HmacSha256Signature)
  };

  var token = tokenHandler.CreateToken(tokenDescriptor);
  return tokenHandler.WriteToken(token);
 }
}
