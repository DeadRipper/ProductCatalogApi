using System.ComponentModel.DataAnnotations;

namespace ProductCatalogApi.DTOs;

public record ProductResponse(int Id, string Name, string? Description, decimal Price, int Stock, DateTime CreatedAt);

public record CreateProductRequest(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(0.01, double.MaxValue)] decimal Price,
    [Range(0, int.MaxValue)] int Stock
);

public record UpdateProductRequest(
    [Required, MaxLength(200)] string Name,
    [MaxLength(1000)] string? Description,
    [Range(0.01, double.MaxValue)] decimal Price,
    [Range(0, int.MaxValue)] int Stock
);
