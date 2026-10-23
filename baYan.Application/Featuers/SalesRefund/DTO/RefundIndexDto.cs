using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.DTO
{
    public class RefundIndexDto
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public double Total { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string InventoryName { get; set; } = string.Empty;

    }
}
