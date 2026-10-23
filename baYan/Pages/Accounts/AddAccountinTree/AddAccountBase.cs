using baYan.Components.Layout.Tabs;
using baYan.Pages.Accounts.AccountTreeIndex;
using baYan.IServices.AccountsTree;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Accounts.AddAccountinTree
{
    public class AddAccountBase :ComponentBase
    {
        [Inject] protected IAccountsTreeServices _AccountsServices { get; set; } = default!;

        [Inject] protected TabService _TabService { get; set; } = default!;
        protected AddAccountDto _AccountDto { get; set; } = new();

        [Parameter] public int ParentId { get; set; }
        [Parameter] public int? Id {  get; set; }

        protected bool Isloading { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                 Isloading = true;
                if(Id.HasValue)
                {
                    _AccountDto = await _AccountsServices.SetUpAdding(ParentId, Id);
                    if (_AccountDto.IsMainAccount == 0)
                        _AccountDto.IsMainAccount = 2;
                }
                else
                {
                    _AccountDto = await _AccountsServices.SetUpAdding(ParentId, Id);
                    _AccountDto.IsMainAccount = null;
                }


            }
            finally
            {
                Isloading = false;
            }
        }

        protected async Task SubmitForm()
        {
            try
            {
                Isloading = true;
                await _AccountsServices.Create(_AccountDto);

            }
            finally
            {
                Isloading = false;
                _TabService.CloseTab(_TabService.ActiveTab.Id);
                _TabService.OpenTab("شجره الحسابات", typeof(AccountTreeIndex.AccountTreeIndex));
            }
        }

        protected async Task Edit()
        {
            _AccountDto = await _AccountsServices.SetUpAdding(ParentId, Id);
        }

        protected void ChangeAccountType()
        {
            switch (_AccountDto.IsMainAccount)
            {
                case 1: _AccountDto.Code = _AccountDto.Code;
                    break;

                case 2: _AccountDto.Code = _AccountDto.Code;
                     break;

                 default: _AccountDto.Code = _AccountDto.Code;
                    break;
            }
        }
    }
}
