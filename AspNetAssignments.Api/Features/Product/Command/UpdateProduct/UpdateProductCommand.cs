using MediatR;

namespace AspNetAssignments.Api.Features.Product.Command.UpdateProduct;

public record UpdateProductCommand(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int Quantity
) : IRequest<bool>;



