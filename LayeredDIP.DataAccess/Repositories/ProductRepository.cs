using LayeredDIP.Business.Interfaces;   // ← DataAccess imports from Business (DIP applied)
using LayeredDIP.DataAccess.Context;
using LayeredDIP.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LayeredDIP.DataAccess.Repositories;

// ╔══════════════════════════════════════════════════════════╗
// ║  NOTICE THE USING AT THE TOP:                           ║
// ║                                                          ║
// ║  using LayeredDIP.Business.Interfaces;                  ║
// ║                                                          ║
// ║  DataAccess is importing from Business.                 ║
// ║  In Classic Layered it was the other way around.        ║
// ║                                                          ║
// ║  This single import proves the dependency is flipped.   ║
// ╚══════════════════════════════════════════════════════════╝
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context) => _context = context;

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await _context.Products
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .ToListAsync();

    public async Task<IEnumerable<Product>> GetByCategoryAsync(string category)
        => await _context.Products
            .Where(p => p.IsActive && p.Category == category)
            .ToListAsync();

    public async Task<Product?> GetByIdAsync(int id)
        => await _context.Products.FindAsync(id);

    public async Task<Product> AddAsync(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();
        return product;
    }

    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await GetByIdAsync(id);
        if (product is not null)
        {
            product.IsActive  = false;   // soft delete
            product.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
        => await _context.Products.AnyAsync(p => p.Id == id);
}
