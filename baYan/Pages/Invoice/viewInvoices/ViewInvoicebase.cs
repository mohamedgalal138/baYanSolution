using baYan.Components.Layout.Tabs;
using baYan.IServices.Invoices;
using baYan.Pages.clientPayment.AddClientPayment;
using baYan.Pages.Invoice.AddInvoices;
using baYan.Pages.SalesRefund.Add;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Invoice.viewInvoices
{
    public partial class InvoiceDetails : ComponentBase
    {
        [Inject] protected IInvoiceServices InvoiceServices { get; set; } = default!;
        [Inject] protected TabService _tabService { get; set; } = default!;

        [Parameter] public int Id { get; set; }


        protected bool IsLoading {  get; set; }

        protected string ActiveTab = "Invoice";

        protected InvoiceViewDto? _Invoice = new();

        protected List<PaymentDto> Payments = [];

        protected List<RefundDto> Refunds = [];

        protected async Task LoadInvoice()
        {
            try
            {
                IsLoading = true;
                _Invoice = await InvoiceServices.GetInvoiceView(Id);

            }
            finally
            {
               IsLoading = false;
            }


        }

        protected async Task<AddInvoiceDto> MapInvoiceCreated()
        {
            var model = new AddInvoiceDto();
            if (_Invoice != null)
            {
                model  = new AddInvoiceDto
                {
                    ClientId = _Invoice.ClientId,
                    Date = _Invoice.Date,
                    Discount = _Invoice.Discount,
                    Id = _Invoice.InvoiceId,
                    Transfer = _Invoice.Transfer,
                    Products = _Invoice.Products,
                    ClientName = _Invoice.ClientName,
                   

                };
            }

            return model;

        }


        protected override async Task OnInitializedAsync()
        {
            await LoadInvoice();

        }

        protected void ChangeTab(string tab)
        {
            ActiveTab = tab;
        }

        protected async Task LoadPayments()
        {
            ActiveTab = "Payments";

            if (Payments.Count > 0)
                return;

          
        }

        protected async Task LoadRefunds()
        {
            ActiveTab = "Refunds";

            if (Refunds.Count > 0)
                return;

          
        }

        protected string GetTabClass(string tab)
        {
            return ActiveTab == tab
                ? "px-6 py-3 bg-white border border-red-300 border-b-white font-semibold"
                : "px-6 py-3 text-red-600";
        }

        protected void CreateRefund()
        {
            _tabService.OpenSelf($"انشاء مرتجع من فاتوره {_Invoice.InvoiceId}", typeof(AddSalesRefund), new Dictionary<string, object> { { "Id", _Invoice.InvoiceId } });
        }

        protected void Edit()
        {
            _tabService.OpenSelf($"تعديل فاتوره مبيعات رقم {_Invoice.InvoiceId}", typeof(AddInvoice), new Dictionary<string, object> { {"Id" ,_Invoice.InvoiceId  } });
        }

        protected void AddPayment()
        {
            _tabService.OpenSelf("اضافه مدفوعات للعملاء", typeof(AddClientsPayments)
                ,new Dictionary<string, object> { {"ClientId" ,_Invoice.ClientId  } ,{"InvoiceId" , _Invoice.InvoiceId  } });
        }

        protected void Delete()
        {

        }

        protected void CreatePDF()
        {

        }

    }

}
