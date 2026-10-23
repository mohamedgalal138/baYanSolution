using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Client.ViewClients
{
    public class ClientRefundsDto
    {
        public int Id { get; set;}
        public DateOnly RefundDate { get; set; }
        public DateOnly InvoiceDate { get; set; }
        public decimal RefundAmount { get; set; }
        public int InvoiceId { get; set; }

    }
}
