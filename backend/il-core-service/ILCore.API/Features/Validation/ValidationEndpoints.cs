using ILCore.Application.Validation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ILCore.API.Features.Validation;

public static class ValidationEndpoints
{
    public static void MapValidationEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/validation").RequireAuthorization();

        group.MapPost("/loans/{id:int}/evaluate", async (int id, ISender sender) =>
        {
            var result = await sender.Send(new EvaluateLoanCommand(id));
            return Results.Ok(result);
        }).RequireAuthorization("action:loan:evaluate");
    }
}
