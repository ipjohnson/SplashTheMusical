using CsCheck;
using SplashTheMusical.Diagrams.XyChart;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="XyChartGenerator"/> reaches every header, orientation, axis form, plot kind and text form.</summary>
public class XyChartGeneratorTests
{
	[VerifyTest]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		XyChartGenerator.Document.Sample(
			document =>
			{
				lock (seen)
				{
					Visit(document, seen);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"beta True", "beta False", "orientation none", "orientation Vertical", "orientation Horizontal", "title", "accTitle",
			"accDescr line", "accDescr lines", "X categories", "X range", "X title only", "Y range", "Y title only", "untitled axis",
			"plot Line", "plot Bar", "titled plot", "untitled plot", "point label", "axis after plot", "multi-line text",
			"@target", "@event category", "@event number", "@callout max", "@callout category", "@callout number", "note on an axis", "no annotation",
		];
		expected.Except(seen).Should().BeEmpty();
	}

	private static void Visit(XyChartDocument document, HashSet<string> seen)
	{
		_ = seen.Add($"beta {document.Beta}");
		_ = seen.Add($"orientation {document.Orientation?.ToString() ?? "none"}");
		if (document.DiagramTitle is { } title)
		{
			_ = seen.Add("title");
			Text(title, seen);
		}

		if (document.AccessibilityTitle is not null)
		{
			_ = seen.Add("accTitle");
		}

		if (document.AccessibilityDescription is { } description)
		{
			_ = seen.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr lines" : "accDescr line");
		}

		if (document.DiagramAnnotations.Count == 0 && document.Statements.TrueForAll(s => s.Annotations.Count == 0))
		{
			_ = seen.Add("no annotation");
		}

		foreach (var annotation in document.DiagramAnnotations.Concat(document.Statements.SelectMany(s => s.Annotations)))
		{
			var place = annotation.Value!.StartsWith('"') ? "category" : annotation.Value.StartsWith("max", StringComparison.Ordinal) ? "max" : "number";
			_ = seen.Add(annotation.Word == "target" ? "@target" : $"@{annotation.Word} {place}");
		}

		var plotted = false;
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case XyChartAxis axis:
					if (axis.Annotations.Count > 0)
					{
						_ = seen.Add("note on an axis");
					}

					_ = seen.Add(axis.Categories is not null ? $"{axis.Axis} categories" : axis.Range is not null ? $"{axis.Axis} range" : $"{axis.Axis} title only");
					if (axis.Title is null)
					{
						_ = seen.Add("untitled axis");
					}

					if (plotted)
					{
						_ = seen.Add("axis after plot");
					}

					break;
				case XyChartPlot plot:
					plotted = true;
					_ = seen.Add($"plot {plot.Kind}");
					_ = seen.Add(plot.Title is null ? "untitled plot" : "titled plot");
					if (plot.Points.Exists(p => p.Label is not null))
					{
						_ = seen.Add("point label");
					}

					break;
			}
		}
	}

	private static void Text(string text, HashSet<string> seen)
	{
		if (text.Contains('\n', StringComparison.Ordinal))
		{
			_ = seen.Add("multi-line text");
		}
	}
}
