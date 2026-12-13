using CsCheck;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Generation;

/// <summary>The coverage of <see cref="FlowchartGenerator"/>: every node shape, every edge type and stroke and every label type.</summary>
public class FlowchartGeneratorTests
{
	// 5,000 documents hold each shape about a hundred times, so a random sample covers every one.
	private static readonly Lazy<List<FlowchartDocument>> Sample = new(() =>
	{
		var documents = new List<FlowchartDocument>();
		FlowchartGenerator.Document.Sample(d => { lock (documents) { documents.Add(d); } }, iter: 5_000);
		return documents;
	});

	[VerifyTest]
	public void TheShapesAreEveryShapeTheParserAccepts()
	{
		// The keys of mermaid.js's shapes map a @{ shape } block accepts: lowercase and without _.
		var keys = File.ReadLines(Path.Combine(Repository(), "corpus", "shapes.txt"))
			.Select(line => line.Split('\t'))
			.Where(fields => fields is ["key", _, _])
			.Select(fields => fields[1])
			.Where(name => name == name.ToLowerInvariant() && !name.Contains('_'));

		VerifyEquivalent(FlowchartGenerator.BlockShapes.ToHashSet(), keys.ToHashSet());
		foreach (var shape in FlowchartGenerator.Shapes)
		{
			var source = FlowchartGenerator.BracketShapes.Contains(shape)
				? Mermaid.Default.Write(new FlowchartDocument { Nodes = { new FlowchartNode("A") { Shape = shape } } })
				: $"flowchart TB\n    A@{{ shape: {shape} }}\n";
			Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue($"{shape}: {string.Join("; ", diagnostics)}");
			((FlowchartDocument)document!).Nodes[0].Shape.Should().Be(shape);
		}
	}

	[VerifyTest]
	public void TheDocumentsUseEveryNodeShape() =>
		VerifyEquivalent(
			Sample.Value.SelectMany(d => d.Nodes).Select(n => n.Shape).OfType<string>().ToHashSet(),
			FlowchartGenerator.Shapes.ToHashSet());

	[VerifyTest]
	public void TheDocumentsUseEveryEdgeTypeAndStroke()
	{
		var edges = Sample.Value.SelectMany(d => d.Edges).ToList();
		VerifyEquivalent(edges.Select(e => e.Type).ToHashSet(), Enum.GetValues<FlowchartEdgeType>().ToHashSet());
		VerifyEquivalent(edges.Select(e => e.Stroke).ToHashSet(), Enum.GetValues<FlowchartStroke>().ToHashSet());
		VerifyEquivalent(edges.Select(e => (e.Type, e.Stroke)).ToHashSet(), FlowchartGenerator.EdgeKinds.ToHashSet());
		edges.Select(e => e.Length).Distinct().Should().Contain(1).And.Contain(10).And.Contain((int?)null);
		edges.Select(e => e.IsUserDefinedId).Distinct().Should().HaveCount(2);
	}

	[VerifyTest]
	public void TheDocumentsUseEveryLabelTypeAndHardText()
	{
		var nodes = Sample.Value.SelectMany(d => d.Nodes).ToList();
		var edges = Sample.Value.SelectMany(d => d.Edges).ToList();
		var subgraphs = Sample.Value.SelectMany(d => d.Subgraphs).ToList();
		VerifyEquivalent(nodes.Select(n => n.LabelType).ToHashSet(), Enum.GetValues<FlowchartLabelType>().ToHashSet());
		VerifyEquivalent(edges.Where(e => e.Label.Length > 0).Select(e => e.LabelType).ToHashSet(), Enum.GetValues<FlowchartLabelType>().ToHashSet());
		VerifyEquivalent(subgraphs.Where(s => s.Title != s.Id).Select(s => s.LabelType).ToHashSet(), Enum.GetValues<FlowchartLabelType>().ToHashSet());

		var labels = nodes.Select(n => n.Label).Concat(edges.Select(e => e.Label)).ToList();
		foreach (var text in new[] { "\"", "'", "[", "]", "(", ")", "{", "}", "#quot;", "#35;", "&amp;", "<br>", "\n", "日本語", "😀" })
		{
			labels.Where(label => label.Contains(text, StringComparison.Ordinal)).Should().NotBeEmpty($"a label holds {text}");
		}
	}

	[VerifyTest]
	public void TheDocumentsNestSubgraphsAndUseTheStatements()
	{
		var documents = Sample.Value;
		VerifyEquivalent(documents.Select(d => d.DiagramType).ToHashSet(), new HashSet<string> { "flowchart-v2", "flowchart-elk" });
		documents.Where(d => d.Subgraphs.Any(s => s.Nodes.Any(m => d.Subgraphs.Any(t => t.Id == m)))).Should().NotBeEmpty("a subgraph holds a subgraph");
		documents.Where(d => d.Nodes.Any(n => n.Styles.Count > 0 && n.Classes.Count > 0)).Should().NotBeEmpty();
		documents.Where(d => d.Edges.Any(e => e.Styles != null && e.Interpolate != null && e.Classes.Count > 0 && e.Animate != null)).Should().NotBeEmpty();
		documents.Where(d => d.Classes.Any(c => c.TextStyles.Count > 0)).Should().NotBeEmpty();
		documents.Where(d => d.DefaultInterpolate != null && d.DefaultEdgeStyles != null).Should().NotBeEmpty();
		documents.Where(d => d.AccessibilityDescription != null && d.AccessibilityDescription.Contains('\n')).Should().NotBeEmpty();
	}

	private static string Repository()
	{
		for (var folder = AppContext.BaseDirectory; folder is not null; folder = Path.GetDirectoryName(folder))
		{
			if (File.Exists(Path.Combine(folder, "SplashTheMusical.slnx")))
			{
				return folder;
			}
		}

		throw new InvalidOperationException("SplashTheMusical.slnx not found above " + AppContext.BaseDirectory);
	}
}
