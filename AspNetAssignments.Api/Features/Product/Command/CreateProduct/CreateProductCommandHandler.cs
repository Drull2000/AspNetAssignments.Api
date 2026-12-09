using AspNetAssignments.Api.Data;
using AspNetAssignments.Api.Entity;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetAssignments.Api.Features.Product.Command.CreateProduct;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, Guid>
{
    private readonly AppDbContext _dbContext;

    public CreateProductCommandHandler(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        var productExists = await _dbContext.Products.AnyAsync(
            p => p.Name == request.Name,
            cancellationToken);
        if (productExists)
        {
            throw new InvalidOperationException($"Product with name '{request.Name}' already exists");
        }

        var product = new Entity.Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Quantity = request.Quantity,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return product.Id;
    }
}



