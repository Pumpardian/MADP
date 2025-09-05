namespace Web_353501_Baskin.Domain.Models
{
    public class ResponseData<T>
    {
        public T? Data { get; set; }
        public bool IsSuccessful { get; set; } = true;
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Get an object of successful response
        /// </summary>
        /// <param name="data">Transfer data</param>
        /// <returns></returns>
        public static ResponseData<T> Success(T data)
        {
            return new ResponseData<T> { Data = data };
        }

        /// <summary>
        /// Get an object of error response
        /// </summary>
        /// <param name="message">Error message</param>
        /// <param name="data">Transfer data</param>
        /// <returns></returns>
        public static ResponseData<T> Error(string message, T? data = default)
        {
            return new ResponseData<T> { ErrorMessage = message, IsSuccessful = false, Data = data };
        }
    }
}
