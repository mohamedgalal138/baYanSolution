using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.SupplierPayment.SupplierPaymentIndex
{
    public class SupplierPaymentsIndexDto
    {
        public int Id { get; set; }
        public int SupplierId { get; set; }
        public string SupplierName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public double Amount { get; set; }
        public int? InvoiceId { get; set; }
    }
}
