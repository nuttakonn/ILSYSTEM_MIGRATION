using Workflow.API.Models;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Workflow.API.Features.Approvals;

public static class ApprovalEndpoints
{
    public static void MapApprovalEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/approvals").RequireAuthorization();

        group.MapGet("/queue", async (ClaimsPrincipal user, ISender sender) =>
        {
            // Extract claims populated by Identity Service
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";
            var branchId = user.FindFirst("branch_id")?.Value ?? "unknown";
            var role = user.FindFirst(ClaimTypes.Role)?.Value ?? "LoanOfficer";

            var result = await sender.Send(new GetApprovalQueueQuery(userId, branchId, role));
            return Results.Ok(result);
        }).RequireAuthorization("action:loan:approve");

        group.MapPost("/process", async (ProcessApprovalDto dto, ClaimsPrincipal user, ISender sender) =>
        {
            var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "unknown";
            
            try
            {
                var result = await sender.Send(new ProcessApprovalCommand(dto, userId));
                return Results.Ok(new { Success = true, FinalState = result ? "Approved" : "Rejected" });
            }
            catch (Exception ex)
            {
                // In production, catch concurrency exceptions separately to return 409 Conflict
                return Results.BadRequest(new { Error = ex.Message });
            }
        }).RequireAuthorization("action:loan:approve");
    }
}
