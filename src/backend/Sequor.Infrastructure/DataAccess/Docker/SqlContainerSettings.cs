namespace Sequor.Infrastructure.DataAccess.Docker;

public sealed record SqlContainerSettings
{
    public const string SectionName = "DockerSqlServer";

    public string Name { get; init; } = "sequor-sqlserver";
    public string Image { get; init; } = "mcr.microsoft.com/mssql/server:latest";
    public required string Password { get; init; }
    public required int HostPort { get; init; }
    public required int ContainerPort { get; init; }
}
