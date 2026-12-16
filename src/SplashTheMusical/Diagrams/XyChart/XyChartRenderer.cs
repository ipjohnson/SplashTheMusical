// Upstream: packages/mermaid/src/diagrams/xychart/xychartRenderer.ts
using SplashTheMusical.Animations;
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
	/// <param name="animation">
	/// The animation of the stylesheet output, whose classes go on a group around each bar, its data label, and each line
	/// plot's path and labels, or <c>null</c>.
	/// </param>
	/// <param name="states">The states' overlays, drawn on the bars and the line plots after the chart, or <c>null</c>.</param>
	/// <param name="messages">The growth drawn after each bar a value grows, and the pills of its values after the chart, or <c>null</c>.</param>
	public static void Render(XyChartLayout layout, SvgWriter svg, AnimationStylesheet? animation = null, StateDrawing? states = null, MessageDrawing? messages = null)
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
		WriteChildren(svg, main, animation, messages);
		var owners = new List<string>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var shape in layout.Shapes)
		{
			foreach (var owner in shape.Owners)
			{
				if (seen.Add(owner))
				{
					owners.Add(owner);
				}
			}
		}

		if (messages is not null)
		{
			foreach (var owner in owners)
			{
				messages.WriteValues(svg, owner);
			}
		}

		if (states is not null && owners.Exists(states.Draws))
		{
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-states");
			foreach (var owner in owners)
			{
				var box = XyChartAnimation.Box(layout, owner);
				if (!box.IsEmpty)
				{
					states.WriteOn(svg, owner, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.Width, box.Height);
				}
			}

			svg.EndElement();
		}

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

	private static void WriteChildren(SvgWriter svg, Group group, AnimationStylesheet? animation, MessageDrawing? messages)
	{
		foreach (var child in group.Children)
		{
			if (child is Group inner)
			{
				svg.StartElement("g");
				svg.WriteAttribute("class", inner.Class);
				WriteChildren(svg, inner, animation, messages);
				svg.EndElement();
			}
			else
			{
				WriteShape(svg, (XyChartShape)child, animation, messages);
			}
		}
	}

	/// <summary>
	/// Writes a shape's rects, data labels, texts and paths, each part of a plot in the layer of its bar or line plot and,
	/// in the stylesheet output, in a group of its class.
	/// </summary>
	private static void WriteShape(SvgWriter svg, XyChartShape shape, AnimationStylesheet? animation, MessageDrawing? messages)
	{
		// A bar plot's rects each have their owner, and a line plot's shapes one for all their parts.
		var bars = shape.Rects.Count > 0 && shape.Owners.Count == shape.Rects.Count;
		var whole = !bars && shape.Owners.Count == 1 ? shape.Owners[0] : null;
		var labelled = new List<string>();
		for (var i = 0; i < shape.Rects.Count; i++)
		{
			var rect = shape.Rects[i];
			var owner = bars ? shape.Owners[i] : null;
			if (owner is not null && rect.Width > 0 && rect.Height > 0)
			{
				labelled.Add(owner);
			}

			var animated = Begin(svg, owner, animation);
			svg.StartElement("rect");
			Number(svg, "x", rect.X);
			Number(svg, "y", rect.Y);
			Number(svg, "width", rect.Width);
			Number(svg, "height", rect.Height);
			Paint(svg, "fill", rect.Fill);
			Paint(svg, "stroke", rect.Stroke);
			svg.WriteAttribute("stroke-width", rect.StrokeWidth);
			svg.EndElement();
			End(svg, owner, animated);
			if (owner is not null)
			{
				messages?.WriteLink(svg, owner);
			}
		}

		for (var i = 0; i < shape.DataLabels.Count; i++)
		{
			var label = shape.DataLabels[i];
			var owner = i < labelled.Count ? labelled[i] : null;
			var animated = Begin(svg, owner, animation);
			svg.StartElement("text");
			Number(svg, "x", label.X);
			Number(svg, "y", label.Y);
			svg.WriteAttribute("text-anchor", label.Anchor);
			svg.WriteAttribute("dominant-baseline", label.Baseline);
			Paint(svg, "fill", label.Fill);
			if (label.FontSize >= 0)
			{
				svg.WriteAttribute("font-size", $"{label.FontSize}px");
			}

			svg.WriteText(label.Text);
			svg.EndElement();
			End(svg, owner, animated);
		}

		var plotted = Begin(svg, whole, animation);
		foreach (var text in shape.Texts)
		{
			svg.StartElement("text");
			svg.WriteAttribute("x", 0);
			svg.WriteAttribute("y", 0);
			Paint(svg, "fill", text.Fill);
			svg.WriteAttribute("font-size", text.FontSize);
			svg.WriteAttribute("dominant-baseline", text.VerticalPos == "top" ? "text-before-edge" : "middle");
			svg.WriteAttribute("text-anchor", text.HorizontalPos switch { "left" => "start", "right" => "end", _ => "middle" });
			svg.WriteAttribute("transform", $"translate({text.X}, {text.Y}) rotate({text.Rotation})");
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

		End(svg, whole, plotted);
	}

	/// <summary>Begins the layer of the element with the id and the group of its class, or nothing without an id.</summary>
	private static bool Begin(SvgWriter svg, string? id, AnimationStylesheet? animation)
	{
		if (id is null)
		{
			return false;
		}

		svg.BeginLayer(id);
		return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
	}

	private static void End(SvgWriter svg, string? id, bool animated)
	{
		if (id is null)
		{
			return;
		}

		AnimationStylesheet.EndGroup(svg, animated);
		svg.EndLayer();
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
