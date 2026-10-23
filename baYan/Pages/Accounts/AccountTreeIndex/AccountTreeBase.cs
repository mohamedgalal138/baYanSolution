using baYan.Components.Layout.Tabs;
using baYan.IServices.AccountsTree;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Accounts.AccountTreeIndex
{
    public class AccountTreeBase : ComponentBase
    {
        [Inject] protected IAccountsTreeServices _AccountsServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;
        protected List<AccountTreeIndexDto> _Accounts { get; set; } = new();

        public bool Isloading { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                Isloading = true;
                await LoadDate();

            }
            finally
            {
                Isloading = false;
            }
        }

        protected async Task LoadDate()
        {
            _Accounts = await _AccountsServices.GetAccountsTree();
        }

    }
}
