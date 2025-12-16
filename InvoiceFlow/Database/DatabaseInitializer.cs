using Microsoft.Data.Sqlite;

namespace InvoiceFlow.Database;

/// <summary>
/// Database initialization and seeding utility
/// Runs schema creation and seed data on application startup
/// </summary>
public static class DatabaseInitializer
{
 public static async Task InitializeDatabaseAsync(IConfiguration configuration, ILogger<Program> logger)
 {
  var connectionString = configuration.GetConnectionString("DefaultConnection")
      ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

  try
  {
   using var connection = new SqliteConnection(connectionString);
   await connection.OpenAsync();
   logger.LogInformation("Database connection successful");

   // Run schema creation
   await ExecuteSqlFileAsync(connection, "Database/schema.sql", logger);
   logger.LogInformation("Database schema created/verified");

   // Run seed data
   await ExecuteSqlFileAsync(connection, "Database/seed-data.sql", logger);
   logger.LogInformation("Database seeded with demo data");
  }
  catch (Exception ex)
  {
   logger.LogError(ex, "Error initializing database");
   throw;
  }
 }

 private static async Task ExecuteSqlFileAsync(SqliteConnection connection, string filePath, ILogger<Program> logger)
 {
  var fullPath = Path.Combine(AppContext.BaseDirectory, filePath);

  if (!File.Exists(fullPath))
  {
   logger.LogWarning("SQL file not found: {FilePath}", filePath);
   return;
  }

  try
  {
   var sql = await File.ReadAllTextAsync(fullPath);

   // Split by semicolon to handle multiple statements
   var statements = sql.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

   foreach (var statement in statements)
   {
    if (string.IsNullOrWhiteSpace(statement))
     continue;

    using var command = connection.CreateCommand();
    command.CommandText = statement.Trim();
    await command.ExecuteNonQueryAsync();
   }

   logger.LogInformation("Successfully executed SQL file: {FilePath}", filePath);
  }
  catch (Exception ex)
  {
   logger.LogError(ex, "Error executing SQL file: {FilePath}", filePath);
   throw;
  }
 }
}
