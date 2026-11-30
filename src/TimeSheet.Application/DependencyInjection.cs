using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TimeSheet.Application.Auth;

namespace TimeSheet.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
        




    }


}