namespace InvoiceFlow.Models.Entities;

/// <summary>
/// User entity representing a system user
/// </summary>
public class User
{
 public int Id { get; set; }
 public string Email { get; set; } = string.Empty;
 public string PasswordHash { get; set; } = string.Empty;
 public string? FirstName { get; set; }
 public string? LastName { get; set; }
 public string Role { get; set; } = "User";
 public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
 public bool IsActive { get; set; } = true;
}
