namespace PgEntra.IntegrationTests;

[TestClass]
public sealed class VersionCommandTests
{
    private const int SuccessExitCode = 0;

    [TestMethod]
    public async Task VersionOptionPrintsSemVerAndExitsSuccessfully()
    {
        CliResult result = await PgEntraExecutable.RunAsync("--version");

        Assert.AreEqual(SuccessExitCode, result.ExitCode);
        Assert.AreEqual(PgEntraExecutable.ExpectedVersion + Environment.NewLine, result.StandardOutput);
        Assert.AreEqual(string.Empty, result.StandardError);
    }
}
