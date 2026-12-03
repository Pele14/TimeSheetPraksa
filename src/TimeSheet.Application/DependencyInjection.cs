using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TimeSheet.Application.Auth;
using TimeSheet.Application.Common.Behaviors;

namespace TimeSheet.Application;


public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly);
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });    
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;





    }


}