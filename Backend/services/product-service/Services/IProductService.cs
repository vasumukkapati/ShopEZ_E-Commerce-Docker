using ProductService.Models;

namespace ProductService.Services;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAll();
    Task<Product?> GetById(int id);
    Task<Product> Add(Product product);
    Task<Product?> Update(int id, Product product);
    Task<bool> Delete(int id);
    Task<IEnumerable<Product>> Search(string query);
    Task<IEnumerable<Product>> GetPaged(int page, int pageSize);
    Task<bool> DecrementStock(int id, int quantity);
    Task<bool> IncrementStock(int id, int quantity);
}
