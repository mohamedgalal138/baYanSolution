using baYan.Pages.SupplierPayment.AddSupplierPayments;
using baYan.Pages.SupplierPayment.SupplierPaymentIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.SupplierPayments
{
    public interface ISupplierPaymentsServices
    {
        Task<PageResponse<SupplierPaymentsIndexDto>> GetAll(DateTime? Date , int? PaymentId , int? InvoiceId , int? SupplierId);
        Task<(bool IsSucces, int Id)> Create(AddSupplierPaymentDto dto);

    }
}
