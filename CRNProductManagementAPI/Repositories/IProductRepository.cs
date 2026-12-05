using CRNProductManagementAPI.Models;

namespace CRNProductManagementAPI.Repositories;

public interface IProductRepository
{
    Task<(List<Product> Items, int TotalCount)> GetPagedAsync(int pageNumber, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
}
