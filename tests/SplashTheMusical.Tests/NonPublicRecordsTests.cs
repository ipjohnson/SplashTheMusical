using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests;

/// <summary>
/// The records of the core and the layout project that are not public API against Fixtures/non-public-records.txt, which
/// gives the reason each one is a record. The members the compiler writes for a record make the assembly larger, so any
/// other type is a plain class or struct.
/// </summary>
public class NonPublicRecordsTests
{
	private const string List = "tests/SplashTheMusical.Tests/Fixtures/non-public-records.txt";

	private static readonly SymbolDisplayFormat FullName =
		SymbolDisplayFormat.FullyQualifiedFormat.WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted);

	[VerifyTest]
	public void EveryNonPublicRecordIsListedWithItsReason()
	{
		var records = new SortedDictionary<string, string>(StringComparer.Ordinal);
		foreach (var project in new[] { "SplashTheMusical", "SplashTheMusical.Layout" })
		{
			var sources = Sources(Path.Combine(Repository.Root(), "src", project));
			sources.Should().NotBeEmpty();
			foreach (var (name, place) in NonPublicRecords(sources))
			{
				records[name] = place;
			}
		}

		var problems = Problems(records, File.ReadAllLines(Repository.Resolve(List)));

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("internal sealed record A(int X);", "A")]
	[Row("record A;", "A")]
	[Row("internal record class A;", "A")]
	[Row("internal readonly record struct A(int X);", "A")]
	[Row("file record A;", "A")]
	[Row("namespace N; internal record A<T>(T X);", "N.A<T>")]
	[Row("public class C { record A; }", "C.A")]
	[Row("public class C { private protected record A; }", "C.A")]
	[Row("internal class C { public record struct A; }", "C.A")]
	[Row("public partial class C; partial class C { internal record A; }", "C.A")]
	public void ARecordThatIsNotPublicApiIsFound(string source, string name)
	{
		var records = NonPublicRecords([("A.cs", source)]);

		string.Join(' ', records.Keys).Should().Be(name);
		records[name].Should().Be("A.cs:1");
	}

	[VerifyTest]
	[Row("public sealed record A(int X);")]
	[Row("public readonly record struct A(int X);")]
	[Row("public class C { public record A; }")]
	[Row("public class C { protected record A; }")]
	[Row("public class C { protected internal record A; }")]
	[Row("public interface I { record A; }")]
	[Row("public partial record A; partial record A { public int X { get; init; } }")]
	[Row("public partial class C; partial class C { public record A; }")]
	[Row("internal sealed class A(int x) { public int X { get; } = x; }")]
	[Row("// internal record A;\ninternal class C { public string record = \"internal record A;\"; }")]
	public void APublicRecordAndAnotherTypeAreNotFound(string source) =>
		NonPublicRecords([("A.cs", source)]).Should().BeEmpty();

	[VerifyTest]
	public void AListedRecordWithAReasonIsNoProblem() =>
		Problems(new() { ["N.A"] = "A.cs:3" }, ["# A comment", "", "N.A\tA key of a set."]).Should().BeEmpty();

	[VerifyTest]
	public void ARecordTheListDoesNotNameFailsWithItsNameAndPlace()
	{
		var problem = Single(Problems(new() { ["N.A"] = "A.cs:3" }, []));

		problem.Should().Contain("A.cs:3: N.A is a record that is not public API");
	}

	[VerifyTest]
	[Row("N.A")]
	[Row("N.A\t ")]
	public void AnEntryWithoutAReasonFails(string line)
	{
		var problem = Single(Problems(new() { ["N.A"] = "A.cs:3" }, [line]));

		problem.Should().Contain($"{List}:1: N.A has no reason");
	}

	[VerifyTest]
	public void AnEntryWhoseRecordIsGoneFails()
	{
		var problem = Single(Problems([], ["N.A\tA key of a set."]));

		problem.Should().Contain($"{List}:1: N.A is no non-public record");
	}

	[VerifyTest]
	public void ASecondEntryOfARecordFails()
	{
		var problem = Single(Problems(new() { ["N.A"] = "A.cs:3" }, ["N.A\tA key of a set.", "N.A\tCopied using with."]));

		problem.Should().Contain($"{List}:2: N.A is listed twice");
	}

	private static List<string> Problems(SortedDictionary<string, string> records, string[] list)
	{
		var problems = new List<string>();
		var listed = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < list.Length; i++)
		{
			if (list[i].Length == 0 || list[i][0] == '#')
			{
				continue;
			}

			var tab = list[i].IndexOf('\t', StringComparison.Ordinal);
			var name = tab < 0 ? list[i] : list[i][..tab];
			if (!listed.Add(name))
			{
				problems.Add($"{List}:{i + 1}: {name} is listed twice. Remove one line.");
			}
			else if (!records.ContainsKey(name))
			{
				problems.Add($"{List}:{i + 1}: {name} is no non-public record of the two projects. Remove its line.");
			}
			else if (tab < 0 || string.IsNullOrWhiteSpace(list[i][tab..]))
			{
				problems.Add($"{List}:{i + 1}: {name} has no reason. Write a tab and the reason after the name.");
			}
		}

		foreach (var (name, place) in records)
		{
			if (!listed.Contains(name))
			{
				problems.Add($"{place}: {name} is a record that is not public API. Make it a plain class or struct, as AGENTS.md says under Conventions, or add it with its reason to {List}.");
			}
		}

		return problems;
	}

	/// <summary>The records of one project that are not public API, by full name, each with the place of its first declaration.</summary>
	private static SortedDictionary<string, string> NonPublicRecords(IReadOnlyList<(string Path, string Text)> sources)
	{
		// Without references the compilation still knows what each declaration says, with the parts of a partial type merged.
		var options = new CSharpParseOptions(LanguageVersion.Latest);
		var trees = sources.AsParallel().AsOrdered().Select(source => CSharpSyntaxTree.ParseText(source.Text, options, source.Path)).ToList();
		var records = new SortedDictionary<string, string>(StringComparer.Ordinal);
		Add(CSharpCompilation.Create("Sources", trees).Assembly.GlobalNamespace, isPublic: true);
		return records;

		void Add(INamespaceOrTypeSymbol container, bool isPublic)
		{
			foreach (var member in container.GetMembers().OfType<INamespaceOrTypeSymbol>())
			{
				var memberIsPublic = isPublic && (member.IsNamespace || member.DeclaredAccessibility
					is Accessibility.Public or Accessibility.Protected or Accessibility.ProtectedOrInternal);
				if (member is INamedTypeSymbol { IsRecord: true } && !memberIsPublic)
				{
					var place = member.Locations[0].GetLineSpan();
					records[member.ToDisplayString(FullName)] = $"{place.Path}:{place.StartLinePosition.Line + 1}";
				}

				Add(member, memberIsPublic);
			}
		}
	}

	private static List<(string Path, string Text)> Sources(string folder)
	{
		var sources = new List<(string Path, string Text)>();
		foreach (var path in Directory.EnumerateFiles(folder, "*.cs", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
		{
			var parts = Path.GetRelativePath(folder, path).Split(Path.DirectorySeparatorChar);
			if (Array.IndexOf(parts, "bin") < 0 && Array.IndexOf(parts, "obj") < 0)
			{
				sources.Add((Path.GetRelativePath(Repository.Root(), path).Replace(Path.DirectorySeparatorChar, '/'), File.ReadAllText(path)));
			}
		}

		return sources;
	}
}
