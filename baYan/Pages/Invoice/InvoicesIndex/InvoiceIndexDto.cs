using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Invoice.InvoicesIndex
{
    public class InvoiceIndexDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Branch { get; set; } = string.Empty;
        public string Inventory { get; set; } = string.Empty;
        public int ClientId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public bool IsAudit { get; set; }
        public double Total { get; set; }
        public double? OutStanding { get; set; }
        public string Status { get; set; } = string.Empty;
        


    }
}
