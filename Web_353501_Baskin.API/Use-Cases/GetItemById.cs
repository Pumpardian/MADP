using MediatR;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.Domain.Entities;
using Web_353501_Baskin.Domain.Models;

namespace Web_353501_Baskin.API.Use_Cases
{
    public sealed record GetItemById(int id) : IRequest<ResponseData<Item>>;

    public class GetItemByIdHandler(AppDbContext context) : IRequestHandler<GetItemById, ResponseData<Item>>
    {
        public async Task<ResponseData<Item>> Handle(GetItemById request, CancellationToken cancellationToken)
        {
            var item = context.Items.FirstOrDefault(i => i.Id == request.id);
            if (item == null)
            {
                return await Task.FromResult(ResponseData<Item>.Error("Item not found"));
            }
            return await Task.FromResult(ResponseData<Item>.Success(item));
        }
    }
}
