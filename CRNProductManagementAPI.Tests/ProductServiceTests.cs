using CRNProductManagementAPI.DTOs;
using CRNProductManagementAPI.Models;
using CRNProductManagementAPI.Repositories;
using CRNProductManagementAPI.Services;
using Moq;
using Xunit;

namespace CRNProductManagementAPI.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(_repoMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct_WhenExists()
    {
        _repoMock.Setup(r => r.GetByIdAsync(1))
                 .ReturnsAsync(new Product { Id = 1, ProductName = "Laptop", CreatedBy = "Khushi" });

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Laptop", result!.ProductName);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var result = await _service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_SetsCreatedOn_AndReturnsDto()
    {
        _repoMock.Setup(r => r.AddAsync(It.IsAny<Product>()))
                 .ReturnsAsync((Product p) => { p.Id = 1; return p; });

        var result = await _service.CreateAsync(new CreateProductDto { ProductName = "Mouse", CreatedBy = "Khushi" });

        Assert.Equal(1, result.Id);
        Assert.Equal("Mouse", result.ProductName);
        Assert.True(result.CreatedOn > DateTime.UtcNow.AddMinutes(-1));
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenProductMissing()
    {
        _repoMock.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((Product?)null);

        var result = await _service.UpdateAsync(5, new UpdateProductDto { ProductName = "X", ModifiedBy = "K" });

        Assert.Null(result);
    }

    [Fact]
    public async Task UpdateAsync_SetsModifiedFields_WhenExists()
    {
        var product = new Product { Id = 1, ProductName = "Old", CreatedBy = "Khushi" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var result = await _service.UpdateAsync(1, new UpdateProductDto { ProductName = "New", ModifiedBy = "Khushi" });

        Assert.Equal("New", result!.ProductName);
        Assert.NotNull(result.ModifiedOn);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_AndCallsRepository_WhenExists()
    {
        var product = new Product { Id = 1, ProductName = "Laptop", CreatedBy = "Khushi" };
        _repoMock.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);

        var result = await _service.DeleteAsync(1);

        Assert.True(result);
        _repoMock.Verify(r => r.DeleteAsync(product), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Product?)null);

        var result = await _service.DeleteAsync(999);

        Assert.False(result);
    }
}