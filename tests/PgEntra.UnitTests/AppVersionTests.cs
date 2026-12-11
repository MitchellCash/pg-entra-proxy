namespace PgEntra.UnitTests;

[TestClass]
public sealed class AppVersionTests
{
    [TestMethod]
    [DataRow("1.2.3+abc123", "1.2.3")]
    [DataRow("1.2.3-beta.1+abc123", "1.2.3-beta.1")]
    [DataRow("1.2.3+abc+def", "1.2.3")]
    public void ParseSemVerStripsBuildMetadata(string informationalVersion, string expected)
    {
        string semVer = AppVersion.ParseSemVer(informationalVersion);

        Assert.AreEqual(expected, semVer);
    }

    [TestMethod]
    [DataRow("1.2.3")]
    [DataRow("1.2.3-rc.1")]
    public void ParseSemVerReturnsVersionWithoutMetadataUnchanged(string informationalVersion)
    {
        string semVer = AppVersion.ParseSemVer(informationalVersion);

        Assert.AreEqual(informationalVersion, semVer);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public void ParseSemVerThrowsWhenInformationalVersionMissing(string? informationalVersion)
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => AppVersion.ParseSemVer(informationalVersion));
    }

    [TestMethod]
    public void SemVerMatchesProjectVersionWithoutBuildMetadata()
    {
        Version? assemblyVersion = typeof(AppVersion).Assembly.GetName().Version;
        Assert.IsNotNull(assemblyVersion);

        Assert.DoesNotContain("+", AppVersion.SemVer);
        Assert.StartsWith(assemblyVersion.ToString(3), AppVersion.SemVer);
    }
}