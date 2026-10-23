using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.clientPayment.AddClientPayment
{
    public class AddClientPaymentDto
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "12345678910";

        [Range(1 , int.MaxValue , ErrorMessage ="يجب ادخال القيمه صحيحة")]
        public double Amount { get; set; }
        public DateTime? Date { get; set; } = DateTime.Now;

        [Range(1 ,int.MaxValue ,  ErrorMessage ="يجب اختيار العميل")]
        public int ClientId { get; set; }
        public int? InvoiceId { get; set; }
        public int BranchId { get; set; } = 1;

        [Range(1 , int.MaxValue , ErrorMessage ="يجب اختيار طريقه الدفع")]
        public int PaymethodId { get; set; }

        [Range(1 , int.MaxValue, ErrorMessage = "يجب اختيار الخزينه")]
        public int TreasuryId { get; set; }
        public string Comment { get; set; } = string.Empty;
        public double? InvoiceTotal { get; set; }

    }
}
