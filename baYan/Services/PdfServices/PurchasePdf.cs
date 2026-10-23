using baYan.Pages.Purchase.ViewPurchase;
using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using Color = QuestPDF.Infrastructure.Color;
using Colors = QuestPDF.Helpers.Colors;
using IContainer = QuestPDF.Infrastructure.IContainer;


namespace baYan.Services.PdfServices
{
    public class PurchasePdf(ViewPurchaseDto dto) : IDocument
    {
        private readonly ViewPurchaseDto _dto = dto;
        public DocumentMetadata Metadata { get; set; } = new DocumentMetadata();

        public void Compose(IDocumentContainer container)
        {
            container.Page(page =>
            {
                page.ContentFromRightToLeft();
                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeContent);

                page.PageColor(Color.FromHex("#FFFFFF"));
                page.Margin(10);


            });
        }

        public void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Spacing(6);
                    col.Item().Text("فاتوره مشتريات ").FontSize(20).Bold().AlignCenter();

                    col.Item().Text(text =>
                    {
                        text.Span("فاتورة من  : ").SemiBold();
                        text.Span($"{_dto.SupplierName}").FontSize(11);
                        text.AlignRight();
                    });

                    col.Item().Text(text =>
                    {
                        text.Span("رقم الفاتورة :  ").SemiBold();
                        text.Span($"{_dto.Id}").FontSize(11);
                        text.AlignRight();

                    });

                    col.Item().Text(text =>
                    {
                        text.Span("تاريخ الفاتورة  : ").SemiBold();
                        text.Span($"{_dto.Date.ToString("dd/MM/yyyy")}").FontSize(11);
                        text.AlignRight();

                    });

                    col.Item().Text(text =>
                    {
                        text.Span("اجمالى عدد القطع : ").SemiBold();
                        text.Span($"{_dto.TotalItems}").FontSize(11);
                        text.AlignRight();

                    });

                });

            });


        }

        public void ComposeContent(IContainer container)
        {
            container.Column(col =>
            {
                col.Item().PaddingTop(15);

                col.Item().Table(table =>
                {
                    table.ColumnsDefinition(col =>
                    {
                        col.RelativeColumn(2);
                        col.RelativeColumn(3);
                        col.RelativeColumn();
                        col.RelativeColumn();
                        col.RelativeColumn();

                    });

                    table.Header(col =>
                    {
                        col.Cell().Element(CellStyle).Text("كود المنتج").AlignCenter();
                        col.Cell().Element(CellStyle).Text("اسم المنتج").AlignCenter();
                        col.Cell().Element(CellStyle).Text("الكمية").AlignCenter();
                        col.Cell().Element(CellStyle).Text("السعر").AlignCenter();
                        col.Cell().Element(CellStyle).Text("الاجمالى").AlignCenter();

                        static IContainer CellStyle(IContainer container)
                        {
                            return container.DefaultTextStyle(x => x.Medium()).Border(1).BorderColor(Colors.Grey.Medium).Background(Colors.Grey.Medium).PaddingVertical(5).PaddingHorizontal(2);
                        }

                    });

                    foreach (var p in _dto.Details)
                    {
                        table.Cell().Element(CellStyle).Text(p.ProductCode).AlignCenter();
                        table.Cell().Element(CellStyle).Text(p.ProductName).AlignCenter();
                        table.Cell().Element(CellStyle).Text($"{p.Quantity}").AlignCenter();
                        table.Cell().Element(CellStyle).Text($"{p.Price}").AlignCenter();
                        table.Cell().Element(CellStyle).Text($"{(p.Quantity * p.Price).ToString("N0")}").AlignCenter();

                    }

                    static IContainer CellStyle(IContainer container)
                    {
                        return container.Border(1).BorderColor(Colors.Grey.Medium).PaddingVertical(5).PaddingHorizontal(3);
                    }

                });

                col.Item().PaddingTop(15);

                col.Item().Column(col =>
                {
                    col.Item().Width(150).PaddingBottom(10).Background(Colors.Grey.Lighten2).Row(row =>
                    {
                        row.RelativeItem().PaddingHorizontal(1).PaddingVertical(2).AlignRight().Text("الاجمالى  ");
                        row.ConstantItem(100).PaddingHorizontal(1).PaddingVertical(2).AlignLeft().Text($"{_dto.Total.ToString("N0")} ج.م");

                    });

                    if (_dto.Discount.HasValue)
                    {
                        col.Item().PaddingBottom(10).Text(text =>
                        {
                            text.Span("الخصم : ");
                            text.Span($"{_dto.Discount}- ج.م").FontSize(11).FontColor(Colors.Grey.Darken3);

                        });
                    }


                    col.Item().Width(150).PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().PaddingHorizontal(1).PaddingVertical(2).AlignRight().Text("اجمالى الفاتورة");
                        row.ConstantItem(50).PaddingHorizontal(1).PaddingVertical(2).AlignLeft().Text($"{_dto.TotalOver.ToString("N0")} ج.م");

                    });

                    if (_dto.PaidAmount > 0)
                    {
                        col.Item().PaddingBottom(10).Text(text =>
                        {
                            text.Span(" المدفوع  ");
                            text.Span($"{_dto.PaidAmount} - ج.م").FontSize(11).FontColor(Colors.Grey.Darken3);

                        });

                    }

                    col.Item().Width(150).PaddingBottom(10).Row(row =>
                    {
                        row.RelativeItem().PaddingHorizontal(1).PaddingVertical(2).AlignRight().Text("الرصيد المستحق");
                        row.ConstantItem(50).PaddingHorizontal(1).PaddingVertical(2).AlignLeft().Text($"{(_dto.OutStanding?? 0).ToString("N0")} ج.م");

                    });

                });

            });


        }

        public void ComposeFooter(IContainer container)
        {

            container.Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text(text =>
                    {
                        text.Span("الاجمالى : ");
                        text.Span($"{_dto.Total}").FontSize(11).FontColor(Colors.Grey.Darken1);

                    });

                    if (_dto.Discount.HasValue)
                    {
                        col.Item().Text(text =>
                        {
                            text.Span("الخصم : ");
                            text.Span($"{_dto.Discount}").FontSize(11).FontColor(Colors.Grey.Darken1);

                        });
                    }

                    //if (invoice.Transfer.HasValue)
                    //{
                    //    col.Item().Text(text =>
                    //    {
                    //        text.Span("الشحن : ");
                    //        text.Span($"{invoice.Transfer}").FontSize(11).FontColor(Colors.Grey.Darken1);

                    //    });
                    //}

                    col.Item().Text(text =>
                    {
                        text.Span("اجمالى الفاتورة : ");
                        text.Span($"{_dto.TotalOver}").FontSize(11).FontColor(Colors.Grey.Darken1);


                    });


                });

            });

        }
        
    }
}
