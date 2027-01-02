using CsCheck;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The notes of <c>docs/enhanced-diagrams.md</c> in a flowchart and a swimlane diagram: where each goes, its warnings and the write.</summary>
public class FlowchartAnnotationTests
{
	/// <summary>A source in the writer's own form, with a note above each node, edge and subgraph.</summary>
	private const string Library = """
		%% @subtitle How a book comes back
		%% @note Two desks: one of them is a machine
		flowchart TB
		    %% @note The reader's own copy
		    desk["Front desk"]
		    shelf
		    %% @note Asks @ada for #35; 100%% of it
		    %% @note Closed on Monday
		    cart
		    %% @note One in nine is late
		    desk -->|sorted| cart
		    cart --> shelf
		    %% @note Once a day
		    cart --> cart
		    %% @note Behind the wall
		    subgraph back["Back room"]
		        cart
		        %% @note An inner part
		        subgraph inner
		            shelf
		        end
		    end

		""";

	[VerifyTest]
	[Row("flowchart TB", "\n")]
	[Row("flowchart TB", "\r\n")]
	[Row("flowchart TB", "\r")]
	[Row("graph LR", "\n")]
	[Row("flowchart-elk TB", "\n")]
	[Row("swimlane-beta TB", "\n")]
	public void EachNoteIsKeptAboveItsStatementThroughAWrite(string header, string newLine)
	{
		var source = Library.Replace("flowchart TB", header, StringComparison.Ordinal);
		var (document, warnings) = Parse(source.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be("subtitle=How a book comes back 1:4|note=Two desks: one of them is a machine 2:4");
		Parts(document).Should().Equal(
			["desk: note=The reader's own copy 4:8",
			"cart: note=Asks @ada for #35; 100%% of it 7:8|note=Closed on Monday 8:8",
			"desk-cart: note=One in nine is late 10:8",
			"cart-cart: note=Once a day 13:8",
			"inner: note=An inner part 18:12",
			"back: note=Behind the wall 15:8"]);
		Mermaid.Default.Write(document).Should().Be(source);
	}

	/// <summary>A statement with an edge that it adds is about that edge, and one without is about its first node.</summary>
	[VerifyTest]
	[Row("%% @note x\nA --> B --> C", "A-B: note=x")]
	[Row("A --> B\n%% @note x\nB --> C & D", "B-C: note=x")]
	[Row("%% @note x\nA & B --> C", "A-C: note=x")]
	[Row("%% @note x\nA[One] & B", "A: note=x")]
	[Row("%% @note x\nA@{ shape: cyl }", "A: note=x")]
	[Row("A e1@--> B\n%% @note x\ne1@{ animate: true }", "A-B: note=x")]
	[Row("%% @note x\n\n%% plain\nA", "A: note=x")]
	[Row("%%@note x  \n%% \nA", "A: note=x")]
	[Row("A; B\n%% @note x\nC; D", "C: note=x")]
	[Row("%%{init: {}}%% %% @note x\nA", "A: note=x")]
	[Row("%% @note x\nA\n%% @note y\nA[One]", "A: note=x|note=y")]
	[Row("A\n%% @note x\nstyle A fill:#fff", "A: note=x")]
	[Row("A\nB\n%% @note x\nclass B,A old", "B: note=x")]
	[Row("A\n%% @note x\nclick A \"https://example.com\"", "A: note=x")]
	[Row("A --> B --> C\n%% @note x\nlinkStyle 1,0 stroke:#f00", "B-C: note=x")]
	[Row("%% @note x\nA --> B\n%% @note y\nlinkStyle 0 stroke:#f00", "A-B: note=x|note=y")]
	[Row("%% @note x\nsubgraph S\nA\nend", "S: note=x")]
	[Row("%% @note x\nsubgraph S[One two]\n%% @note y\nA\nend", "A: note=y/S: note=x")]
	[Row("%% @note x\nsubgraph One two\nA\nend", "subGraph0: note=x")]
	[Row("subgraph S\n%% @note x\ndirection LR\nA\nend", "S: note=x")]
	[Row("%% @note x\nsubgraph S\n%% @note y\nsubgraph T\n%% @note z\ndirection LR\nA\nend\nend", "T: note=y|note=z/S: note=x")]
	[Row("subgraph S\nA\nend\n%% @note x\nS --> B", "S-B: note=x")]
	[Row("subgraph S\nA\nend\n%% @note x\nstyle S fill:#fff", "S: note=x")]
	[Row("%% @note x\nstyle S fill:#fff\nsubgraph S\nA\nend", "S: note=x")]
	public void ANoteIsAboutWhatTheNextStatementAdds(string statements, string expected)
	{
		foreach (var header in new[] { "flowchart TD\n", "swimlane-beta TD\n" })
		{
			var (document, warnings) = Parse(header + statements + "\n");

			warnings.Should().BeEmpty();
			document.DiagramAnnotations.Should().BeEmpty();
			string.Join('/', Parts(document, places: false)).Should().Be(expected, header);
			var written = Mermaid.Default.Write(document);
			var again = Parse(written).Document;
			string.Join('/', Parts(again, places: false)).Should().Be(expected, written);
			Mermaid.Default.Write(again).Should().Be(written);
		}
	}

	[VerifyTest]
	public void TheWholeDiagramsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @note in the front matter"
			---
			%% @source The handbook
			flowchart
			%% @note Above the direction
			direction LR
			%% @note Above the accessibility title
			accTitle: The library
			%% @note Above the description
			accDescr {
			  two
			  lines
			}
			%% @note Above a style's definition
			classDef old fill:#f9f
			%%{init: {"theme": "dark"}}%%
			A --> B
			%% @note Above the style of every edge
			linkStyle default stroke:#f00
			subgraph S
			  %% @leftout The price
			  %% @view matrix
			  C
			end
			%% @subtitle Below the nodes
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"source=The handbook 4:4|note=Above the direction 6:4|note=Above the accessibility title 8:4|note=Above the description 10:4|note=Above a style's definition 15:4|leftout=The price 22:6|view=matrix 23:6|subtitle=Below the nodes 26:4|note=Above the style of every edge 19:4");
		Parts(document).Should().BeEmpty();
		var written = Mermaid.Default.Write(document);
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("flowchart TD\nA\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("flowchart TD\nsubgraph S\nA\n%% @note Late\nend\nB\n", "4:4: warning: '@note' has no statement under it.")]
	[Row("flowchart TD\n%% @note a %%{ }\nA\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	[Row("flowchart TD\n%% @noet Less\nA\n", "2:4: warning: A flowchart has no word '@noet'. Did you mean '@note'? Its words are @view, @title, @subtitle, @source, @leftout, @look and @note.")]
	[Row("swimlane-beta TD\n%% @noet Less\nA\n", "2:4: warning: A swimlane diagram has no word '@noet'. Did you mean '@note'? Its words are @title, @subtitle, @source, @leftout, @look and @note.")]
	[Row("flowchart TD\n%% @note\nA\n", "2:4: warning: '@note' takes a text, and none is given.")]
	public void AProblemIsAWarningAndTheDiagramDrawsTheSame(string source, string warning)
	{
		var (document, warnings) = Parse(source);

		warnings.Should().Equal([warning]);
		_ = Parse(Mermaid.Default.Write(document));
		if (!warning.Contains("no statement", StringComparison.Ordinal) && !warning.Contains("directive", StringComparison.Ordinal))
		{
			var plain = string.Join('\n', source.Split('\n').Where(l => !l.StartsWith("%%", StringComparison.Ordinal)));
			Mermaid.Default.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(plain));
		}
	}

	/// <summary>Comments between any lines of a flowchart change none of its nodes, edges and subgraphs.</summary>
	[VerifyTest]
	public void TheStatementsAreTheSameWithTheCommentsAsWithout()
	{
		string[] lines =
		[
			"flowchart TD", "accTitle: T", "accDescr {", "one", "}", "subgraph S [One]", "direction LR", "A --> B & C", "subgraph T", "D", "end", "end",
			"A -->|has| D; B", "E e1@--> A", "e1@{ animate: true }", "style A fill:#fff", "linkStyle 0,1 stroke:#333", "class B,S old", "click A \"https://example.com\"", "classDef old fill:#f00",
		];
		string[] comments = ["%% @note Yes: 5", "  %% @note Less #1; or #quot;", "%%@note A --> B", "%% @title end", "%% @note } %", "%% @note"];
		var plain = Statements(Parse(string.Join('\n', lines)).Document);

		Gen.Select(Gen.Int[0, lines.Length], Gen.Int[0, comments.Length - 1]).Array[1, 8].Sample(places =>
		{
			var commented = new List<string>();
			for (var i = 0; i <= lines.Length; i++)
			{
				commented.AddRange(places.Where(p => p.Item1 == i).Select(p => comments[p.Item2]));
				if (i < lines.Length)
				{
					commented.Add(lines[i]);
				}
			}

			var source = string.Join('\n', commented);
			Statements(Parse(source).Document).Should().Be(plain, source);
		});
	}

	[VerifyTest]
	[Row("Note", "less", "a word with a capital")]
	[Row("note", "", "an empty value")]
	[Row("note", " less", "space before the value")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("view", "matrix", "a word of the whole diagram above a statement")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		MermaidAnnotation[] annotations = [new(word, value)];
		FlowchartDocument[] documents =
		[
			new() { Nodes = { new FlowchartNode("A") { Annotations = annotations } } },
			new() { Nodes = { new FlowchartNode("A") }, Edges = { new FlowchartEdge("A", "A", "L_A_A_0") { Annotations = annotations } } },
			new() { Subgraphs = { new FlowchartSubgraph("S", "S") { Annotations = annotations } } },
		];
		foreach (var document in documents)
		{
			Action write = () => Mermaid.Default.Write(document);

			write.Should().Throw<ArgumentException>(reason);
		}
	}

	[VerifyTest]
	public void ADiagramThatDoesNotParseStillReportsItsError()
	{
		foreach (var broken in new[] { "%% @noet Less\nA --> [", "%% @note x\nsubgraph S\nA", "A\n%% @note x\nlinkStyle 4 stroke:#f00" })
		{
			Mermaid.Default.TryParse("flowchart TD\n" + broken + "\n", out _, out var diagnostics).Should().BeFalse(broken);

			diagnostics.Count(d => d.Severity == DiagnosticSeverity.Error).Should().Be(1, broken);
		}
	}

	private static List<string> Parts(FlowchartDocument document, bool places = true) =>
	[
		.. document.Nodes.Where(n => n.Annotations.Count > 0).Select(n => $"{n.Id}: {Text(n.Annotations, places)}"),
		.. document.Edges.Where(e => e.Annotations.Count > 0).Select(e => $"{e.Start}-{e.End}: {Text(e.Annotations, places)}"),
		.. document.Subgraphs.Where(s => s.Annotations.Count > 0).Select(s => $"{s.Id}: {Text(s.Annotations, places)}"),
	];

	/// <summary>The document as a write gives it without its annotations.</summary>
	private static string Statements(FlowchartDocument document)
	{
		document.DiagramAnnotations = [];
		document.Nodes.ForEach(n => n.Annotations = []);
		document.Edges.ForEach(e => e.Annotations = []);
		document.Subgraphs.ForEach(s => s.Annotations = []);
		return Mermaid.Default.Write(document);
	}

	private static (FlowchartDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((FlowchartDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations, bool places = true) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value}{(places ? $" {a.Line}:{a.Column}" : "")}"));
}
