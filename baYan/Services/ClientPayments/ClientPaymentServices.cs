using baYan.Pages.clientPayment.clientPaymentIndex;
using baYan.IServices.ClientPayments;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using baYan.Pages.clientPayment.AddClientPayment;

namespace baYan.Services.ClientPayments
{
    public class ClientPaymentServices(HttpClient httpClient) : IClientPaymentServices
    {
        private HttpClient _httpClient = httpClient;

        public async Task<int> Create(AddClientPaymentDto dto)
        {
            var Response = await _httpClient.PostAsJsonAsync<AddClientPaymentDto>("ClientsPayments/Create", dto);
            if (!Response.IsSuccessStatusCode) return 0;

            return await Response.Content.ReadFromJsonAsync<int>();
        }

        public async Task<PageResponse<ClientPaymentIndexDto>> GetClientPaymentsAsync
            (int? clientId , int? invoiceId , DateTime? date , int? paymentId)
        {
            var Date = date.HasValue ? date.Value.ToString("yyyy-MM-dd") : string.Empty;

            var model = await _httpClient.GetFromJsonAsync<PageResponse<ClientPaymentIndexDto>>
                ($"ClientsPayments/GetAll?ClientId={clientId}&InvoiceId={invoiceId}&PaymentId={paymentId}&Date={Date}");

            return model ?? new PageResponse<ClientPaymentIndexDto>();
        }
    }
}
