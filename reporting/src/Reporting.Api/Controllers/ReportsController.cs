
using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Requests;
using Reporting.Application.Responses;
using Reporting.Application.Services;

namespace Reporting.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly IReportingService ReportingService;

    public ReportsController(IReportingService reportingService)
    {
        ReportingService = reportingService;
    }

    [HttpGet]
    public async Task<ActionResult<ReportResponse>> GetReport([FromQuery] ReportFilterRequest filter, CancellationToken cancellationToken)
    {
        return Ok(await ReportingService.GetReportAsync(filter, cancellationToken));
    }

    [HttpGet("projects/{id:guid}")]
    public async Task<ActionResult<ProjectReportResponse>> GetProjectResponse(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await ReportingService.GetProjectReportAsync(id, cancellationToken));

    }

    [HttpGet("clients/{id:guid}")]
    public async Task<ActionResult<ClientReportResponse>> GetClientReport(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await ReportingService.GetClientReportAsync(id, cancellationToken));
    }

    [HttpGet("leads/{id:guid}")]
    public async Task<ActionResult<LeadReportResponse>> GetLeadReport(Guid id, CancellationToken cancellationToken)
    {
        return Ok(await ReportingService.GetLeadReportAsync(id, cancellationToken));
    }
}