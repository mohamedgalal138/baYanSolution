using baYan.Components.Layout.Tabs;
using baYan.Pages.Client.AddClients;
using baYan.Pages.Client.ClientsIndex;
using baYan.Pages.Client.ViewClients;
using baYan.IServices.Clients;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using baYan.Pages.JournalEntries.AddJournalEntry;
using baYan.IServices.AccountsTree;
using System.Collections;

namespace baYan.Pages.Client
{
    public class AddClientBase : ComponentBase
    {
        [Inject] protected  IClientServices _clientServices { get; set; } = default!;
        [Inject] protected IAccountsTreeServices _accountsServices { get; set; } = default!;
        [Inject] protected TabService _tabService { get; set; } = default!;

        [Parameter] public AddClientDto Model { get; set; } = new AddClientDto();
        protected List<AccountLookupDto> RelatedAccount { get; set; } = new List<AccountLookupDto>();
        protected AccountLookupDto? SelectedAccount { get; set; } = new AccountLookupDto();


        protected bool IsProcessing  = false;



        protected override void OnInitialized()
        {
            if(Model == null)
            {
                Model = new AddClientDto();
            }

            if (Model.phoneNos == null)
            {
                Model.phoneNos = new List<PhoneNumber>();
            }

            if (!Model.phoneNos.Any())
            {
                Model.phoneNos.Add(new PhoneNumber());
            }
                
        }

        protected void AddLine()
        {
            Model.phoneNos.Add(new PhoneNumber());
        }

        protected void RemoveLine(PhoneNumber item)
        {
            Model.phoneNos.Remove(item);
        }

        protected async Task<IEnumerable<AccountLookupDto>> SearchAccounts(string searchText , CancellationToken token)
        {
            if (string.IsNullOrWhiteSpace(searchText))
                    return Enumerable.Empty<AccountLookupDto>();

            RelatedAccount =  await _accountsServices.GetAccountsLookup(searchText ,token );
            return RelatedAccount;
        }

        protected void OnAccountSelected(AccountLookupDto? account)
        {
            if(account != null)
            {
                SelectedAccount = account;
                Model.AccountId = account.Id;
            }
            else
            {
                SelectedAccount = null;
            }


        }

        protected async Task HandleValidSubmit()
        {
                IsProcessing = true;
                StateHasChanged();
                try
                {
                    if (!Model.id.HasValue)
                    {
                        var result = await _clientServices.AddClient(Model);
                        _tabService.CloseTab(_tabService.ActiveTab.Id);
                        _tabService.OpenSelf("اداره العملاء", typeof(ClientIndex), new Dictionary<string, object> { { "Result", result } });
                    }
                    else
                    {
                         var ModelId = await _clientServices.EditClient(Model);
                        _tabService.CloseTab(_tabService.ActiveTab.Id);
                        _tabService.OpenSelf($"عميل : {Model.Name}", typeof(ViewClient), new Dictionary<string, object>() { { "ClientId", ModelId } });

                    }


                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(ex.Message);
                }
                finally
                {
                    IsProcessing = false;
                    StateHasChanged();
                }

        }


    }
}
