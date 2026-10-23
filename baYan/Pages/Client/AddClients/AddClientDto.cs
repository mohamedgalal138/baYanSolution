using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Client.AddClients
{
    public class AddClientDto
    {
        public int? id { get; set; }

        [Required(ErrorMessage ="يجب ادخال اسم العميل")]
        public string Name { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "يجب اختيار الحساب المرتبط")]
        public int AccountId { get; set; }
        public string? Address { get; set; } 
        public double? CreditLimte { get; set; }
        public bool IsActive { get; set; } = true;
        public List<PhoneNumber> phoneNos { get; set; } = [];
    }

    public class PhoneNumber 
    {
        public string Number { get; set; } = string.Empty;

    }
}
