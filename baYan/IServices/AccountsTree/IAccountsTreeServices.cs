using baYan.Pages.Accounts.AccountTreeIndex;
using baYan.Pages.Accounts.AddAccountinTree;
using baYan.Pages.JournalEntries.AddJournalEntry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.IServices.AccountsTree
{
    public interface IAccountsTreeServices
    {
        Task<List<AccountTreeIndexDto>> GetAccountsTree();
        Task<AddAccountDto> SetUpAdding(int ParentId, int? id);
        Task Create(AddAccountDto Dto);
        Task<AddAccountDto> GetbyId(int Id);
        Task<List<AccountLookupDto>> GetAccountsLookup();
        Task<List<AccountLookupDto>> GetAccountsLookup(string value , CancellationToken cancellationToken);
    }
}
