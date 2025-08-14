using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace PDFGeneral2
{
    internal class pdfGenerator : IDocument             // Alt+ Enter - berakja automatikusan az interface kötelező elemeit (szerkezeti felépítést adja)
                                                        // Pontosan paraméterezni nekünk kell!
    {
        public void Compose(IDocumentContainer container)
        {
            container                       // .Page létrehoz egy új oldalt
                .Page(page =>
                {
                    page.Margin(30);

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Height(50).Background(Colors.Grey.Lighten1);
                });
        }
        public void ComposeHeader(IContainer container)
        {
            container.Height(70).Background(Colors.Grey.Lighten1).Padding(10).Row(row =>
            {
                row.RelativeItem().Column(col =>
                {
                    col.Item().Text("Ez az első sor első oszlopa").FontSize(12);
                    col.Item().Text(text =>
                    {
                        text.Span("Ez az első rész ").FontSize(14);
                        text.Span("... és a második rész.").FontSize(10);
                    });
                    col.Item().Text("Ez a harmadik sor első oszlopa");
                });
                row.ConstantItem(100).Height(50).Background(Colors.Blue.Medium);
            });
        }
        public void ComposeContent(IContainer container)
        {
            /*container                                   // A paraméterek sorrendje nagyon fontos, hogy  megfelelő eredményt kapjuk.
                                                        // Ami előbb fut le ahhoz képest lesz relatív a következő paraméter.
                .PaddingVertical(40)
                .Height(250)
                .Background(Colors.Grey.Lighten3)
                .AlignCenter()
                .AlignMiddle()
                .Text("Szöveg").FontSize(16);*/


            container.Column(col =>
            {
                col.Item().Element(ComposeTable);
            });
        }
        public void ComposeTable(IContainer container)
        {
            container.Table(table =>
            {
                table.ColumnsDefinition(col =>
                {
                    col.ConstantColumn(25);
                    col.RelativeColumn(3);
                    col.RelativeColumn();
                    col.RelativeColumn();
                    col.RelativeColumn();
                });
                table.Header(header =>
                {
                    header.Cell().Element(CellStyle).Text("#");
                    header.Cell().Element(CellStyle).Text("Product");
                    header.Cell().Element(CellStyle).AlignRight().Text("Unit price");
                    header.Cell().Element(CellStyle).AlignRight().Text("Quantity");
                    header.Cell().Element(CellStyle).AlignRight().Text("Total");

                    static IContainer CellStyle(IContainer container)
                    {
                        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black);
                    }
                });

                table.Cell().Text("1");
                table.Cell().Text("kolbász");
                table.Cell().Text("sajt");
                table.Cell().Text("paradicsom");
                table.Cell().Text("1000");
                table.Cell().Text("2");
                table.Cell().Text("hagyma");
                table.Cell();
                table.Cell();
                table.Cell();
                table.Cell().Text("3");
                table.Cell().Text("nyulcomb");
            });
        }

    }

}
