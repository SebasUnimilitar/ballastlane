namespace InvoiceFlow.Models.DTOs;

public class InvoiceDto
{
 public int Id { get; set; }
 public string InvoiceNumber { get; set; } = string.Empty;
 public decimal Amount { get; set; }
 public string VendorName { get; set; } = string.Empty;
 public bool IsPreferredVendor { get; set; }
 public string Status { get; set; } = string.Empty;
 public string? Description { get; set; }
 public int UserId { get; set; }
 public DateTime CreatedAt { get; set; }
 public DateTime? UpdatedAt { get; set; }
}
