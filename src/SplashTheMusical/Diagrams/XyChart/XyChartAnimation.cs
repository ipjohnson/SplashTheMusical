using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// What an animation names on an XY chart: each bar by its category or <c>bar:&lt;n&gt;</c>, counted through the bar
/// plots in source order, and each line plot by its title or <c>line:&lt;n&gt;</c>. The highlight <c>biggest</c> picks
/// the bars of the largest value, and <c>lowest</c> those of the smallest. <c>set</c> grows a bar to a value.
/// </summary>
internal static class XyChartAnimation
{
	public const string BarPrefix = "bar:";
	public const string LinePrefix = "line:";

	private const string Hint = "write a bar's category, bar:<n>, bar:<first>..bar:<last>, a line's title, line:<n>, nodes, or the highlight biggest or lowest";

	public static string BarId(int index) => BarPrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	public static string LineId(int index) => LinePrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>
	/// The bars and the line plots in the order of the plots, with each bar's value. A bar that a callout names and a line
	/// that has a text are the leaders of a follower, which holds what the enhanced layout draws beside them.
	/// </summary>
	public static AnimationScope Scope(XyChartDocument document)
	{
		var db = XyChartDb.From(document, null);
		var elements = new List<(string, ScopeElement)>();
		var values = new Dictionary<string, double>(StringComparer.Ordinal);
		var valued = new List<(ScopeElement Bar, double Value)>();
		var followers = new List<ScopeFollower>();
		void Follow(ScopeElement leader) =>
			followers.Add(new ScopeFollower(new AnimationElement(AnimationFollowers.TextsId(leader.Element.Id), AnimationElementKind.Node), leader));

		var places = new XyChartPlaces(document, db);
		var statements = document.Statements.FindAll(s => s is XyChartPlot);
		var (bars, lines) = (0, 0);
		for (var p = 0; p < db.Plots.Count; p++)
		{
			var plot = db.Plots[p];
			var callouts = statements[p].Annotations.Count > 0 ? XyChartDetails.CalloutsOf(statements[p], places, plot, XyChartSeries.ValuesOf(plot, db)) : [];
			if (plot.Kind == XyChartPlotKind.Line)
			{
				var line = new ScopeElement(new AnimationElement(LineId(lines++), AnimationElementKind.Node), null, plot.Title, null, null, []);
				elements.Add((LinePrefix, line));
				if (plot.Title.Length > 0 || plot.PointLabels is not null || callouts.Count > 0)
				{
					Follow(line);
				}

				continue;
			}

			for (var i = 0; i < plot.Data.Count; i++)
			{
				var (category, value) = plot.Data[i];
				var element = new ScopeElement(new AnimationElement(BarId(bars++), AnimationElementKind.Node), null, category, null, null, []);
				elements.Add((BarPrefix, element));
				var index = i;
				if (callouts.Exists(c => c.Index == index))
				{
					Follow(element);
				}

				if (value is { } number && double.IsFinite(number))
				{
					values[element.Element.Id] = number;
					valued.Add((element, number));
				}
			}
		}

		IReadOnlyList<ScopeElement> Valued(double? value)
		{
			var matching = new List<ScopeElement>();
			foreach (var (bar, number) in valued)
			{
				if (value.HasValue && number == value.Value)
				{
					matching.Add(bar);
				}
			}

			return matching;
		}

		double? lowest = null;
		double? highest = null;
		foreach (var (_, number) in valued)
		{
			if (lowest is null || number < lowest)
			{
				lowest = number;
			}

			if (highest is null || number > highest)
			{
				highest = number;
			}
		}

		return AnimationScope.Numbered(
			"XY chart",
			"bar",
			Hint,
			elements,
			lowest: Valued(lowest),
			biggest: Valued(highest),
			values: values,
			followers: followers);
	}

	/// <summary>The box of the element with the id: a bar's rect, or the points of a line plot's path and its labels.</summary>
	public static ShapeBounds Box(XyChartLayout layout, string id)
	{
		var box = ShapeBounds.None;
		foreach (var shape in layout.Shapes)
		{
			for (var i = 0; i < shape.Owners.Count; i++)
			{
				if (shape.Owners[i] != id)
				{
					continue;
				}

				if (shape.Rects.Count > 0)
				{
					var rect = shape.Rects[i];
					box = box.Union(new ShapeBounds(rect.X, rect.Y, rect.X + rect.Width, rect.Y + rect.Height));
					continue;
				}

				foreach (var path in shape.Paths)
				{
					foreach (var point in path.Points)
					{
						box = box.Add(point.X, point.Y);
					}
				}

				foreach (var text in shape.Texts)
				{
					box = box.Add(text.X, text.Y);
				}
			}
		}

		return box.IsEmpty || !double.IsFinite(box.Width) || !double.IsFinite(box.Height) ? ShapeBounds.None : box;
	}

	/// <summary>Where a bar or a line plot is drawn.</summary>
	public static AttentionPlace? Place(XyChartLayout layout, AnimationElement element)
	{
		var box = Box(layout, element.Id);
		return box.IsEmpty ? null : new AttentionPlace(box, box);
	}

	/// <summary>The places of the bars and the line plots that the enhanced layout draws, by their animation id.</summary>
	public static Dictionary<string, XyChartPlace> Places(XyChartDrawing drawing)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var texts = new Dictionary<string, ShapeBounds>(StringComparer.Ordinal);
		var names = new Dictionary<string, ShapeBounds>(StringComparer.Ordinal);
		var drawnApart = new Dictionary<string, ShapeBounds>(StringComparer.Ordinal);
		void Add(string? element, ShapeBounds box)
		{
			if (element is not null)
			{
				texts[element] = texts.GetValueOrDefault(element, ShapeBounds.None).Union(box);
			}
		}

		foreach (var label in drawing.Labels)
		{
			if (label.Element is not { } element)
			{
				continue;
			}

			var box = drawing.BoxOf(label);
			Add(element, box);
			if (label.Kind == XyChartLabelKind.Series)
			{
				names[element] = box;
			}
			else if (label.Kind == XyChartLabelKind.Data)
			{
				drawnApart[element] = box;
			}
		}

		foreach (var (at, element) in drawing.Marks)
		{
			Add(element, Around(at.X, at.Y, NumberedMark.Height / 2));
		}

		var dots = new Dictionary<string, XyChartDot>(StringComparer.Ordinal);
		foreach (var dot in drawing.Dots)
		{
			dots[dot.Element] = dot;
			drawnApart[dot.Element] = drawnApart.GetValueOrDefault(dot.Element, ShapeBounds.None).Union(Around(dot.At.X, dot.At.Y, XyChartDot.Radius));
		}

		var places = new Dictionary<string, XyChartPlace>(StringComparer.Ordinal);
		foreach (var bar in drawing.Bars)
		{
			// A ring around the bar passes outside the dot on its end, and under the number over that.
			var shape = dots.TryGetValue(bar.Id, out var dot) ? bar.Box.Union(Around(dot.At.X, dot.At.Y, 2.5)) : bar.Box;
			ShapeBounds? beside = texts.TryGetValue(bar.Id, out var own) ? own : null;
			var place = new XyChartPlace(shape, new AttentionPlace(beside is null ? shape : shape.Union(own), bar.Box, beside: beside))
			{
				Scaled = drawnApart.TryGetValue(bar.Id, out var value) ? bar.Box.Union(value) : null,
			};
			places[bar.Id] = place;
		}

		foreach (var line in drawing.Lines)
		{
			var shape = ShapeBounds.None;
			foreach (var point in line.Points)
			{
				shape = shape.Union(Around(point.X, point.Y, SeriesDrawing.MarkerRadius));
			}

			// A leader and the line of a reason meet a line plot at its end, past its name when that stands there.
			var last = line.Points[^1];
			var end = names.TryGetValue(line.Id, out var name) && name.MinX > last.X
				? new ShapeBounds(last.X, name.MinY, name.MaxX + 3, name.MaxY)
				: Around(last.X, last.Y, SeriesDrawing.MarkerRadius);
			var place = new XyChartPlace(shape, new AttentionPlace(texts.TryGetValue(line.Id, out var own) ? shape.Union(own) : shape, end))
			{
				Scaled = drawnApart.TryGetValue(line.Id, out var dotted) ? shape.Union(dotted) : null,
			};
			places[line.Id] = place;
		}

		return places;
	}

	private static ShapeBounds Around(double x, double y, double radius) => new(x - radius, y - radius, x + radius, y + radius);

	/// <summary>
	/// The fill and the stroke the enhanced layout draws a bar in, those of a line, or those of the marker of a line with one
	/// point.
	/// </summary>
	public static AnimationTarget Target(XyChartDrawing drawing, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		foreach (var bar in drawing.Bars)
		{
			if (bar.Id == element.Id)
			{
				return bar.Paint.Texture == BarTexture.Solid ? new(bar.Paint.Color, null, null) : new(bar.Paint.Pale, bar.Paint.Color, null);
			}
		}

		foreach (var line in drawing.Lines)
		{
			if (line.Id == element.Id)
			{
				return line.Points.Count > 1 ? new(null, line.Paint.Color, null)
					: line.Paint.Marker == PointMarker.Ring ? new(line.Paint.Background, line.Paint.Color, null)
					: new(line.Paint.Color, line.Paint.Background, null);
			}
		}

		return default;
	}

	/// <summary>Each bar of the enhanced layout as a <c>value</c> track grows it, on either side of what the bars stand on.</summary>
	public static Dictionary<string, BarGeometry> Bars(XyChartDrawing drawing)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		var scale = drawing.Scale;
		var bars = new Dictionary<string, BarGeometry>(StringComparer.Ordinal);
		foreach (var bar in drawing.Bars)
		{
			var (box, paint) = (bar.Box, bar.Paint);
			var (middle, thickness) = scale.Horizontal ? ((box.MinY + box.MaxY) / 2, box.Height) : ((box.MinX + box.MaxX) / 2, box.Width);
			var solid = paint.Texture == BarTexture.Solid;
			var geometry = new BarGeometry(middle, thickness, scale.Horizontal, scale.Base, scale.Far, scale.At, paint.Color, bar.Value)
			{
				Back = scale.Near == scale.Base ? null : scale.Near,
				Inner = solid ? null : paint.Pale,
				Outline = solid ? 0 : SeriesDrawing.OutlineWidth(box.Width, box.Height),
				KeepsValuesInside = true,
			};
			bars[bar.Id] = geometry;
		}

		return bars;
	}
}

/// <summary>Where the enhanced layout draws a bar or a line plot.</summary>
/// <param name="shape">The bar with the dot on it, or the points of the line, which a mark's ring is drawn around.</param>
internal sealed class XyChartPlace(ShapeBounds shape, AttentionPlace attention)
{
	public ShapeBounds Shape { get; } = shape;

	/// <summary>Where the attention actions find it, with its texts.</summary>
	public AttentionPlace Attention { get; } = attention;

	/// <summary>
	/// The box that a scale of a bar or a line is about when its value or the dots of its callouts are drawn apart from it, or
	/// <c>null</c> without either.
	/// </summary>
	public ShapeBounds? Scaled { get; init; }
}
