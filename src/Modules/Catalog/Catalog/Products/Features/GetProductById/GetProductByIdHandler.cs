


namespace Catalog.Products.Features.GetProductById;

public record GetProductByIdQuery(Guid Id):IQuery<GetProductByIdResult>;

public record GetProductByIdResult(ProductDto ProductDto);


public class GetProductByIdHandler (CatalogDbContext dbContext)
    : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
{
    public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FindAsync(query.Id);
        if(product is null)
        {
            throw new Exception($"Product not found:{query.Id}");
        }
        return new GetProductByIdResult(product.Adapt<ProductDto>());
    }
}
