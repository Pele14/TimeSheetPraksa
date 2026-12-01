using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TimeSheet.Core.Reports;
using TimeSheet.Core.Repositories;

namespace TimeSheet.Infrastructure.Reports;

public class ReportPdfExporter : IReportPdfExporter
{
    private static readonly string[] Headers =
        { "Date", "Team member", "Client", "Project", "Category", "Description", "Time" };

    static ReportPdfExporter()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Export(IReadOnlyList<ReportItem> items, double total)
    {
        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header()
                    .Text($"TimeSheet report – {DateTime.Today:yyyy-MM-dd}")
                    .FontSize(16).Bold();

                page.Content().PaddingVertical(10).Column(column =>
                {
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(70);
                            columns.RelativeColumn(2); 
                            columns.RelativeColumn(2);  
                            columns.RelativeColumn(2);  
                            columns.RelativeColumn(2);  
                            columns.RelativeColumn(3);   
                            columns.ConstantColumn(45);  
                        });

                        table.Header(header =>
                        {
                            foreach (var title in Headers)
                            {
                                header.Cell()
                                    .Background(Colors.Grey.Lighten2)
                                    .Padding(4)
                                    .Text(title).Bold();
                            }
                        });

                        foreach (var item in items)
                        {
                            table.Cell().BorderBottom(0.5f).Padding(4).Text(item.Date.ToString("yyyy-MM-dd"));
                            table.Cell().BorderBottom(0.5f).Padding(4).Text(item.TeamMemberName);
                            table.Cell().BorderBottom(0.5f).Padding(4).Text(item.ClientName);
                            table.Cell().BorderBottom(0.5f).Padding(4).Text(item.ProjectName);
                            table.Cell().BorderBottom(0.5f).Padding(4).Text(item.CategoryName);
                            table.Cell().BorderBottom(0.5f).Padding(4).Text(item.Description ?? string.Empty);
                            table.Cell().BorderBottom(0.5f).Padding(4).AlignRight().Text(item.Time.ToString("0.##"));
                        }
                    });

                    column.Item()
                        .PaddingTop(10)
                        .AlignRight()
                        .Text($"Report total: {total:0.##}")
                        .FontSize(12).Bold();
                });

                page.Footer().AlignCenter().Text(text =>
                {
                    text.Span("Page ");
                    text.CurrentPageNumber();
                    text.Span(" of ");
                    text.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }
}