using baYan.Pages.clientPayment.AddClientPayment;
using baYan.Pages.clientPayment.clientPaymentIndex;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.ClientPayments
{
    public interface IClientPaymentServices
    {
        Task<PageResponse<ClientPaymentIndexDto>> GetClientPaymentsAsync
            (int? clientId , int? invoiceId , DateTime? date , int? paymentId);

        Task<int> Create(AddClientPaymentDto dto);
    }
}
