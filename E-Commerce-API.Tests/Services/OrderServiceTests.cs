using System.Security.Claims;
using E_Commerce_API.Data.Repositories;
using E_Commerce_API.Models.Domain;
using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace E_Commerce_API.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<IOrderItemRepository> _orderItemRepoMock = new();
    private readonly Mock<IProductRepository> _productRepoMock = new();
    private readonly Mock<IHttpContextAccessor> _httpContextMock = new();

    private OrderService CreateSut() => new(
        _orderRepoMock.Object,
        _orderItemRepoMock.Object,
        _productRepoMock.Object,
        _httpContextMock.Object);

    private void SetupAuthenticatedUser(int userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "test");
        var principal = new ClaimsPrincipal(identity);

        var httpContext = new DefaultHttpContext { User = principal };
        _httpContextMock.Setup(h => h.HttpContext).Returns(httpContext);
    }

    // ── CreateOrderAsync ─────────────────────────────────────────────────────

    [Fact]
    public async Task CreateOrder_UnauthenticatedUser_ThrowsException()
    {
        // HttpContext has no NameIdentifier claim → Value is null → throws
        var httpContext = new DefaultHttpContext { User = new ClaimsPrincipal() };
        _httpContextMock.Setup(h => h.HttpContext).Returns(httpContext);

        var request = new OrderRequest
        {
            Address = "123 Test St",
            OrderItems = [new OrderItemDto { ProductId = 1, Quantity = 1 }]
        };

        var products = new List<Product> { new() { Id = 1, Name = "P1", Description = "d", Price = 10m } };
        _productRepoMock.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>())).ReturnsAsync(products);

        await Assert.ThrowsAsync<Exception>(() => CreateSut().CreateOrderAsync(request));
    }

    [Fact]
    public async Task CreateOrder_ValidRequest_CalculatesTotalAndCreatesOrder()
    {
        SetupAuthenticatedUser(userId: 7);

        var products = new List<Product>
        {
            new() { Id = 1, Name = "Widget", Description = "d", Price = 5.00m },
            new() { Id = 2, Name = "Gadget", Description = "d", Price = 3.50m }
        };
        _productRepoMock.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>())).ReturnsAsync(products);

        Order? capturedOrder = null;
        _orderRepoMock
            .Setup(r => r.CreateOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(o => capturedOrder = o)
            .ReturnsAsync(42);

        _orderItemRepoMock.Setup(r => r.CreateOrderItemsAsync(It.IsAny<IEnumerable<OrderItem>>())).ReturnsAsync(true);

        var request = new OrderRequest
        {
            Address = "42 Commerce Rd",
            OrderItems =
            [
                new OrderItemDto { ProductId = 1, Quantity = 2 },  // 5.00 × 2 = 10.00
                new OrderItemDto { ProductId = 2, Quantity = 1 }   // 3.50 × 1 =  3.50
            ]
        };

        var result = await CreateSut().CreateOrderAsync(request);

        Assert.True(result);
        Assert.NotNull(capturedOrder);
        Assert.Equal(13.50m, capturedOrder!.TotalPrice);
        Assert.Equal(7, capturedOrder.UserId);
        Assert.Equal("42 Commerce Rd", capturedOrder.Address);
    }

    [Fact]
    public async Task CreateOrder_ValidRequest_PersistsCorrectOrderItems()
    {
        SetupAuthenticatedUser(userId: 3);

        var products = new List<Product>
        {
            new() { Id = 10, Name = "A", Description = "d", Price = 2.00m }
        };
        _productRepoMock.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>())).ReturnsAsync(products);
        _orderRepoMock.Setup(r => r.CreateOrderAsync(It.IsAny<Order>())).ReturnsAsync(99);

        IEnumerable<OrderItem>? capturedItems = null;
        _orderItemRepoMock
            .Setup(r => r.CreateOrderItemsAsync(It.IsAny<IEnumerable<OrderItem>>()))
            .Callback<IEnumerable<OrderItem>>(items => capturedItems = items)
            .ReturnsAsync(true);

        var request = new OrderRequest
        {
            Address = "1 Test Ave",
            OrderItems = [new OrderItemDto { ProductId = 10, Quantity = 3 }]
        };

        await CreateSut().CreateOrderAsync(request);

        Assert.NotNull(capturedItems);
        var item = Assert.Single(capturedItems!);
        Assert.Equal(10, item.ProductId);
        Assert.Equal(3, item.Quantity);
        Assert.Equal(2.00m, item.PriceAtOrder);
        Assert.Equal(99, item.OrderId);
    }

    [Fact]
    public async Task CreateOrder_WhenItemRepoReturnsFalse_ReturnsFalse()
    {
        SetupAuthenticatedUser(userId: 1);

        _productRepoMock.Setup(r => r.GetProductsByIdsAsync(It.IsAny<IEnumerable<int>>()))
            .ReturnsAsync([new Product { Id = 1, Name = "P", Description = "d", Price = 1m }]);
        _orderRepoMock.Setup(r => r.CreateOrderAsync(It.IsAny<Order>())).ReturnsAsync(1);
        _orderItemRepoMock.Setup(r => r.CreateOrderItemsAsync(It.IsAny<IEnumerable<OrderItem>>())).ReturnsAsync(false);

        var request = new OrderRequest
        {
            Address = "X",
            OrderItems = [new OrderItemDto { ProductId = 1, Quantity = 1 }]
        };

        var result = await CreateSut().CreateOrderAsync(request);

        Assert.False(result);
    }
}
