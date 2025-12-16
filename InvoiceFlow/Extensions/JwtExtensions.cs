using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

namespace InvoiceFlow.Extensions;

/// <summary>
/// Extension methods for JWT authentication configuration
/// </summary>
public static class JwtExtensions
{
 public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
 {
  var jwtSettings = configuration.GetSection("Jwt");
  var secretKey = jwtSettings["SecretKey"]
      ?? throw new InvalidOperationException("JWT secret key not configured in appsettings.json");

  var key = Encoding.UTF8.GetBytes(secretKey);

  services.AddAuthentication(options =>
  {
   options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
   options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
  })
  .AddJwtBearer(options =>
  {
   options.TokenValidationParameters = new TokenValidationParameters
   {
    ValidateIssuerSigningKey = true,
    IssuerSigningKey = new SymmetricSecurityKey(key),
    ValidateIssuer = true,
    ValidIssuer = jwtSettings["Issuer"],
    ValidateAudience = true,
    ValidAudience = jwtSettings["Audience"],
    ValidateLifetime = true,
    ClockSkew = TimeSpan.Zero // Remove default 5-minute clock skew
   };

   // Add logging for debugging
   options.Events = new JwtBearerEvents
   {
    OnMessageReceived = context =>
    {
     var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
     var authHeader = context.Request.Headers["Authorization"].ToString();
     logger.LogInformation("🔐 MESSAGE RECEIVED - Authorization Header: {Header}", authHeader);
     return Task.CompletedTask;
    },
    OnTokenValidated = context =>
    {
     var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
     logger.LogInformation("✅ TOKEN VALIDATED - User: {User}", context.Principal?.Identity?.Name);
     return Task.CompletedTask;
    },
    OnAuthenticationFailed = context =>
    {
     var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<JwtBearerEvents>>();
     logger.LogError("❌ AUTHENTICATION FAILED - Exception: {Exception}", context.Exception?.Message);
     if (context.Exception is SecurityTokenExpiredException)
      logger.LogError("Token expired at {ExpireTime}", ((SecurityTokenExpiredException)context.Exception).Expires);
     if (context.Exception is SecurityTokenInvalidSignatureException)
      logger.LogError("Invalid signature - key mismatch");
     return Task.CompletedTask;
    }
   };
  });

  services.AddAuthorization();
  return services;
 }
}
