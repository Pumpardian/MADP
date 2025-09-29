namespace Web_353501_Baskin.UI.Services.Authentication
{
    public interface ITokenAccessor
    {
        /// <summary> 
        /// Addition of header Authorizition : bearer 
        /// </summary> 
        /// <param name="httpClient">HttpLient in which header should be added</param>
        /// <param name="isClient">if true - get client token, else get user token</param>
        /// <returns></returns> 
        Task SetAuthorizationHeaderAsync(HttpClient httpClient, bool isClient);
    }
}
