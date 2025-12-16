using InvoiceFlow.DataAccess.Interfaces;
using InvoiceFlow.Models.Entities;
using Microsoft.Data.Sqlite;

namespace InvoiceFlow.DataAccess.Repositories;

/// <summary>
/// ApprovalHistory Repository implementation using direct SQL queries (no ORM)
/// Maintains audit trail of all invoice approvals and rejections
/// </summary>
public class ApprovalHistoryRepository : IApprovalHistoryRepository
{
 private readonly string _connectionString;
 private readonly ILogger<ApprovalHistoryRepository> _logger;

 public ApprovalHistoryRepository(IConfiguration configuration, ILogger<ApprovalHistoryRepository> logger)
 {
  _connectionString = configuration.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
  _logger = logger;
 }

 public async Task<ApprovalHistory> CreateAsync(ApprovalHistory approvalHistory)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                INSERT INTO ApprovalHistory (InvoiceId, ApproverRole, ApproverUserId, Status, Comment, ApprovedAt)
                VALUES (@invoiceId, @approverRole, @approverUserId, @status, @comment, @approvedAt)
            ";
   command.Parameters.AddWithValue("@invoiceId", approvalHistory.InvoiceId);
   command.Parameters.AddWithValue("@approverRole", approvalHistory.ApproverRole);
   command.Parameters.AddWithValue("@approverUserId", approvalHistory.ApproverUserId ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@status", approvalHistory.Status);
   command.Parameters.AddWithValue("@comment", approvalHistory.Comment ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@approvedAt", approvalHistory.ApprovedAt);

   await command.ExecuteNonQueryAsync();

   var idCommand = connection.CreateCommand();
   idCommand.CommandText = "SELECT last_insert_rowid()";
   var result = await idCommand.ExecuteScalarAsync();
   if (result != null)
   {
    approvalHistory.Id = (int)(long)result;
   }

   _logger.LogInformation("Approval history created with ID: {ApprovalId}, Invoice: {InvoiceId}, Status: {Status}",
       approvalHistory.Id, approvalHistory.InvoiceId, approvalHistory.Status);
   return approvalHistory;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error creating approval history for invoice: {InvoiceId}", approvalHistory.InvoiceId);
   throw;
  }
 }

 public async Task<List<ApprovalHistory>> GetByInvoiceIdAsync(int invoiceId)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceId, ApproverRole, ApproverUserId, Status, Comment, ApprovedAt
                FROM ApprovalHistory 
                WHERE InvoiceId = @invoiceId
                ORDER BY ApprovedAt DESC
            ";
   command.Parameters.AddWithValue("@invoiceId", invoiceId);

   using var reader = await command.ExecuteReaderAsync();
   var histories = new List<ApprovalHistory>();
   while (await reader.ReadAsync())
   {
    histories.Add(MapToApprovalHistory(reader));
   }

   _logger.LogInformation("Retrieved {HistoryCount} approval records for invoice {InvoiceId}", histories.Count, invoiceId);
   return histories;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting approval history by invoice id: {InvoiceId}", invoiceId);
   throw;
  }
 }

 public async Task<List<ApprovalHistory>> GetByUserIdAsync(int userId)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceId, ApproverRole, ApproverUserId, Status, Comment, ApprovedAt
                FROM ApprovalHistory 
                WHERE ApproverUserId = @userId
                ORDER BY ApprovedAt DESC
            ";
   command.Parameters.AddWithValue("@userId", userId);

   using var reader = await command.ExecuteReaderAsync();
   var histories = new List<ApprovalHistory>();
   while (await reader.ReadAsync())
   {
    histories.Add(MapToApprovalHistory(reader));
   }

   _logger.LogInformation("Retrieved {HistoryCount} approval records for user {UserId}", histories.Count, userId);
   return histories;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting approval history by user id: {UserId}", userId);
   throw;
  }
 }

 public async Task<ApprovalHistory?> GetByIdAsync(int id)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, InvoiceId, ApproverRole, ApproverUserId, Status, Comment, ApprovedAt
                FROM ApprovalHistory 
                WHERE Id = @id
            ";
   command.Parameters.AddWithValue("@id", id);

   using var reader = await command.ExecuteReaderAsync();
   if (await reader.ReadAsync())
   {
    return MapToApprovalHistory(reader);
   }
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting approval history by id: {Id}", id);
   throw;
  }

  return null;
 }

 private static ApprovalHistory MapToApprovalHistory(SqliteDataReader reader)
 {
  return new ApprovalHistory
  {
   Id = reader.GetInt32(0),
   InvoiceId = reader.GetInt32(1),
   ApproverRole = reader.GetString(2),
   ApproverUserId = reader.IsDBNull(3) ? null : reader.GetInt32(3),
   Status = reader.GetString(4),
   Comment = reader.IsDBNull(5) ? null : reader.GetString(5),
   ApprovedAt = DateTime.Parse(reader.GetString(6))
  };
 }
}
