using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Moq;
using ProductCatalogApi.Data;
using ProductCatalogApi.DTOs;
using ProductCatalogApi.Models;
using ProductCatalogApi.Services;

namespace ProductCatalogApi.Tests;

public class ProductServiceTests : IDisposable
{
    private readonly AppDbContext _db;
    private readonly Mock<IDistributedCache> _cacheMock;
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) // fresh DB per test
            .Options;

        _db = new AppDbContext(options);
        _cacheMock = new Mock<IDistributedCache>();

        // Cache returns null by default → forces DB hit
        _cacheMock
            .Setup(c => c.GetAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((byte[]?)null);

        _sut = new ProductService(_db, _cacheMock.Object);
    }

    // ── GetAll ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetAllAsync_ReturnsAllProducts()
    {
        // Arrange
        _db.Products.AddRange(
            new Product { Name = "Laptop", Price = 3999m, Stock = 5 },
            new Product { Name = "Mouse", Price = 149m, Stock = 20 }
        );
        await _db.SaveChangesAsync();

        // Act
        var result = await _sut.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmpty_WhenNoProducts()
    {
        var result = await _sut.GetAllAsync();
        result.Should().BeEmpty();
    }

    // ── GetById ─────────────────────────────────────────────────────────────

    [Fact]
    public async Task GetByIdAsync_ReturnsProduct_WhenExists()
    {
        // Arrange
        var product = new Product { Name = "Keyboard", Price = 299m, Stock = 10 };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        // Act
        var result = await _sut.GetByIdAsync(product.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("Keyboard");
        result.Price.Should().Be(299m);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _sut.GetByIdAsync(999);
        result.Should().BeNull();
    }

    // ── Create ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task CreateAsync_SavesProductAndReturnsResponse()
    {
        // Arrange
        var request = new CreateProductRequest("Monitor", "4K display", 1599.99m, 8);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().BeGreaterThan(0);
        result.Name.Should().Be("Monitor");
        result.Price.Should().Be(1599.99m);

        _db.Products.Should().HaveCount(1);
    }

    [Fact]
    public async Task CreateAsync_InvalidatesCacheAfterCreation()
    {
        var request = new CreateProductRequest("Headphones", null, 499m, 15);

        await _sut.CreateAsync(request);

        _cacheMock.Verify(c => c.RemoveAsync("ProductCatalog:products:all", It.IsAny<CancellationToken>()), Times.Once);
    }

    // ── Update ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task UpdateAsync_UpdatesProduct_WhenExists()
    {
        // Arrange
        var product = new Product { Name = "Old Name", Price = 100m, Stock = 5 };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        var request = new UpdateProductRequest("New Name", "Updated desc", 200m, 10);

        // Act
        var result = await _sut.UpdateAsync(product.Id, request);

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("New Name");
        result.Price.Should().Be(200m);
        result.Stock.Should().Be(10);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsNull_WhenProductNotFound()
    {
        var request = new UpdateProductRequest("Name", null, 100m, 1);
        var result = await _sut.UpdateAsync(999, request);
        result.Should().BeNull();
    }

    // ── Delete ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_AndRemovesProduct()
    {
        // Arrange
        var product = new Product { Name = "To Delete", Price = 50m, Stock = 1 };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        // Act
        var result = await _sut.DeleteAsync(product.Id);

        // Assert
        result.Should().BeTrue();
        _db.Products.Should().BeEmpty();
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenProductNotFound()
    {
        var result = await _sut.DeleteAsync(999);
        result.Should().BeFalse();
    }

    public void Dispose() => _db.Dispose();
}
