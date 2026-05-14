using E_Commerce_API.Controllers;
using E_Commerce_API.Models.DTOs;
using E_Commerce_API.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace E_Commerce_API.Tests.Controllers;

public class OrderControllerTests
{
    private readonly Mock<IOrderService> _orderServiceMock = new();
    private OrderController CreateSut() => new(_orderServiceMock.Object);

    private static OrderRequest ValidRequest() => new()
    {
        Address = "1 Test Street",
        OrderItems = [new OrderItemDto { ProductId = 1, Quantity = 2 }]
    };



    [Fact]
    public async Task CreateOrder_ServiceReturnsTrue_ReturnsOkWithMessage()
    {
        _orderServiceMock.Setup(s => s.CreateOrderAsync(It.IsAny<OrderRequest>())).ReturnsAsync(true);

        var result = await CreateSut().CreateOrder(ValidRequest());

        Assert.IsType<OkObjectResult>(result);
    }

    [Fact]
    public async Task CreateOrder_ServiceReturnsFalse_ReturnsBadRequest()
    {
        _orderServiceMock.Setup(s => s.CreateOrderAsync(It.IsAny<OrderRequest>())).ReturnsAsync(false);

        var result = await CreateSut().CreateOrder(ValidRequest());

        Assert.IsType<BadRequestObjectResult>(result);
    }

    [Fact]
    public async Task CreateOrder_ServiceReturnsTrue_ResponseContainsSuccessMessage()
    {
        _orderServiceMock.Setup(s => s.CreateOrderAsync(It.IsAny<OrderRequest>())).ReturnsAsync(true);

        var result = (OkObjectResult)(await CreateSut().CreateOrder(ValidRequest()));

        var json = System.Text.Json.JsonSerializer.Serialize(result.Value);
        Assert.Contains("message", json);
    }

    [Fact]
    public async Task CreateOrder_ForwardsRequestToService()
    {
        _orderServiceMock.Setup(s => s.CreateOrderAsync(It.IsAny<OrderRequest>())).ReturnsAsync(true);
        var request = ValidRequest();

        await CreateSut().CreateOrder(request);

        _orderServiceMock.Verify(s => s.CreateOrderAsync(request), Times.Once);
    }
}
