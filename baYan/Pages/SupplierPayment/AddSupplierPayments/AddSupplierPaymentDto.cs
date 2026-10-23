using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.SupplierPayment.AddSupplierPayments
{
    public class AddSupplierPaymentDto
    {
        public int Id { get; set; }
        public int? InvoiceId { get; set; }

        [Range(1 , int.MaxValue , ErrorMessage = "يجب اختيار المورد")]
        public int SupplierId { get; set; }
        public string? SupplierName { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "يجب ادخال القيمة صحيحة")]
        public double Amount { get; set; }
        public double? InvoiceTotal { get; set; }

        [Required(ErrorMessage ="يجب اختيار التاريخ")]
        public DateTime? Date { get; set; } = DateTime.Now;
        public string? Comment { get; set; }

        [Required(ErrorMessage = "يجب اختيار طريقة الدفع")]
        public LookUpDTO? PayMethod { get; set; } 

        [Required(ErrorMessage = "يجب اختيار الخزينة")]
        public LookUpDTO? Treasury { get; set; } 
        public string UserId { get; set; } = "12345678910";
    }
}
