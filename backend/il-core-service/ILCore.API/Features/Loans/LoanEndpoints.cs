using ILCore.Application.Loans;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ILCore.API.Features.Loans;

public static class LoanEndpoints
{
    public static void MapLoanEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/loans").RequireAuthorization();

        group.MapGet("/{id:int}", async (int id, ISender sender) =>
        {
            var result = await sender.Send(new GetLoanByIdQuery(id));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        }).RequireAuthorization("action:loan:view");

        group.MapPost("/draft", async (SaveLoanDraftDto dto, ISender sender) =>
        {
            var id = await sender.Send(new SaveLoanDraftCommand(dto));
            return Results.Ok(new { Id = id });
        }).RequireAuthorization("action:loan:originate");

        group.MapPost("/submit", async (SubmitLoanApplicationDto dto, ISender sender) =>
        {
            await sender.Send(new SubmitLoanApplicationCommand(dto));
            return Results.NoContent();
        }).RequireAuthorization("action:loan:originate");
    }
}
