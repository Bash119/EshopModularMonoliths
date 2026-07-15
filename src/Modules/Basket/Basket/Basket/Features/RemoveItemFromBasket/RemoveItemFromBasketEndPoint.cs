

namespace Basket.Basket.Features.RemoveItemFromBasket;

//public record RemoveItemFromBasketRequest(string UserName, Guid ProductId);

public record RemoveItemFromBasketResponse(Guid Id);

public class RemoveItemFromBasketEndPoint : ICarterModule
{
    public void AddRoutes(IEndpointRouteBuilder app)
    {
        app.MapDelete("/basket/{userName}/items/{itemId}", async ([FromRoute] string userName,
                                                                  [FromRoute] Guid itemId,
                                                                   ISender sender) =>
        {
            var command = new RemoveItemFromBasketCommand(userName, itemId);
            var result = await sender.Send(command);
            var response = new RemoveItemFromBasketResponse(result.Id);
            return Results.Ok(response);
        }).Produces<RemoveItemFromBasketResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .WithSummary("Delete item from basket")
            .WithDescription("Delete item from Basket")
            .RequireAuthorization();
    }
}
