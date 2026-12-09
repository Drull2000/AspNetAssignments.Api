using AspNetAssignments.Api.Features.Product.Query.GetProductById;
using MediatR;

namespace AspNetAssignments.Api.Features.Product.Query.GetAllProducts;

public record GetAllProductsQuery() : IRequest<List<ProductDto>>;



