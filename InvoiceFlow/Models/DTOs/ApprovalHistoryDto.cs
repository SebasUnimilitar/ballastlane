namespace InvoiceFlow.Models.DTOs;

public class ApprovalHistoryDto
{
 public int Id { get; set; }
 public int InvoiceId { get; set; }
 public string ApproverRole { get; set; } = string.Empty;
 public int? ApproverUserId { get; set; }
 public string Status { get; set; } = string.Empty;
 public string? Comment { get; set; }
 public DateTime? ApprovedAt { get; set; }
}
