// Upstream: packages/mermaid/src/diagrams/xychart/xychartRenderer.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// Writes an <see cref="XyChartLayout"/> as <c>xychartRenderer.ts</c>'s <c>draw</c> builds its DOM: a <c>g.main</c>
/// with the background rect, and a group per class of each element's group list, made where the list first names it,
/// so <c>plot</c> holds <c>bar-plot-0</c> and <c>line-plot-1</c>. The empty <c>g.mermaid-tmp-group</c>, where mermaid.js
/// measured the text, follows it.
/// </summary>
/// <remarks>
/// mermaid.js writes a NaN, such as the place of a value a plot lacks, as <c>NaN</c>, which the browser reads as no
/// value. STM leaves the attribute out, which draws the same, and ends a line plot's path at its first point without a
/// value, where the browser stops reading it.
/// </remarks>
internal static class XyChartRenderer
{
	public static void Render(XyChartLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		var main = new Group("main");
		var groups = new Dictionary<string, Group>(StringComparer.Ordinal);
		foreach (var shape in layout.Shapes)
		{
			if (shape.IsEmpty)
			{
				continue;
			}

			GetGroup(main, groups, shape.Groups).Children.Add(shape);
		}

		svg.StartElement("g");
		svg.WriteAttribute("class", "main");
		svg.StartElement("rect");
		svg.WriteAttribute("width", layout.ChartWidth);
		svg.WriteAttribute("height", layout.ChartHeight);
		svg.WriteAttribute("class", "background");
		Paint(svg, "fill", layout.Background);
		svg.EndElement();
		WriteChildren(svg, main);
		svg.EndElement();

		svg.StartElement("g");
		svg.WriteAttribute("class", "mermaid-tmp-group");
		svg.EndElement();
	}

	/// <summary><c>getGroup</c>: the group of each class in turn, keyed by the classes up to it.</summary>
	private static Group GetGroup(Group main, Dictionary<string, Group> groups, IReadOnlyList<string> classes)
	{
		var element = main;
		var prefix = "";
		for (var i = 0; i < classes.Count; i++)
		{
			var parent = i > 0 && groups.TryGetValue(prefix, out var previous) ? previous : main;
			prefix += classes[i];
			if (!groups.TryGetValue(prefix, out element))
			{
				element = new Group(classes[i]);
				groups[prefix] = element;
				parent.Children.Add(element);
			}
		}

		return element;
	}

	private static void WriteChildren(SvgWriter svg, Group group)
	{
		foreach (var child in group.Children)
		{
			if (child is Group inner)
			{
				svg.StartElement("g");
				svg.WriteAttribute("class", inner.Class);
				WriteChildren(svg, inner);
				svg.EndElement();
			}
			else
			{
				WriteShape(svg, (XyChartShape)child);
			}
		}
	}

	private static void WriteShape(SvgWriter svg, XyChartShape shape)
	{
		foreach (var rect in shape.Rects)
		{
			svg.StartElement("rect");
			Number(svg, "x", rect.X);
			Number(svg, "y", rect.Y);
			Number(svg, "width", rect.Width);
			Number(svg, "height", rect.Height);
			Paint(svg, "fill", rect.Fill);
			Paint(svg, "stroke", rect.Stroke);
			svg.WriteAttribute("stroke-width", rect.StrokeWidth);
			svg.EndElement();
		}

		foreach (var label in shape.DataLabels)
		{
			svg.StartElement("text");
			Number(svg, "x", label.X);
			Number(svg, "y", label.Y);
			svg.WriteAttribute("text-anchor", label.Anchor);
			svg.WriteAttribute("dominant-baseline", label.Baseline);
			Paint(svg, "fill", label.Fill);
			if (label.FontSize >= 0)
			{
				svg.WriteAttribute("font-size", JsNumber.ToString(label.FontSize) + "px");
			}

			svg.WriteText(label.Text);
			svg.EndElement();
		}

		foreach (var text in shape.Texts)
		{
			svg.StartElement("text");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", 0);
			Paint(svg, "fill", text.Fill);
			svg.WriteAttribute("font-size", text.FontSize);
			svg.WriteAttribute("dominant-baseline", text.VerticalPos == "top" ? "text-before-edge" : "middle");
			svg.WriteAttribute("text-anchor", text.HorizontalPos switch { "left" => "start", "right" => "end", _ => "middle" });
			svg.WriteAttribute("transform", "translate(" + JsNumber.ToString(text.X) + ", " + JsNumber.ToString(text.Y) + ") rotate(" + JsNumber.ToString(text.Rotation) + ")");
			svg.WriteText(text.Shown);
			svg.EndElement();
		}

		foreach (var path in shape.Paths)
		{
			svg.StartElement("path");
			if (path.D.Length > 0)
			{
				svg.WriteAttribute("d", path.D);
			}

			svg.WriteAttribute("fill", path.Fill ?? "none");
			Paint(svg, "stroke", path.Stroke);
			svg.WriteAttribute("stroke-width", path.StrokeWidth);
			svg.EndElement();
		}
	}

	private static void Number(SvgWriter svg, string name, double value)
	{
		if (double.IsFinite(value))
		{
			svg.WriteAttribute(name, value);
		}
	}

	private static void Paint(SvgWriter svg, string name, string? value)
	{
		if (value is not null && SvgValues.IsAllowedPaint(value))
		{
			svg.WriteAttribute(name, value);
		}
	}

	private sealed class Group(string className)
	{
		public string Class { get; } = className;

		public List<object> Children { get; } = [];
	}
}
