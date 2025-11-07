using Dapper;
using DemoAPI.Infrastructure;
using Microsoft.Data.SqlClient;

namespace DemoAPI.Features.Products;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateProductRequest request);
    Task<bool> UpdateAsync(int id, UpdateProductRequest request);
    Task<bool> DeleteAsync(int id);
}

public class ProductRepository(ProductContext productContext) : IProductRepository
{

    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        const string sql = @"
            SELECT Id, Name, Description, Price, CreatedAt 
            FROM Products 
            ORDER BY CreatedAt DESC";
        
        await using var connection = productContext.CreateConnection();
        return await connection.QueryAsync<Product>(sql);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = @"
            SELECT Id, Name, Description, Price, CreatedAt 
            FROM Products 
            WHERE Id = @Id";

        await using var connection = productContext.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<int> CreateAsync(CreateProductRequest request)
    {
        const string sql = @"
            INSERT INTO Products (Name, Description, Price, CreatedAt)
            OUTPUT INSERTED.Id
            VALUES (@Name, @Description, @Price, @CreatedAt)";
        await using var connection = productContext.CreateConnection();

        return await connection.QuerySingleAsync<int>(sql, new
        {
            request.Name,
            request.Description,
            request.Price,
            CreatedAt = DateTime.UtcNow
        });
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductRequest request)
    {
        const string sql = @"
            UPDATE Products 
            SET Name = @Name, Description = @Description, Price = @Price
            WHERE Id = @Id";

        await using var connection = productContext.CreateConnection();

        var rowsAffected = await connection.ExecuteAsync(sql, new
        {
            Id = id,
            request.Name,
            request.Description,
            request.Price
        });
        
        return rowsAffected > 0;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        const string sql = "DELETE FROM Products WHERE Id = @Id";

        await using var connection = productContext.CreateConnection();
        var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });
        return rowsAffected > 0;
    }
}