using baYan.Application.Common.Interfaces;
using baYan.Domain.Enums;
using baYan.Domain.Interfaces;
using baYan.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;


namespace baYan.Data.Services
{
    public class ProductServices(IUnitOfWork unitOfWork) : IProductServices
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        public async Task<MemoryStream> GetExcelProductModel()
        {
            var stream = new MemoryStream();

            using var package = new ExcelPackage(stream);
            
                var worksheet = package.Workbook.Worksheets.Add("Products");
                worksheet.View.RightToLeft = true;
                worksheet.Cells.AutoFitColumns();
                // إضافة الهيدر
                worksheet.Cells[1, 1].Value = "الكود";
                worksheet.Cells[1, 2].Value = "اسم الصنف";
                worksheet.Cells[1, 3].Value = "السعر";
                worksheet.Cells[1, 4].Value = "الباركود";


               await package.SaveAsAsync(stream);
               stream.Position = 0;

            return stream;
        }

        public async Task<IEnumerable<Product>> UpLoadExcelFile(IFormFile file)
        {
            var products = new List<Product>();
            var rnd = new Random();
            using (var stream = new MemoryStream())
            {
                await file.CopyToAsync(stream);

                using (var package = new ExcelPackage(stream))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0]; 
                    int rowCount = worksheet.Dimension.Rows;

                    for (int row = 2; row <= rowCount; row++) 
                    {
                        if(string.IsNullOrEmpty(worksheet.Cells[row, 1].Text) ||
                           string.IsNullOrEmpty(worksheet.Cells[row, 2].Text) ||
                           string.IsNullOrEmpty(worksheet.Cells[row, 3].Text)  )
                        {
                            continue; 
                        }
                        
                        if(string.IsNullOrEmpty(worksheet.Cells[row, 4].Text))
                        {
                            worksheet.Cells[row, 4].Value = rnd.Next().ToString();

                        }
                        products.Add(new Product()
                        {
                            Code = Convert.ToString(worksheet.Cells[row, 1].Text),
                            Name = worksheet.Cells[row, 2].Text,
                            Price = Convert.ToDecimal(worksheet.Cells[row, 3].Text),
                            barCode = Convert.ToString(worksheet.Cells[row, 4].Text)

                        });
                    }
                }
            }

            return products;
        }

    }
}
