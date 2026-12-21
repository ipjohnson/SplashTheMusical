using System.Globalization;
using InauguralSwim;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// What an animation names on a pie chart: each slice it draws by its label or <c>slice:&lt;n&gt;</c> in the order of
/// the sections. Every action shows a slice by moving it along the middle of its arc, and its legend entry,
/// <c>slice:&lt;n&gt;~legend</c>, follows it. The highlight <c>biggest</c> picks the slices of the largest value, and
/// <c>lowest</c> those of the smallest.
/// </summary>
internal static class PieAnimation
{
	public const string SlicePrefix = "slice:";

	private const string Hint = "write a slice's label, slice:<n>, slice:<first>..slice:<last>, nodes, or the highlight biggest or lowest";

	public static string SliceId(int index) => SlicePrefix + (index + 1).ToString(CultureInfo.InvariantCulture);

	/// <summary>The id of the legend entry of the slice at <paramref name="index"/>, which plays the slice's tracks.</summary>
	public static string LegendId(int index) => SliceId(index) + "~legend";

	/// <summary>The unit direction from the centre through the middle of an arc, as d3 measures angles clockwise from 12 o'clock.</summary>
	public static PieBisector Bisector(PieAngles angles)
	{
		var middle = (angles.StartAngle + angles.EndAngle) / 2;
		return new PieBisector(Math.Round(JsMath.Sin(middle), 6), Math.Round(-JsMath.Cos(middle), 6));
	}

	/// <summary>The slices the chart draws, in order, each pulling out along its bisector, and their legend entries.</summary>
	public static AnimationScope Scope(PieDocument document)
	{
		var sections = PieLayoutStep.Sections(document);
		var elements = new List<(string, ScopeElement)>();
		var followers = new List<ScopeFollower>();
		var values = new List<(ScopeElement Slice, double Value)>();
		foreach (var (index, angles) in PieLayoutStep.DrawnSlices(sections))
		{
			var (label, value) = sections[index];
			var bisector = Bisector(angles);
			var element = new ScopeElement(new AnimationElement(SliceId(elements.Count), AnimationElementKind.Node), null, label.Trim(), null, null, [])
			{
				Pull = (bisector.X, bisector.Y),
				PullOnly = true,
			};
			followers.Add(new ScopeFollower(new AnimationElement(LegendId(elements.Count), AnimationElementKind.Node), element));
			elements.Add((SlicePrefix, element));
			values.Add((element, value));
		}

		IReadOnlyList<ScopeElement> Valued(double? value)
		{
			var valued = new List<ScopeElement>();
			foreach (var (slice, sliceValue) in values)
			{
				if (value.HasValue && sliceValue == value.Value)
				{
					valued.Add(slice);
				}
			}

			return valued;
		}

		double? lowest = null;
		double? biggest = null;
		if (values.Count > 0)
		{
			var low = values[0].Value;
			var high = low;
			for (var i = 1; i < values.Count; i++)
			{
				var value = values[i].Value;
				if (value < low || double.IsNaN(value))
				{
					low = value;
				}

				if (value > high || double.IsNaN(high))
				{
					high = value;
				}
			}

			lowest = low;
			biggest = high;
		}

		return AnimationScope.Numbered(
			"pie chart",
			"slice",
			Hint,
			elements,
			lowest: Valued(lowest),
			biggest: Valued(biggest),
			followers: followers);
	}

	/// <summary>Where a slice is drawn: the box of its arc.</summary>
	public static AttentionPlace? Place(PieLayout layout, AnimationElement element)
	{
		for (var i = 0; i < layout.Slices.Count; i++)
		{
			if (SliceId(i) == element.Id)
			{
				var box = Box(layout.Slices[i].Box);
				return new AttentionPlace(box, box);
			}
		}

		return null;
	}

	/// <summary>
	/// The box a state overlay is drawn around, such as the badge of a <c>fail</c> or the count of a <c>hang</c>: the slice's
	/// arc's, and the same moved out as far as a highlight pulls it.
	/// </summary>
	public static ShapeBounds Ring(PieSliceDrawing slice)
	{
		var box = Box(slice.Box);
		var x = slice.Bisector.X;
		var y = slice.Bisector.Y;
		var pull = AnimationReader.HighlightPull;
		return box.Union(new ShapeBounds(box.MinX + (x * pull), box.MinY + (y * pull), box.MaxX + (x * pull), box.MaxY + (y * pull)));
	}

	private static ShapeBounds Box(PieBox box) => new(box.X, box.Y, box.X + box.Width, box.Y + box.Height);
}
