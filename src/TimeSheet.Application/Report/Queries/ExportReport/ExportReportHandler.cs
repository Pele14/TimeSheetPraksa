using System.Reflection.Metadata.Ecma335;
using MediatR;
using TimeSheet.Application.Extensions;
using TimeSheet.Application.Responses.RepostResponses;
using TimeSheet.Core.Repositories;

namespace TimeSheet.Application.Report.Queries.ExportReport;

public class ExportReportHandler: IRequestHandler<ExportReportQuery, ExportFileResponse>
{
    private readonly IReportRepository ReportRepository;
    private readonly IReportExcelExporter ExcelExporter;

    public ExportReportHandler(IReportRepository reportRepository, IReportExcelExporter excelExporter)
    {
        ReportRepository=reportRepository;
        ExcelExporter=excelExporter;
    }

    public async Task<ExportFileResponse> Handle(ExportReportQuery query, CancellationToken cancellationToken)
    {
        var items=await ReportRepository.GetReportAsync(query.Request.ToFilter());
        var total=items.Sum(i=> i.Time);

        return new ExportFileResponse
        {
            Content=ExcelExporter.Export(items, total),
            FileName=$"report-{DateTime.Today:yyyy-MM-dd}.xlsx",
            ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        };
    }
    
}