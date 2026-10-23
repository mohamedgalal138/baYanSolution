using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Application.Featuers.JournalEntries.DTO
{
    public class AddJournalEntryDTO
    {
        public int Id { get; set; }

        [Required]
        public  string Description { get; set; } = string.Empty;
        public DateTime Date {  get; set; }

        public List<JournalEntryRowDto> CreditAccounts { get; set; } = new();
        public List<JournalEntryRowDto> DebitAccounts { get; set; } = new(); 
    }


    public class JournalEntryRowDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string? Notes { get; set; }
        public decimal Amount { get; set; }

    }

}
