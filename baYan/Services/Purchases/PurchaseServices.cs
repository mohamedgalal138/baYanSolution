using baYan.Pages.Purchase.AddPurchase;
using baYan.Pages.Purchase.IndexPurchase;
using baYan.Pages.Purchase.ViewPurchase;
using baYan.IServices.Purchases;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Purchases
{
    public class PurchaseServices(HttpClient httpClient) : IPurchaseServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<(bool isSucces, int Id)> Create(PurchaseDto dto)
        {
            var Response = await _httpClient.PostAsJsonAsync("PurchaseInvoice/Create", dto);
            if(Response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var Id = await Response.Content.ReadFromJsonAsync<int>();
                return ( true, Id);
            }
            else
            {
                return (false , 0 );
            }
        }

        public async Task<PageResponse<PurchaseIndexDto>> GetAll(int? PurchaseId, DateTime? Date, int? SupplierId)
        {
            var DateString = Date.HasValue ? Date.Value.ToString("yyyy/MM/dd") : string.Empty;

            var model = await _httpClient.GetFromJsonAsync<PageResponse<PurchaseIndexDto>>
                ($"PurchaseInvoice/GetAll?purchaseid={PurchaseId}&date={DateString}&supplierid={SupplierId}");
            return model  ?? new PageResponse<PurchaseIndexDto>();
        }

        public async Task<PurchaseDto?> GetbyId(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<PurchaseDto>($"PurchaseInvoice/GetbyId/{Id}");

            return model;
        }

        public async Task<ViewPurchaseDto?> PurchaseView(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<ViewPurchaseDto>($"PurchaseInvoice/View/{Id}");
            return model;
        }
    }
}
