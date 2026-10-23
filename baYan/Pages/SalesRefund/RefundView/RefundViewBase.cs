using baYan.Components.Layout.Tabs;
using baYan.IServices.SalesRefund;
using Microsoft.AspNetCore.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.SalesRefund.RefundView
{
    public class RefundViewBase : ComponentBase
    {
        [Inject] protected ISalesRefundServices RefundServices { get; set; } = default!;
        [Inject] protected TabService TabService { get; set; } = default!;


        protected RefundViewDto? _Model { get; set; } = new();

        [Parameter] public int Id { get; set; }
        protected bool Isloading { get; set; }


        protected override async Task OnInitializedAsync()
        {
            Isloading = true;
            await GetRefund();

            Isloading = false;
        }

        protected async Task GetRefund()
        {
            _Model = await RefundServices.ViewRefund(Id);
            if(_Model == null)
            {
                Application.Current.MainPage.DisplayAlert("خطا", " لا يوجد مرتجع بهذا \n الرقم حدث خطا ما اثناء التحميل", "موافق");
            }



        }

    }
}
