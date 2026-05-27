using ILCore.Application.Customers;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace ILCore.API.Features.Customers;

public static class CustomerEndpoints
{
    public static void MapCustomerEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/customers").RequireAuthorization();

        group.MapGet("/", async (string? search, int? page, int? pageSize, ISender sender) =>
        {
            var result = await sender.Send(new GetCustomersQuery(search, page ?? 1, pageSize ?? 10));
            return Results.Ok(result);
        }).RequireAuthorization("action:customer:view");

        group.MapGet("/{id:int}", async (int id, ISender sender) =>
        {
            var result = await sender.Send(new GetCustomerByIdQuery(id));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        }).RequireAuthorization("action:customer:view");

        group.MapPost("/", async (CreateCustomerDto dto, ISender sender) =>
        {
            var id = await sender.Send(new CreateCustomerCommand(dto));
            return Results.Created($"/api/v1/customers/{id}", id);
        }).RequireAuthorization("action:customer:manage");

        group.MapPut("/{id:int}", async (int id, UpdateCustomerDto dto, ISender sender) =>
        {
            await sender.Send(new UpdateCustomerCommand(id, dto));
            return Results.NoContent();
        }).RequireAuthorization("action:customer:manage");
    }
}
