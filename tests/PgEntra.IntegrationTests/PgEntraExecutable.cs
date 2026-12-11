using System.Diagnostics;
using System.Reflection;

namespace PgEntra.IntegrationTests;

/// <summary>
/// Runs the <c>pgentra</c> executable as a child process. By default, this is
/// the apphost from the regular build. Set
/// <see cref="ExecutablePathVariable"/> to run another binary instead, such as
/// a Native AOT publish.
/// </summary>
internal static class PgEntraExecutable
{
    private const string ExecutablePathVariable = "PGENTRA_EXECUTABLE";

    private const string AssemblyPathMetadataKey = "PgEntraAssemblyPath";
    private const char BuildMetadataSeparator = '+';
    private static readonly TimeSpan ProcessTimeout = TimeSpan.FromSeconds(30);

    /// <summary>
    /// The full path of the executable under test.
    /// </summary>
    private static string ExecutablePath => ResolveExecutablePath();

    /// <summary>
    /// The SemVer version <c>pgentra --version</c> should print: the built
    /// assembly's informational version with build metadata removed.
    /// </summary>
    public static string ExpectedVersion => ReadExpectedVersion();

    /// <summary>
    /// Starts the executable with <paramref name="arguments"/> and waits for it
    /// to exit.
    /// </summary>
    public static async Task<CliResult> RunAsync(params string[] arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);

        string executablePath = ExecutablePath;
        ProcessStartInfo startInfo = new(executablePath)
        {
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
        };
        foreach (string argument in arguments)
        {
            startInfo.ArgumentList.Add(argument);
        }

        using Process process = Process.Start(startInfo)
            ?? throw new InvalidOperationException($"Could not start '{executablePath}'.");

        Task<string> standardOutput = process.StandardOutput.ReadToEndAsync();
        Task<string> standardError = process.StandardError.ReadToEndAsync();

        using CancellationTokenSource timeout = new(ProcessTimeout);
        try
        {
            await process.WaitForExitAsync(timeout.Token);
        }
        catch (OperationCanceledException exception)
        {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync(CancellationToken.None);
            throw new TimeoutException(
                $"'{executablePath} {string.Join(' ', arguments)}' did not exit within {ProcessTimeout.TotalSeconds} seconds."
                + $"{Environment.NewLine}stdout: {await standardOutput}"
                + $"{Environment.NewLine}stderr: {await standardError}",
                exception);
        }

        return new CliResult(process.ExitCode, await standardOutput, await standardError);
    }

    private static string ResolveExecutablePath()
    {
        string? overridePath = Environment.GetEnvironmentVariable(ExecutablePathVariable);
        string executablePath = string.IsNullOrWhiteSpace(overridePath)
            ? Path.ChangeExtension(ReadAssemblyPath(), OperatingSystem.IsWindows() ? ".exe" : null)
            : Path.GetFullPath(overridePath);

        if (!File.Exists(executablePath))
        {
            throw new FileNotFoundException(
                $"The pgentra executable was not found at '{executablePath}'. Build the solution, or set {ExecutablePathVariable} to an existing pgentra binary.",
                executablePath);
        }

        return executablePath;
    }

    private static string ReadExpectedVersion()
    {
        string assemblyPath = ReadAssemblyPath();
        string? informationalVersion = FileVersionInfo.GetVersionInfo(assemblyPath).ProductVersion;
        if (string.IsNullOrWhiteSpace(informationalVersion))
        {
            throw new InvalidOperationException($"'{assemblyPath}' has no informational version.");
        }

        int separatorIndex = informationalVersion.IndexOf(BuildMetadataSeparator, StringComparison.Ordinal);
        return separatorIndex < 0 ? informationalVersion : informationalVersion[..separatorIndex];
    }

    private static string ReadAssemblyPath()
    {
        string? assemblyPath = typeof(PgEntraExecutable).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .SingleOrDefault(attribute => attribute.Key == AssemblyPathMetadataKey)?
            .Value;

        if (string.IsNullOrWhiteSpace(assemblyPath))
        {
            throw new InvalidOperationException(
                $"The test assembly has no '{AssemblyPathMetadataKey}' metadata; it is set in PgEntra.IntegrationTests.csproj.");
        }

        return Path.GetFullPath(assemblyPath);
    }
}
