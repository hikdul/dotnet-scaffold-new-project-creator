using System.Reflection;

namespace __P__.Architecture.Tests;

/// <summary>
/// Dependency direction rules from AGENTS.md §9. Never weaken or skip these tests:
/// fix the dependency instead.
/// </summary>
[TestClass]
public class LayerDependencyTests
{
    private static readonly string[] HigherLayersOfCore =
    [
        "__P__.Application", "__P__.Persistence", "__P__.Identity", "__P__.API", "__P__.Infrastructure",
    ];

    private static readonly string[] HigherLayersOfApplication =
    [
        "__P__.Persistence", "__P__.Identity", "__P__.API", "__P__.Infrastructure",
    ];

    private static readonly string[] ForbiddenFrameworks =
    [
        "Microsoft.AspNetCore", "Microsoft.EntityFrameworkCore", "Npgsql", "Microsoft.Data.SqlClient",
    ];

    [TestMethod]
    public void Core_does_not_depend_on_higher_layers() => AssertNoReferences("__P__.Core", HigherLayersOfCore);

    [TestMethod]
    public void Core_does_not_depend_on_frameworks() => AssertNoReferences("__P__.Core", ForbiddenFrameworks);

    [TestMethod]
    public void Application_does_not_depend_on_infrastructure_layers() =>
        AssertNoReferences("__P__.Application", HigherLayersOfApplication);

    [TestMethod]
    public void Application_does_not_depend_on_frameworks() =>
        AssertNoReferences("__P__.Application", ForbiddenFrameworks);

    [TestMethod]
    public void Persistence_does_not_depend_on_web_or_identity_layers() =>
        AssertNoReferences("__P__.Persistence", ["__P__.API", "__P__.Identity"]);
// #if IDENTITY

    [TestMethod]
    public void Identity_does_not_depend_on_web_or_persistence_layers() =>
        AssertNoReferences("__P__.Identity", ["__P__.API", "__P__.Persistence"]);
// #endif

    private static void AssertNoReferences(string assemblyName, IEnumerable<string> forbidden)
    {
        var references = Assembly
            .Load(new AssemblyName(assemblyName))
            .GetReferencedAssemblies()
            .Select(a => a.Name ?? string.Empty);
        var violations = references
            .Where(r => forbidden.Any(f => r.Equals(f, StringComparison.Ordinal) || r.StartsWith(f + ".", StringComparison.Ordinal)))
            .ToList();
        Assert.IsEmpty(violations, $"{assemblyName} references forbidden assemblies: {string.Join(", ", violations)}");
    }
}
