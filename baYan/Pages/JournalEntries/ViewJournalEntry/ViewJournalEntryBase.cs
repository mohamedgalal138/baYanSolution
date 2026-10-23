using baYan.Components.Layout.Tabs;
using baYan.IServices.JournalEntries;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.JournalEntries.ViewJournalEntry
{
    public class ViewJournalEntryBase : ComponentBase
    {

        protected ViewJournalEntryDto _ViewJournal { get; set; } = new();

        [Inject] protected TabService _TabService { get; set; } = default!;
        [Inject] protected IJournalEntryServices _JournalEntryServices { get; set; } = default!;

        protected bool ISloading { get; set; }

        [Parameter] public int Id { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                ISloading = true;
                _ViewJournal = await _JournalEntryServices.ViewEntry(Id);

            }
            catch (Exception ex)
            {
                Console.Write(ex);
            }
            finally
            {
                ISloading = false;
            }
        }

    }
}
