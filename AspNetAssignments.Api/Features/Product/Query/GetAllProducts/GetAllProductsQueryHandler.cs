using AspNetAssignments.Api.Data;
using AspNetAssignments.Api.Features.Product.Query.GetProductById;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AspNetAssignments.Api.Features.Product.Query.GetAllProducts;

public class GetAllProductsQueryHandler : IRequestHandler<GetAllProductsQuery, List<ProductDto>>
{
    private readonly AppDbContext _appDbContext;

    public GetAllProductsQueryHandler(AppDbContext appDbContext)
    {
        _appDbContext = appDbContext;
    }

    public async Task<List<ProductDto>> Handle(GetAllProductsQuery request, CancellationToken cancellationToken)
    {
        return await _appDbContext.Products.AsNoTracking()
            .Select(p => new ProductDto(p.Id, p.Name, p.Description, p.Price, p.Quantity, p.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}



