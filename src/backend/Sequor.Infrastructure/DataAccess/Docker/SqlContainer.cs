using DotNet.Testcontainers.Containers;
using Microsoft.Extensions.Configuration;
using Testcontainers.MsSql;

namespace Sequor.Infrastructure.DataAccess.Docker;

public static class SqlContainer
{
    private static readonly SemaphoreSlim _semaphore = new(1, 1);
    private static MsSqlContainer? _container;

    public static async Task StartAsync(IConfiguration configuration)
    {
        if (_container?.State == TestcontainersStates.Running)
            return;

        await _semaphore.WaitAsync();

        try
        {
            if (_container?.State != TestcontainersStates.Running)
            {
                _container ??= Build(configuration);
                await _container.StartAsync();
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static MsSqlContainer Build(IConfiguration configuration)
    {
        var settings = configuration.GetSection(SqlContainerSettings.SectionName).Get<SqlContainerSettings>()
            ?? throw new InvalidOperationException($"A seção '{SqlContainerSettings.SectionName}' não foi encontrada no appsettings.");

        return new MsSqlBuilder(settings.Image)
            .WithName(settings.Name)
            .WithPassword(settings.Password)
            .WithPortBinding(settings.HostPort, settings.ContainerPort)
            .Build();
    }
}

