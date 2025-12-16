using Microsoft.OpenApi.Models;

namespace InvoiceFlow.Extensions;

public static class SwaggerExtensions
{
 public static IServiceCollection AddSwaggerWithAuth(this IServiceCollection services)
 {
  services.AddSwaggerGen(options =>
  {
   options.SwaggerDoc("v1", new OpenApiInfo
   {
    Title = "Invoice Flow API",
    Version = "v1",
    Description = "Invoice management system with approval workflow",
    Contact = new OpenApiContact
    {
     Name = "Invoice Flow"
    }
   });

   // Define security scheme
   var securityScheme = new OpenApiSecurityScheme
   {
    Name = "JWT Authentication",
    Type = SecuritySchemeType.Http,
    Scheme = "bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header,
    Description = "Enter your JWT token. Example: eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
   };

   options.AddSecurityDefinition("bearer", securityScheme);

   // Add security requirement for protected endpoints
   var securityRequirement = new OpenApiSecurityRequirement
   {
    {
     new OpenApiSecurityScheme
     {
      Reference = new OpenApiReference
      {
       Type = ReferenceType.SecurityScheme,
       Id = "bearer"
      }
     },
     new string[] { }
    }
   };

   options.AddSecurityRequirement(securityRequirement);
  });

  return services;
 }
}
