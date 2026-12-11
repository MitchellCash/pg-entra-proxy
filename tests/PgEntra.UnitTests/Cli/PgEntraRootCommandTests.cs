using System.CommandLine;

using PgEntra.Cli;

namespace PgEntra.UnitTests.Cli;

[TestClass]
public sealed class PgEntraRootCommandTests
{
    [TestMethod]
    public async Task VersionOptionWritesSemVerAndReturnsSuccess()
    {
        await using StringWriter output = new();
        await using StringWriter error = new();

        int exitCode = await InvokeAsync(["--version"], output, error);

        Assert.AreEqual(ExitCodes.Success, exitCode);
        Assert.AreEqual(AppVersion.SemVer + Environment.NewLine, output.ToString());
        Assert.AreEqual(string.Empty, error.ToString());
    }

    [TestMethod]
    public void VersionOptionUsesVersionAction()
    {
        RootCommand rootCommand = PgEntraRootCommand.Create();

        VersionOption versionOption = rootCommand.Options.OfType<VersionOption>().Single();

        Assert.IsInstanceOfType<VersionAction>(versionOption.Action);
    }

    [TestMethod]
    public async Task HelpOptionShowsDescriptionAndReturnsSuccess()
    {
        await using StringWriter output = new();
        await using StringWriter error = new();

        string? description = PgEntraRootCommand.Create().Description;
        Assert.IsNotNull(description);

        int exitCode = await InvokeAsync(["--help"], output, error);

        Assert.AreEqual(ExitCodes.Success, exitCode);
        Assert.Contains(description, output.ToString());
    }

    private static Task<int> InvokeAsync(string[] args, TextWriter output, TextWriter error)
    {
        InvocationConfiguration configuration = new() { Output = output, Error = error };
        return PgEntraRootCommand.Create().Parse(args).InvokeAsync(configuration);
    }
}