using baYan.Components.Layout.Tabs;
using baYan.IServices.Purchases;
using baYan.Services.PdfServices;
using Microsoft.AspNetCore.Components;
using QuestPDF.Fluent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Pages.Purchase.ViewPurchase
{
    public class ViewPurchaseBase : ComponentBase
    {

        protected ViewPurchaseDto? _Model = new ViewPurchaseDto();
        [Inject] protected IPurchaseServices _PurchaseServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;

        [Parameter]
        public int Id { get; set; }
        protected bool IsLoading { get; set; }
        protected string Message { get; set; } = string.Empty;

        override protected async Task OnInitializedAsync()
        {
            await LoadData();
        }

        protected async Task LoadData()
        {
            _Model = await _PurchaseServices.PurchaseView(Id);
        }

        protected async Task Pdf()
        {
            try
            {
                IsLoading = true;

                var purchasePdf = new PurchasePdf(_Model);

                var pdf = purchasePdf.GeneratePdf();
                string _TimeSpan = DateTime.Now.ToString("mmss");
                string fileName = $"فاتورة رقم {_Model.Id}_{_TimeSpan}.pdf";
                string filePath = Path.Combine(FileSystem.CacheDirectory, fileName);

                await File.WriteAllBytesAsync(filePath, pdf);

                await Launcher.Default.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(filePath)


                });

                IsLoading = false;
            }
            catch(IOException)
            {
                //if (Application.Current?.Windows[0].Page != null)
                //{
                //    await Application.Current.Windows[0].Page.DisplayAlert(
                //        "تنبيه",
                //        "ملف الفاتورة مفتوح حالياً في برنامج آخر. برجاء إغلاقه أولاً ثم إعادة المحاولة.",
                //        "موافق"
                //    );

                //    Message = "حدث خطا ما .. ";
                //}
            }
            finally
            {
                IsLoading = false;
            }
        }




    }
}
