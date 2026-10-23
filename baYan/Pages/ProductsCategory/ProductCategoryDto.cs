using MiniExcelLibs.Attributes;
using MudBlazor;


namespace baYan.Pages.ProductsCategory
{
    public class ProductCategoryDto
    {
        public int Id { get; set; }

        [ExcelColumn(Name ="الاسم" , Index =1 , Width =15 , Format ="Text")]
        public string Name { get; set; } = string.Empty;

        [ExcelColumn(Ignore = true)]
        public string Icon { get; set; } = Icons.Material.Filled.Category;

        [ExcelColumn(Ignore = true)]
        public bool IsExpanded { get; set; }

        [ExcelColumn(Ignore = true)] 
        public List<ProductSubCategoryDto> SubCategories { get; set; } = [];

        [ExcelColumn(Name = "عدد المنتجات" )] 
        public int ProductsCount { get; set; }
    }

    public class ProductSubCategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int ProductsCount { get; set; }
    }
}
