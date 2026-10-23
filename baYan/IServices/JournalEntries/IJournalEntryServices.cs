using baYan.Pages.JournalEntries.AddJournalEntry;
using baYan.Pages.JournalEntries.JournalIndex;
using baYan.Pages.JournalEntries.ViewJournalEntry;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.JournalEntries
{
    public interface IJournalEntryServices
    {
        Task<PageResponse<JournalIndexDto>> GetAllEntries(int? EntryId, DateTime? Date, int Page, int PageSize);
        Task Create(AddJournalEntryDto entryDto);
        Task<ViewJournalEntryDto> ViewEntry(int Id);
        
    }
}
