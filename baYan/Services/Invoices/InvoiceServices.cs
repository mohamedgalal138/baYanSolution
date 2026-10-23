using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.Invoice.InvoicesIndex;
using baYan.Pages.Invoice.viewInvoices;
using baYan.Pages.Pos.AddNew;
using baYan.IServices.Invoices;
using baYan.ViewModel;
using System.Net.Http.Json;

namespace baYan.Services.Invoices
{
    public class InvoiceServices(HttpClient httpClient) : IInvoiceServices
    {
        protected HttpClient _httpClient = httpClient;


        public async Task<int> Create(AddInvoiceDto dto)
        {
            var respons = await _httpClient.PostAsJsonAsync<AddInvoiceDto>("SalesInvoice/Create", dto);
            if(!respons.IsSuccessStatusCode) return 0;

            var id = await respons.Content.ReadFromJsonAsync<int>();
            return id;

        }

        public async Task<PageResponse<InvoiceIndexDto>> GetAll(int? ClientId, int? invoiceId, DateTime? date)
        {
            var Date = date.HasValue ? date.Value.ToString("yyyy-MM-dd") : string.Empty;

            var model = await _httpClient.GetFromJsonAsync<PageResponse<InvoiceIndexDto>>
                ($"SalesInvoice/GetAll?ClientId={ClientId}&InvoiceId={invoiceId}&Date={Date}");
            return model!;
        }

        public async Task<AddInvoiceDto?> GetInvoiceById(int id)
        {
            var model = await _httpClient.GetFromJsonAsync<AddInvoiceDto?>($"SalesInvoice/Edit/{id}");
            return model!;
        }

        public async Task<InvoiceViewDto> GetInvoiceView(int id)
        {
            var model = await _httpClient.GetFromJsonAsync<InvoiceViewDto>($"SalesInvoice/ViewInvoice/{id}");
            return model!;

        }

    }
}
