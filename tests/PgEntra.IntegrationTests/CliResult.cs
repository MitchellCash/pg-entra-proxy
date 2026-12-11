namespace PgEntra.IntegrationTests;

/// <summary>
/// What a finished <c>pgentra</c> process produced.
/// </summary>
internal sealed record CliResult(int ExitCode, string StandardOutput, string StandardError);
