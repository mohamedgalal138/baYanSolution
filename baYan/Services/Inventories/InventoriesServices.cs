using baYan.Pages.Inventory.InventoryIndex;
using baYan.IServices.Inventories;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Inventories
{
    public class InventoriesServices(HttpClient httpClient) : IInventoriesServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<(bool isSuccess, string message)> Create(InventoriesIndexDto dto)
        {
            var response = await _httpClient.PostAsJsonAsync("Inventories/Create", dto);
            if(response.IsSuccessStatusCode)
            {
                return (true , "تم بنجاح");
            }
            else
            {
                return (false ,  "فشل العملية");
            }
        }

        public async Task<List<InventoriesIndexDto>> GetAll()
        {
            var model = await _httpClient.GetFromJsonAsync<List<InventoriesIndexDto>>("Inventories/GetAll");
            return model ?? new List<InventoriesIndexDto>();
        }

        public async Task<List<LookUpDTO>> GetAllLookups()
        {
            var list = await _httpClient.GetFromJsonAsync<List<LookUpDTO>>("Inventories/LookUp");
            return list ?? new List<LookUpDTO>();
        }

        public async Task<InventoriesIndexDto?> GetbyId(int id)
        {
            var model = await _httpClient.GetFromJsonAsync<InventoriesIndexDto?>($"Inventories/GetbyId?id={id}");
            return model;
        }
    }
}
