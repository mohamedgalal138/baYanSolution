using baYan.Components.Layout.Tabs;
using baYan.Pages.Invoice.AddInvoices;
using baYan.IServices.Clients;
using baYan.IServices.Invoices;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using baYan.Pages.Invoice.viewInvoices;


namespace baYan.Pages.Invoice.InvoicesIndex
{
    public class InvoiceIndexBase : ComponentBase
    {
        protected PageResponse<InvoiceIndexDto> _Response = new PageResponse<InvoiceIndexDto>();


        [Inject] protected TabService TabService { get; set; } = default!;
        [Inject] protected IInvoiceServices _InvoiceServices { get; set; } = default!; 
        [Inject] protected IClientServices _ClientServices { get; set; } = default!;


        protected ClientAutoComplateDto? _SelectedClient {  get; set; }
        protected int? _ClientId { get; set; }
        protected int? _InvoiceId { get; set; }
        protected DateTime? _Date { get; set; } 

        protected bool Isloading { get; set; } = true;

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }

        protected async Task LoadData()
        {
            try
            {
                Isloading = true;
                _Response = await _InvoiceServices.GetAll(_ClientId, _InvoiceId, _Date);

            }
            catch (Exception)
            {
                
            }
            finally
            {
                Isloading = false;
            }
        }

        protected async Task<IEnumerable<ClientAutoComplateDto?>> SearchClients(string value, CancellationToken token = default)
        {
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<ClientAutoComplateDto>();

            return await _ClientServices.GetClientList(value);


        }

        protected async Task OnClientSelected(ClientAutoComplateDto? client)
        {
            _SelectedClient = client;
            if (_SelectedClient != null)
            {
                _ClientId= _SelectedClient.Id;
            }
            else
            {
                _SelectedClient = null;
            }

            await Task.CompletedTask;
        }

        protected async Task Clear()
        {
            _ClientId = null;
            _InvoiceId = null;
            _Date = null;
            _SelectedClient = null;
            await LoadData();
        }

        protected void ViewInvoice(int Id)
        {
             TabService.OpenTab($"فاتوره مبيعات رقم {Id}", typeof(ViewInvoice) , new Dictionary<string, object> { { "Id" , Id} });
        }

    }
}
