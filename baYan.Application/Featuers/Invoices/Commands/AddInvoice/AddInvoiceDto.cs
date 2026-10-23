using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Invoices.Commands.AddInvoice
{
    public class AddInvoiceDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } 
        public LookUpDTO Branch { get; set; }
        public LookUpDTO Inventory { get; set; }
        public int ClientId { get; set; }
        public string? ClientName { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public decimal TotalAmount {  get; set; }
        public decimal? Discount { get; set; }
        public decimal? Transfer { get; set; }
        public string? Notes { get; set; }

        public List<InvoiceProductViewModel> Products { get; set; } = new();
    }
}
