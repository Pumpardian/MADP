using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.Domain.Entities;
using MediatR;
using Web_353501_Baskin.API.Use_Cases;
namespace Web_353501_Baskin.API.EndPoints;

public static class ItemEndpoints
{
    public static void MapItemEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/Items").WithTags(nameof(Item));

        //group.MapGet("/", async (AppDbContext db) =>
        //{
        //    return await db.Items.ToListAsync();
        //})
        group.MapGet("/", async (IMediator mediator, string? category, int pageNumber = 1, int pageSize = 3) =>
        {
            var data = await mediator.Send(new GetListOfItems(category, pageNumber, pageSize));
            return TypedResults.Ok(data);
        })
        .WithName("GetAllItems")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<Item>, NotFound>> (int id, AppDbContext db) =>
        {
            return await db.Items.AsNoTracking()
                .FirstOrDefaultAsync(model => model.Id == id)
                is Item model
                    ? TypedResults.Ok(model)
                    : TypedResults.NotFound();
        })
        .WithName("GetItemById")
        .WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Item item, AppDbContext db) =>
        {
            var affected = await db.Items
                .Where(model => model.Id == id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Id, item.Id)
                    .SetProperty(m => m.Name, item.Name)
                    .SetProperty(m => m.Description, item.Description)
                    .SetProperty(m => m.CategoryId, item.CategoryId)
                    .SetProperty(m => m.Price, item.Price)
                    .SetProperty(m => m.Image, item.Image)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateItem")
        .WithOpenApi();

        group.MapPost("/", async (Item item, AppDbContext db) =>
        {
            db.Items.Add(item);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Item/{item.Id}",item);
        })
        .WithName("CreateItem")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, AppDbContext db) =>
        {
            var affected = await db.Items
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteItem")
        .WithOpenApi();
    }
}
