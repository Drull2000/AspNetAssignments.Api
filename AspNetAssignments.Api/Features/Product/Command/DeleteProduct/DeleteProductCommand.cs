using MediatR;

namespace AspNetAssignments.Api.Features.Product.Command.DeleteProduct;

public record DeleteProductCommand(Guid Id) : IRequest<bool>;



