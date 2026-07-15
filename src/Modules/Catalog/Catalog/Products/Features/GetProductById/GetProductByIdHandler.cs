




namespace Catalog.Products.Features.GetProductById;


public class GetProductByIdHandler (CatalogDbContext dbContext)
    : IQueryHandler<GetProductByIdQuery, GetProductByIdResult>
{
    public async Task<GetProductByIdResult> Handle(GetProductByIdQuery query, CancellationToken cancellationToken)
    {
        var product = await dbContext.Products.FindAsync(query.Id);
        if(product is null)
        {
            throw new ProductNotFoundException(query.Id);
        }
        return new GetProductByIdResult(product.Adapt<ProductDto>());
    }
}
