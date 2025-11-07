using Microsoft.Data.SqlClient;
using Dapper;

namespace DemoAPI.Infrastructure;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(string connectionString)
    {
        // Retry logic for database connection
        var maxRetries = 3;
        var delay = TimeSpan.FromSeconds(5);
        
        for (int i = 0; i < maxRetries; i++)
        {
            try
            {
                // First, create the database if it doesn't exist
                await CreateDatabaseAsync(connectionString);
                
                // Then create the tables
                await CreateTablesAsync(connectionString);
                
                return; // Success, exit retry loop
            }
            catch (Exception ex) when (i < maxRetries - 1)
            {
                Console.WriteLine($"Database initialization attempt {i + 1} failed: {ex.Message}");
                Console.WriteLine($"Retrying in {delay.TotalSeconds} seconds...");
                await Task.Delay(delay);
            }
        }
    }

    private static async Task CreateDatabaseAsync(string connectionString)
    {
        var builder = new SqlConnectionStringBuilder(connectionString);
        var databaseName = builder.InitialCatalog;
        
        // Connect to master database to create the target database
        builder.InitialCatalog = "master";
        var masterConnectionString = builder.ConnectionString;

        using var connection = new SqlConnection(masterConnectionString);
        await connection.OpenAsync();

        var checkDbSql = "SELECT COUNT(*) FROM sys.databases WHERE name = @DatabaseName";
        var dbExists = await connection.QuerySingleAsync<int>(checkDbSql, new { DatabaseName = databaseName });

        if (dbExists == 0)
        {
            var createDbSql = $"CREATE DATABASE [{databaseName}]";
            await connection.ExecuteAsync(createDbSql);
        }
    }

    private static async Task CreateTablesAsync(string connectionString)
    {
        using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        const string createProductsTableSql = @"
            IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Products' AND xtype='U')
            BEGIN
                CREATE TABLE Products (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(255) NOT NULL,
                    Description NVARCHAR(1000),
                    Price DECIMAL(18,2) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                )
            END";

        await connection.ExecuteAsync(createProductsTableSql);
    }
}