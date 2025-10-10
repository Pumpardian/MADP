using MediatR;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.Domain.Entities;
using Web_353501_Baskin.Domain.Models;

namespace Web_353501_Baskin.API.Use_Cases
{

    public sealed record GetListOfItems(string? CategoryNormalizedName, int PageNumber = 1, int PageSize = 3) : IRequest<ResponseData<ListModel<Item>>>;

    public class GetListOfItemsHandler(AppDbContext context) : IRequestHandler<GetListOfItems, ResponseData<ListModel<Item>>>
    {
        private readonly int _maxPageSize = 20;

        public async Task<ResponseData<ListModel<Item>>> Handle(GetListOfItems request, CancellationToken cancellationToken)
        {
            var pageSize = request.PageSize;
            if (pageSize > _maxPageSize)
            {
                pageSize = _maxPageSize;
            }

            var filteredByCategory = context.Items.Where(i => request.CategoryNormalizedName == null || (i.Category != null && i.Category.NormalizedName == request.CategoryNormalizedName));

            int itemsCount = filteredByCategory.Count();
            int pageCount = (int)Math.Ceiling((double)itemsCount / pageSize);

            if (request.PageNumber > pageCount)
            {
                return await Task.FromResult(ResponseData<ListModel<Item>>.Error("No such page"));
            }

            var filtered = filteredByCategory.Skip((request.PageNumber - 1) * pageSize).Take(pageSize);

            var list = new ListModel<Item>() { Items = [.. filtered], CurrentPage = request.PageNumber, TotalPages = pageCount };
            return await Task.FromResult(ResponseData<ListModel<Item>>.Success(list));
        }
    }
}
