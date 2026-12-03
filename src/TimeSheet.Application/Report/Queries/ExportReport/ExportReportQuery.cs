using MediatR;
using TimeSheet.Application.Requests.RepostRequest;
using TimeSheet.Application.Responses.RepostResponses;

namespace TimeSheet.Application.Report.Queries.ExportReport;

public record ExportReportQuery(GetReportRequest Request, ExportFormat Format) : IRequest<ExportFileResponse>;