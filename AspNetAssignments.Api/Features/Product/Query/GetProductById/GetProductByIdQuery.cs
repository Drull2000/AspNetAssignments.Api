using MediatR;

namespace AspNetAssignments.Api.Features.Product.Query.GetProductById;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto?>;



