using System.CommandLine;

namespace PgEntra.Cli;

/// <summary>
/// Builds the application's command tree. New subcommands are registered here.
/// </summary>
internal static class PgEntraRootCommand
{
    private const string Description =
        "A local proxy for Azure Database for PostgreSQL servers that use Microsoft Entra ID authentication.";

    public static RootCommand Create()
    {
        RootCommand rootCommand = new(Description);

        VersionOption versionOption = rootCommand.Options.OfType<VersionOption>().Single();
        versionOption.Action = new VersionAction();

        return rootCommand;
    }
}
