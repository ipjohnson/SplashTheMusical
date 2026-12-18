using System.Globalization;
using SplashTheMusical.Animations;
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

	/// <summary>The bars and the line plots in the order of the plots, with each bar's value.</summary>
	public static AnimationScope Scope(XyChartDocument document)
	{
		var db = XyChartDb.From(document, null);
		var elements = new List<(string, ScopeElement)>();
		var values = new Dictionary<string, double>(StringComparer.Ordinal);
		var valued = new List<(ScopeElement Bar, double Value)>();
		var (bars, lines) = (0, 0);
		foreach (var plot in db.Plots)
		{
			if (plot.Kind == XyChartPlotKind.Line)
			{
				elements.Add((LinePrefix, new ScopeElement(new AnimationElement(LineId(lines++), AnimationElementKind.Node), null, plot.Title, null, null, [])));
				continue;
			}

			foreach (var (category, value) in plot.Data)
			{
				var element = new ScopeElement(new AnimationElement(BarId(bars++), AnimationElementKind.Node), null, category, null, null, []);
				elements.Add((BarPrefix, element));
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
			values: values);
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
}
