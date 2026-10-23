using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.SalesRefund.RefundView
{
    public class RefundViewDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public double Total { get; set; }
        public int TotalQuantity { get; set; }

        public List<InvoiceTypeDetailsViewDto> Details { get; set; } = new(); 
    }
}
