
using System.Text;
using System.Text.Json;

namespace Web_353501_Baskin.UI.Services.ProductService
{
    public class ApiProductService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiProductService> logger) : IProductService
    {
        private readonly HttpClient _client = httpClient;
        private readonly IConfiguration _configuration = configuration;
        private readonly ILogger _logger = logger;
        private readonly JsonSerializerOptions _serializerOptions = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public Task<ResponseData<Item>> CreateProductAsync(Item item, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }

        public Task DeleteProductAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<ResponseData<Item>> GetProductByIdAsync(int id)
        {
            throw new NotImplementedException();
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

        public Task UpdateProductAsync(int id, Item item, IFormFile? formFile)
        {
            throw new NotImplementedException();
        }
    }
}
