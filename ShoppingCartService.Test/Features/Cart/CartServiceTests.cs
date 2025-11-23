using FluentAssertions;
using Moq;
using ShoppingCartService.Features.Cart.Models;
using ShoppingCartService.Features.Cart.Services;
using ShoppingCartService.Infrastructure.Database.Models;
using ShoppingCartService.Infrastructure.Database.Repositories;

namespace ShoppingCartService.Test.Features.Cart;

[TestFixture]
public class CartServiceTests
{
    private Mock<ICartRepository> _repositoryMock = null!;
    private CartService _sut = null!;

    [SetUp]
    public void Setup()
    {
        _repositoryMock = new Mock<ICartRepository>();
        _sut = new CartService(_repositoryMock.Object);
    }

    [Test]
    public async Task GetCartByIdAsync_WhenCartExists_ReturnsCartResponse()
    {
        // Arrange
        var cartId = 1;
        var cart = new Infrastructure.Database.Models.Cart
        {
            Id = cartId,
            Items =
            [
                new() { Id = 1, ProductId = 100, ProductName = "Product 1", Quantity = 2, Price = 10.50m, CartId = cartId },
                new() { Id = 2, ProductId = 200, ProductName = "Product 2", Quantity = 1, Price = 25.00m, CartId = cartId }
            ]
        };

        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync(cart);

        // Act
        var result = await _sut.GetCartByIdAsync(cartId);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(cartId);
        result.Items.Should().HaveCount(2);
        result.Items[0].ProductName.Should().Be("Product 1");
        result.Items[0].Quantity.Should().Be(2);
        result.Items[1].ProductName.Should().Be("Product 2");
    }

    [Test]
    public async Task GetCartByIdAsync_WhenCartDoesNotExist_ReturnsNull()
    {
        // Arrange
        var cartId = 999;
        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync((Infrastructure.Database.Models.Cart?)null);

        // Act
        var result = await _sut.GetCartByIdAsync(cartId);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task CreateCartAsync_ReturnsNewCartWithEmptyItems()
    {
        // Arrange
        var newCart = new Infrastructure.Database.Models.Cart
        {
            Id = 42,
            Items = []
        };

        _repositoryMock.Setup(r => r.CreateCartAsync()).ReturnsAsync(newCart);

        // Act
        var result = await _sut.CreateCartAsync();

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(42);
        result.Items.Should().BeEmpty();
        _repositoryMock.Verify(r => r.CreateCartAsync(), Times.Once);
    }

    [Test]
    public async Task AddItemToCartAsync_WhenCartDoesNotExist_ReturnsFalse()
    {
        // Arrange
        var cartId = 999;
        var request = new AddCartItemRequest
        {
            ProductId = 100,
            ProductName = "Test Product",
            Quantity = 1,
            Price = 10.00m
        };

        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync((Infrastructure.Database.Models.Cart?)null);

        // Act
        var result = await _sut.AddItemToCartAsync(cartId, request);

        // Assert
        result.Should().BeFalse();
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Test]
    public async Task AddItemToCartAsync_WhenProductDoesNotExistInCart_AddsNewItem()
    {
        // Arrange
        var cartId = 1;
        var cart = new Infrastructure.Database.Models.Cart
        {
            Id = cartId,
            Items = []
        };

        var request = new AddCartItemRequest
        {
            ProductId = 100,
            ProductName = "New Product",
            Quantity = 3,
            Price = 15.99m
        };

        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync(cart);

        // Act
        var result = await _sut.AddItemToCartAsync(cartId, request);

        // Assert
        result.Should().BeTrue();
        cart.Items.Should().HaveCount(1);
        cart.Items[0].ProductId.Should().Be(100);
        cart.Items[0].ProductName.Should().Be("New Product");
        cart.Items[0].Quantity.Should().Be(3);
        cart.Items[0].Price.Should().Be(15.99m);
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task AddItemToCartAsync_WhenProductExistsInCart_IncreasesQuantity()
    {
        // Arrange
        var cartId = 1;
        var existingItem = new CartItem
        {
            Id = 1,
            ProductId = 100,
            ProductName = "Existing Product",   
            Quantity = 2,
            Price = 10.00m,
            CartId = cartId
        };

        var cart = new Infrastructure.Database.Models.Cart
        {   
            Id = cartId,
            Items = [existingItem]
        };

        var request = new AddCartItemRequest
        {
            ProductId = 100,
            ProductName = "Existing Product",
            Quantity = 3,
            Price = 10.00m
        };

        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync(cart);

        // Act
        var result = await _sut.AddItemToCartAsync(cartId, request);

        // Assert
        result.Should().BeTrue();
        cart.Items.Should().HaveCount(1);
        cart.Items[0].Quantity.Should().Be(5); // 2 + 3
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Test]
    public async Task GetCartSummaryAsync_WhenCartDoesNotExist_ReturnsNull()
    {
        // Arrange
        var cartId = 999;
        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync((Infrastructure.Database.Models.Cart?)null);

        // Act
        var result = await _sut.GetCartSummaryAsync(cartId);

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task GetCartSummaryAsync_WhenCartExists_ReturnsCorrectSummary()
    {
        // Arrange
        var cartId = 1;
        var cart = new Infrastructure.Database.Models.Cart
        {
            Id = cartId,
            Items = new List<CartItem>
            {
                new() { Id = 1, ProductId = 100, ProductName = "Product 1", Quantity = 2, Price = 10.00m, CartId = cartId },
                new() { Id = 2, ProductId = 200, ProductName = "Product 2", Quantity = 3, Price = 15.00m, CartId = cartId },
                new() { Id = 3, ProductId = 300, ProductName = "Product 3", Quantity = 1, Price = 50.00m, CartId = cartId }
            }
        };

        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync(cart);

        // Act
        var result = await _sut.GetCartSummaryAsync(cartId);

        // Assert
        result.Should().NotBeNull();
        result!.TotalItems.Should().Be(6); // 2 + 3 + 1
        result.TotalPrice.Should().Be(115.00m); // (2*10) + (3*15) + (1*50)
    }

    [Test]
    public async Task GetCartSummaryAsync_WhenCartIsEmpty_ReturnsZeroSummary()
    {
        // Arrange
        var cartId = 1;
        var cart = new Infrastructure.Database.Models.Cart
        {
            Id = cartId,
            Items = new List<CartItem>()
        };

        _repositoryMock.Setup(r => r.GetCartByIdAsync(cartId)).ReturnsAsync(cart);

        // Act
        var result = await _sut.GetCartSummaryAsync(cartId);

        // Assert
        result.Should().NotBeNull();
        result!.TotalItems.Should().Be(0);
        result.TotalPrice.Should().Be(0.00m);
    }
}
