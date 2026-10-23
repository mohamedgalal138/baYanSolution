using baYan.Components.Layout.Tabs;
using baYan.Pages.Client.AddClients;
using baYan.IServices.Clients;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.clientPayment.AddClientPayment;

namespace baYan.Pages.Client.ViewClients
{
    public class ViewClientBase : ComponentBase
    {
        [Inject] protected IClientServices _ClientService { get; set; } = default!;
        [Inject] protected TabService TabService { get; set; } = default!;
        protected bool Loading { get; set; } 
        protected string ActiveSubTab { get; set; } = "Summary";
        protected Profile ClientProfile { get; set; } = new Profile();
        protected List<ClientOrSupplierInvoicesDto> ClientInvoices { get; set; } = new();
        protected List<ClientRefundsDto> ClientRefunds { get; set; } = new();
        protected List<ClientPaymentsDto> ClientPayments { get; set; } = new();

        [Parameter] public int ClientId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            ActiveSubTab = "Summary";
            await LoadClientProfile();
        }

        protected async Task LoadClientProfile()
        {
            Loading = true;

            try
            {
                    ClientProfile = await _ClientService.GetClientProfile(ClientId);

            }
            finally
            {
                    Loading = false;
            }
            

        }

        protected async Task GetInvoice()
        {
            ClientInvoices = await _ClientService.GetClientInvoices(ClientProfile.Id , false);
        }

        protected async Task GetRefunds()
        {
            ClientRefunds = await _ClientService.GetClientRefunds(ClientProfile.Id);
        }

        protected async Task GetPayments()
        {
            ClientPayments = await _ClientService.GetClientPayments(ClientProfile.Id);
        }

        protected async Task GetTransaction()
        {
            await Task.CompletedTask;

        }

        protected async Task SwitchSubTab(string tabName)
        {
            ActiveSubTab = tabName;

            switch (tabName)
            {
                case "Summary":
                  await LoadClientProfile();
                    break;

                case "Invoices":
                    await GetInvoice();
                    break;

                case "Refunds":
                    await GetRefunds();
                    break;

                case "Payments":
                    await GetPayments();
                break;

                case "Transactions":
                    await GetTransaction();
                break;

                default:
                   await LoadClientProfile();
                    break;
            }
        }

        protected async Task EditClient()
        {
           var model =   await _ClientService.GetbyId(ClientId);
            TabService.CloseTab(TabService.ActiveTab.Id);
           TabService.OpenSelf($"تعديل  : {ClientProfile.Name}", typeof(AddClient), new Dictionary<string, object>() { { "Model", model } });
        } 

        protected void AddInvoice()
        {
            TabService.OpenTab("انشاء فاتورة", typeof(AddInvoice), new Dictionary<string, object>() { {"ClientId" , ClientProfile.Id } , { "ClientName", ClientProfile.Name } });
        }
        
        protected void AddPayment()
        {
            TabService.OpenTab("اضافه مدفوعات للعملاء", typeof(AddClientsPayments), new Dictionary<string, object> { {"ClientId" , ClientProfile.Id } });
        }

    }
}
