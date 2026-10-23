using baYan.Components.Layout.Tabs;
using baYan.Pages.Supplier.SupplierIndex;
using baYan.IServices.SupplierPayments;
using baYan.IServices.Suppliers;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.SupplierPayment.SupplierPaymentIndex
{
    public class SupplierPaymentsIndexBase : ComponentBase
    {
        protected PageResponse<SupplierPaymentsIndexDto> _respone { get; set; } = new();
        [Inject] protected TabService _TabService { get; set; } = default!;
        [Inject] protected ISupplierPaymentsServices _PaymentsServices { get; set; } = default!;
        [Inject] protected ISupplierServices _SupplierServices { get; set; } = default!;
        protected SupplierIndexDto? SelectedSupplier { get; set; } = new();

        protected bool IsLoading { get; set; }
        protected DateTime? Date {  get; set; }
        protected int? PaymentId { get; set; }
        protected int? InvoiceId { get; set; }
        protected int? SupplierId { get; set; } 

        protected override async Task OnInitializedAsync()
        {
            await LoadData();
        }

        protected async Task LoadData()
        {
            try
            {
                IsLoading = true;

                _respone = await _PaymentsServices.GetAll( Date , PaymentId , InvoiceId , SupplierId);
            }
            finally
            {
                IsLoading = false;
            }

        }

        protected async Task<IEnumerable<SupplierIndexDto>>SearchSupplier(string value , CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(value))
                return Enumerable.Empty<SupplierIndexDto>();


            return await _SupplierServices.GetToSelect(value, cancellationToken);
        }

        protected void OnValueChanged(SupplierIndexDto? dto )
        {
            SelectedSupplier = dto;

            if(SelectedSupplier != null)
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
            Date = null;
            PaymentId = null;
            InvoiceId = null;
            SelectedSupplier = null;
            SupplierId = null;
            await LoadData();
        }

    }
}
