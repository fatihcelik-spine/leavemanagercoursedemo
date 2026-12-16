using System.Xml.Linq;

namespace LeaveManager.Domain.Tests.Architecture;

/// <summary>
/// docs/architecture.md, forbidden dependencies 1–3, read from the project files themselves: an unused
/// reference never reaches the compiled assembly, so only the .csproj shows it.
/// </summary>
public sealed class ProjectReferenceRulesTests
{
    [Fact]
    public void Domain_ProjectFile_ReferencesNoProjectAndNoPackage()
    {
        Assert.Empty(References("LeaveManager.Domain", "ProjectReference"));
        Assert.Empty(References("LeaveManager.Domain", "PackageReference"));
    }

    [Fact]
    public void Contracts_ProjectFile_ReferencesNoProject()
    {
        Assert.Empty(References("LeaveManager.Contracts", "ProjectReference"));
    }

    [Fact]
    public void Web_ProjectFile_ReferencesOnlyContracts()
    {
        Assert.Equal(["LeaveManager.Contracts"], References("LeaveManager.Web", "ProjectReference"));
    }

    [Fact]
    public void Api_ProjectFile_ReferencesOnlyDomainAndContracts()
    {
        Assert.Equal(["LeaveManager.Contracts", "LeaveManager.Domain"], References("LeaveManager.Api", "ProjectReference"));
    }

    private static string[] References(string project, string kind)
    {
        var file = Path.Combine(RepositoryRoot(), "src", project, project + ".csproj");
        return [.. XDocument.Load(file).Descendants(kind)
            .Select(reference => Path.GetFileNameWithoutExtension(((string?)reference.Attribute("Include") ?? "").Replace('\\', '/')))
            .Order(StringComparer.Ordinal)];
    }

    private static string RepositoryRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "LeaveManager.slnx")))
            {
                return directory.FullName;
            }
        }

        throw new InvalidOperationException("LeaveManager.slnx not found above " + AppContext.BaseDirectory);
    }
}
