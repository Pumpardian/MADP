using MediatR;
using Web_353501_Baskin.API.Data;
using Web_353501_Baskin.Domain.Entities;
using Web_353501_Baskin.Domain.Models;

namespace Web_353501_Baskin.API.Use_Cases
{
    public sealed record GetListOfItems(string? CategoryNormalizedName, int PageNumber = 1, int PageSize = 3) : IRequest<ResponseData<ListModel<Item>>>;

    public class GetListOfItemsHandler(AppDbContext context) : IRequestHandler<GetListOfItems, ResponseData<ListModel<Item>>>
    {
        public async Task<ResponseData<ListModel<Item>>> Handle(GetListOfItems request, CancellationToken cancellationToken)
        {
            var filteredByCategory = context.Items.Where(i => request.CategoryNormalizedName == null || (i.Category != null && i.Category.NormalizedName == request.CategoryNormalizedName));

            int itemsPerPage = request.PageSize;
            int itemsCount = filteredByCategory.Count();
            int pageCount = (int)Math.Ceiling((double)itemsCount / itemsPerPage);

            var filtered = filteredByCategory.Skip((request.PageNumber - 1) * itemsPerPage).Take(itemsPerPage);

            var list = new ListModel<Item>() { Items = [.. filtered], CurrentPage = request.PageNumber, TotalPages = pageCount };
            return await Task.FromResult(ResponseData<ListModel<Item>>.Success(list));
        }
    }
}
