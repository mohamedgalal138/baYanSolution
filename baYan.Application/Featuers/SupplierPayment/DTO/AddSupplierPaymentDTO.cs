using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.SupplierPayment.DTO
{
    public class AddSupplierPaymentDTO
    {
        public int Id { get; set; }
        public int? InvoiceId { get; set; }
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; } 
        public double Amount { get; set; }
        public double? InvoiceTotal { get; set; }
        public DateTime? Date { get; set; }
        public string? Comment { get; set; }
        public LookUpDTO? PayMethod { get; set; } 
        public LookUpDTO? Treasury { get; set; } 
        public string UserId { get; set; }


    }
}
