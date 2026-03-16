using FluentMigrator.Runner;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Sequor.Domain.Repositories.Order;
using Sequor.Domain.Repositories.Production;
using Sequor.Domain.Repositories.UnitOfWork;
using Sequor.Domain.Repositories.User;
using Sequor.Infrastructure.DataAccess.Context;
using Sequor.Infrastructure.DataAccess.Docker;
using Sequor.Infrastructure.DataAccess.Repositories.Order;
using Sequor.Infrastructure.DataAccess.Repositories.Production;
using Sequor.Infrastructure.DataAccess.Repositories.UnitOfWork;
using Sequor.Infrastructure.DataAccess.Repositories.User;
using Sequor.Infrastructure.Extensions;
using System.Reflection;

namespace Sequor.Infrastructure.DependencyInjectionExtension;

public static class DependencyInjectionExtension
{
    public static async Task AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        await AddContainer(configuration);
        AddDbContext(services, configuration);
        AddFluentMigrator(services, configuration);
        AddRepositories(services);
    }

    private static async Task AddContainer(IConfiguration configuration)
        => await SqlContainer.StartAsync(configuration);

    private static void AddDbContext(IServiceCollection services, IConfiguration configuration)
        => services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(configuration.ConnectionString()));

    private static void AddFluentMigrator(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.ConnectionString();

        services.AddFluentMigratorCore().ConfigureRunner(options =>
        {
            options
            .AddSqlServer()
            .WithGlobalConnectionString(connectionString)
            .ScanIn(Assembly.Load("Sequor.Infrastructure")).For.All();
        });
    }

    private static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IOrderReadOnlyRepository, OrderRepository>();
        services.AddScoped<IUserReadOnlyRepository, UserRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IProductionWriteOnlyRepository, ProductionRepository>();
        services.AddScoped<IProductionReadOnlyRepository, ProductionRepository>();
    }
}
