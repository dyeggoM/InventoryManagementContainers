using System.Globalization;

namespace IMCAPI.Services;

public static class ItemHierarchyLimits
{
    public const string EnvironmentVariable = "ITEMS_MAX_DEPTH";

    public const int DefaultMaxDepth = 12;

    public static int ResolveMaxDepth(IConfiguration? configuration)
    {
        var fromEnvironment = Environment.GetEnvironmentVariable(EnvironmentVariable);
        if (int.TryParse(fromEnvironment, NumberStyles.Integer, CultureInfo.InvariantCulture, out var environmentDepth)
            && environmentDepth > 0)
        {
            return environmentDepth;
        }

        if (int.TryParse(configuration?["Items:MaxDepth"], NumberStyles.Integer, CultureInfo.InvariantCulture,
                out var configuredDepth) && configuredDepth > 0)
        {
            return configuredDepth;
        }

        return DefaultMaxDepth;
    }

    public static int JsonDepthFor(int maxDepth) => maxDepth * 3 + 8;
}
