using baYan.Application.Featuers.SupplierPayment.DTO;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.Queries.GetPaymentFormData
{
    public class GetPaymentFormDataQuery(int? InvoiceId, int SupplierId) : IRequest<AddSupplierPaymentDTO>
    {
        public int? invoiceid = InvoiceId;
        public int supplierid = SupplierId;
    }
}
