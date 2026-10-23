using baYan.Components.Layout.Tabs;
using baYan.IServices.Clients;
using baYan.Pages.Client.ViewClients;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;



namespace baYan.Pages.Client.ClientsIndex
{
    public class ClientIndexBase : ComponentBase
    {
        [Inject] protected IClientServices ClientService { get; set; } = default!;

        [Inject] protected TabService TabService { get; set; } = default!;

        protected bool Loading;

        protected int? ClientId {  get; set; }

        protected ClientAutoComplateDto? SelectedClient {  get; set; }

        [Parameter] public string Result { get; set; } = string.Empty;

        protected PageResponse<GetAllClientsDto> Response { get; set; } = new PageResponse<GetAllClientsDto>();

        protected override async Task OnInitializedAsync()
        {
            Loading = true;
            await LoadClients();
            Loading = false;
        }

        protected async Task LoadClients()
        {
           Response = await ClientService.GetAllCliets(ClientId);            
        }

        protected async Task Clear()
        {
            SelectedClient = null;
            ClientId = null;

            await LoadClients();
        }

        protected void GetClientProfile(int Id , string Name)
        {
            TabService.OpenTab($"عميل :  {Name}", typeof(ViewClient), new() { { "ClientId", Id } });
        }

        protected async Task OnClientSelected(ClientAutoComplateDto? Selected)
        {
            if(Selected != null)
            {
                SelectedClient = Selected;
                ClientId = SelectedClient.Id;

                await LoadClients();
            }
        }
        
    }
}
