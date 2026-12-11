using System.CommandLine;
using System.CommandLine.Invocation;

namespace PgEntra.Cli;

internal sealed class VersionAction : SynchronousCommandLineAction
{
    public override int Invoke(ParseResult parseResult)
    {
        parseResult.InvocationConfiguration.Output.WriteLine(AppVersion.SemVer);
        return ExitCodes.Success;
    }
}
