using baYan.Pages.Treasuries.AddTreasuries;
using baYan.Pages.Treasuries.TreasuriesIndex;
using baYan.IServices.Treasuries;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Treasuries
{
    public class TreasuriesServices(HttpClient httpClient) : ITreasuriesServices
    {
        protected HttpClient _HttpClient = httpClient;

        public async Task<bool> Create(AddTreasuryDto dto)
        {
            var Respons = await _HttpClient.PostAsJsonAsync("Treasuries/Create", dto);

            if (Respons.IsSuccessStatusCode)  return true;
            
            return false;
        }

        public async Task<List<TreasuriesIndexDto>> GetAll()
        {
            var model = await _HttpClient.GetFromJsonAsync<List<TreasuriesIndexDto>>("Treasuries/GetAll");
            return model ?? new List<TreasuriesIndexDto>();
        }

        public async Task<(bool, AddTreasuryDto?)> GetbyId(int id)
        {
            var Respons = await _HttpClient.GetAsync($"Treasuries/GetbyId/{id}");

            if (!Respons.IsSuccessStatusCode) return (false, new AddTreasuryDto());

            var result = await Respons.Content.ReadFromJsonAsync<AddTreasuryDto>();
            return (true, result);
                
        }

        public async Task<TreasuryDetailsDto?> GetDetails(int Id)
        {
            var response = await _HttpClient.GetAsync($"Treasuries/Details/{Id}");
            if (!response.IsSuccessStatusCode) return null;

            return await response.Content.ReadFromJsonAsync<TreasuryDetailsDto>();
        }

        public async Task<List<LookUpDTO>> GetTreasriesLookUp()
        {
            var lookup = await _HttpClient.GetFromJsonAsync<List<LookUpDTO>>("Treasuries/LookUp");
            return lookup ?? new List<LookUpDTO>();
        }

    }
}
