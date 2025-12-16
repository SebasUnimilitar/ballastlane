namespace InvoiceFlow.Models.DTOs;

public class UpdateInvoiceRequest
{
 public string InvoiceNumber { get; set; } = string.Empty;
 public decimal Amount { get; set; }
 public string VendorName { get; set; } = string.Empty;
 public bool IsPreferredVendor { get; set; }
 public string? Description { get; set; }
}
