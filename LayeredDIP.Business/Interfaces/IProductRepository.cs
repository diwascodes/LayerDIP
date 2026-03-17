using LayeredDIP.Domain.Entities;

namespace LayeredDIP.Business.Interfaces;

// ╔══════════════════════════════════════════════════════════╗
// ║  KEY DIFFERENCE FROM CLASSIC LAYERED ARCHITECTURE       ║
// ║                                                          ║
// ║  Classic Layered:  IProductRepository in DataAccess     ║
// ║    → Business references DataAccess (wrong direction)   ║
// ║                                                          ║
// ║  This project:     IProductRepository in Business       ║
// ║    → DataAccess references Business (DIP applied)       ║
// ║                                                          ║
// ║  Result: Business has ZERO knowledge of databases.      ║
// ║  Swap SQL Server → PostgreSQL = only DataAccess changes ║
// ╚══════════════════════════════════════════════════════════╝
public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<IEnumerable<Product>> GetByCategoryAsync(string category);
    Task<Product?> GetByIdAsync(int id);
    Task<Product> AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
