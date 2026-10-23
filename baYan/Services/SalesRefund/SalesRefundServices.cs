using baYan.IServices.SalesRefund;
using baYan.Pages.SalesRefund.Add;
using baYan.Pages.SalesRefund.Index;
using baYan.Pages.SalesRefund.RefundView;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.SalesRefund
{
    public class SalesRefundServices(HttpClient httpClient) : ISalesRefundServices
    {
        private readonly HttpClient _httpClient = httpClient;


        public async Task<int> Create(AddSalesRefundDto dto)
        {
            var Response = await _httpClient.PostAsJsonAsync<AddSalesRefundDto>("SalesRefunds/Create", dto);

            if(!Response.IsSuccessStatusCode) return 0;

            return await Response.Content.ReadFromJsonAsync<int>();
        }

        public async Task<PageResponse<SalesRefundIndexDto>> GetAll(int? Id, int? ClientId, DateTime? Date)
        {
            var date = Date.HasValue ? Date.Value.ToString("yyyy-MM-dd") : string.Empty;

            var Response = await _httpClient.GetFromJsonAsync<PageResponse<SalesRefundIndexDto>>
                ($"SalesRefunds/GetAll?Id={Id}&ClientId={ClientId}&Date={date}");

            return Response!;
        }

        public async Task<RefundViewDto?> ViewRefund(int Id)
        {
            var Response = await _httpClient.GetAsync($"SalesRefunds/ViewRefund/{Id}");

            if (!Response.IsSuccessStatusCode) return null;

            return await Response.Content.ReadFromJsonAsync<RefundViewDto>();

        }
    }
}
