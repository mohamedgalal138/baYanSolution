using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.Products.AddProduct;
using baYan.Pages.Products.ProductIndex;
using baYan.Pages.Products.ViewProduct;
using baYan.IServices.Products;
using baYan.ViewModel;
using System.Net.Http.Json;

namespace baYan.Services.Products
{
    public class ProductsServices(HttpClient httpClient) : IProductsServices
    {
        protected HttpClient _httpClient = httpClient;

        public async Task<string> Create(AddProductDto model)
        {
          var Respones =   await _httpClient.PostAsJsonAsync("Products/Create", model);

            return await Respones.Content.ReadAsStringAsync();
        }

        public async Task<AddProductDto?> Edit(AddProductDto model)
        {
            var Respones = await _httpClient.PostAsJsonAsync("Products/Create", model);
            return await Respones.Content.ReadFromJsonAsync<AddProductDto?>();
        }

        public async Task<PageResponse<ProductIndexDto>> GetAll(string? Search, int Page)
        {
            var model = await _httpClient.GetFromJsonAsync<PageResponse<ProductIndexDto>>
                ($"Products/GetAll?Search={Search}&Page={Page}");
            return model ?? new PageResponse<ProductIndexDto>();
        }

        public async Task<List<ProductsDto?>> GetbyCategoryId(int CategoryId)
        {
            var Products = await _httpClient.GetFromJsonAsync<List<ProductsDto?>>
                ($"Products/GetByCategoryId/{CategoryId}");
            return Products ?? new List<ProductsDto?>();
        }

        public async Task<ProductsDto?> GetbyCode(string code)
        {
            var model =  await  _httpClient.GetAsync($"Products/GetByCode?code={code}");
          
            if(model.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null;

            if (!model.IsSuccessStatusCode)
                return null;

            return await model.Content.ReadFromJsonAsync<ProductsDto?>();
        }

        public async Task<AddProductDto?> GetbyId(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<AddProductDto?>($"Products/Edit/{Id}");
            return model;
        }

        public async Task<List<ProductLogDto>> GetProductLog(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<List<ProductLogDto>>($"Products/Logs/{Id}");
            return model ?? new List<ProductLogDto>();
        }

        public async Task<List<ProductsDto>> GetProductsList(string value, CancellationToken cancellationToken = default)
        {
            var products = await _httpClient.GetFromJsonAsync<List<ProductsDto>>($"Products/GetProducts?value={value}");

            return products ?? new List<ProductsDto>();
        }

        public async Task<ViewProductDto> View(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<ViewProductDto>($"Products/View/{Id}");
            return model ?? new ViewProductDto();
        }
    }
}
