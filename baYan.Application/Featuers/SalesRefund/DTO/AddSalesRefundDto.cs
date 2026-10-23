using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SalesRefund.DTO
{
    public class AddSalesRefundDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public int InvoiceId { get; set; }
        public int ClientId { get; set; }
        public double Total { get; set; }
        public DateTime Date {  get; set; }
        public int BranchId { get; set; }
        public int InventoryId { get; set; }
        public string? Comment {  get; set; }


        public List<InvoiceProductViewModel> Products { get; set; } = new(); 
    }
}
