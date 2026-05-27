using ILCore.Application.Servicing;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ILCore.API.Features.Servicing;

public static class ServicingEndpoints
{
    public static void MapServicingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/servicing").RequireAuthorization();

        group.MapPost("/repayments", async (ProcessRepaymentDto dto, ISender sender) =>
        {
            var result = await sender.Send(new ProcessRepaymentCommand(dto));
            return Results.Ok(result);
        }).RequireAuthorization("action:loan:service");
    }
}
