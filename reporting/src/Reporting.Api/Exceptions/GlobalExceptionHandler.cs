
using System.Net;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Reporting.Application.Exceptions;

namespace Reporting.Api.Exceptions;

public class GlobalExceptionHandler: IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> Logger;
    public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
    {
        Logger=logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var(status, title)=exception switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, exception.Message),

            HttpRequestException{ StatusCode: HttpStatusCode.Unauthorized}
                => (StatusCodes.Status401Unauthorized, "Not authorized by TimeSheet API"),

            HttpRequestException{StatusCode: HttpStatusCode.Forbidden,}
                => (StatusCodes.Status403Forbidden, "Access denied by TimeSheet API"),

            HttpRequestException
                => (StatusCodes.Status502BadGateway, "TimeSheet API is not available"),

            _ => (StatusCodes.Status500InternalServerError, "Unexpected error")

        };

        if(status >= 500)
            Logger.LogError(exception, "Unexpected error");

        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(new ProblemDetails
        {
            Status = status,
            Title = title

        }, cancellationToken);

        return true;    
    }
}