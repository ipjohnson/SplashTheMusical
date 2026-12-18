using System.Globalization;
using SplashTheMusical.Animations;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The edges of a flowchart that mermaid.js animates without an <c>animation</c> block, as the stylesheet output draws
/// them: dashes that the stylesheet's <c>dash</c> keyframes move, and the dots of <c>step</c> edges.
/// </summary>
internal static class FlowchartEdgeAnimations
{
	/// <summary>The dash pattern of <c>.edge-animation-fast</c> and <c>.edge-animation-slow</c>, which is <c>!important</c>.</summary>
	private static readonly double[] AnimationPattern = [9, 5];

	/// <summary>The <c>stroke-dashoffset</c> of <c>.edge-animation-fast</c> and <c>.edge-animation-slow</c>.</summary>
	private const double AnimationOffset = 900;

	/// <summary>The edges <paramref name="layout"/> draws that mermaid.js animates, in source order, or <c>null</c> when it animates none.</summary>
	public static EdgeAnimations? Of(FlowchartLayout layout)
	{
		ArgumentNullException.ThrowIfNull(layout);
		var edges = new List<FlowchartEdgeDrawing>();
		Collect(layout.Root, edges);
		var flows = new List<EdgeFlow>();
		var steps = new List<EdgeStep>();
		var stepDuration = 0.0;
		var stepCount = 0;
		var sorted = new List<(FlowchartEdgeDrawing Edge, int At)>(edges.Count);
		for (var i = 0; i < edges.Count; i++)
		{
			sorted.Add((edges[i], i));
		}

		sorted.Sort((a, b) => a.Edge.Index != b.Edge.Index ? a.Edge.Index.CompareTo(b.Edge.Index) : a.At.CompareTo(b.At));
		foreach (var (edge, _) in sorted)
		{
			if (Flow(edge) is { } flow)
			{
				flows.Add(flow);
			}

			if (edge.Step is { } step && step.MotionPath.Length > 0)
			{
				steps.Add(new EdgeStep(edge.Id, step.Step));
				stepDuration = step.Duration;
				stepCount = Math.Max(stepCount, step.Count);
			}
		}

		return flows.Count == 0 && steps.Count == 0
			? null
			: new EdgeAnimations(flows, steps, TimeSpan.FromSeconds(stepDuration), stepCount);
	}

	/// <summary>
	/// Whether an edge has <c>animate</c>, <c>animation</c> or <c>step</c>, or an edge style, <c>linkStyle default</c> or
	/// <c>classDef</c> holds an <c>animation</c>, which <see cref="Of"/> then reads from the drawn edges.
	/// </summary>
	public static bool MayAnimate(FlowchartDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		static bool Animates(IEnumerable<string>? styles)
		{
			if (styles is null)
			{
				return false;
			}

			foreach (var style in styles)
			{
				if (style.Contains("animation", StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}

			return false;
		}

		return document.Edges.Exists(e => (e.Animate ?? false) || e.Animation is not null || e.Step is not null || Animates(e.Styles))
			|| Animates(document.DefaultEdgeStyles)
			|| document.Classes.Exists(c => Animates(c.Styles));
	}

	private static void Collect(FlowchartDrawing drawing, List<FlowchartEdgeDrawing> edges)
	{
		edges.AddRange(drawing.Edges);
		foreach (var node in drawing.Nodes)
		{
			if (node.Subgraph is { } subgraph)
			{
				Collect(subgraph, edges);
			}
		}
	}

	/// <summary>
	/// The movement of the edge's dashes in a browser, or <c>null</c> when they do not move. The <c>edge-animation-*</c>
	/// class of <c>animate</c> and <c>animation</c> gives the pattern <c>9,5</c>, the offset 900 and <c>dash</c> over
	/// 20 s or 50 s. The path's own style, from its <c>classDef</c> classes, <c>style</c> and <c>linkStyle</c>, replaces
	/// the offset and the animation, and gives the pattern when no such class does, as an attribute's style outranks
	/// a rule. The <c>dash</c> keyframes take the offset to 0 in the animation's duration, so the dashes move at the
	/// offset over the duration. The animation's timing and iteration count are not read: a flow is linear for the whole
	/// cycle.
	/// </summary>
	internal static EdgeFlow? Flow(FlowchartEdgeDrawing edge)
	{
		var classes = edge.Classes.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		double? classSeconds = classes.Contains("edge-animation-fast") ? 20 : classes.Contains("edge-animation-slow") ? 50 : null;
		string? animation = null;
		string? dasharray = null;
		string? dashoffset = null;
		if (edge.PathStyle.Trim(';').Length > 0)
		{
			foreach (var declaration in FlowchartStyles.Declarations(edge.PathStyle, important: false, colorAsFill: false))
			{
				switch (declaration?.Property)
				{
					case "animation":
						animation = declaration.Value;
						break;
					case "stroke-dasharray":
						dasharray = declaration.Value;
						break;
					case "stroke-dashoffset":
						dashoffset = declaration.Value;
						break;
				}
			}
		}

		var pattern = classSeconds is not null ? AnimationPattern
			: dasharray is not null ? Lengths(dasharray)
			: classes.Contains("edge-pattern-dotted") ? [2]
			: classes.Contains("edge-pattern-dashed") ? [3]
			: null;
		var offset = dashoffset is not null ? (Lengths(dashoffset) is [var single] ? single : 0) : classSeconds is not null ? AnimationOffset : 0;
		var (name, seconds) = animation is not null ? Shorthand(animation) : classSeconds is { } fromClass ? ("dash", fromClass) : (null, 0);
		if (name != "dash" || seconds <= 0 || offset == 0 || pattern is null || Sum(pattern) <= 0)
		{
			return null;
		}

		return new EdgeFlow(edge.Id, pattern, offset, offset / seconds, TimeSpan.FromSeconds(seconds));
	}

	/// <summary>
	/// The name and the seconds of <see cref="Rendering.CssDeclaration"/>'s <c>animation</c>, which writes the duration
	/// first and the name last, or no name for another value.
	/// </summary>
	private static (string? Name, double Seconds) Shorthand(string value)
	{
		var parts = value.Split(' ');
		if (parts.Length < 2)
		{
			return (null, 0);
		}

		var duration = parts[0];
		var (number, scale) = duration.EndsWith("ms", StringComparison.Ordinal) ? (duration[..^2], 0.001)
			: duration.EndsWith('s') ? (duration[..^1], 1.0)
			: (duration, double.NaN);
		return double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var amount) && double.IsFinite(amount * scale)
			? (parts[^1], amount * scale)
			: (null, 0);
	}

	/// <summary>The numbers of a list of lengths in user units or <c>px</c>, or <c>null</c> for <c>none</c>, another unit or a keyword.</summary>
	private static double[]? Lengths(string value)
	{
		var lengths = new List<double>();
		foreach (var part in value.Split([',', ' '], StringSplitOptions.RemoveEmptyEntries))
		{
			var number = part.EndsWith("px", StringComparison.Ordinal) ? part[..^2] : part;
			if (!double.TryParse(number, NumberStyles.Float, CultureInfo.InvariantCulture, out var length) || !double.IsFinite(length))
			{
				return null;
			}

			lengths.Add(length);
		}

		return lengths.Count == 0 ? null : [.. lengths];
	}

	private static double Sum(double[] values)
	{
		var sum = 0.0;
		foreach (var value in values)
		{
			sum += value;
		}

		return sum;
	}
}
