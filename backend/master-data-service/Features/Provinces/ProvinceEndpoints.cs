using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MasterData.API.Features.Provinces;

public static class ProvinceEndpoints
{
    public static void MapProvinceEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/master-data/provinces");

        group.MapGet("/", async (ISender sender) =>
        {
            var result = await sender.Send(new GetProvincesQuery());
            return Results.Ok(result);
        })
        .WithName("GetProvinces")
        .RequireAuthorization("action:masterdata:view");

        group.MapGet("/{id:int}", async (int id, ISender sender) =>
        {
            var result = await sender.Send(new GetProvinceByIdQuery(id));
            return result is not null ? Results.Ok(result) : Results.NotFound();
        })
        .WithName("GetProvinceById")
        .RequireAuthorization("action:masterdata:view");

        group.MapPost("/", async (CreateProvinceCommand command, ISender sender) =>
        {
            var id = await sender.Send(command);
            return Results.Created($"/api/v1/master-data/provinces/{id}", id);
        })
        .WithName("CreateProvince")
        .RequireAuthorization("action:masterdata:manage");

        group.MapPut("/{id:int}", async (int id, UpdateProvinceCommand command, ISender sender) =>
        {
            if (id != command.Id) return Results.BadRequest("ID mismatch");
            await sender.Send(command);
            return Results.NoContent();
        })
        .WithName("UpdateProvince")
        .RequireAuthorization("action:masterdata:manage");

        group.MapDelete("/{id:int}", async (int id, ISender sender) =>
        {
            await sender.Send(new DeleteProvinceCommand(id));
            return Results.NoContent();
        })
        .WithName("DeleteProvince")
        .RequireAuthorization("action:masterdata:manage");
    }
}
