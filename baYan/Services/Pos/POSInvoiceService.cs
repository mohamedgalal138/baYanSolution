using baYan.Pages.Pos.AddNew;
using baYan.Pages.Pos.PosIndex;
using baYan.IServices.Pos;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Pos
{
    public class POSInvoiceService(HttpClient httpClient) : IPOSInvoiceService
    {
        private readonly HttpClient _httpClient = httpClient;
        public async Task<int> Create(POSDto dto)
        {
            var respons = await _httpClient.PostAsJsonAsync("Pos/Create", dto);
            if(!respons.IsSuccessStatusCode) return 0;

            var InvoiceNum = await respons.Content.ReadFromJsonAsync<int>();
            return InvoiceNum;
        }

        public async Task<PageResponse<PosIndexDto>> GetAll(int? PosId, DateOnly? Date, int? ClientId, int? BranchId, int? TreasuryId, int? InventoryId)
        {
            var Response = await _httpClient.GetAsync
                ($"Pos/Index?PosId={PosId}&Date={Date}&ClientId={ClientId}&BranchId={BranchId}&TreasuryId={TreasuryId}&InventoryId={InventoryId}");
            if(Response.IsSuccessStatusCode)
            {
                var result = await Response.Content.ReadFromJsonAsync<PageResponse<PosIndexDto>>();
                return result!;
            }
            else
            {
                return new PageResponse<PosIndexDto>();
            }

        }
    }
}
