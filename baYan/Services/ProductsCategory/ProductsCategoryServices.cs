using baYan.IServices.ProductsCategory;
using baYan.Pages.ProductsCategory;
using baYan.ViewModel;
using System.Net.Http.Json;

namespace baYan.Services.ProductsCategory
{
    public class ProductsCategoryServices(HttpClient httpClient) : IProductsCategoryServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<bool> Create(AddProductCategoryDto dto)
        {
            var Result = await _httpClient.PostAsJsonAsync("ProductsCategory/Create", dto);

            return await Result.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<bool> CreateSubCategory(AddSubCategoryDto dto)
        {
            var Response = await _httpClient.PostAsJsonAsync("ProductsCategory/CreateSubCategory", dto);
            if (!Response.IsSuccessStatusCode) return false;

            return await Response.Content.ReadFromJsonAsync<bool>();
        }

        public async Task<List<ProductCategoryDto>> GetAll()
        {
            var list = await _httpClient.GetFromJsonAsync<List<ProductCategoryDto>>("ProductsCategory/GetAll");
            return list!;
        }

        public async Task<AddProductCategoryDto?> GetbyId(int id)
        {
            var Result = await _httpClient.GetAsync($"ProductsCategory/GetbyId/{id}");
            if (!Result.IsSuccessStatusCode) return null;

            return await Result.Content.ReadFromJsonAsync<AddProductCategoryDto>();
        }

        public async Task<List<LookUpDTO>> GetCategoryList()
        {
            var list = await _httpClient.GetFromJsonAsync<List<LookUpDTO>>("ProductsCategory/GetCategories");
            return list ?? new List<LookUpDTO>();
        }

        public async Task<List<LookUpDTO>> GetSubCategoryList(int CategoryId)
        {
            var SubList = await _httpClient.GetFromJsonAsync<List<LookUpDTO>>($"ProductsCategory/GetSubCategories/{CategoryId}");
            return SubList ?? new List<LookUpDTO>();
        }
    }
}
