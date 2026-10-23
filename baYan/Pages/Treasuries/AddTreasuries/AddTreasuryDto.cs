using baYan.Pages.JournalEntries.AddJournalEntry;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Treasuries.AddTreasuries
{
    public class AddTreasuryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب اضافه اسم الخزينه")]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "يجب اختيار الحساب الفرعي للخزينه")]
        public AccountLookupDto? SelectedAccount { get; set; }  


    }
}
