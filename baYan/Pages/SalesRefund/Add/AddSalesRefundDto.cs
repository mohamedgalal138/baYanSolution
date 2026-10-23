using baYan.Pages.Invoice.viewInvoices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Security.Authentication.OnlineId;

namespace baYan.Pages.SalesRefund.Add
{
    public class AddSalesRefundDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "12345678910";
        public int InvoiceId { get; set; }
        public int ClientId { get; set; }
        public DateTime InvoiceDate {  get; set; }
        public double Total { get; set; }
        public DateTime? Date { get; set; } = DateTime.Now;
        public string? Comment { get; set; }
        public int BranchId {  get; set; }
        public List<InvoiceProductViewModel> Products { get; set; } = new();
    }
}
