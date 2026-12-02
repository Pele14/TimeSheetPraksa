using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Reporting.Application.Abstractions;
using Reporting.Infrastructure.Http;
using Reporting.Infrastructure.Options;


namespace Reporting.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<TimeSheetApiOptions>(configuration.GetSection(TimeSheetApiOptions.SectionName));

        services.AddHttpContextAccessor();
        services.AddTransient<ForwardAuthorizationHandler>();

        services.AddHttpClient(TimeSheetApiOptions.ClientName, (serviceProvider, client) =>
        {
            var options= serviceProvider.GetRequiredService<IOptions<TimeSheetApiOptions>>().Value;
            client.BaseAddress= new Uri(options.BaseUrl);
        })
            .AddHttpMessageHandler<ForwardAuthorizationHandler>();
        
        services.AddScoped<ITimeSheetApiClient, TimeSheetApiClient>();

        return services;
    }
}