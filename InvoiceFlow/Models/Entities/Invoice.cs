namespace InvoiceFlow.Models.Entities;

/// <summary>
/// ApprovalHistory entity tracking all invoice approvals and rejections
/// </summary>
public class ApprovalHistory
{
 public int Id { get; set; }
 public int InvoiceId { get; set; }
 public string ApproverRole { get; set; } = string.Empty;
 public int? ApproverUserId { get; set; }
 public string Status { get; set; } = "Pending";
 public string? Comment { get; set; }
 public DateTime ApprovedAt { get; set; } = DateTime.UtcNow;
}
