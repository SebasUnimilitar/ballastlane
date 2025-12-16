using InvoiceFlow.Models;

namespace InvoiceFlow.Services;

/// <summary>
/// Decorator that adds logging to approval strategies without modifying their code
/// Implements the Decorator pattern to separate concerns
/// </summary>
public class LoggingApprovalStrategyDecorator : IApprovalStrategy
{
 private readonly IApprovalStrategy _innerStrategy;
 private readonly ILogger<LoggingApprovalStrategyDecorator> _logger;

 public LoggingApprovalStrategyDecorator(
  IApprovalStrategy innerStrategy,
  ILogger<LoggingApprovalStrategyDecorator> logger)
 {
  _innerStrategy = innerStrategy;
  _logger = logger;
 }

 public List<string> DetermineApprovers(InvoiceRequest invoice)
 {
  var strategyName = _innerStrategy.GetType().Name;

  _logger.LogInformation(
   "Processing invoice with strategy {Strategy}. Amount: ${Amount:F2}, Preferred Vendor: {IsPreferred}",
   strategyName,
   invoice.Amount,
   invoice.IsPreferredVendor);

  var approvers = _innerStrategy.DetermineApprovers(invoice);

  _logger.LogInformation(
   "Approvers determined by {Strategy}: {Approvers}",
   strategyName,
   string.Join(", ", approvers));

  return approvers;
 }
}
