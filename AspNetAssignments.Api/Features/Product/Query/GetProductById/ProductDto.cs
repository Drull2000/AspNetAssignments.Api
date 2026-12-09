namespace AspNetAssignments.Api.Features.Product.Query.GetProductById;

public record ProductDto(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Quantity,
    DateTime CreatedAt
);



