using InvoiceFlow.Models.Entities;

namespace InvoiceFlow.DataAccess.Interfaces;

/// <summary>
/// Repository interface for Invoice entity
/// Defines CRUD operations and filtering without exposing ORM details
/// </summary>
public interface IInvoiceRepository
{
 Task<Invoice?> GetByIdAsync(int id);
 Task<Invoice> CreateAsync(Invoice invoice);
 Task<Invoice> UpdateAsync(Invoice invoice);
 Task DeleteAsync(int id);
 Task<List<Invoice>> GetAllAsync();
 Task<List<Invoice>> GetByUserIdAsync(int userId);
 Task<List<Invoice>> GetByStatusAsync(string status);
 Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber);
}
