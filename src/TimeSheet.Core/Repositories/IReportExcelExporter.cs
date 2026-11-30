using TimeSheet.Core.Reports;

namespace TimeSheet.Core.Repositories;

public interface IReportExcelExporter
{
    byte[] Export(IReadOnlyList<ReportItem> items, double total);


}