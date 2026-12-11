using System.Reflection;

namespace PgEntra;

/// <summary>
/// The application's version, as set by the <c>Version</c> property in the
/// project file.
/// </summary>
internal static class AppVersion
{
    private const char BuildMetadataSeparator = '+';

    /// <summary>
    /// The SemVer version (including any prerelease tag) with build metadata
    /// removed, e.g. <c>1.2.3-beta.1+abc123</c> becomes <c>1.2.3-beta.1</c>.
    /// </summary>
    public static string SemVer { get; } = ParseSemVer(
        typeof(AppVersion).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?
            .InformationalVersion);

    /// <summary>
    /// Removes build metadata from an informational version string.
    /// </summary>
    internal static string ParseSemVer(string? informationalVersion)
    {
        if (string.IsNullOrWhiteSpace(informationalVersion))
        {
            throw new InvalidOperationException(
                $"Assembly '{typeof(AppVersion).Assembly.GetName().Name}' has no {nameof(AssemblyInformationalVersionAttribute)}.");
        }

        int separatorIndex = informationalVersion.IndexOf(BuildMetadataSeparator, StringComparison.Ordinal);
        return separatorIndex < 0 ? informationalVersion : informationalVersion[..separatorIndex];
    }
}
