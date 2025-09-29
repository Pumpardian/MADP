namespace Web_353501_Baskin.UI.Services.FileService
{
    public interface IFileService
    {
        /// <summary> 
        /// Saves file data
        /// </summary> 
        /// <param name="file">data to save</param> 
        /// <returns>saved file address</returns> 
        Task<string> SaveFileAsync(IFormFile file);
    }
}
