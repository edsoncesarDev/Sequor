namespace Sequor.Domain.Common;

public static class CodeGenerator
{
    public static string Generate()
    {
        return Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
    }
}
