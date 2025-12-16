using InvoiceFlow.Models;

namespace InvoiceFlow.Services;

/// <summary>
/// Abstract base class that implements the Template Method pattern
/// Handles common logic for vendor exceptions and delegates amount-based logic to subclasses
/// </summary>
public abstract class ApprovalStrategyBase : IApprovalStrategy
{
  /// <summary>
  /// Template method that defines the algorithm structure
  /// </summary>
  public List<string> DetermineApprovers(InvoiceRequest invoice)
  {
    var approvers = GetBaseApprovers();
    ApplyVendorExceptions(approvers, invoice.IsPreferredVendor);
    return approvers;
  }

  /// <summary>
  /// Hook method - subclasses implement this to return base approvers for their amount range
  /// </summary>
  protected abstract List<string> GetBaseApprovers();

  /// <summary>
  /// Applies vendor exceptions to the approvers list
  /// Removes Manager for preferred vendors
  /// </summary>
  private static void ApplyVendorExceptions(List<string> approvers, bool isPreferredVendor)
  {
    if (isPreferredVendor)
      approvers.Remove("Manager");
  }
}

/// <summary>
/// Strategy for small invoices (< 1000)
/// Requires Manager approval
/// </summary>
public class SmallAmountStrategy : ApprovalStrategyBase
{
  protected override List<string> GetBaseApprovers() => new List<string> { "Manager" };
}

/// <summary>
/// Strategy for medium invoices (1000 - 10000)
/// Requires Manager and Director approval
/// </summary>
public class MediumAmountStrategy : ApprovalStrategyBase
{
  protected override List<string> GetBaseApprovers() => new List<string> { "Manager", "Director" };
}

/// <summary>
/// Strategy for large invoices (>= 10000)
/// Requires Manager, Director and VP approval
/// </summary>
public class LargeAmountStrategy : ApprovalStrategyBase
{
  protected override List<string> GetBaseApprovers() => new List<string> { "Manager", "Director", "VP" };
}
