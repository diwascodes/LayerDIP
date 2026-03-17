using LayeredDIP.Business.DTOs;
using LayeredDIP.Business.Interfaces;
using LayeredDIP.Domain.Entities;
using LayeredDIP.Domain.Exceptions;

namespace LayeredDIP.Business.Services;

// ╔══════════════════════════════════════════════════════════╗
// ║  WHAT IS SAME AS CLASSIC LAYERED ARCHITECTURE           ║
// ║  — All CRUD in one class (no Use Cases)                 ║
// ║  — Business rules in the service, not the entity        ║
// ║  — Product entity has public setters (not enforced)     ║
// ║                                                          ║
// ║  WHAT IS DIFFERENT FROM CLASSIC LAYERED                 ║
// ║  — IProductRepository imported from Business.Interfaces ║
// ║  — NOT from DataAccess — so no DB coupling here         ║
// ║  — This class compiles with zero DataAccess dependency  ║
// ╚══════════════════════════════════════════════════════════╝
public class ProductService
{
    private readonly IProductRepository _repository;

    // IProductRepository comes from Business.Interfaces — NOT from DataAccess
    // This is Dependency Injection + Dependency Inversion in action
    public ProductService(IProductRepository repository)
        => _repository = repository;

    public async Task<IEnumerable<ProductDto>> GetAllAsync()
    {
        var products = await _repository.GetAllAsync();
        return products.Select(MapToDto);
    }

    public async Task<IEnumerable<ProductDto>> GetByCategoryAsync(string category)
    {
        var products = await _repository.GetByCategoryAsync(category);
        return products.Select(MapToDto);
    }

    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        return product is null ? null : MapToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        // Business rules live in the SERVICE in Layered Architecture
        // In Clean Architecture these would live in Product.Create() entity factory method
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new BusinessException("Product name is required.");

        if (dto.Name.Length > 200)
            throw new BusinessException("Product name cannot exceed 200 characters.");

        if (dto.Price <= 0)
            throw new BusinessException("Price must be greater than zero.");

        if (dto.Stock < 0)
            throw new BusinessException("Stock cannot be negative.");

        if (string.IsNullOrWhiteSpace(dto.Category))
            throw new BusinessException("Category is required.");

        var product = new Product
        {
            Name        = dto.Name.Trim(),
            Description = dto.Description,
            Price       = dto.Price,
            Stock       = dto.Stock,
            Category    = dto.Category,
            IsActive    = dto.Stock > 0
        };

        var created = await _repository.AddAsync(product);
        return MapToDto(created);
    }

    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Product {id} not found.");

        // Business rules in service — same problem as Classic Layered
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new BusinessException("Product name is required.");

        if (dto.Price <= 0)
            throw new BusinessException("Price must be greater than zero.");

        product.Name        = dto.Name.Trim();
        product.Description = dto.Description;
        product.Price       = dto.Price;
        product.Category    = dto.Category;
        product.UpdatedAt   = DateTime.UtcNow;

        await _repository.UpdateAsync(product);
        return MapToDto(product);
    }

    public async Task DeleteAsync(int id)
    {
        if (!await _repository.ExistsAsync(id))
            throw new KeyNotFoundException($"Product {id} not found.");

        await _repository.DeleteAsync(id);
    }

    public async Task ActivateAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Product {id} not found.");

        // Business rule in service — in Clean Architecture this would be product.Activate()
        if (product.Stock == 0)
            throw new BusinessException("Cannot activate a product with no stock.");

        product.IsActive  = true;
        product.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(product);
    }

    public async Task DeactivateAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id)
            ?? throw new KeyNotFoundException($"Product {id} not found.");

        product.IsActive  = false;
        product.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(product);
    }

    // Map Domain entity → DTO — keeps entities out of controllers
    private static ProductDto MapToDto(Product p) => new(
        p.Id, p.Name, p.Description, p.Price,
        p.Stock, p.IsActive, p.Category, p.CreatedAt
    );
}
