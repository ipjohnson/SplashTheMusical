using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// mermaid.js's three edge animations: the corpus cases that use them carry the oracle's animation facts, STM gives the
/// same facts, and a drawing that animates otherwise fails L1.
/// </summary>
public class EdgeAnimationTests
{
	private static readonly string[] Kinds = ["edge-animation", "edge-plays", "class-plays", "edge-step-dot", "edge-step-highlight", "media-rule", "edge-step-badge"];

	[VerifyTest]
	[Row("flowchart/docs-flowchart-087")]
	[Row("flowchart/docs-flowchart-088")]
	[Row("flowchart/docs-flowchart-089")]
	[Row("flowchart/docs-flowchart-090")]
	[Row("flowchart/docs-flowchart-091")]
	[Row("flowchart/e2e-flowchart-nightly-check-classic-03-40-should-add-edge-animation")]
	[Row("flowchart/e2e-flowchart-nightly-check-handdrawn-03-fdh49-should-add-edge-animation")]
	[Row("flowchart/parser-flow-node-data-030")]
	[Row("flowchart/parser-flow-node-data-031")]
	[Row("flowchart/parser-flow-node-data-032")]
	[Row("flowchart/parser-flow-node-data-033")]
	[Row("flowchart/parser-flow-node-data-035")]
	[Row("flowchart/stm-edge-animation-classdef")]
	[Row("flowchart/stm-edge-step-dagre")]
	[Row("flowchart/stm-edge-step-numbers")]
	public void StmAnimatesTheEdgesAsMermaidJsDoes(string name)
	{
		var oracle = OracleFiles.Read(CorpusCheck.CorpusRoot, name);
		var comparison = CorpusComparison.Run(CorpusCheck.CorpusRoot, name, new StmFactsProvider());

		oracle.Facts.Any(IsAnimation).Should().BeTrue($"{name} has no animation fact");
		comparison[Level.L1].Outcome.Should().Be(Outcome.Pass, $"{string.Join('\n', comparison[Level.L1].Differences)}");
		comparison[Level.L2].Outcome.Should().Be(Outcome.Pass, $"{string.Join('\n', comparison[Level.L2].Differences)}");
	}

	[VerifyTest]
	[Row("flowchart/docs-flowchart-087", " edge-animation-fast\"", "\"", "edge-animation")]
	[Row("flowchart/docs-flowchart-089", "running dash", "running edge-animation-frame", "edge-plays")]
	[Row("flowchart/docs-flowchart-091", "begin=\"0.5s;", "begin=\"0s;", "edge-step-dot")]
	[Row("flowchart/docs-flowchart-091", "stroke-opacity=\"0.6\"", "stroke-opacity=\"1\"", "edge-step-highlight")]
	[Row("flowchart/docs-flowchart-091", "@media (prefers-reduced-motion: reduce)", "@media print", "media-rule")]
	public void ADrawingThatAnimatesOtherwiseFailsL1(string name, string find, string replace, string kind)
	{
		var source = File.ReadAllText(Path.Combine(CorpusCheck.CorpusRoot, name + ".mmd"));
		var actual = new StmFactsProvider().Facts(source);
		NotNull(actual.Svg).Should().Contain(find);
		Mermaid.Default.TryParse(source, out var document, out _).Should().BeTrue();

		var facts = actual.Facts.Where(f => !IsAnimation(f)).ToList();
		FlowchartAnimationFacts.Add(facts, (FlowchartDocument)document!, null, actual.Svg.Replace(find, replace, StringComparison.Ordinal));
		var comparison = Comparer.Compare(name, OracleFiles.Read(CorpusCheck.CorpusRoot, name), actual with { Facts = facts });

		comparison[Level.L1].Differences.Any(d => d.Line.StartsWith(kind + "\t", StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', comparison[Level.L1].Differences)}");
	}

	private static bool IsAnimation(string fact) => Kinds.Any(kind => fact.StartsWith(kind + "\t", StringComparison.Ordinal));
}
