using InvoiceFlow.Models;

namespace InvoiceFlow.Services;

public class ApprovalService : IApprovalService
{
 private readonly ILogger<ApprovalService> _logger;
 private readonly ILoggerFactory _loggerFactory;

 public ApprovalService(
  ILogger<ApprovalService> logger,
  ILoggerFactory loggerFactory)
 {
  _logger = logger;
  _loggerFactory = loggerFactory;
 }

 /// <summary>
 /// Selects the appropriate strategy based on the invoice amount
 /// and wraps it with the logging decorator
 /// </summary>
 private IApprovalStrategy SelectStrategy(decimal amount)
 {
  IApprovalStrategy strategy = amount switch
  {
   < 1000 => new SmallAmountStrategy(),
   < 10000 => new MediumAmountStrategy(),
   _ => new LargeAmountStrategy()
  };

  var decoratorLogger = _loggerFactory.CreateLogger<LoggingApprovalStrategyDecorator>();
  return new LoggingApprovalStrategyDecorator(strategy, decoratorLogger);
 }

 public List<string> DetermineApprovers(InvoiceRequest invoice)
 {
  // Validate input
  if (invoice.Amount < 0)
   throw new ArgumentException("Invoice amount cannot be negative.", nameof(invoice.Amount));

  _logger.LogInformation("Starting approvers determination for invoice");

  var strategy = SelectStrategy(invoice.Amount);
  var approvers = strategy.DetermineApprovers(invoice);

  _logger.LogInformation("Invoice processed successfully. Total approvers: {ApproverCount}", approvers.Count);

  return approvers;
 }
}
