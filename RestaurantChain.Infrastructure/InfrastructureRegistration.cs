using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RestaurantChain.Infrastructure.EFCore;
using RestaurantChain.Infrastructure.EFCore.Repositories;
using RestaurantChain.Repository;
using RestaurantChain.Repository.Repositories;

namespace RestaurantChain.Infrastructure;

public static class InfrastructureRegistration
{
    /// <summary>
    /// Регистрация БД
    /// </summary>
    /// <param name="services"></param>
    /// <param name="connectionString"></param>
    public static void UseStorage(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton<IUnitOfWork, UnitOfWork>(_ => new UnitOfWork(connectionString));
        services.AddDbContext<SvcDbContext>(options => options.UseNpgsql(connectionString));

        services.AddTransient<IStreetsRepository, EFStreetsRepository>();
    }
}