using baYan.Components.Layout.Tabs;
using baYan.IServices.Products;
using baYan.ViewModel;
using Microsoft.AspNetCore.Components;
using MiniExcelLibs;


namespace baYan.Pages.Products.ProductIndex
{
    public class ProductIndexBase : ComponentBase
    {
        [Inject] protected IProductsServices _productsServices { get; set; } = default!;
        [Inject] protected TabService _TabService { get; set; } = default!;

        protected PageResponse<ProductIndexDto>? Response { get; set; }

        protected bool Isloading { get; set; }

        protected string? Search {  get; set; }

   
        protected override async Task OnInitializedAsync()
        {
            await GetAll();

        }

        protected async Task<PageResponse<ProductIndexDto>> GetAll()
        {
            Isloading = true;
             Response = await _productsServices.GetAll(Search, 1);
            Isloading = false;

            return Response;
        }
    
        protected async Task Reset()
        {
            Search = null;
            await GetAll();
        }

        protected async Task Next()
        {

        }

        protected async Task Previce()
        {

        }

        protected async Task ExportExcel()
        {
            var data = Response.model;

            // 2. تحديد مسار الحفظ المباشر داخل الجهاز (Windows/Android/iOS)
            string fileName = $"Export_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            string filePath = Path.Combine(FileSystem.AppDataDirectory, fileName);


            // 3. التصدير بأمر واحد فقط!
            await MiniExcel.SaveAsAsync(filePath, data);

            // 4. فتح/مشاركة الملف للمستخدم باستخدام MAUI Share
            await Launcher.Default.OpenAsync(new OpenFileRequest
            {
                Title = "تصدير ملف إكسيل",
                File = new ReadOnlyFile(filePath)
            });
        }
    }

}
