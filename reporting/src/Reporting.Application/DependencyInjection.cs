using Microsoft.Extensions.DependencyInjection;
using Reporting.Application.Services;

namespace Reporting.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IReportingService, ReportingService>();

        return services;

    }

}