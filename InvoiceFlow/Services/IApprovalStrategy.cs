using InvoiceFlow.Models;

namespace InvoiceFlow.Services;

/// <summary>
/// Defines the contract for approval strategies
/// </summary>
public interface IApprovalStrategy
{
 /// <summary>
 /// Determines the required approvers based on the strategy
 /// </summary>
 List<string> DetermineApprovers(InvoiceRequest invoice);
}
