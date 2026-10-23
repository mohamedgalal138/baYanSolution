using baYan.Components.Layout.Tabs;
using baYan.IServices.ClientPayments;
using baYan.IServices.Clients;
using baYan.IServices.PayMethod;
using baYan.IServices.Treasuries;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;


namespace baYan.Pages.clientPayment.AddClientPayment
{
    public class AddClientPaymentBase : ComponentBase
    {
        protected EditContext _Form  = default!;
        [Inject] protected IClientPaymentServices _PaymentServices { get; set; } = default!;
        [Inject] protected IClientServices _ClientServices { get; set; } = default!;
        [Inject] protected IPayMethodServices _PayMethodServices { get; set; } = default!;
        [Inject] protected ITreasuriesServices _TreasuryServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;

        protected AddClientPaymentDto dto { get; set; } = new();
        protected List<LookUpDTO> PayMethods { get; set; } = new();
        protected List<LookUpDTO> Treasuries { get; set; } = new();
        protected ClientAutoComplateDto? _SelectedClient { get; set; }
        protected LookUpDTO? _selectedPayMethod { get; set; } 
        protected LookUpDTO? _selectedTreasury { get; set; } 
        protected List<ClientOrSupplierInvoicesDto> Invoices {  get; set; } = new();
        protected ClientOrSupplierInvoicesDto? _SelectedInvoice { get; set; }


        // اضافه عمليه دفع على عميل محدد
        [Parameter] public int? ClientId { get; set; }

        // اضافه عمليه دفع على فاتورة محددة
        [Parameter] public int? InvoiceId { get; set; }

        // للتعديل
        [Parameter] public int Id { get; set; }

        protected bool Isloading { get; set; }
        protected bool ShowInvoiceList {  get; set; }

        protected override async Task OnInitializedAsync()
        {
            Isloading = true;

            _Form = new EditContext(dto);

            if(ClientId.HasValue)
            {
                _SelectedClient = await _ClientServices.GetbyId(ClientId.Value, true);
                if(_SelectedClient != null)
                dto.ClientId = _SelectedClient.Id;


                if (InvoiceId.HasValue)
                {
                    ShowInvoiceList = true;
                    Invoices = await _ClientServices.GetClientInvoices(dto.ClientId, true);

                    _SelectedInvoice = Invoices.FirstOrDefault(e => e.Id == InvoiceId.Value);

                    if(_SelectedInvoice != null)
                    {
                        dto.Amount = _SelectedInvoice.Outstanding;
                        dto.InvoiceId = _SelectedInvoice.Id;
                    }

                }
            }
            

            await LoadPayMethod();
            await LoadTreasuries();
            Isloading = false;
        }

        protected async Task LoadPayMethod()
        {
            PayMethods = await _PayMethodServices.GetLookUps();
        }

        protected async Task LoadTreasuries()
        {
            Treasuries = await _TreasuryServices.GetTreasriesLookUp();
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
                dto.ClientId = _SelectedClient.Id;
                Invoices = await _ClientServices.GetClientInvoices(dto.ClientId, true);
            }
            else
            {
                _SelectedClient = null;
                _SelectedInvoice = null;
                dto.Amount = 0;
            }

        }

        protected async Task<IEnumerable<ClientOrSupplierInvoicesDto>> SearchInvoices(string value, CancellationToken cancellationToken)
        {
            if (_SelectedClient == null || Invoices == null || !Invoices.Any())
                return Enumerable.Empty<ClientOrSupplierInvoicesDto>();
            
            if (string.IsNullOrEmpty(value))
                return Invoices.Take(10).ToList();

            if (int.TryParse(value, out var Id))
            {
                return Invoices.Where(e => e.Id == Id).ToList();

            }

            await Task.CompletedTask;
            return Enumerable.Empty<ClientOrSupplierInvoicesDto>();

        }

        protected void OnInvoiceSelected(ClientOrSupplierInvoicesDto? invoice)
        {
            _SelectedInvoice = invoice;

            if (invoice != null)
            {
                dto.InvoiceId = invoice.Id;
                dto.Amount = invoice.Outstanding;
            }
            else
            {
                dto.InvoiceId = null;
                dto.Amount = 0;
            }
        }

        protected void OnPaymethodSelected(LookUpDTO? selected)
        {
            if(selected!= null)
            {
                _selectedPayMethod = selected;
                dto.PaymethodId = _selectedPayMethod.Id;
            }
            else
            {
                _selectedPayMethod = null;
            }
            
        }

        protected void OnTreasurySelected(LookUpDTO? selected)
        {
            if (selected != null)
            {
                _selectedTreasury = selected;
                dto.TreasuryId = _selectedTreasury.Id;
            }
            else
            {
                _selectedTreasury = null;
            }

        }

        protected void ResetForm()
        {
            _selectedPayMethod = null;
            _selectedTreasury = null;
            _SelectedClient = null;
            _SelectedInvoice = null;

            dto = new AddClientPaymentDto();
            _Form = new EditContext(dto);
        }

        protected async Task Save()
        {
            Isloading = true;

            if (_Form.Validate())
            {
                var id = await _PaymentServices.Create(dto);
                if (id == 0) Application.Current.MainPage.DisplayAlert("", "", "");
                Isloading = false;


                _TabService.CloseTab(_TabService.ActiveTab.Id);


            }
            else
            {
                Isloading = false;
            }


        }

    }
}
