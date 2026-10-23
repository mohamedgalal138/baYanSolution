using baYan.Pages.Client.AddClients;
using baYan.Pages.Client.ClientsIndex;
using baYan.Pages.Client.ViewClients;
using baYan.Pages.Invoice.AddInvoices;
using baYan.IServices.Clients;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Client
{
    public class ClientServices(HttpClient httpClient) : IClientServices
    {
        private HttpClient _httpClient = httpClient;

        public async Task<string> AddClient(AddClientDto addClientDto)
        {
            var response = await _httpClient.PostAsJsonAsync("Clients/Create", addClientDto);

            if (response.IsSuccessStatusCode)
            {
                return "تم اضافه العميل بنجاح....";
            }

            // 🚨 لو رجع 400 أو أي إيرور.. اقرأ الحرامي المستخبي جوه الـ Content
            var errorJson = await response.Content.ReadAsStringAsync();

            // اطبعه في الـ Output window عشان تشوفه بالملّي
            System.Diagnostics.Debug.WriteLine($"🚨 السيرفر زعلان بسبب: {errorJson}");

            // واعمل له throw عشان الـ try-catch اللي في الشاشة تقفشه وتعرضهولك في Alert
            throw new Exception($"خطأ من السيرفر (400):\n {errorJson}");



        }

        public async Task<int> EditClient(AddClientDto addClientDto)
        {
            var Response =  await _httpClient.PostAsJsonAsync("Clients/Create", addClientDto);
            if (Response.IsSuccessStatusCode)
            {
                return addClientDto.id.Value;
            }
            else
            {
                var errorJson = await Response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"🚨 السيرفر زعلان بسبب: {errorJson}");
                throw new Exception($"خطأ من السيرفر (400):\n {errorJson}");
            }
        }

        public async Task<PageResponse<GetAllClientsDto>> GetAllCliets(int? ClientId)
        {

            var model =  await _httpClient.GetFromJsonAsync<PageResponse<GetAllClientsDto>>($"Clients?ClientId={ClientId}");

            return model ?? new PageResponse<GetAllClientsDto>();
        }

        public async Task<AddClientDto?> GetbyId(int ClientId)
        {
            var model = await _httpClient.GetFromJsonAsync<AddClientDto>($"Clients/GetbyId/{ClientId}");
            return model;
        }

        public async Task<ClientAutoComplateDto?> GetbyId(int ClientId, bool Active)
        {
            var model = await _httpClient.GetFromJsonAsync<ClientAutoComplateDto>($"Clients/GetClientbyId/{ClientId}");
            return model;
        }

        public async Task<List<ClientOrSupplierInvoicesDto>> GetClientInvoices(int ClientId , bool UnPaid)
        {
            var model = await _httpClient.GetFromJsonAsync<List<ClientOrSupplierInvoicesDto>>
                ($"Clients/ClientInvoices?Id={ClientId}&UnPaid={UnPaid}");

            return model!;
        }

        public async Task<List<ClientAutoComplateDto?>> GetClientList(string value )
        {
            var model = await _httpClient.GetFromJsonAsync<List<ClientAutoComplateDto>>
                ($"Clients/GetClients?value={value}");

            return model!;
        }

        public async Task<List<ClientPaymentsDto>> GetClientPayments(int ClientId)
        {
            var model = await _httpClient.GetFromJsonAsync<List<ClientPaymentsDto>>($"Clients/ClientPayments/{ClientId}");

            return model ?? new List<ClientPaymentsDto>();
        }

        public async Task<Profile> GetClientProfile(int ClientId)
        {
            var model = await _httpClient.GetFromJsonAsync<Profile>($"Clients/View/{ClientId}");

            return model ?? new Profile();
        }

        public async Task<List<ClientRefundsDto>> GetClientRefunds(int ClientId)
        {
            var model = await _httpClient.GetFromJsonAsync<List<ClientRefundsDto>>($"Clients/ClientRefunds/{ClientId}");

            return model ?? new List<ClientRefundsDto>();
        }
    }
}
