using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The box behind an edge label of each type that draws through the flowchart renderer, in the colour and opacity of
/// mermaid.js 12.3.0's. An HTML label's box is a <c>path.labelBkg</c>, which the stylesheet's <c>.edgeLabel rect</c>
/// rules, some of which set <c>opacity: 0.5</c>, do not match. An SVG label's box is mermaid.js's <c>rect.background</c>,
/// which those rules make as transparent as mermaid.js's.
/// </summary>
public class EdgeLabelBackgroundTests
{
	private const string SvgLabels = "%%{init: {\"htmlLabels\": false, \"flowchart\": {\"htmlLabels\": false}}}%%\n";

	[Test]
	[Arguments("flowchart LR\n  A -->|hello label| B\n", "hsl(-120, 0%, 80%)", 1)]
	[Arguments("stateDiagram-v2\n  A --> B : hello label\n", "hsl(-120, 0%, 80%)", 1)]
	[Arguments("classDiagram\n  A --> B : hello label\n", "#ffffff", 1)]
	[Arguments("erDiagram\n  A ||--o{ B : \"hello label\"\n", "#FFFFFF", 1)]
	[Arguments("block-beta\n  A space B\n  A -- \"hello label\" --> B\n", "rgba(232,232,232, 0.8)", 2)]
	[Arguments("requirementDiagram\n  requirement r {\n    id: 1\n  }\n  element e {\n    type: sim\n  }\n  e - satisfies -> r\n", "#FFFFFF", 1)]
	public void AnHtmlLabelIsDrawnOnAnOpaqueBox(string source, string paint, int layers)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		var label = Label(svg);

		var box = "class=\"labelBkg\" d=\"M0,0H";
		Verify(() => Count(label, box) == layers, $"{label}");
		Verify(() => Count(label, "fill=\"" + paint + "\"") == layers, $"{label}");
		Verify(() => !label.Contains("<rect", StringComparison.Ordinal), $"{label}");
		Verify(() => label.IndexOf(box, StringComparison.Ordinal) < label.IndexOf("<text", StringComparison.Ordinal), $"{label}");
	}

	[Test]
	[Arguments("flowchart LR\n  A -->|hello label| B\n", "hsl(-120, 0%, 80%)")]
	[Arguments("stateDiagram-v2\n  A --> B : hello label\n", "#ffffff")]
	[Arguments("classDiagram\n  A --> B : hello label\n", "#ffffff")]
	[Arguments("erDiagram\n  A ||--o{ B : \"hello label\"\n", "#FFFFFF")]
	[Arguments("block-beta\n  A space B\n  A -- \"hello label\" --> B\n", "rgba(232,232,232, 0.8)")]
	[Arguments("requirementDiagram\n  requirement r {\n    id: 1\n  }\n  element e {\n    type: sim\n  }\n  e - satisfies -> r\n", "hsl(-120, 0%, 80%)")]
	public void AnSvgLabelIsDrawnOnMermaidsRect(string source, string paint)
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(SvgLabels + source));
		var label = Label(svg);

		Verify(() => Count(label, "<rect class=\"background\"") == 1, $"{label}");
		Verify(() => label.Contains("fill=\"" + paint + "\"", StringComparison.Ordinal), $"{label}");
		Verify(() => !label.Contains("labelBkg", StringComparison.Ordinal), $"{label}");
	}

	[Test]
	public void AnEmptyLabelHasNoBox()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg("flowchart LR\n  A --> B\n"));

		Verify(() => !svg.Contains("class=\"labelBkg\"", StringComparison.Ordinal));
		Verify(() => !svg.Contains("class=\"background\"", StringComparison.Ordinal));
	}

	[Test]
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

		Verify(() => Count(svg, "<path class=\"labelBkg\"") == 4);
	}

	/// <summary>The first <c>g.edgeLabel</c>'s inner <c>g.label</c>, from its start to the end of its text.</summary>
	private static string Label(string svg)
	{
		var start = svg.IndexOf("<g class=\"edgeLabel", StringComparison.Ordinal);
		Verify(() => start >= 0, $"{svg}");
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
