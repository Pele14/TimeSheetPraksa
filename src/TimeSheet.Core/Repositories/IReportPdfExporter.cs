using TimeSheet.Core.Reports;

namespace TimeSheet.Core.Repositories;

public interface IReportPdfExporter
{
    byte[] Export(IReadOnlyList<ReportItem> items, double total);

}