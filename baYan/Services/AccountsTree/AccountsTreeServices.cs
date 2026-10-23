using baYan.Pages.Accounts.AccountTreeIndex;
using baYan.Pages.Accounts.AddAccountinTree;
using baYan.Pages.JournalEntries.AddJournalEntry;
using baYan.IServices.AccountsTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Services.AccountsTree
{
    public class AccountsTreeServices(HttpClient httpClient) : IAccountsTreeServices
    {
        private readonly HttpClient _httpClient = httpClient;

        public async Task Create(AddAccountDto Dto)
        {
           var Response =  await _httpClient.PostAsJsonAsync("Accounts/Create", Dto);
            if (Response.IsSuccessStatusCode)
            {
                Console.WriteLine("Done ...... ");
            }
            else
            {
                var errorContent = await Response.Content.ReadAsStringAsync();
                Console.WriteLine($"Status Code: {Response.StatusCode}");
                Console.WriteLine($"Error Details: {errorContent}");
            }
        }

        public async Task<List<AccountLookupDto>> GetAccountsLookup()
        {
            var model = await _httpClient.GetFromJsonAsync<List<AccountLookupDto>>("Accounts/accounts");
            return model ?? new List<AccountLookupDto>();
        }

        public async Task<List<AccountLookupDto>> GetAccountsLookup(string value, CancellationToken cancellationToken)
        {
            var account = await _httpClient.GetFromJsonAsync<List<AccountLookupDto>>
                ($"Accounts/AccountsLookUp?value={value}" , cancellationToken);
            return account?? new List<AccountLookupDto>();
        }

        public async Task<List<AccountTreeIndexDto>> GetAccountsTree()
        {
            var model = await _httpClient.GetFromJsonAsync<List<AccountTreeIndexDto>>("Accounts/GetAll");

            return model!;
        }

        public Task<AddAccountDto> GetbyId(int Id)
        {
            throw new NotImplementedException();
        }

        public async Task<AddAccountDto> SetUpAdding(int ParentId, int? id)
        {
            var model = await _httpClient.GetFromJsonAsync<AddAccountDto>($"Accounts/SetUp-Create?ParentId={ParentId}&id={id}");

            return model!;
        }
    }
}
