using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;
using eCommerce.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace eCommerce.Infrastructure;


public static class DependencyInjection
{
     //Extension method to add  infrastructure services to the dependency injection container
     public static IServiceCollection AddInfrastructure(this IServiceCollection services)
     {
          //To Do: Add Services to the IoC container
          //Infrastructure services often includes data access, caching and other low-level components
          services.AddTransient<IUsersRepository, UsersRepository>();
          services.AddTransient<DapperDbContext>();
          return services;
     }
}