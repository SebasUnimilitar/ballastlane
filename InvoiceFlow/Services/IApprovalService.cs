using InvoiceFlow.Models;

namespace InvoiceFlow.Services;

public interface IApprovalService
{
 List<string> DetermineApprovers(InvoiceRequest invoice);
}
