using baYan.Components.Layout.Tabs;
using baYan.Pages.Purchase.AddPurchase;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.IServices.Purchases;
using baYan.IServices.Suppliers;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using baYan.Pages.Purchase.ViewPurchase;

namespace baYan.Pages.Purchase.IndexPurchase
{
    public class PurchaseIndexBase : ComponentBase
    {
        protected PageResponse<PurchaseIndexDto> _Model { get; set; } = new();
        protected SupplierIndexDto? _Supplier { get; set; }
        [Inject] protected IPurchaseServices _PurchaseServices { get; set; } = default!;
        [Inject] protected ISupplierServices _SupplierServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;
        protected bool IsLoading {  get; set; }
        protected int? SupplierId { get; set; }
        protected DateTime? Date {  get; set; }
        protected int? PurchaseId { get; set; }


        protected override async Task OnInitializedAsync()
        {
            await LoadDate();
        }

        protected async Task LoadDate()
        {
            try
            {
                IsLoading = true;
                _Model = await _PurchaseServices.GetAll( PurchaseId , Date , SupplierId);
            }
            catch
            {

            }
            finally
            {
                IsLoading = false;
            }
        }

        protected async Task<IEnumerable<SupplierIndexDto>>SearchSupplier(string value , CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
            {
                return Enumerable.Empty<SupplierIndexDto>();
            }

            return   await _SupplierServices.GetToSelect(value , cancellationToken);

        }

        protected void OnSupplierSelected(SupplierIndexDto? dto)
        {
            _Supplier = dto;
            
            if(_Supplier != null)
            {
                SupplierId = _Supplier.Id;

            }
            else
            {
                SupplierId = null;
            }

        }

        protected async Task Reset()
        {
            SupplierId = null;
            PurchaseId = null;
            Date = null;

            await LoadDate();
        }

        protected void ViewPurchase(int Id)
        {
            _TabService.OpenTab($"فاتورة مشتريات رقم {Id}", typeof(ViewPurchases), new Dictionary<string, object> { {"Id" , Id } });
        }

    }
}
