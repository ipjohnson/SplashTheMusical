using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// What an animation names on a radar chart: each curve it draws by its name, its label or <c>curve:&lt;n&gt;</c> in
/// source order. The highlight <c>biggest</c> picks the widest curves, those that enclose the most area, and
/// <c>lowest</c> the narrowest.
/// </summary>
internal static class RadarAnimation
{
	public const string CurvePrefix = "curve:";

	private const string Hint = "write a curve's name or label, curve:<n>, curve:<first>..curve:<last>, nodes, or the highlight biggest or lowest";

	public static string CurveId(int index) => CurvePrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The curves with a value per axis, which the chart draws, in source order.</summary>
	public static AnimationScope Scope(RadarDocument document)
	{
		var axes = document.Axes.Count;
		var values = new double[document.Curves.Count][];
		for (var i = 0; i < values.Length; i++)
		{
			values[i] = RadarDb.Values(document, document.Curves[i]);
		}

		var max = document.Max ?? RadarLayoutStep.CurvesMax(values);
		var min = document.Min ?? 0;
		var elements = new List<(string, ScopeElement)>();
		var areas = new List<(ScopeElement Curve, double Area)>();
		for (var i = 0; i < values.Length; i++)
		{
			if (values[i].Length != axes || axes == 0)
			{
				continue;
			}

			var curve = document.Curves[i];
			var element = new ScopeElement(new AnimationElement(CurveId(elements.Count), AnimationElementKind.Node), curve.Name, RadarDb.Label(curve.Name, curve.Label).Trim(), null, null, []);
			elements.Add((CurvePrefix, element));

			// The area between neighbouring axes is half the product of their radii and the sine of the angle between them,
			// which every pair shares, so the sum of the products ranks the curves.
			var radii = new double[values[i].Length];
			for (var k = 0; k < radii.Length; k++)
			{
				radii[k] = RadarLayoutStep.RelativeRadius(values[i][k], min, max, 1);
			}

			var area = 0.0;
			for (var k = 0; k < radii.Length; k++)
			{
				area += radii[k] * radii[(k + 1) % radii.Length];
			}

			// Rounded, so curves of the same area in exact arithmetic tie.
			if (double.IsFinite(area))
			{
				areas.Add((element, Math.Round(area, 9)));
			}
		}

		IReadOnlyList<ScopeElement> Sized(double? area)
		{
			var sized = new List<ScopeElement>();
			foreach (var (curve, value) in areas)
			{
				if (area.HasValue && value == area.Value)
				{
					sized.Add(curve);
				}
			}

			return sized;
		}

		double? lowest = null;
		double? biggest = null;
		foreach (var (_, value) in areas)
		{
			lowest = lowest is { } low && low <= value ? low : value;
			biggest = biggest is { } high && high >= value ? high : value;
		}

		return AnimationScope.Numbered(
			"radar chart",
			"curve",
			Hint,
			elements,
			lowest: Sized(lowest),
			biggest: Sized(biggest));
	}

	/// <summary>The box of a curve's points in the root's coordinates.</summary>
	public static ShapeBounds Box(RadarLayout layout, RadarCurveDrawing curve)
	{
		var box = ShapeBounds.Of(curve.Points);
		return box.Offset(layout.Center);
	}

	/// <summary>Where a curve is drawn: the box of its points.</summary>
	public static AttentionPlace? Place(RadarLayout layout, AnimationElement element)
	{
		for (var i = 0; i < layout.Curves.Length; i++)
		{
			if (CurveId(i) == element.Id)
			{
				var box = Box(layout, layout.Curves[i]);
				return new AttentionPlace(box, box);
			}
		}

		return null;
	}
}
