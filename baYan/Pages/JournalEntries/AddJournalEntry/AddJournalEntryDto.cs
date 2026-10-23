using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.JournalEntries.AddJournalEntry
{
    public class AddJournalEntryDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage ="يجب اختيار التاريخ")]
        public DateTime? Date { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "الرجاء إدخال الوصف")]
        public string Description { get; set; } = string.Empty;


        public List<JournalEntryRowDto> CreditAccounts { get; set; } = new();
        public List<JournalEntryRowDto> DebitAccounts { get; set; } = new();
    }

    public class JournalEntryRowDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string? Notes { get; set; }
        public decimal Amount { get; set; }

        public AccountLookupDto? SelectedAccount { get; set; }
    }

    public class AccountLookupDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
    }
}
