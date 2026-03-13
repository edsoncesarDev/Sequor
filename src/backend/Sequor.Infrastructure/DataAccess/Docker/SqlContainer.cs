using Docker.DotNet;
using Docker.DotNet.Models;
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
                var settings = GetSettings(configuration);
                await RemoveContainerIfExistsAsync(settings.Name);
                _container = Build(settings);
                await _container.StartAsync();
            }
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private static async Task RemoveContainerIfExistsAsync(string name)
    {
        using var client = new DockerClientConfiguration().CreateClient();
        var containers = await client.Containers.ListContainersAsync(new ContainersListParameters
        {
            All = true,
            Filters = new Dictionary<string, IDictionary<string, bool>>
            {
                ["name"] = new Dictionary<string, bool> { [$"/{name}"] = true }
            }
        });

        foreach (var container in containers)
            await client.Containers.RemoveContainerAsync(container.ID, new ContainerRemoveParameters { Force = true });
    }

    private static SqlContainerSettings GetSettings(IConfiguration configuration)
        => configuration.GetSection(SqlContainerSettings.SectionName).Get<SqlContainerSettings>()
            ?? throw new InvalidOperationException($"A seção '{SqlContainerSettings.SectionName}' não foi encontrada no appsettings.");

    private static MsSqlContainer Build(SqlContainerSettings settings)
    {
        return new MsSqlBuilder(settings.Image)
            .WithName(settings.Name)
            .WithPassword(settings.Password)
            .WithPortBinding(settings.HostPort, settings.ContainerPort)
            .Build();
    }
}

