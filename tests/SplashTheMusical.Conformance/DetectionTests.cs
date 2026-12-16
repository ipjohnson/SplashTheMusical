using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Conformance;

/// <summary>Detection on every corpus case mermaid.js accepts against the oracle's <c>type</c> fact.</summary>
public class DetectionTests
{
	[VerifyTest]
	public void EveryAcceptedCaseIsDetectedAsTheTypeTheOracleRecorded()
	{
		// tools/oracle registers ZenUML as an external diagram, as a host adds a module.
		var mermaid = new Mermaid(modules: [new ZenUmlDetector()]);
		var checkedCases = 0;
		var problems = new List<string>();
		var listed = LedgerFolder.ListedBugs(Level.L1);
		foreach (var name in CorpusCheck.Cases(CorpusCheck.CorpusRoot))
		{
			var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
			if (!oracle.Accepted)
			{
				continue;
			}

			var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
			var expected = oracle.Facts.First(f => f.StartsWith("type\t", StringComparison.Ordinal))["type\t".Length..];
			if (!PreambleParser.TryParse(source, new Preamble(), [], ResourceLimits.Unlimited, out var bodyStart))
			{
				problems.Add($"{name}: the preamble did not parse");
				continue;
			}

			var detected = mermaid.DetectType(source, bodyStart, out _);
			if (detected != expected && !listed.Lists(name))
			{
				problems.Add($"{name}: oracle {expected}, stm {detected ?? "none"}");
			}

			checkedCases++;
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		checkedCases.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void ASourceOfNoKnownTypeGivesMermaidsError()
	{
		var parsed = Mermaid.Default.TryParse("%%{init: {}}%%\n%% a comment\nnot a diagram %% trailing\nsecond line", out var document, out var diagnostics);

		parsed.Should().BeFalse();
		document.Should().BeNull();
		diagnostics.Should().HaveCount(1);
		diagnostics[0].Message.Should().Be("No diagram type detected matching given configuration for text: not a diagram\nsecond line");
		diagnostics[0].Line.Should().Be(3);
	}

	[VerifyTest]
	public void TheC4KeywordsAfterTheFirstMatchAnywhereOutsideComments()
	{
		Detect("flowchart LR\n  a[C4Container] --> b").Should().Be("c4");
		Detect("flowchart LR\n  %% C4Container\n  a --> b").Should().Be("flowchart-v2");
		Detect("%%{init: {\"x\": \"C4Dynamic\"}}%%\nflowchart LR").Should().Be("flowchart-v2");
		Detect("mindmap\n  C4Container").Should().Be("mindmap");
	}

	[VerifyTest]
	public void KeywordsMatchAsMermaidsExpressionsDo()
	{
		Detect("graphs").Should().Be("flowchart-v2");
		Detect("flowchart-elk TD").Should().Be("flowchart-elk");
		Detect("agentflow-betax").Should().BeNull();
		Detect("agentflow-beta%% c\n").Should().Be("agentflow");
		Detect("ISHIKAWA-beta").Should().Be("ishikawa");
		Detect("ishikawas").Should().BeNull();
		Detect("Railroad-EBNF-beta").Should().Be("railroadEbnf");
		Detect("usecase-beta:").Should().BeNull();
		Detect("cynefin-beta:").Should().Be("cynefin");
		Detect("  Error  \n").Should().Be("error");
		Detect("---\nx").Should().Be("---");
		Detect("%%\ninfo").Should().Be("info");
		Detect("%%{} not a directive\ninfo").Should().Be("info");
		Detect("%%{ word as a directive\ninfo").Should().BeNull();
	}

	private static string? Detect(string source)
	{
		var bodyStart = PreambleParser.TryParse(source, new Preamble(), [], ResourceLimits.Unlimited, out var start) ? start : 0;
		return Mermaid.Default.DetectType(source, bodyStart, out _);
	}

	private sealed class Preamble : MermaidDocument
	{
		public override string DiagramType => "";
	}

	/// <summary>The detector of <c>@mermaid-js/mermaid-zenuml</c>, <c>/^\s*zenuml/</c>. The other parts are not used.</summary>
	private sealed class ZenUmlDetector : IDiagramModule
	{
		public string DiagramType => "zenuml";

		public bool Detect(ReadOnlySpan<char> text) => text.StartsWith("zenuml", StringComparison.Ordinal);

		public MermaidDocument? ParseDocument(ReadOnlySpan<char> source, DiagramParseContext context) => throw new NotSupportedException();

		public void WriteDocument(MermaidDocument document, StringBuilder output) => throw new NotSupportedException();

		public DiagramLayout LayoutDocument(MermaidDocument document, DiagramRenderContext context) => throw new NotSupportedException();

		public void RenderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) =>
			throw new NotSupportedException();
	}
}
