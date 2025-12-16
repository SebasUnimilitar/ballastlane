using InvoiceFlow.Models;
using InvoiceFlow.Models.DTOs;

namespace InvoiceFlow.Services;

public interface IInvoiceService
{
 Task<InvoiceDto> CreateInvoiceAsync(CreateInvoiceRequest request, int userId);
 Task<InvoiceDto?> GetInvoiceAsync(int invoiceId);
 Task<List<InvoiceDto>> GetUserInvoicesAsync(int userId);
 Task<List<InvoiceDto>> GetAllInvoicesAsync();
 Task<InvoiceDto?> UpdateInvoiceAsync(int invoiceId, UpdateInvoiceRequest request);
 Task DeleteInvoiceAsync(int invoiceId);
}

public class ApprovalResult
{
 public bool Success { get; set; }
 public string Message { get; set; } = string.Empty;
 public string? NextApproverRole { get; set; }
}
