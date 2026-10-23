using baYan.Pages.Supplier.AddSupplier;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.Pages.SupplierPayment.AddSupplierPayments;
using baYan.IServices.Suppliers;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.Suppliers
{
    public class SupplierServices(HttpClient httpClient) : ISupplierServices
    {
        protected HttpClient _HttpClient { get; set; } = httpClient;

        public async Task<string> Create(AddSupplierDto supplierDto)
        {
            var Respones = await _HttpClient.PostAsJsonAsync("Suppliers/Create", supplierDto);

            if(Respones.IsSuccessStatusCode)
            {
                return "تم اضافه المورد بنجاح";
            }
            else
            {
                  return await Respones.Content.ReadAsStringAsync();
               // return "";
            }
            
        }

        public async Task<PageResponse<SupplierIndexDto>> Getall(string? Name, int? InvoiceId , int? Id)
        {
            var model = await _HttpClient.GetFromJsonAsync<PageResponse<SupplierIndexDto>>
                ($"Suppliers/GetAll?Name={Name}&InvoiceNo={InvoiceId}&Id={Id}");
            return model ?? new PageResponse<SupplierIndexDto>();
        }

        public async Task<AddSupplierDto> GetbyId(int Id)
        {
            var model = await _HttpClient.GetFromJsonAsync<AddSupplierDto>($"Suppliers/GetbyId/{Id}");
            return model ?? new AddSupplierDto();
        }

        public async Task<List<SupplierInvoicesDto>?> GetInvoices(int SupplierId)
        {
            var model = await _HttpClient.GetFromJsonAsync<List<SupplierInvoicesDto>?>
                ($"Suppliers/GetInvoices/{SupplierId}");

            return model ?? new List<SupplierInvoicesDto>();
        }

        public async Task<List<SupplierIndexDto>> GetToSelect(string value, CancellationToken cancellationToken)
        {
            try
            {
                var model = await _HttpClient.GetFromJsonAsync<List<SupplierIndexDto>>($"Suppliers/GetSuppliers?value={value}", cancellationToken);

                return model ?? new List<SupplierIndexDto>();
            }
            catch(OperationCanceledException)
            {
                return new List<SupplierIndexDto>();
            }

        }
    }
}
