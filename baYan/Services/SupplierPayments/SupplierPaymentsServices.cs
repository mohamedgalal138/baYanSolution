using baYan.Pages.SupplierPayment.AddSupplierPayments;
using baYan.Pages.SupplierPayment.SupplierPaymentIndex;
using baYan.IServices.SupplierPayments;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;


namespace baYan.Services.SupplierPayments
{
    public class SupplierPaymentsServices(HttpClient httpClient) : ISupplierPaymentsServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task<(bool IsSucces, int Id)> Create(AddSupplierPaymentDto dto)
        {
            var respons = await _httpClient.PostAsJsonAsync("SuppliersPayments/Create", dto);
            if (respons.IsSuccessStatusCode)
            {
                var id = await respons.Content.ReadFromJsonAsync<(bool , int)>();
                return (true, id.Item2);
            }

            return (false, 0);
        }

        public async Task<PageResponse<SupplierPaymentsIndexDto>> GetAll(DateTime? Date, int? PaymentId, int? InvoiceId, int? SupplierId)
        {
            var date = Date.HasValue ? Date.Value.ToString("yyyy/MM/dd") : string.Empty;

            var model = await _httpClient.GetFromJsonAsync<PageResponse<SupplierPaymentsIndexDto>>
                ($"SuppliersPayments/GetAll?Date={date}&PaymentId={PaymentId}&InvoiceId={InvoiceId}&SupplierId={SupplierId}");
            return model ?? new PageResponse<SupplierPaymentsIndexDto>();
        }
    }
}
