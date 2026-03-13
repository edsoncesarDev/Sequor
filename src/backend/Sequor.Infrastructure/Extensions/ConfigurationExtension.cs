using Microsoft.Extensions.Configuration;

namespace Sequor.Infrastructure.Extensions;

public static class ConfigurationExtension
{
    public static string ConnectionString(this IConfiguration configuration)
        => configuration.GetConnectionString("Connection")!;

    public static bool IsUnitTestEnvironment(this IConfiguration configuration)
        => configuration.GetValue<bool>("InMemoryTest");
}
