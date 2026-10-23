using baYan.Domain.DTO;
using baYan.Domain.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore.Storage.Json;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baYan.Data.BaseRepository
{
    public class ExcelService : IExcelService
    {
        public async Task<MemoryStream> GenerateSalesExcel(string JsonData)
        {
            var Report = JsonConvert.DeserializeObject<List<InvoicesReportViewModel>>(JsonData);

            using var package = new ExcelPackage();
            var worksheet = package.Workbook.Worksheets.Add("Report");
            worksheet.View.RightToLeft = true;

            worksheet.Cells["A1"].Value = "رقم الفاتورة ";
            worksheet.Cells["B1"].Value = "التاريخ";
            worksheet.Cells["C1"].Value = "اسم العميل";
            worksheet.Cells["D1"].Value = "اجمالى";
            worksheet.Cells["E1"].Value = "مدفوع";
            worksheet.Cells["F1"].Value = "متبقى";
            worksheet.Cells["G1"].Value = "مرتجع";

            using (var range = worksheet.Cells["A1:G1"])
            {
                range.Style.Font.Bold = true;
                range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                range.Style.Fill.PatternType = ExcelFillStyle.Solid;
                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                range.Style.Border.BorderAround(ExcelBorderStyle.Thin);
            }

            double TotalSales = 0;
            double TotalPaid = 0;
            double TotalOutstanding = 0;
            double TotalRefunds = 0;

            int row = 2;
            foreach (var r in Report)
            {

                worksheet.Cells[$"A{row}"].Value = r.InvoiceId;
                worksheet.Cells[$"B{row}"].Value = r.Date;
                worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "yyyy-mm-dd";
                worksheet.Cells[$"C{row}"].Value = r.ClientName;
                worksheet.Cells[$"D{row}"].Value = r.Total;
                worksheet.Cells[$"E{row}"].Value = r.PaidAmount;
                worksheet.Cells[$"F{row}"].Value = r.Outstanding;
                worksheet.Cells[$"G{row}"].Value = r.TotalRefund;
                TotalSales += r.Total;
                TotalPaid += r.PaidAmount;
                TotalOutstanding += r.Outstanding;
                TotalRefunds += r.TotalRefund;
                using (var rang = worksheet.Cells[$"A{row}:G{row}"])
                {
                    rang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    rang.AutoFitColumns();
                    rang.Style.Border.BorderAround(ExcelBorderStyle.Thin);

                }
                row++;

            }

            int Rang = Report.Count + 2;
            worksheet.Cells[$"A{Rang}:C{Rang}"].Merge = true;
            worksheet.Cells[$"A{Rang}:C{Rang}"].Value = "الاجمالى";
            worksheet.Cells[$"D{Rang}"].Value = TotalSales;
            worksheet.Cells[$"E{Rang}"].Value = TotalPaid;
            worksheet.Cells[$"F{Rang}"].Value = TotalOutstanding;
            worksheet.Cells[$"G{Rang}"].Value = TotalRefunds;
            using (var rang = worksheet.Cells[$"A{Rang}:G{Rang}"])
            {
                rang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                rang.Style.Font.Bold = true;
                rang.Style.Border.BorderAround(ExcelBorderStyle.Thin);

            }


            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;


            return stream;
        }

        public async Task<MemoryStream> GeneratePaidExcel(string JsonData)
        {
            var Report = JsonConvert.DeserializeObject<List<PaidReportViewModel>>(JsonData);

            using var package = new ExcelPackage();
            var Worksheet = package.Workbook.Worksheets.Add("Report");
            Worksheet.View.RightToLeft = true;
            int row = 1;
            foreach (var R in Report)
            {
                Worksheet.Cells[$"A{row}"].Value = "رقم عملية الدفع";
                Worksheet.Cells[$"B{row}"].Value = "التاريخ";
                Worksheet.Cells[$"C{row}"].Value = "اسم العميل";
                Worksheet.Cells[$"D{row}"].Value = "رقم الفاتورة";
                Worksheet.Cells[$"E{row}"].Value = "الخزينة";
                Worksheet.Cells[$"F{row}"].Value = "طريقة السداد";
                Worksheet.Cells[$"G{row}"].Value = "القيمة";

                using var Rang = Worksheet.Cells[$"A{row}:G{row}"];
                Rang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                Rang.Style.Font.Bold = true;
                Rang.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightGray);
                Rang.AutoFitColumns();
            }
            int Row = 2;
            foreach (var R in Report)
            {

                Worksheet.Cells[$"A{Row}"].Value = R.Id;
                Worksheet.Cells[$"A{Row}"].Value = R.Date;
                Worksheet.Cells[$"A{Row}"].Value = R.ClientName;
                Worksheet.Cells[$"A{Row}"].Value = R.InvoiceId.Value == null ? "-" : R.InvoiceId;
                Worksheet.Cells[$"A{Row}"].Value = R.Treasury;
                Worksheet.Cells[$"A{Row}"].Value = R.PaymentMethod;
                Worksheet.Cells[$"A{Row}"].Value = R.Amount;
                using (var Rang = Worksheet.Cells[$"A{row}:G{row}"])
                {
                    Rang.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    Rang.AutoFitColumns();

                }

                Row++;
            }




            var stream = new MemoryStream();
            await package.SaveAsAsync(stream);
            stream.Position = 0;

            return stream;


        }
    }
}
