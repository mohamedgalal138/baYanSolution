using baYan.Components.Layout.Tabs;
using baYan.IServices.Suppliers;
using baYan.Services.Suppliers;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.UI.Composition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.ApplicationModel.Activation;

namespace baYan.Pages.Supplier.SupplierIndex
{
    public class SupplierIndexBase : ComponentBase
    {

        protected PageResponse<SupplierIndexDto> _Response = new();

        [Inject] protected ISupplierServices _SupplierService { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;
        [Parameter] public string? Message { get; set; }
        protected SupplierIndexDto? SelectedSupplier { get; set; }

        protected int? SupplierId { get; set; }
        protected string? Name { get; set; }
        protected int? InvoiceId { get; set; } 
        protected bool IsLoading { get; set; }
        protected bool ShowMessage {  get; set; }

        protected override async Task OnInitializedAsync()
        {
            if (!string.IsNullOrEmpty(Message))
            {
                ShowMessage = true;
                _ = HideMessageAfterDelayAsync();
            }

            await LoadData();
        }

        protected async Task LoadData()
        {
            try
            {
                IsLoading = true;
                _Response = await _SupplierService.Getall(Name, InvoiceId , SupplierId);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task HideMessageAfterDelayAsync()
        {
            await Task.Delay(1500); // انتظار 1500 مللي ثانية (ثانية ونص)
            ShowMessage = false;   // إخفاء الرسالة
            StateHasChanged();     // 💡 مهم جداً: إجبار Blazor لإعادة رسم الشاشة وإخفاء الـ Div
        }

        protected async Task<IEnumerable<SupplierIndexDto>> SearchSupplier(string value, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
            {
                return Enumerable.Empty<SupplierIndexDto>();
            }

            return await _SupplierService.GetToSelect(value, cancellationToken);

        }

        protected void OnSupplierSelected(SupplierIndexDto? dto)
        {
            SelectedSupplier = dto;

            if (SelectedSupplier != null)
            {
                SupplierId = SelectedSupplier.Id;

            }
            else
            {
                SupplierId = null;
            }

        }

        protected async Task Reset()
        {
            InvoiceId = null;
            Name = null;
            SelectedSupplier = null;
            SupplierId = null;

            await LoadData();
        }



    }
}
