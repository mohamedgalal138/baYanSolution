using baYan.Domain.DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.Expenses.DTO
{
    public class AddExpenseDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب اختيار التاريخ")]
        public DateTime Date {  get; set; }
        public string? Description { get; set; }

        [Range(1, double.MaxValue, ErrorMessage = "القيمة لازم تكون أكبر من أو تساوي 1")]
        [Required(ErrorMessage ="يجب ادخال قيمة صحيحة")]
        public double Amount { get; set; }

        [Required(ErrorMessage = "يجب اختيار التصنيف")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "يجب اختيار الخزينة ")]
        public int TreasuryId { get; set; }

        [Required(ErrorMessage = "يجب اختيار الحساب الفرعي")]
        public int AccountId { get; set; }

        public string? ImageUrl { get; set; }


        public List<LookUpDTO> ExCategory { get; set; } = new ();

        public List<LookUpDTO> Treasury { get; set; } = new ();

    }
}
