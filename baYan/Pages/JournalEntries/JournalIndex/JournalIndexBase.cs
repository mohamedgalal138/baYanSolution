using baYan.Components.Layout.Tabs;
using baYan.IServices.JournalEntries;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.JournalEntries.JournalIndex
{
    public class JournalIndexBase : ComponentBase
    {
        [Inject] protected IJournalEntryServices _journalEntryServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;
        protected PageResponse<JournalIndexDto> _pageResponse { get; set; } = new ();

        protected int? EntryId { get; set; }
        protected DateTime? Date { get; set; } 

        protected override async Task OnInitializedAsync()
        {
            _pageResponse = await _journalEntryServices.GetAllEntries(EntryId, Date, 1, 10);
        }
    
    
    }
}
