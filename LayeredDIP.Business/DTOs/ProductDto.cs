namespace LayeredDIP.Business.DTOs;

// DTOs live in Business — what the outside world sees
// Never expose raw Domain entities to controllers
public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    bool IsActive,
    string Category,
    DateTime CreatedAt
);

public record CreateProductDto(
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string Category
);

public record UpdateProductDto(
    string Name,
    string Description,
    decimal Price,
    string Category
);
