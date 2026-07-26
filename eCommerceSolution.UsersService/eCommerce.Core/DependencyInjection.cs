using eCommerce.Core.ServiceContracts;
using eCommerce.Core.Services;
using eCommerce.Core.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
namespace eCommerce.Core;
public static class DependencyInjection
{
    //Extension method to add Core services to the dependency injection container
    public static IServiceCollection AddCore(this IServiceCollection services)
    {
   
        services.AddTransient<IUsersService, UsersService>();
        services.AddValidatorsFromAssemblyContaining<LoginRequestValidator>();
        return services;
    }
}
;