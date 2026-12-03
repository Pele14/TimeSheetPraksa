using System.Reflection.Metadata.Ecma335;
using MediatR;
using TimeSheet.Application.Extensions;
using TimeSheet.Application.Requests.RepostRequest;
using TimeSheet.Application.Responses.RepostResponses;
using TimeSheet.Core.Repositories;

namespace TimeSheet.Application.Report.Queries.ExportReport;

public class ExportReportHandler : IRequestHandler<ExportReportQuery, ExportFileResponse>
{
    private readonly IReportRepository ReportRepository;
    private readonly IReportExcelExporter ExcelExporter;
    private readonly IReportPdfExporter PdfExporter;
    public ExportReportHandler(IReportRepository reportRepository, IReportExcelExporter excelExporter, IReportPdfExporter pdfExporter)
    {
        ReportRepository = reportRepository;
        ExcelExporter = excelExporter;
        PdfExporter = pdfExporter;
    }

    public async Task<ExportFileResponse> Handle(ExportReportQuery query, CancellationToken cancellationToken)
    {
        var items = await ReportRepository.GetReportAsync(query.Request.ToFilter());
        var total = items.Sum(i => i.Time);
        var date = DateTime.Today.ToString("yyyy-MM-dd");

        return query.Format switch
        {
            ExportFormat.Pdf => new ExportFileResponse
            {
                Content = PdfExporter.Export(items, total),
                FileName = $"report-{date}.pdf",
                ContentType = "application/pdf"
            },

            _ => new ExportFileResponse
            {
                Content = ExcelExporter.Export(items, total),
                FileName = $"report-{DateTime.Today:yyyy-MM-dd}.xlsx",
                ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            }
        };
    }
}