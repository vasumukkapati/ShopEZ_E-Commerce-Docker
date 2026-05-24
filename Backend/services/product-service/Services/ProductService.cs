using ProductService.Models;
using ProductService.Repositories;

namespace ProductService.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;

    public ProductService(IProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<Product>> GetAll() => await _repo.GetAllAsync();

    public async Task<Product?> GetById(int id) => await _repo.GetByIdAsync(id);

    public async Task<Product> Add(Product product) => await _repo.AddAsync(product);

    public async Task<Product?> Update(int id, Product product) => await _repo.UpdateAsync(id, product);

    public async Task<bool> Delete(int id) => await _repo.DeleteAsync(id);

    public async Task<IEnumerable<Product>> Search(string query) => await _repo.SearchAsync(query);

    public async Task<IEnumerable<Product>> GetPaged(int page, int pageSize) => await _repo.GetPagedAsync(page, pageSize);

    public async Task<bool> DecrementStock(int id, int quantity) => await _repo.DecrementStockAsync(id, quantity);
    public async Task<bool> IncrementStock(int id, int quantity) => await _repo.IncrementStockAsync(id, quantity);
}
