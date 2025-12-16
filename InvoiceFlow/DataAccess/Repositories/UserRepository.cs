using InvoiceFlow.DataAccess.Interfaces;
using InvoiceFlow.Models.Entities;
using Microsoft.Data.Sqlite;

namespace InvoiceFlow.DataAccess.Repositories;

/// <summary>
/// User Repository implementation using direct SQL queries (no ORM)
/// Demonstrates parameterized queries to prevent SQL injection
/// </summary>
public class UserRepository : IUserRepository
{
 private readonly string _connectionString;
 private readonly ILogger<UserRepository> _logger;

 public UserRepository(IConfiguration configuration, ILogger<UserRepository> logger)
 {
  _connectionString = configuration.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
  _logger = logger;
 }

 public async Task<User?> GetByEmailAsync(string email)
 {
  try
  {
   _logger.LogDebug("🔎 SEARCHING USER BY EMAIL: {Email}", email);

   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, Email, PasswordHash, FirstName, LastName, Role, CreatedAt, IsActive
                FROM Users 
                WHERE LOWER(Email) = LOWER(@email) AND IsActive = 1
            ";
   command.Parameters.AddWithValue("@email", email);

   _logger.LogDebug("📋 SQL QUERY: {Query}", command.CommandText);

   using var reader = await command.ExecuteReaderAsync();
   if (await reader.ReadAsync())
   {
    var user = MapToUser(reader);
    _logger.LogInformation("✓ USER FOUND - ID: {UserId}, Email: {Email}, Role: {Role}", user.Id, user.Email, user.Role);
    return user;
   }

   _logger.LogWarning("❌ USER NOT FOUND - Email: {Email}", email);
   return null;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "❌ ERROR GETTING USER - Email: {Email}, Exception: {Message}", email, ex.Message);
   throw;
  }
 }

 public async Task<User?> GetByIdAsync(int id)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, Email, PasswordHash, FirstName, LastName, Role, CreatedAt, IsActive
                FROM Users 
                WHERE Id = @id AND IsActive = 1
            ";
   command.Parameters.AddWithValue("@id", id);

   using var reader = await command.ExecuteReaderAsync();
   if (await reader.ReadAsync())
   {
    return MapToUser(reader);
   }
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting user by id: {Id}", id);
   throw;
  }

  return null;
 }

 public async Task<User> CreateAsync(User user)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                INSERT INTO Users (Email, PasswordHash, FirstName, LastName, Role, CreatedAt, IsActive)
                VALUES (@email, @passwordHash, @firstName, @lastName, @role, @createdAt, 1)
            ";
   command.Parameters.AddWithValue("@email", user.Email);
   command.Parameters.AddWithValue("@passwordHash", user.PasswordHash);
   command.Parameters.AddWithValue("@firstName", user.FirstName ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@lastName", user.LastName ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@role", user.Role);
   command.Parameters.AddWithValue("@createdAt", user.CreatedAt);

   await command.ExecuteNonQueryAsync();

   // Get the inserted ID
   var idCommand = connection.CreateCommand();
   idCommand.CommandText = "SELECT last_insert_rowid()";
   var result = await idCommand.ExecuteScalarAsync();
   if (result != null)
   {
    user.Id = (int)(long)result;
   }

   _logger.LogInformation("User created with ID: {UserId}, Email: {Email}", user.Id, user.Email);
   return user;
  }
  catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // UNIQUE constraint
  {
   _logger.LogWarning("Email already exists: {Email}", user.Email);
   throw new InvalidOperationException("Email already in use.", ex);
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error creating user: {Email}", user.Email);
   throw;
  }
 }

 public async Task<User> UpdateAsync(User user)
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                UPDATE Users 
                SET FirstName = @firstName, LastName = @lastName, Role = @role
                WHERE Id = @id
            ";
   command.Parameters.AddWithValue("@firstName", user.FirstName ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@lastName", user.LastName ?? (object)DBNull.Value);
   command.Parameters.AddWithValue("@role", user.Role);
   command.Parameters.AddWithValue("@id", user.Id);

   await command.ExecuteNonQueryAsync();
   _logger.LogInformation("User updated with ID: {UserId}", user.Id);
   return user;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error updating user: {UserId}", user.Id);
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
   command.CommandText = "UPDATE Users SET IsActive = 0 WHERE Id = @id";
   command.Parameters.AddWithValue("@id", id);

   await command.ExecuteNonQueryAsync();
   _logger.LogInformation("User soft-deleted with ID: {UserId}", id);
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error deleting user: {UserId}", id);
   throw;
  }
 }

 public async Task<List<User>> GetAllAsync()
 {
  try
  {
   using var connection = new SqliteConnection(_connectionString);
   await connection.OpenAsync();

   var command = connection.CreateCommand();
   command.CommandText = @"
                SELECT Id, Email, PasswordHash, FirstName, LastName, Role, CreatedAt, IsActive
                FROM Users 
                WHERE IsActive = 1
                ORDER BY CreatedAt DESC
            ";

   using var reader = await command.ExecuteReaderAsync();
   var users = new List<User>();
   while (await reader.ReadAsync())
   {
    users.Add(MapToUser(reader));
   }

   _logger.LogInformation("Retrieved {UserCount} users", users.Count);
   return users;
  }
  catch (Exception ex)
  {
   _logger.LogError(ex, "Error getting all users");
   throw;
  }
 }

 private static User MapToUser(SqliteDataReader reader)
 {
  return new User
  {
   Id = reader.GetInt32(0),
   Email = reader.GetString(1),
   PasswordHash = reader.GetString(2),
   FirstName = reader.IsDBNull(3) ? null : reader.GetString(3),
   LastName = reader.IsDBNull(4) ? null : reader.GetString(4),
   Role = reader.GetString(5),
   CreatedAt = DateTime.Parse(reader.GetString(6)),
   IsActive = reader.GetInt32(7) == 1
  };
 }
}
