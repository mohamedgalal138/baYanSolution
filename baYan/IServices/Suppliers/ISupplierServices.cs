using baYan.Pages.Supplier.AddSupplier;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.Pages.SupplierPayment.AddSupplierPayments;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Suppliers
{
    public interface ISupplierServices
    {
        Task<PageResponse<SupplierIndexDto>> Getall(string? Name , int? InvoiceId , int? Id);
        Task<AddSupplierDto> GetbyId(int Id);
        Task<string> Create(AddSupplierDto supplierDto);
        Task<List<SupplierIndexDto>> GetToSelect(string value, CancellationToken cancellationToken);
        Task<List<SupplierInvoicesDto>?> GetInvoices(int SupplierId);
    }
}
