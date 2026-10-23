using baYan.Pages.PayMethod.PayMethodIndex;
using baYan.IServices.PayMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using baYan.ViewModel;


namespace baYan.Services.PayMethod
{
    public class PayMethodServices(HttpClient httpClient) : IPayMethodServices
    {
        private HttpClient _httpClient = httpClient;
        public async Task Create(PayMethodDto dto)
        {
            await _httpClient.PostAsJsonAsync("PayMethod/Create", dto);
        }

        public async Task<List<PayMethodDto>> GetAll()
        {
            var model = await _httpClient.GetFromJsonAsync<List<PayMethodDto>>("PayMethod/GetAll");
            return model ?? new List<PayMethodDto>();
        }

        public async Task<PayMethodDto> GetById(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<PayMethodDto>($"PayMethod/GetById?Id={Id}");
            return model ?? new PayMethodDto();
        }

        public async Task<List<LookUpDTO>> GetLookUps()
        {
            var model = await _httpClient.GetFromJsonAsync<List<LookUpDTO>>("PayMethod/LookUp");
            return model ?? new List<LookUpDTO>();
        }

        public async Task UpdateState(int Id)
        {
            await _httpClient.PostAsync($"PayMethod/UpdateState?id={Id}", null);
        }
    }
}
