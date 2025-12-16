using InvoiceFlow.Models.Entities;

namespace InvoiceFlow.DataAccess.Interfaces;

/// <summary>
/// Repository interface for ApprovalHistory entity
/// Tracks all invoice approval actions for audit purposes
/// </summary>
public interface IApprovalHistoryRepository
{
 Task<ApprovalHistory> CreateAsync(ApprovalHistory approvalHistory);
 Task<List<ApprovalHistory>> GetByInvoiceIdAsync(int invoiceId);
 Task<List<ApprovalHistory>> GetByUserIdAsync(int userId);
 Task<ApprovalHistory?> GetByIdAsync(int id);
}
