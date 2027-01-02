using System.Xml.Linq;
using CustomerServiceChat.Modules.Identity;
using CustomerServiceChat.Sql;
using CustomerServiceChat.Web;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Xunit;

namespace CustomerServiceChat.ArchitectureTests;

public class BoundaryTests
{
    private const string Prefix = "CustomerServiceChat.Modules.";
    private static readonly Dictionary<string, string[]> Allowed = new()
    {
        ["Identity"] = ["Audit"],
        ["Conversations"] = ["Agents", "Messaging", "Identity", "Audit"],
        ["Messaging"] = [],
        ["Agents"] = ["Identity", "Audit"],
        ["Reporting"] = [],
        ["Audit"] = [],
        ["Shared"] = []
    };

    private static string Root()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir != null; dir = dir.Parent)
            if (File.Exists(Path.Combine(dir.FullName, "DatingApp.sln")))
                return dir.FullName;
        throw new DirectoryNotFoundException("Cannot find the source checkout.");
    }

    [Fact]
    public void ProjectEdgesPointInwardAndOnlyWebHostsTheTarget()
    {
        var solution = File.ReadAllText(Path.Combine(Root(), "DatingApp.sln")).Replace('\\', '/');
        Assert.Contains("API/API.csproj", solution);
        foreach (var (assembly, dependencies) in new[]
        {
            (typeof(Program).Assembly, new[] { "Modules", "Sql" }),
            (typeof(SqlRegistration).Assembly, new[] { "Modules" }),
            (typeof(BusinessRole).Assembly, Array.Empty<string>())
        })
        {
            var name = assembly.GetName().Name!;
            var file = $"src/{name}/{name}.csproj";
            Assert.Contains(file, solution);
            var project = XDocument.Load(Path.Combine(Root(), file));
            var references = project.Descendants("ProjectReference")
                .Select(e => Path.GetFileNameWithoutExtension(e.Attribute("Include")!.Value.Replace('\\', '/')));
            Assert.Equal(dependencies.Select(d => "CustomerServiceChat." + d), references.Order());
            Assert.Equal(name == "CustomerServiceChat.Web", assembly.EntryPoint != null);
            Assert.DoesNotContain(assembly.GetReferencedAssemblies(), r => r.Name == "API");
            if (name == "CustomerServiceChat.Modules")
            {
                Assert.Empty(project.Descendants("PackageReference"));
                Assert.Empty(project.Descendants("FrameworkReference"));
                Assert.All(assembly.GetReferencedAssemblies(), reference =>
                {
                    var name = reference.Name!;
                    // The coverage collector instruments even the contract assembly with netstandard.
                    Assert.True(name == "netstandard" || name.StartsWith("System.", StringComparison.Ordinal), name);
                    Assert.NotEqual("System.Linq.Queryable", name);
                    Assert.False(name.StartsWith("System.Net.", StringComparison.Ordinal), name);
                });
            }
        }
    }

    [Fact]
    public void EachFeatureHasAnOwnerAndObeysTheCallGraph()
    {
        var folder = Path.Combine(Root(), "src", "CustomerServiceChat.Modules");
        var trees = Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories)
            .Where(path => Path.GetRelativePath(folder, path).Split(Path.DirectorySeparatorChar)[0] is not ("bin" or "obj"))
            .Select(path => CSharpSyntaxTree.ParseText(File.ReadAllText(path), path: path));
        var owners = typeof(BusinessRole).Assembly.GetExportedTypes().Select(t => Owner(t.Namespace!)).ToHashSet();
        Assert.Subset(owners, Allowed.Keys.Where(k => k != "Shared").ToHashSet());
        Assert.Empty(Violations(trees));
    }

    private static string Owner(string ns)
    {
        Assert.StartsWith(Prefix, ns);
        var name = ns[Prefix.Length..].Split('.')[0];
        Assert.Contains(name, Allowed.Keys);
        return name;
    }

    // Resolve identifiers rather than matching "using" text, including aliases and method bodies.
    private static IEnumerable<string> Violations(IEnumerable<SyntaxTree> sources)
    {
        var compilation = CSharpCompilation.Create("Modules", sources,
            Directory.EnumerateFiles(Path.GetDirectoryName(typeof(object).Assembly.Location)!, "System.*.dll")
                .Select(path => MetadataReference.CreateFromFile(path)),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        Assert.Empty(compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error));
        foreach (var tree in compilation.SyntaxTrees)
        {
            var model = compilation.GetSemanticModel(tree);
            foreach (var node in tree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
            {
                var symbol = model.GetSymbolInfo(node).Symbol;
                if (symbol == null || symbol is INamespaceSymbol) continue;
                // For positional parameters Roslyn can return the declaring namespace itself.
                var enclosing = model.GetEnclosingSymbol(node.SpanStart);
                var source = enclosing as INamespaceSymbol ?? enclosing?.ContainingNamespace;
                if (source == null || source.IsGlobalNamespace) continue;
                var from = Owner(source.ToDisplayString());
                var ns = symbol.ContainingNamespace?.ToDisplayString();
                if (ns == null || !ns.StartsWith(Prefix, StringComparison.Ordinal)) continue;
                var to = Owner(ns);
                if (from != to && to != "Shared" && !Allowed[from].Contains(to))
                    yield return $"{from} cannot depend on {to}";
            }
        }
    }

    [Fact]
    public void PositionalRecordParametersRespectTheDeclaringModulesEdges()
    {
        var sample = CSharpSyntaxTree.ParseText("""
            namespace CustomerServiceChat.Modules.Identity { internal enum Role { Agent } }
            namespace CustomerServiceChat.Modules.Conversations { internal record Granted(Identity.Role Role); }
            namespace CustomerServiceChat.Modules.Messaging { internal record Denied(Identity.Role Role); }
            """);
        Assert.Equal("Messaging cannot depend on Identity", Assert.Single(Violations([sample])));
    }

    [Fact]
    public void AQualifiedReverseCallInsideAMethodIsRejected()
    {
        var sample = CSharpSyntaxTree.ParseText("""
            namespace CustomerServiceChat.Modules.Conversations { internal enum State { Waiting } }
            namespace CustomerServiceChat.Modules.Messaging
            {
                internal class Example { internal int Read() => (int)Conversations.State.Waiting; }
            }
            """);
        Assert.Contains("Messaging cannot depend on Conversations", Violations([sample]));
    }
}
