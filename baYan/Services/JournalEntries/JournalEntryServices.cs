using baYan.Pages.JournalEntries.AddJournalEntry;
using baYan.Pages.JournalEntries.JournalIndex;
using baYan.Pages.JournalEntries.ViewJournalEntry;
using baYan.IServices.JournalEntries;
using baYan.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.JournalEntries
{
    public class JournalEntryServices (HttpClient httpClient): IJournalEntryServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task Create(AddJournalEntryDto entryDto)
        {
            var response = await _httpClient.PostAsJsonAsync("JournalEntries/Create", entryDto);
        }

        public async Task<PageResponse<JournalIndexDto>> GetAllEntries(int? EntryId, DateTime? Date, int Page, int PageSize)
        {
            var model = await _httpClient.GetFromJsonAsync<PageResponse<JournalIndexDto>>
                ($"JournalEntries/GetAll?entryId={EntryId}&Date={Date}");

            return model ?? new PageResponse<JournalIndexDto>();
        }

        public async Task<ViewJournalEntryDto> ViewEntry(int Id)
        {
            var model = await _httpClient.GetFromJsonAsync<ViewJournalEntryDto>($"JournalEntries/ViewEntry/{Id}");
            return model ?? new ViewJournalEntryDto();
        }
    }
}
