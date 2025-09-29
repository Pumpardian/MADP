using System.Net.Http;
using System.Text;
using System.Text.Json;
using Web_353501_Baskin.UI.Services.Authentication;

namespace Web_353501_Baskin.UI.Services.ProductService
{
    public class ApiProductService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiProductService> logger, ITokenAccessor tokenAccessor) : IProductService
    {
        private readonly HttpClient _client = httpClient;
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger _logger = logger;
        private readonly ITokenAccessor _tokenAccessor = tokenAccessor;
        private readonly JsonSerializerOptions _serializerOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public async Task<ResponseData<Item>> CreateProductAsync(Item item, IFormFile? formFile)
        {
            item.Image = "Images/default.jpg";
            var request = new HttpRequestMessage { Method = HttpMethod.Post, RequestUri = _client.BaseAddress };
            var content = new MultipartFormDataContent();


            if (formFile != null)
            {
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "file", formFile.FileName);
            }

            var data = new StringContent(JsonSerializer.Serialize(item));
            content.Add(data, "item");

            request.Content = content;

            try
            {
                await _tokenAccessor.SetAuthorizationHeaderAsync(_client, false);
            }
            catch (Exception e)
            {
                return ResponseData<Item>.Error($"Object was not created. Error: {e.Message}");
            }

            var response = await _client.SendAsync(request, CancellationToken.None);

            if (response.IsSuccessStatusCode)
            {
                return (await response.Content.ReadFromJsonAsync<ResponseData<Item>>(_serializerOptions))!;
            }
            _logger.LogError($"Error while creating object. Error:{response.StatusCode}");

            return ResponseData<Item>.Error($"Error while creating object. Error:{response.StatusCode}");
        }

        public async Task DeleteProductAsync(int id)
        {
            try
            {
                await _tokenAccessor.SetAuthorizationHeaderAsync(_client, false);
            }
            catch (Exception e)
            {
                ResponseData<Item>.Error($"Object was not deleted. Error: {e.Message}");
                return;
            }

            var response = await _client.DeleteAsync($"{_client.BaseAddress!.AbsoluteUri}/{id}");
            response.EnsureSuccessStatusCode();
        }

        public async Task<ResponseData<Item>> GetProductByIdAsync(int id)
        {
            var urlString = new StringBuilder($"{_client.BaseAddress!.AbsoluteUri}");
            urlString.Append($"/{id}");

            try
            {
                await _tokenAccessor.SetAuthorizationHeaderAsync(_client, false);
            }
            catch (Exception e)
            {
                return ResponseData<Item>.Error($"Object was not get. Error: {e.Message}");
            }

            var response = await _client.GetAsync(new Uri(urlString.ToString()));
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    return (await response.Content.ReadFromJsonAsync<ResponseData<Item>>(_serializerOptions))!;
                }
                catch (JsonException ex)
                {
                    _logger.LogError($"Error: {ex.Message}");
                }
            }
            _logger.LogError($"Error while receiving data. Error:{response.StatusCode}");

            return ResponseData<Item>.Error($"Error while receiving data. Error:{response.StatusCode}");
        }

        public async Task<ResponseData<ListModel<Item>>> GetProductListAsync(string? categoryNormalizedName, int pageNumber = 1)
        {
            var urlString = new StringBuilder($"{_client.BaseAddress!.AbsoluteUri}");

            List<KeyValuePair<string, string?>> parameters = [];
            if (categoryNormalizedName != null)
            {
                parameters.Add(new KeyValuePair<string, string?>("category", categoryNormalizedName));
            }
            if (pageNumber > 1)
            {
                parameters.Add(new KeyValuePair<string, string?>("pageNumber", pageNumber.ToString()));
            }

            var _pageSize = _configuration.GetValue<string>("PageSettings:ItemsPerPage");
            if (_pageSize!.Equals("3"))
            {
                parameters.Add(new KeyValuePair<string, string?>("pageSize", _pageSize));
            }
            urlString.Append(QueryString.Create(parameters));

            var response = await _client.GetAsync(new Uri(urlString.ToString()));
            if (response.IsSuccessStatusCode)
            {
                try
                {
                    return (await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Item>>>(_serializerOptions))!;
                }
                catch (JsonException ex)
                {
                    _logger.LogError($"Error: {ex.Message}");
                }
            }
            _logger.LogError($"Error while receiving data. Error:{response.StatusCode}");

            return ResponseData<ListModel<Item>>.Error($"Error while receiving data. Error:{response.StatusCode}");
        }

        public async Task UpdateProductAsync(int id, Item item, IFormFile? formFile)
        {
            var request = new HttpRequestMessage { Method = HttpMethod.Put, RequestUri = new Uri($"{_client.BaseAddress}/{id}") };
            var content = new MultipartFormDataContent();

            if (formFile != null)
            {
                var streamContent = new StreamContent(formFile.OpenReadStream());
                content.Add(streamContent, "file", formFile.FileName);
            }

            var data = new StringContent(JsonSerializer.Serialize(item));
            content.Add(data, "item");

            request.Content = content;
            var response = await _client.SendAsync(request, CancellationToken.None);
            if (response.IsSuccessStatusCode)
            {
                return;
            }
            _logger.LogError($"Error while creating object. Error:{response.StatusCode}");

            throw new HttpRequestException($"Error while updating item: {response.ReasonPhrase}");
        }
    }
}
