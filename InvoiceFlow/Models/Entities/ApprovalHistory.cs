namespace InvoiceFlow.Models.Entities;

/// <summary>
/// Invoice entity representing a financial invoice
/// </summary>
public class Invoice
{
 public int Id { get; set; }
 public string InvoiceNumber { get; set; } = string.Empty;
 public decimal Amount { get; set; }
 public string VendorName { get; set; } = string.Empty;
 public bool IsPreferredVendor { get; set; }
 public string Status { get; set; } = "Pending";
 public string? Description { get; set; }
 public int UserId { get; set; }
 public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
 public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
