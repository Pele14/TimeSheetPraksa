using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office.CustomUI;
using TimeSheet.Core.Reports;
using TimeSheet.Core.Repositories;

namespace TimeSheet.Infrastructure.Reports;


public class ReportExcelExporter : IReportExcelExporter
{
    public byte[] Export(IReadOnlyList<ReportItem> items, double total)
    {
        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Report");

        var headers = new[] { "Date", "TeamMember", "Client", "Project", "Category", "Description", "Time" };
        for (var i = 0; i < headers.Length; i++)
        {
            sheet.Cell(1, i + 1).Value = headers[i];
        }
        var headerRow = sheet.Range(1, 1, 1, headers.Length);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        var row = 2;
        foreach (var item in items)
        {
            sheet.Cell(row, 1).Value = item.Date.ToDateTime(TimeOnly.MinValue);
            sheet.Cell(row, 1).Style.DateFormat.Format = "yyyy-MM-dd";
            sheet.Cell(row, 2).Value = item.TeamMemberName;
            sheet.Cell(row, 3).Value = item.ClientName;
            sheet.Cell(row, 4).Value = item.ProjectName;
            sheet.Cell(row, 5).Value = item.CategoryName;
            sheet.Cell(row, 6).Value = item.Description ?? string.Empty;
            sheet.Cell(row, 7).Value = item.Time;
            row++;
        }

        sheet.Cell(row, 6).Value = "Report total: ";
        sheet.Cell(row, 6).Style.Font.Bold = true;
        sheet.Cell(row, 7).Value = total;
        sheet.Cell(row, 7).Style.Font.Bold = true;

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }
}