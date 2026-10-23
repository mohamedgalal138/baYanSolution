using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.DTO
{
    public class PaidReportViewModel
    {
        public int Id { get; set; }

        public double Amount { get; set; }
        public DateTime Date {  get; set; }
        public int? InvoiceId { get; set; }
        public string ClientName { get; set; }

        public string PaymentMethod { get; set; }

        public string Treasury { get; set; }



    }
}
