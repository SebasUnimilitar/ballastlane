namespace InvoiceFlow.Models.DTOs;

public class ApproveInvoiceRequest
{
 public string Status { get; set; } = string.Empty; // "Approved" or "Rejected"
 public string? Comment { get; set; }
}
