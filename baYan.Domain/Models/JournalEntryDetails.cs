using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Domain.Models
{
    public class JournalEntryDetails
    {
        public int Id { get; set; }
        public int JournalId { get; set; }
        public int AccountId { get; set; }
        public double? Debit { get; set; }
        public double? Credit { get; set; }
        public string? Comment { get; set; }


        public JournalEntry JournalEntry { get; set; } 
        public Account Account { get; set; } 
    }
}
