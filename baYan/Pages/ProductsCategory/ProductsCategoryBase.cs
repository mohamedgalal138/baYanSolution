using baYan.IServices.ProductsCategory;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MiniExcelLibs;
using MudBlazor;


namespace baYan.Pages.ProductsCategory
{
    public class ProductsCategoryBase : ComponentBase
    {
        [Inject] protected IJSRuntime JS { get; set; } = default!;
        [Inject] protected IProductsCategoryServices ProductsCategory { get; set; } = default!;

        protected string SearchText = string.Empty;

        protected bool OpenAddModal { get; set; }
        protected bool OpenAddSubCategory { get; set; }
        protected bool _IsFaliure { get; set; }

        protected string Massege { get; set; } = string.Empty;

        protected List<ProductCategoryDto> Categories { get; set; } = new();

        protected AddProductCategoryDto? AddModel { get; set; } = new();

        protected AddSubCategoryDto AddSubModel { get; set; } = new();

        protected override async Task OnInitializedAsync()
        {
            await LoadDate();
        }

        protected async Task LoadDate()
        {
            Categories = await ProductsCategory.GetAll();

        }

        protected IEnumerable<ProductCategoryDto> FilteredCategories
        {
            get
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return Categories;

                return Categories.Where(x =>
                    x.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                    ||
                    x.SubCategories.Any(s =>
                        s.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));
            }
        }

        protected void ToggleCategory(ProductCategoryDto category) =>
            category.IsExpanded = !category.IsExpanded;
        
        protected void OpenCloseModal() => OpenAddModal = !OpenAddModal;

        protected void CloseModal()
        {
            AddModel = new(); 
            OpenAddModal = false;
            _IsFaliure = false;
            Massege = string.Empty;
        }

        protected async Task AddCategory()
        {
           var flag = await ProductsCategory.Create(AddModel);
            if (flag)
            {
                await LoadDate();
                AddModel = new();
                OpenCloseModal();

            }
            else
            {
                _IsFaliure = true;
                 Massege = "هذا التصنيف موجود بالفعل";
            }


        }

        protected async Task EditMainCategory(int Id)
        {
            AddModel = await ProductsCategory.GetbyId(Id);

            if(AddModel != null)
                OpenCloseModal();
        }

        protected void OpenSubModal(int CategoryId)
        {
            AddSubModel = new AddSubCategoryDto
            {
                CategoryId = CategoryId,
            };

            OpenAddSubCategory = true;
        }

        protected void CloseSubModal()
        {
            AddSubModel = new();
            OpenAddSubCategory = false;
            _IsFaliure = false;

        }

        protected async Task AddSubCategory()
        {
            var Result = await ProductsCategory.CreateSubCategory(AddSubModel);
            if (!Result)
            {
                _IsFaliure = true;
                 Massege = "هذا التصنيف موجود بالفعل";
                return;
            }
            

            CloseSubModal();
           await LoadDate();
        }

        protected async Task DeleteMainCategory(ProductCategoryDto category)
        {
            var ok = await JS.InvokeAsync<bool>("confirm",
                $"هل تريد حذف تصنيف «{category.Name}» وكل تصنيفاته الفرعية؟");

            if (!ok) return;

            Categories.Remove(category);
        }


        protected async Task DeleteSubCategory(ProductCategoryDto category, ProductSubCategoryDto subCategory)
        {
            var ok = await JS.InvokeAsync<bool>("confirm",
                $"هل تريد حذف التصنيف الفرعي «{subCategory.Name}»؟");

            if (!ok) return;

            category.SubCategories.Remove(subCategory);
        }

        protected async Task ExportExcel()
        {
            var data = Categories;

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
