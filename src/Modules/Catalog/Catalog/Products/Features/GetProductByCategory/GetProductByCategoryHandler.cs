


namespace Catalog.Products.Features.GetProductByCategory;


public record GetProductByCategoryQuery(string category):IQuery<GetProductByCategoryResult>;

public record GetProductByCategoryResult(IEnumerable<ProductDto> productDtos);
public class GetProductByCategoryHandler(CatalogDbContext dbContext)
    : IQueryHandler<GetProductByCategoryQuery, GetProductByCategoryResult>
{
    public async Task<GetProductByCategoryResult> Handle(GetProductByCategoryQuery query, CancellationToken cancellationToken)
    {
        var products = await dbContext.Products
            .AsNoTracking()
            .Where(p => p.Category.Contains(query.category))
            .OrderBy(p => p.Name)
            .ToListAsync(cancellationToken);

        var productDtos= products.Adapt<List<ProductDto>>();
        return new GetProductByCategoryResult(productDtos);
    }
}
