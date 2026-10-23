using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Suppliers.Dto
{
    public class TransactionDTO
    {
        public int id { get; set; }
        public DateTime date { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public string type { get; set; }
        public int? invoiceid { get; set; }

    }
    public class InvoiceDTO
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public double Total { get; set; }
        public double? Discount { get; set; }
        public double Debit => Total - Discount ?? 0;
        public double Credit { get; set; }
        public string Type { get; set; }
    }

    public class RefundDTO
    {
        public int Id { get; set; }
        public int Invoiceid { get; set; }
        public double Debit { get; set; }
        public double Credit { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
    }

    public class PaymentDTO
    {
        public int Id { get; set; }
        public int? Invoiceid { get; set; }
        public double Debit { get; set; }
        public double Credit { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; }
    }
}
