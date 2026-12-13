using SplashTheMusical.Diagrams.Architecture;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("architecture", ...)</c>, the parser of mermaid 12.3.0, and
/// of <c>architectureDb.ts</c>'s checks.
/// </summary>
public class ArchitectureParserTests
{
	[VerifyTest]
	[Row("architecture-beta")]
	[Row("\n\narchitecture-beta\n")]
	[Row("architecture-beta service a")]
	[Row("architecture-beta %% c\n  service a")]
	[Row("architecture-beta\n  group g\n  service a(server)[A] in g\n  junction j in g\n")]
	[Row("architecture-beta\n  service a in g\n  group g\n")]
	[Row("architecture-beta\n  service a\n  service b\n  a:L -- R:b")]
	[Row("architecture-beta\n  group g\n  group h\n  service a in g\n  service b in h\n  a{group}:L <-[x y]-> R:b{group}\n")]
	[Row("architecture-beta\n  service a\n  service b\n  service c\n  align column a b c\n")]
	[Row("architecture-beta\n  service inside\n  service groups\n  service in-side_2\n  service 1b\n  service _a\n")]
	[Row("architecture-beta\n  group g [ t ]")]
	[Row("architecture-beta\n  service a['it\\'s']")]
	[Row("architecture-beta\n  service a[\"multi\nline\"]")]
	[Row("architecture-beta\n  service a[x]in g\n  group g")]
	[Row("architecture-beta\r\n  service a\r\n  service b\r\n")]
	[Row("architecture-beta\n---\nx: 1\n---\n    service a(server)[A]\n")]
	[Row("architecture-beta\n    service a(server)[A]\n---\nfoo\n---\n    service b(server)[B]\n")]
	[Row("architecture-beta\n---  \n---\n  service a")]
	[Row("architecture-beta\n  service a\n---\n---\n---\n  service b")]
	public void AcceptsWhatTheGrammarAndTheDbAccept(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[VerifyTest]
	[Row("architecture-betax")]
	[Row("architecture")]
	[Row("architecture-beta group g service a")]
	[Row("architecture-beta\n  service Backend")]
	[Row("architecture-beta\n  service titlex")]
	[Row("architecture-beta\n  service in")]
	[Row("architecture-beta\n  service a b")]
	[Row("architecture-beta\n  service a(server) \"x\"")]
	[Row("architecture-beta\n  service a \"x\" (y)")]
	[Row("architecture-beta\n  service a\n  service b\n  align row a")]
	[Row("architecture-beta\n  service a\n  service b\n  a:L - R:b")]
	[Row("architecture-beta\n  service a\n  service b\n  a:L --- R:b")]
	[Row("architecture-beta\n  service a\n  service b\n  a:X -- R:b")]
	[Row("architecture-beta\n  service a\n  service b\n  a:L -- R:b c")]
	[Row("architecture-beta\n  group a(x y)")]
	[Row("architecture-beta\n  service a[]")]
	[Row("architecture-beta\n  service é")]
	[Row("architecture-beta\n  junction j(x)")]
	[Row("architecture-beta\n  service a-b--c-")]
	[Row("architecture-beta\n  service a\n---\n---x")]
	[Row("architecture-beta\n  service a\n  service b\n  a:L ---\n-- R:b")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[VerifyTest]
	[Row("architecture-beta\n  service a\n  junction a\n", "The junction id [a] is already in use by another node")]
	[Row("architecture-beta\n  group a in b\n  group b\n", "The group [a]'s parent does not exist. Please make sure the parent is created before this group")]
	[Row("architecture-beta\n  group a in a\n", "The group [a] cannot be placed within itself")]
	[Row("architecture-beta\n  service a\n  service b in a\n", "The service [b]'s parent is not a group")]
	[Row("architecture-beta\n  service a\n  junction j in a\n", "The junction [j]'s parent is not a group")]
	[Row("architecture-beta\n  service a in __proto__\n", "The service [a]'s parent does not exist. Please make sure the parent is created before this service")]
	[Row("architecture-beta\n  group g\n  service a\n  a:L -- R:g\n", "Cannot read properties of undefined (reading 'in')")]
	[Row("architecture-beta\n  service a\n  a:L -- R:missing\n", "The right-hand id [missing] does not yet exist. Please create the service/group before declaring an edge to it.")]
	[Row("architecture-beta\n  group g\n  service a in g\n  service b in g\n  a:R -- L:b{group}\n", "The right-hand id [b] is modified to traverse the group boundary, but the edge does not pass through two groups.")]
	[Row("architecture-beta\n  group g\n  service a\n  align row g a\n", "align row references [g], which is not a service or junction")]
	[Row("architecture-beta\n  service a\n  service b\n  align column a b a\n", "align column lists [a] more than once")]
	public void RefusesWhatTheDbThrowsOn(string source, string message)
	{
		Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();
		diagnostics.Single().Message.Should().Be(message);
	}

	[VerifyTest]
	public void RefusesToDrawTwoEdgesCytoscapeGivesOneId()
	{
		var document = Mermaid.Default.Parse("architecture-beta\n  service a\n  service b\n  a:R -- L:b\n  a:T -- B:b\n");

		Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(document)).Message.Should().Contain("Can not create second element with ID `a-b`");
		ArchitectureModule.DuplicateElementId(Parse("architecture-beta\n  service a\n  service b\n  a:R -- L:b\n  b:L -- R:a\n")).Should().BeNull();
		ArchitectureModule.DuplicateElementId(Parse("architecture-beta\n  service a\n  service b\n  service a-b\n  a:R -- L:b\n")).Should().Be("a-b");
	}

	[VerifyTest]
	public void ReadsEveryStatement()
	{
		var document = Parse("""
			architecture-beta
			    title  Cloud   view %% c
			    accTitle: a title
			    group outer(logos:aws)[Outer]
			    group inner(cloud) in outer
			    service db(database)[ Database ] in inner
			    service txt "a \"b\"\n" ["Main \"API\""]
			    junction j in outer
			    db{group}:L <-[ label ]- R:txt
			    txt:T --> B:j
			    align row db txt j
			""".Replace("\r\n", "\n", StringComparison.Ordinal));

		document.DiagramTitle.Should().Be("Cloud view");
		document.AccessibilityTitle.Should().Be("a title");
		document.Groups.Select(g => (g.Id, g.Icon, g.Title, g.Parent)).Should().Equal([("outer", "logos:aws", "Outer", null), ("inner", "cloud", null, "outer")]);
		document.Services.Select(s => (s.Id, s.Icon, s.IconText, s.Title, s.Parent)).Should().Equal([("db", "database", null, "Database", "inner"), ("txt", null, "a \"b\"\n", "Main \"API\"", null)]);
		document.Junctions.Select(j => (j.Id, j.Parent)).Should().Equal([("j", "outer")]);
		document.Edges.Select(e => (e.LhsId, e.LhsDir, e.LhsInto, e.LhsGroup, e.RhsId, e.RhsDir, e.RhsInto, e.RhsGroup, e.Title)).Should().Equal(
			[("db", ArchitectureDirection.Left, true, true, "txt", ArchitectureDirection.Right, false, false, "label"),
			("txt", ArchitectureDirection.Top, false, false, "j", ArchitectureDirection.Bottom, true, false, null)]);
		document.Alignments.Single().Direction.Should().Be(ArchitectureAlignmentDirection.Row);
		document.Alignments.Single().Members.Should().Equal(["db", "txt", "j"]);
	}

	[VerifyTest]
	[Row("[x]", "x")]
	[Row("[  spaced  out  ]", "spaced  out")]
	[Row("[\"say \\\"hi\\\"\"]", "say \"hi\"")]
	[Row("['it\\'s']", "it's")]
	[Row("[\"  padded  \"]", "padded")]
	[Row("[\"]", "")]
	[Row("[\"\"]", "")]
	[Row("[\"a\" b]", "\"a\" b")]
	[Row("[\"a\\\\\"]", "a\\\\")]
	public void ReadsATitleAsTheValueConverterDoes(string title, string expected) =>
		Parse($"architecture-beta\n  service a{title}\n").Services.Single().Title.Should().Be(expected);

	[VerifyTest]
	public void SkipsAYamlBlockBetweenStatementsAsTheLongerAlternativeOfTheDashKeywords()
	{
		var document = Parse("architecture-beta\n    service a(server)[A]\n---\nfoo\n---\n    service b(server)[B]\n");

		document.Services.Select(s => s.Id).Should().Equal(["a", "b"]);
	}

	[VerifyTest]
	public void KeepsTheLastTitleAndAnEmptyOne()
	{
		Parse("architecture-beta\n title a\n title b\n").DiagramTitle.Should().Be("b");
		Parse("architecture-beta title a\ntitle\n").DiagramTitle.Should().Be("");
		Parse("architecture-beta\n").DiagramTitle.Should().BeNull();
	}

	[VerifyTest]
	public void ReportsTheFirstErrorWhereLangiumDoes()
	{
		Mermaid.Default.TryParse("architecture-beta\n  service Backend(server)[B]", out _, out var diagnostics).Should().BeFalse();
		diagnostics.Single().Message.Should().Be("Parsing failed:  Parse error on line 2, column 11: Expecting token of type 'ID' but found `B`.");
	}

	[VerifyTest]
	public void ReusesOneStringPerId()
	{
		var document = Parse("architecture-beta\n group g\n service a in g\n service b in g\n a:L -- R:b\n");

		ReferenceEquals(document.Groups[0].Id, document.Services[0].Parent).Should().BeTrue();
		ReferenceEquals(document.Services[0].Id, document.Edges[0].LhsId).Should().BeTrue();
	}

	private static ArchitectureDocument Parse(string source) => (ArchitectureDocument)Mermaid.Default.Parse(source);
}
