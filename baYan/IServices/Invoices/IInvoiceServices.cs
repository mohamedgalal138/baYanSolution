using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.Invoice.InvoicesIndex;
using baYan.Pages.Invoice.viewInvoices;
using baYan.Pages.Pos.AddNew;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.Invoices
{
    public interface IInvoiceServices
    {

        Task<PageResponse<InvoiceIndexDto>> GetAll(int? ClientId, int? invoiceId, DateTime? date);
        Task<AddInvoiceDto?> GetInvoiceById(int id);
        Task<int>Create(AddInvoiceDto dto);
        Task<InvoiceViewDto> GetInvoiceView(int id);
    }
}
