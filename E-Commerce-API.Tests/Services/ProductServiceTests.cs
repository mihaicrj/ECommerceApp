using E_Commerce_API.Data.Repositories;
using E_Commerce_API.Models.Domain;
using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Moq;
using Xunit;

namespace E_Commerce_API.Tests.Services;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _repoMock = new();
    private ProductService CreateSut() => new(_repoMock.Object);


    [Fact]
    public async Task GetAllProducts_EmptyRepository_ReturnsEmptyCollection()
    {
        _repoMock.Setup(r => r.GetAllProductsAsync()).ReturnsAsync([]);

        var result = await CreateSut().GetAllProductsAsync();

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllProducts_ReturnsAllProductsMappedToDto()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Widget", Description = "A widget", Price = 9.99m, ImgUrl = "img1.jpg" },
            new() { Id = 2, Name = "Gadget", Description = "A gadget", Price = 19.99m }
        };
        _repoMock.Setup(r => r.GetAllProductsAsync()).ReturnsAsync(products);

        var result = (await CreateSut().GetAllProductsAsync()).ToList();

        Assert.Equal(2, result.Count);
        Assert.Equal(products[0].Id, result[0].Id);
        Assert.Equal(products[0].Name, result[0].Name);
        Assert.Equal(products[0].Price, result[0].Price);
        Assert.Equal("img1.jpg", result[0].ImgUrl);
        Assert.Equal(products[1].Id, result[1].Id);
        Assert.Null(result[1].ImgUrl);
    }

    [Fact]
    public async Task GetAllProducts_MapsDescriptionCorrectly()
    {
        var product = new Product { Id = 1, Name = "X", Description = "desc", Price = 1m };
        _repoMock.Setup(r => r.GetAllProductsAsync()).ReturnsAsync([product]);

        var result = (await CreateSut().GetAllProductsAsync()).Single();

        Assert.Equal("desc", result.Description);
    }

    [Fact]
    public async Task GetProductById_ProductNotFound_ReturnsNull()
    {
        _repoMock.Setup(r => r.GetProductByIdAsync(99)).ReturnsAsync((Product?)null);

        var result = await CreateSut().GetProductByIdAsync(99);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetProductById_ProductExists_ReturnsMappedDto()
    {
        var product = new Product { Id = 5, Name = "Thing", Description = "A thing", Price = 4.50m, ImgUrl = "t.png" };
        _repoMock.Setup(r => r.GetProductByIdAsync(5)).ReturnsAsync(product);

        var result = await CreateSut().GetProductByIdAsync(5);

        Assert.NotNull(result);
        Assert.Equal(product.Id, result.Id);
        Assert.Equal(product.Name, result.Name);
        Assert.Equal(product.Description, result.Description);
        Assert.Equal(product.Price, result.Price);
        Assert.Equal(product.ImgUrl, result.ImgUrl);
    }

    [Fact]
    public async Task GetProductById_CallsRepositoryWithCorrectId()
    {
        _repoMock.Setup(r => r.GetProductByIdAsync(It.IsAny<int>())).ReturnsAsync((Product?)null);

        await CreateSut().GetProductByIdAsync(42);

        _repoMock.Verify(r => r.GetProductByIdAsync(42), Times.Once);
    }
}
