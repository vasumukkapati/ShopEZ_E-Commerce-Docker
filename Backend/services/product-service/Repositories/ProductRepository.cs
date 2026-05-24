using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using ProductService.Data;
using ProductService.Models;
using System.Data;

namespace ProductService.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;
    private readonly string _connectionString;

    public ProductRepository(ApplicationDbContext context, IConfiguration configuration)
    {
        _context = context;
        _connectionString = configuration.GetConnectionString("DefaultConnection") 
                           ?? throw new ArgumentNullException(nameof(configuration));
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    // READ OPERATIONS (Using Dapper for performance)
    public async Task<IEnumerable<Product>> GetAllAsync()
    {
        const string sql = "SELECT * FROM Products";
        using var connection = CreateConnection();
        return await connection.QueryAsync<Product>(sql);
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        const string sql = "SELECT * FROM Products WHERE Id = @Id";
        using var connection = CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
    }

    public async Task<IEnumerable<Product>> SearchAsync(string query)
    {
        const string sql = "SELECT * FROM Products WHERE Name LIKE @Query OR Description LIKE @Query";
        using var connection = CreateConnection();
        return await connection.QueryAsync<Product>(sql, new { Query = $"%{query}%" });
    }

    public async Task<IEnumerable<Product>> GetPagedAsync(int page, int pageSize)
    {
        const string sql = @"
            SELECT * FROM Products 
            ORDER BY Id 
            OFFSET @Offset ROWS 
            FETCH NEXT @PageSize ROWS ONLY";
        
        using var connection = CreateConnection();
        return await connection.QueryAsync<Product>(sql, new 
        { 
            Offset = (page - 1) * pageSize, 
            PageSize = pageSize 
        });
    }

    // WRITE OPERATIONS (Using EF Core for ease of use)
    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task<Product?> UpdateAsync(int id, Product product)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing == null) return null;

        existing.Name = product.Name;
        existing.Price = product.Price;
        existing.Description = product.Description;
        existing.ImageUrl = product.ImageUrl;
        existing.Category = product.Category;
        existing.FreeDelivery = product.FreeDelivery;
        existing.Warranty = product.Warranty;
        existing.Rating = product.Rating;
        existing.Quality = product.Quality;
        existing.ReturnAvailable = product.ReturnAvailable;
        existing.IsLatest = product.IsLatest;
        existing.IsFastDeal = product.IsFastDeal;
        existing.Discount = product.Discount;
        existing.Stock = product.Stock;

        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _context.Products.FindAsync(id);
        if (existing == null) return false;

        _context.Products.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DecrementStockAsync(int id, int quantity)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null || product.Stock < quantity) return false;

        product.Stock -= quantity;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IncrementStockAsync(int id, int quantity)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null) return false;

        product.Stock += quantity;
        await _context.SaveChangesAsync();
        return true;
    }
}
