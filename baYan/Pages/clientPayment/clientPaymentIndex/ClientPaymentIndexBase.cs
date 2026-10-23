using baYan.Pages.Invoice.AddInvoices;
using baYan.IServices.ClientPayments;
using baYan.IServices.Clients;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using baYan.Components.Layout.Tabs;

namespace baYan.Pages.clientPayment.clientPaymentIndex
{
    public class ClientPaymentIndexBase : ComponentBase
    {

        [Inject] protected IClientPaymentServices _PaymentService { get; set; } = default!;
        [Inject] protected IClientServices _ClientService { get; set; } = default!;
        [Inject] protected TabService TabService { get; set; } = default!;
        protected PageResponse<ClientPaymentIndexDto> _Model { get; set; } = new PageResponse<ClientPaymentIndexDto>();
        protected ClientAutoComplateDto? SelectedClient { get; set; } 
        protected int? ClientId { get; set; }
        protected int? InvoiceId { get; set; }
        protected DateTime? Date { get; set; } 
        protected int? PaymentId { get; set; }
        protected bool IsLoading { get; set; } 

        protected override async Task OnInitializedAsync()
        {
            await GetAllPayments();
        }

        protected async Task GetAllPayments()
        {
            try
            {
                IsLoading = true;
                _Model = await _PaymentService.GetClientPaymentsAsync(ClientId, InvoiceId, Date, PaymentId);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching payments: {ex.Message}");
                _Model = new PageResponse<ClientPaymentIndexDto>();
            }
            finally
            {
                IsLoading = false;
                StateHasChanged(); // ضمان إعادة رسم الصفحة بعد انتهاء التحميل
            }
        }

        protected async Task ResetSearch()
        {
            ClientId = null;
            InvoiceId = null;
            Date = null;
            SelectedClient = null;
            PaymentId = null;
            await GetAllPayments();
        }
        

        protected void OnClientSelected(ClientAutoComplateDto? client)
        {
            SelectedClient = client;
            ClientId = client?.Id;
        }


    }
}
