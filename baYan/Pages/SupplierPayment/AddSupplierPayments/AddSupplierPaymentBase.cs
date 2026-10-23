using baYan.Components.Layout.Tabs;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.Pages.SupplierPayment.SupplierPaymentIndex;
using baYan.IServices.PayMethod;
using baYan.IServices.Purchases;
using baYan.IServices.SupplierPayments;
using baYan.IServices.Suppliers;
using baYan.IServices.Treasuries;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;

namespace baYan.Pages.SupplierPayment.AddSupplierPayments
{
    public class AddSupplierPaymentBase : ComponentBase
    {
        protected AddSupplierPaymentDto _Model { get; set; } = new();
        protected SupplierIndexDto? _SelectedSupplier { get; set; } 
        protected List<SupplierInvoicesDto>? _Invoices { get; set; } = new(); 
        protected SupplierInvoicesDto? _SelectedInvoices { get; set; }
        protected List<LookUpDTO> Treasuries { get; set; } = new();
        protected List<LookUpDTO> PayMethods { get; set; } = new();

        [Inject] protected ISupplierPaymentsServices _PaymentsServices { get; set; } = default!;
        [Inject] protected IPayMethodServices _PayMethodServices { get; set; } = default!;
        [Inject] protected ITreasuriesServices _TreasuryServices { get; set; } = default!;
        [Inject] protected TabService _TabService {  get; set; } = default!;
        [Inject] protected ISupplierServices _SupplierServices {  get; set; } = default!;
        [Inject] protected IPurchaseServices _PurchaseServices { get; set; } = default!;

        protected bool IsLoading { get; set; }
        protected bool ShowInvoiceList { get; set; }
        [Parameter] public int? InvoiceId { get; set; }
        [Parameter] public int? SupplierId { get; set; }

        protected override async Task OnInitializedAsync()
        {
            IsLoading = true;

            Treasuries = await _TreasuryServices.GetTreasriesLookUp();

            PayMethods =  await _PayMethodServices.GetLookUps();


            _SelectedSupplier = null;
            _SelectedInvoices = null;
            _Model.Treasury = null;
            _Model.PayMethod = null;

            IsLoading = false;
        }

        protected async Task<IEnumerable<SupplierIndexDto>> SearchSupplier(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<SupplierIndexDto>();


            return await _SupplierServices.GetToSelect(value, cancellationToken);
        }

        protected async Task OnValueChanged(SupplierIndexDto? dto)
        {
            _SelectedSupplier = dto;

            _SelectedInvoices = null;
            _Model.InvoiceId = null;

            if (_SelectedSupplier != null)
            {
                SupplierId = _SelectedSupplier.Id;
                _Model.SupplierId = SupplierId.Value;
                _Invoices = await GetSupplierInvoices();
            }
            else
            {
                SupplierId = null;
                _Invoices = new List<SupplierInvoicesDto>();
            }
        }

        protected void OnInvoiceSelected(SupplierInvoicesDto? invoice)
        {
            _SelectedInvoices = invoice;

            if(invoice != null)
            {
                _Model.InvoiceId = invoice.Id;
                _Model.Amount = invoice.Total;
            }
            else
            {
                _Model.InvoiceId = null;
            }
            

        }

        protected async Task<List<SupplierInvoicesDto>?> GetSupplierInvoices()
        {
            if (_SelectedSupplier == null) return new List<SupplierInvoicesDto>();

          return  _Invoices = await _SupplierServices.GetInvoices(_SelectedSupplier.Id);

        }

        protected async Task<IEnumerable<SupplierInvoicesDto>> SearchInvoices(string value , CancellationToken cancellationToken)
        {
            if(_SelectedSupplier == null || _Invoices == null || !_Invoices.Any())
            {
                return Enumerable.Empty<SupplierInvoicesDto>();
            } 

            
            if (string.IsNullOrEmpty(value))
            {
                return _Invoices.Take(10).ToList();

            }


            if (int.TryParse(value , out var Id))
            {
                return _Invoices.Where(e => e.Id == Id).ToList();

            }
            await Task.CompletedTask;
            return Enumerable.Empty<SupplierInvoicesDto>();


        }

        protected void ResetForm()
        {
            ShowInvoiceList = false;

            _SelectedSupplier = null;
            _SelectedInvoices = null;
            _Model = new AddSupplierPaymentDto();
        }

        protected async Task Save()
        {
            IsLoading = true;
            var respons = await _PaymentsServices.Create(_Model);
            if(!respons.IsSucces)
            {
                await Application.Current.MainPage.DisplayAlert("خطا", "حدث خطا ما ...", "مواقق");
                IsLoading = false;
            }
            else
            {
                IsLoading = false;
                _TabService.OpenSelf("مدفوعات الموردين", typeof(SupplierPaymentsIndex));

            }
        }
    }
}
