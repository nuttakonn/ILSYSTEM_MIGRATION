using ILCore.Application.Financial;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ILCore.API.Features.Financial;

public static class FinancialEndpoints
{
    public static void MapFinancialEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/financial").RequireAuthorization();

        group.MapPost("/disburse", async (DisburseLoanDto dto, ISender sender) =>
        {
            var status = await sender.Send(new DisburseLoanCommand(dto));
            
            return status switch
            {
                ILCore.Domain.Entities.Financial.JournalStatus.Success => Results.Ok(new { Status = "Success" }),
                ILCore.Domain.Entities.Financial.JournalStatus.Failed => Results.BadRequest(new { Status = "Failed" }),
                ILCore.Domain.Entities.Financial.JournalStatus.Unknown => Results.Accepted(value: new { Status = "Pending_Reconciliation" }),
                _ => Results.StatusCode(500)
            };
        }).RequireAuthorization("action:loan:disburse");
    }
}
