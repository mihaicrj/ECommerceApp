using E_Commerce_API.Controllers;
using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace E_Commerce_API.Tests.Controllers;

public class ProductsControllerTests
{
    private readonly Mock<IProductService> _productServiceMock = new();
    private ProductsController CreateSut() => new(_productServiceMock.Object);


    [Fact]
    public async Task GetAllProducts_ReturnsOkWithProducts()
    {
        var products = new List<ProductDto>
        {
            new() { Id = 1, Name = "Widget", Description = "d", Price = 9.99m },
            new() { Id = 2, Name = "Gadget", Description = "d", Price = 4.99m }
        };
        _productServiceMock.Setup(s => s.GetAllProductsAsync()).ReturnsAsync(products);

        var result = await CreateSut().GetAllProducts();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(products, ok.Value);
    }

    [Fact]
    public async Task GetAllProducts_EmptyList_ReturnsOkWithEmptyCollection()
    {
        _productServiceMock.Setup(s => s.GetAllProductsAsync()).ReturnsAsync([]);

        var result = await CreateSut().GetAllProducts();

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Empty((IEnumerable<ProductDto>)ok.Value!);
    }


    [Fact]
    public async Task GetProductById_ProductExists_ReturnsOkWithDto()
    {
        var product = new ProductDto { Id = 5, Name = "Thing", Description = "t", Price = 1.00m };
        _productServiceMock.Setup(s => s.GetProductByIdAsync(5)).ReturnsAsync(product);

        var result = await CreateSut().GetProductById(5);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Equal(product, ok.Value);
    }

    [Fact]
    public async Task GetProductById_ProductNotFound_ReturnsNotFound()
    {
        _productServiceMock.Setup(s => s.GetProductByIdAsync(99)).ReturnsAsync((ProductDto?)null);

        var result = await CreateSut().GetProductById(99);

        Assert.IsType<NotFoundResult>(result);
    }
}
