using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.HttpResults;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.Domain.Entities;
using MediatR;
using Web_353501_Baskin.API.Use_Cases;
using Microsoft.AspNetCore.Components.Forms;
using Web_353501_Baskin.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
namespace Web_353501_Baskin.API.EndPoints;

public static class ItemEndpoints
{
    public static void MapItemEndpoints (this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/api/items").WithTags(nameof(Item)).DisableAntiforgery();

        group.MapGet("/", async (IMediator mediator, string? category, int pageNumber = 1, int pageSize = 3) =>
        {
            var data = await mediator.Send(new GetListOfItems(category, pageNumber, pageSize));
            return TypedResults.Ok(data);
        })
        .WithName("GetAllItems")
        .WithOpenApi();

        group.MapGet("/{id}", async Task<Results<Ok<ResponseData<Item>>, NotFound>> (IMediator mediator, int id) =>
        {
            var data = await mediator.Send(new GetItemById(id));
            return data.IsSuccessful ? TypedResults.Ok(data) : TypedResults.NotFound();
        })
        .WithName("GetItemById")
        .WithOpenApi();

        //group.MapPut("/{id}", async Task<Results<Ok, NotFound>> (int id, Item item, AppDbContext db) =>
        //{
        //    var affected = await db.Items
        //        .Where(model => model.Id == id)
        //        .ExecuteUpdateAsync(setters => setters
        //            .SetProperty(m => m.Id, item.Id)
        //            .SetProperty(m => m.Name, item.Name)
        //            .SetProperty(m => m.Description, item.Description)
        //            .SetProperty(m => m.CategoryId, item.CategoryId)
        //            .SetProperty(m => m.Price, item.Price)
        //            .SetProperty(m => m.Image, item.Image)
        //            );
        //    return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        //})
        //.WithName("UpdateItem")
        //.WithOpenApi();

        group.MapPut("/{id}", async Task<Results<Ok, NotFound>> ([FromForm] string item, [FromForm] IFormFile? file, AppDbContext db, IMediator mediator) =>
        {
            var updatedItem = JsonSerializer.Deserialize<Item>(item);
            if (file != null)
            {
                await mediator.Send(new DeleteImage(updatedItem!.Id));
                updatedItem!.Image = await mediator.Send(new SaveImage(file));
            }
            var affected = await db.Items
                .Where(model => model.Id == updatedItem!.Id)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(m => m.Id, updatedItem!.Id)
                    .SetProperty(m => m.Name, updatedItem!.Name)
                    .SetProperty(m => m.Description, updatedItem!.Description)
                    .SetProperty(m => m.CategoryId, updatedItem!.CategoryId)
                    .SetProperty(m => m.Price, updatedItem!.Price)
                    .SetProperty(m => m.Image, updatedItem!.Image)
                    );
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("UpdateItem")
        .WithOpenApi();

        //group.MapPost("/", async (Item item, AppDbContext db) =>
        //{
        //    db.Items.Add(item);
        //    await db.SaveChangesAsync();
        //    return TypedResults.Created($"/api/Item/{item.Id}",item);
        //})
        //.WithName("CreateItem")
        //.WithOpenApi();

        group.MapPost("/", async ([FromForm] string item, [FromForm] IFormFile? file, AppDbContext db, IMediator mediator) =>
        {
            var newItem = JsonSerializer.Deserialize<Item>(item);
            if (file != null)
            {
                newItem!.Image = await mediator.Send(new SaveImage(file));
            }
            db.Items.Add(newItem!);
            await db.SaveChangesAsync();
            return TypedResults.Created($"/api/Item/{newItem!.Id}", newItem);
        })
        .WithName("CreateItem")
        .WithOpenApi();

        group.MapDelete("/{id}", async Task<Results<Ok, NotFound>> (int id, AppDbContext db, IMediator mediator) =>
        {
            await mediator.Send(new DeleteImage(id));
            var affected = await db.Items
                .Where(model => model.Id == id)
                .ExecuteDeleteAsync();
            return affected == 1 ? TypedResults.Ok() : TypedResults.NotFound();
        })
        .WithName("DeleteItem")
        .WithOpenApi();
    }
}
