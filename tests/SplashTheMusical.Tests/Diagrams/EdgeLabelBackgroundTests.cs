using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The box behind an edge label of each type that draws through the flowchart renderer. With <c>layout: dagre</c> it
/// has the colour and opacity of mermaid.js 12.3.0's: an HTML label's box is a <c>path.labelBkg</c>, which the
/// stylesheet's <c>.edgeLabel rect</c> rules, some of which set <c>opacity: 0.5</c>, do not match, and an SVG label's
/// box is mermaid.js's <c>rect.background</c>, which those rules make as transparent as mermaid.js's. A drawing that
/// STM's own engine lays out, as the default layout's is, has mermaid 13's tag in place of either, which the owner
/// chose for every look on 2026-12-26.
/// </summary>
public class EdgeLabelBackgroundTests
{
	private const string SvgLabels = "%%{init: {\"htmlLabels\": false, \"flowchart\": {\"htmlLabels\": false}}}%%\n";

	private static readonly Mermaid Dagre = new(new MermaidOptions
	{
		SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["layout"] = MermaidValue.FromString("dagre") }),
	});

	[VerifyTest]
	[Row("flowchart LR\n  A -->|hello label| B\n", "hsl(-120, 0%, 80%)", 1)]
	[Row("stateDiagram-v2\n  A --> B : hello label\n", "hsl(-120, 0%, 80%)", 1)]
	[Row("classDiagram\n  A --> B : hello label\n", "#ffffff", 1)]
	[Row("erDiagram\n  A ||--o{ B : \"hello label\"\n", "#FFFFFF", 1)]
	[Row("block-beta\n  A space B\n  A -- \"hello label\" --> B\n", "rgba(232,232,232, 0.8)", 2)]
	[Row("requirementDiagram\n  requirement r {\n    id: 1\n  }\n  element e {\n    type: sim\n  }\n  e - satisfies -> r\n", "#FFFFFF", 1)]
	public void AnHtmlLabelIsDrawnOnAnOpaqueBox(string source, string paint, int layers)
	{
		var svg = SvgDocuments.Checked(Dagre.RenderSvg(source, new RenderOptions { Look = "mermaid" }));
		var label = Label(svg);

		var box = "class=\"labelBkg\" d=\"M0,0H";
		Count(label, box).Should().Be(layers, $"{label}");
		Count(label, "fill=\"" + paint + "\"").Should().Be(layers, $"{label}");
		label.Should().NotContain("<rect", $"{label}");
		label.IndexOf(box, StringComparison.Ordinal).Should().BeLessThan(label.IndexOf("<text", StringComparison.Ordinal), $"{label}");
	}

	[VerifyTest]
	[Row("flowchart LR\n  A -->|hello label| B\n", "hsl(-120, 0%, 80%)")]
	[Row("stateDiagram-v2\n  A --> B : hello label\n", "#ffffff")]
	[Row("classDiagram\n  A --> B : hello label\n", "#ffffff")]
	[Row("erDiagram\n  A ||--o{ B : \"hello label\"\n", "#FFFFFF")]
	[Row("block-beta\n  A space B\n  A -- \"hello label\" --> B\n", "rgba(232,232,232, 0.8)")]
	[Row("requirementDiagram\n  requirement r {\n    id: 1\n  }\n  element e {\n    type: sim\n  }\n  e - satisfies -> r\n", "hsl(-120, 0%, 80%)")]
	public void AnSvgLabelIsDrawnOnMermaidsRect(string source, string paint)
	{
		var svg = SvgDocuments.Checked(Dagre.RenderSvg(SvgLabels + source, new RenderOptions { Look = "mermaid" }));
		var label = Label(svg);

		Count(label, "<rect class=\"background\"").Should().Be(1, $"{label}");
		label.Should().Contain("fill=\"" + paint + "\"", $"{label}");
		label.Should().NotContain("labelBkg", $"{label}");
	}

	[VerifyTest]
	[Row("flowchart LR\n  A -->|hello label| B\n")]
	[Row("stateDiagram-v2\n  A --> B : hello label\n")]
	[Row("classDiagram\n  A --> B : hello label\n")]
	[Row("erDiagram\n  A ||--o{ B : \"hello label\"\n")]
	[Row("requirementDiagram\n  requirement r {\n    id: 1\n  }\n  element e {\n    type: sim\n  }\n  e - satisfies -> r\n")]
	public void WithTheDefaultLayoutALabelIsDrawnOnATag(string source)
	{
		foreach (var text in new[] { source, SvgLabels + source })
		{
			var label = Label(SvgDocuments.Checked(Mermaid.Default.RenderSvg(text, new RenderOptions { Look = "mermaid" })));

			Count(label, "<path class=\"labelTag\"").Should().Be(1, $"{label}");
			label.Should().NotContain("labelBkg", $"{label}");
			label.Should().NotContain("<rect", $"{label}");
			label.IndexOf("labelTag", StringComparison.Ordinal).Should().BeLessThan(label.IndexOf("<text", StringComparison.Ordinal), $"{label}");
		}
	}

	[VerifyTest]
	public void ABlockDiagramKeepsItsOwnLabelBox()
	{
		var label = Label(SvgDocuments.Checked(Mermaid.Default.RenderSvg("block-beta\n  A space B\n  A -- \"hello label\" --> B\n")));

		label.Should().Contain("class=\"labelBkg\"", $"{label}");
		label.Should().NotContain("labelTag", $"{label}");
	}

	[VerifyTest]
	public void AnEmptyLabelHasNoBox()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("flowchart LR\n  A --> B\n"));

		svg.Should().NotContain("class=\"labelBkg\"");
		svg.Should().NotContain("class=\"background\"");
		svg.Should().NotContain("class=\"labelTag\"");
	}

	[VerifyTest]
	public void EachLabelOfTheIssueFlowchartHasABox()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("""
			flowchart LR
			    F["stdout of one run"] -->|"Seek, ReadExactly"| B["byte#91;#93;<br/>256 KB"]
			    B -->|"Encoding.UTF8.GetString"| S["one string<br/>512 KB"]
			    S -->|"Split on newlines"| L["a string per line<br/>about 512 KB"]
			    L -->|"Reverse, Parse"| J["the result line<br/>JsonDocument"]
			    J --> R["the reply text<br/>a few KB"]
			"""));

		Count(svg, "<path class=\"labelTag\"").Should().Be(4);
	}

	/// <summary>The first <c>g.edgeLabel</c>'s inner <c>g.label</c>, from its start to the end of its text.</summary>
	private static string Label(string svg)
	{
		var start = svg.IndexOf("<g class=\"edgeLabel", StringComparison.Ordinal);
		start.Should().BeGreaterThanOrEqualTo(0, $"{svg}");
		var end = svg.IndexOf("</text>", start, StringComparison.Ordinal);
		return svg[start..end];
	}

	private static int Count(string text, string part)
	{
		var count = 0;
		for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}
}
