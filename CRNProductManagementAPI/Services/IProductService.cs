using CRNProductManagementAPI.DTOs;

namespace CRNProductManagementAPI.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetPagedAsync(int pageNumber, int pageSize);
    Task<ProductDto?> GetByIdAsync(int id);
    Task<ProductDto> CreateAsync(CreateProductDto dto);
    Task<ProductDto?> UpdateAsync(int id, UpdateProductDto dto);
    Task<bool> DeleteAsync(int id);
}