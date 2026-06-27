using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using ProductCatalogApi.Data;
using ProductCatalogApi.DTOs;
using ProductCatalogApi.Models;
using System.Text.Json;

namespace ProductCatalogApi.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly IDistributedCache _cache;

    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    private const string AllProductsCacheKey = "products:all";
    private static string ProductCacheKey(int id) => $"products:{id}";

    public ProductService(AppDbContext db, IDistributedCache cache)
    {
        _db = db;
        _cache = cache;
    }

    public async Task<IEnumerable<ProductResponse>> GetAllAsync()
    {
        // Try cache first
        var cached = await _cache.GetStringAsync(AllProductsCacheKey);
        if (cached is not null)
            return JsonSerializer.Deserialize<IEnumerable<ProductResponse>>(cached)!;

        var products = await _db.Products
            .OrderBy(p => p.Name)
            .Select(p => MapToResponse(p))
            .ToListAsync();

        await _cache.SetStringAsync(AllProductsCacheKey,
            JsonSerializer.Serialize(products),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = CacheDuration });

        return products;
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        var cacheKey = ProductCacheKey(id);

        var cached = await _cache.GetStringAsync(cacheKey);
        if (cached is not null)
            return JsonSerializer.Deserialize<ProductResponse>(cached);

        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;

        var response = MapToResponse(product);

        await _cache.SetStringAsync(cacheKey,
            JsonSerializer.Serialize(response),
            new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = CacheDuration });

        return response;
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        await InvalidateCacheAsync();

        return MapToResponse(product);
    }

    public async Task<ProductResponse?> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return null;

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;

        await _db.SaveChangesAsync();

        await InvalidateCacheAsync(id);

        return MapToResponse(product);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return false;

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        await InvalidateCacheAsync(id);

        return true;
    }

    private async Task InvalidateCacheAsync(int? id = null)
    {
        await _cache.RemoveAsync(AllProductsCacheKey);
        if (id.HasValue)
            await _cache.RemoveAsync(ProductCacheKey(id.Value));
    }

    private static ProductResponse MapToResponse(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Stock, p.CreatedAt);
}
