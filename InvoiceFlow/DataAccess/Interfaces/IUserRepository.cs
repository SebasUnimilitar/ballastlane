using InvoiceFlow.Models.Entities;

namespace InvoiceFlow.DataAccess.Interfaces;

/// <summary>
/// Repository interface for User entity
/// Defines CRUD operations without exposing ORM details
/// </summary>
public interface IUserRepository
{
 Task<User?> GetByEmailAsync(string email);
 Task<User?> GetByIdAsync(int id);
 Task<User> CreateAsync(User user);
 Task<User> UpdateAsync(User user);
 Task DeleteAsync(int id);
 Task<List<User>> GetAllAsync();
}
