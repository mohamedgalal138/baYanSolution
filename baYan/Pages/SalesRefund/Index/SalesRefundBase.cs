using baYan.Components.Layout.Tabs;
using baYan.IServices.Clients;
using baYan.IServices.SalesRefund;
using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.SalesRefund.RefundView;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;


namespace baYan.Pages.SalesRefund.Index
{
    public class SalesRefundBase : ComponentBase
    {
        protected PageResponse<SalesRefundIndexDto> _Response { get; set; } = new();

        [Inject] protected TabService _TabService {  get; set; } = default!;
        [Inject] protected ISalesRefundServices _RefundServices { get; set; } = default!;
        [Inject] protected IClientServices _ClientServices { get; set; } = default!;



        protected ClientAutoComplateDto? _SelectedClient { get; set; }

        protected bool Isloading { get; set; }
        protected int? Id { get; set; }
        protected int? ClientId { get; set; }
        protected DateTime? Date {  get; set; }


        protected override async Task OnInitializedAsync()
        {
            Isloading = true;
            await LoadData();
            Isloading = false;
        }

        protected async Task LoadData()
        {
            _Response = await _RefundServices.GetAll(Id , ClientId , Date);
        }

        protected async Task<IEnumerable<ClientAutoComplateDto?>> SearchClients(string value, CancellationToken token = default)
        {
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<ClientAutoComplateDto>();

            return await _ClientServices.GetClientList(value);


        }

        protected void OnClientSelected(ClientAutoComplateDto? client)
        {
            _SelectedClient = client;
            if (_SelectedClient != null)
            {
                ClientId = _SelectedClient.Id;
            }
            else
            {
                _SelectedClient = null;
            }

        }


        protected void ViewRefund(int Id)
        {
            _TabService.OpenTab($"مرتجع مبيعات رقم {Id}" , typeof(SalesRefundView) , new Dictionary<string, object> { {  "Id", Id } } );
        }
    }
}
