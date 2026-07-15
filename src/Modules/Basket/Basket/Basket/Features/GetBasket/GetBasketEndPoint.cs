

namespace Basket.Basket.Features.GetBasket;

//public record GetBasketRequest(string username);

public record GetBasketResponse(ShoppingCartDto ShoppingCart);

public class GetBasketEndPoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapGet("/basket/{username}", async (string username, ISender sender) =>
        {
            var result = await sender.Send(new GetBasketQuery(username));
            var response = result.Adapt<GetBasketResponse>();
            return Results.Ok(response);
        })
            .Produces<GetBasketResponse>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .WithDescription("Get Basket.")
            .WithSummary("Get Basket");
    }
}
