using InvoiceFlow.DataAccess.Interfaces;
using InvoiceFlow.Models.Entities;
using Microsoft.Data.Sqlite;

namespace InvoiceFlow.DataAccess.Repositories;

/// <summary>
/// Invoice Repository implementation using direct SQL queries (no ORM)
/// Provides CRUD operations and filtering for invoice management
/// </summary>
public class InvoiceRepository : IInvoiceRepository
{
 private readonly string _connectionString;
 private readonly ILogger<InvoiceRepository> _logger;

 public InvoiceRepository(IConfiguration configuration, ILogger<InvoiceRepository> logger)
 {
  _connectionString = configuration.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
  _logger = logger;
 }

 public async Task<Invoice?> GetByIdAsync(int id)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId, CreatedAt, UpdatedAt
                FROM Invoices 
                WHERE Id = @id
            ";
   command.Parameters.AddWithValue("@id", id);

   using var reader = await command.ExecuteReaderAsync();
   if (await reader.ReadAsync())
   {
    return MapToInvoice(reader);
   }
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting invoice by id: {Id}", id);
   throw;
  }

  return null;
 }

 public async Task<Invoice> CreateAsync(Invoice invoice)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                INSERT INTO Invoices (InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId, CreatedAt, UpdatedAt)
                VALUES (@invoiceNumber, @amount, @vendorName, @isPreferredVendor, @status, @description, @userId, @createdAt, @updatedAt)
            ";
   command.Parameters.AddWithValue("@invoiceNumber", invoice.InvoiceNumber);
   command.Parameters.AddWithValue("@amount", invoice.Amount);
   command.Parameters.AddWithValue("@vendorName", invoice.VendorName);
   command.Parameters.AddWithValue("@isPreferredVendor", invoice.IsPreferredVendor ? 1 : 0);
   command.Parameters.AddWithValue("@status", invoice.Status);
   command.Parameters.AddWithValue("@description", invoice.Description ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@userId", invoice.UserId);
   command.Parameters.AddWithValue("@createdAt", invoice.CreatedAt);
   command.Parameters.AddWithValue("@updatedAt", invoice.UpdatedAt);

   await command.ExecuteNonQueryAsync();

   var idCommand = connection.CreateCommand();
   idCommand.CommandText = "SELECT last_insert_rowid()";
   var result = await idCommand.ExecuteScalarAsync();
   if (result != null)
   {
    invoice.Id = (int)(long)result;
   }

   _logger.LogInformation("Invoice created with ID: {InvoiceId}, Number: {InvoiceNumber}", invoice.Id, invoice.InvoiceNumber);
   return invoice;
  }
  catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // UNIQUE constraint
  {
   _logger.LogWarning("Invoice number already exists: {InvoiceNumber}", invoice.InvoiceNumber);
   throw new InvalidOperationException("Invoice number already exists.", ex);
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error creating invoice: {InvoiceNumber}", invoice.InvoiceNumber);
   throw;
  }
 }

 public async Task<Invoice> UpdateAsync(Invoice invoice)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   invoice.UpdatedAt = DateTime.UtcNow;

   var command = connection.CreateCommand();
   command.CommandText = @"
                UPDATE Invoices 
                SET Amount = @amount, VendorName = @vendorName, IsPreferredVendor = @isPreferredVendor, 
                    Status = @status, Description = @description, UpdatedAt = @updatedAt
                WHERE Id = @id
            ";
   command.Parameters.AddWithValue("@amount", invoice.Amount);
   command.Parameters.AddWithValue("@vendorName", invoice.VendorName);
   command.Parameters.AddWithValue("@isPreferredVendor", invoice.IsPreferredVendor ? 1 : 0);
   command.Parameters.AddWithValue("@status", invoice.Status);
   command.Parameters.AddWithValue("@description", invoice.Description ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@updatedAt", invoice.UpdatedAt);
   command.Parameters.AddWithValue("@id", invoice.Id);

   await command.ExecuteNonQueryAsync();
   _logger.LogInformation("Invoice updated with ID: {InvoiceId}", invoice.Id);
   return invoice;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error updating invoice: {InvoiceId}", invoice.Id);
   throw;
  }
 }

 public async Task DeleteAsync(int id)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = "DELETE FROM Invoices WHERE Id = @id";
   command.Parameters.AddWithValue("@id", id);

   await command.ExecuteNonQueryAsync();
   _logger.LogInformation("Invoice deleted with ID: {InvoiceId}", id);
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error deleting invoice: {InvoiceId}", id);
   throw;
  }
 }

 public async Task<List<Invoice>> GetAllAsync()
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId, CreatedAt, UpdatedAt
                FROM Invoices 
                ORDER BY CreatedAt DESC
            ";

   using var reader = await command.ExecuteReaderAsync();
   var invoices = new List<Invoice>();
   while (await reader.ReadAsync())
   {
    invoices.Add(MapToInvoice(reader));
   }

   _logger.LogInformation("Retrieved {InvoiceCount} invoices", invoices.Count);
   return invoices;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting all invoices");
   throw;
  }
 }

 public async Task<List<Invoice>> GetByUserIdAsync(int userId)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId, CreatedAt, UpdatedAt
                FROM Invoices 
                WHERE UserId = @userId
                ORDER BY CreatedAt DESC
            ";
   command.Parameters.AddWithValue("@userId", userId);

   using var reader = await command.ExecuteReaderAsync();
   var invoices = new List<Invoice>();
   while (await reader.ReadAsync())
   {
    invoices.Add(MapToInvoice(reader));
   }

   _logger.LogInformation("Retrieved {InvoiceCount} invoices for user {UserId}", invoices.Count, userId);
   return invoices;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting invoices by user id: {UserId}", userId);
   throw;
  }
 }

 public async Task<List<Invoice>> GetByStatusAsync(string status)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId, CreatedAt, UpdatedAt
                FROM Invoices 
                WHERE Status = @status
                ORDER BY CreatedAt DESC
            ";
   command.Parameters.AddWithValue("@status", status);

   using var reader = await command.ExecuteReaderAsync();
   var invoices = new List<Invoice>();
   while (await reader.ReadAsync())
   {
    invoices.Add(MapToInvoice(reader));
   }

   _logger.LogInformation("Retrieved {InvoiceCount} invoices with status {Status}", invoices.Count, status);
   return invoices;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting invoices by status: {Status}", status);
   throw;
  }
 }

 public async Task<Invoice?> GetByInvoiceNumberAsync(string invoiceNumber)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceNumber, Amount, VendorName, IsPreferredVendor, Status, Description, UserId, CreatedAt, UpdatedAt
                FROM Invoices 
                WHERE InvoiceNumber = @invoiceNumber
            ";
   command.Parameters.AddWithValue("@invoiceNumber", invoiceNumber);

   using var reader = await command.ExecuteReaderAsync();
   if (await reader.ReadAsync())
   {
    return MapToInvoice(reader);
   }
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting invoice by number: {InvoiceNumber}", invoiceNumber);
   throw;
  }

  return null;
 }

 private static Invoice MapToInvoice(SqliteDataReader reader)
 {
  return new Invoice
  {
   Id = reader.GetInt32(0),
   InvoiceNumber = reader.GetString(1),
   Amount = reader.GetDecimal(2),
   VendorName = reader.GetString(3),
   IsPreferredVendor = reader.GetInt32(4) == 1,
   Status = reader.GetString(5),
   Description = reader.IsDBNull(6) ? null : reader.GetString(6),
   UserId = reader.GetInt32(7),
   CreatedAt = DateTime.Parse(reader.GetString(8)),
   UpdatedAt = DateTime.Parse(reader.GetString(9))
  };
 }
}
