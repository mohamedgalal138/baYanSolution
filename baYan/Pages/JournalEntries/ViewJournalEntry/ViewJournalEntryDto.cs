using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.JournalEntries.ViewJournalEntry
{
    public class ViewJournalEntryDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Description { get; set; } = string.Empty;
        public List<JournalEntryRowViewDto> CreditAccounts { get; set; } = new();
        public List<JournalEntryRowViewDto> DebitAccounts { get; set; } = new();

    }
    public class JournalEntryRowViewDto
    {
        public int Id { get; set; }
        public int AccountId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string AccountCode { get; set; } = string.Empty;
        public int JoournalId { get; set; }
        public double Amount { get; set; }
    }
}
