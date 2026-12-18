using System.Text.Json;
using System.Text.Json.Nodes;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The manifest layer's <c>index</c> of docs/animation/manifest.schema.json: its position in <c>layers</c>, unique in the
/// manifest where an <c>id</c> repeats, in the file form and the bundle form.
/// </summary>
public class ManifestLayerIndexTests
{
	// An edge's path and its label are in different groups of the still, so e1 has two layers.
	private const string LabelledEdge = "---\nanimation:\n  steps:\n    - travel: e1\n---\nflowchart LR\n  A e1@-->|first| B\n  B --> C\n";

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void EachLayersIndexIsItsPositionWhereTwoLayersShareAnId(bool bundle)
	{
		var animated = Mermaid.Default.Render(LabelledEdge).Animation!;
		var manifest = bundle ? animated.WriteBundle() : animated.Manifest!;
		using var json = JsonDocument.Parse(manifest);
		var layers = json.RootElement.GetProperty("layers").EnumerateArray().ToList();

		layers.Count(l => l.GetProperty("id").GetString() == "e1").Should().Be(2);
		layers.Select(l => l.GetProperty("index").GetInt32()).Should().Equal(Enumerable.Range(0, layers.Count));
		layers.Should().HaveCount(animated.Layers.Count);
		if (!bundle)
		{
			layers.Select(l => l.GetProperty("svg").GetString()).Should().Equal(layers.Select(l => $"layer-{l.GetProperty("index").GetInt32()}.svg"));
		}

		var problems = ManifestRules.Problems(manifest, bundle);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheRulesReportALayerWhoseIndexIsNotItsPosition()
	{
		var manifest = JsonNode.Parse(Mermaid.Default.Render(LabelledEdge).Animation!.Manifest!)!;
		manifest["layers"]![1]!["index"] = 0;

		var problems = ManifestRules.Problems(manifest.ToJsonString(), bundle: false);

		problems.Should().Contain("$.layers[1].index 0 is not its position, 1");
	}

	[VerifyTest]
	[Row("-1")]
	[Row("1.5")]
	[Row("\"0\"")]
	public void TheRulesReportAnIndexThatIsNotANonNegativeInteger(string index)
	{
		var manifest = JsonNode.Parse(Mermaid.Default.Render(LabelledEdge).Animation!.Manifest!)!;
		manifest["layers"]![0]!["index"] = JsonNode.Parse(index);

		var problems = ManifestRules.Problems(manifest.ToJsonString(), bundle: false);

		problems.Should().Contain($"$.layers[0].index {index} is not a non-negative integer");
	}

	[VerifyTest]
	public void TheRulesReportALayerWithoutAnIndex()
	{
		var manifest = JsonNode.Parse(Mermaid.Default.Render(LabelledEdge).Animation!.Manifest!)!;
		manifest["layers"]![0]!.AsObject().Remove("index");

		var problems = ManifestRules.Problems(manifest.ToJsonString(), bundle: false);

		problems.Should().Contain("$.layers[0] has no 'index'");
	}
}
