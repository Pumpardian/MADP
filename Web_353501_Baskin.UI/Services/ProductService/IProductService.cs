namespace Web_353501_Baskin.UI.Services.ProductService
{
    public interface IProductService
    {
        /// <summary>
        /// Receive an object list
        /// </summary>
        /// <param name="categoryNormalizedName">Normalized category name for filtering</param>
        /// <param name="pageNumber">List page number</param>
        /// <returns></returns>
        Task<ResponseData<ListModel<Item>>> GetProductListAsync(string? categoryNormalizedName, int pageNumber = 1);
        /// <summary>
        /// Get object by id
        /// </summary>
        /// <param name="id">Object id</param>
        /// <returns>Object or Null</returns>
        Task<ResponseData<Item>> GetProductByIdAsync(int id);
        /// <summary>
        /// Object creation
        /// </summary>
        /// <param name="item">New object</param>
        /// <param name="formFile">Image file</param>
        /// <returns>Created object</returns>
        Task<ResponseData<Item>> CreateProductAsync(Item item, IFormFile? formFile);
        /// <summary>
        /// Object updating
        /// </summary>
        /// <param name="id">Change-object id</param>
        /// <param name="item">Changed object</param>
        /// <param name="formFile">Image file</param>
        /// <returns></returns>
        Task UpdateProductAsync(int id, Item item, IFormFile? formFile);
        /// <summary>
        /// Object deletion
        /// </summary>
        /// <param name="id">Object id</param>
        /// <returns></returns>
        Task DeleteProductAsync(int id);
    }
}
