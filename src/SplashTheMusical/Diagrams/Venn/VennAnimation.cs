using System.Globalization;
using System.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// What an animation names on a Venn diagram: each set by its id, its label or <c>set:&lt;n&gt;</c>, and each overlap
/// venn.js draws by its sets joined with <c>&amp;</c> in sorted order, such as <c>A&amp;B</c>, its label or
/// <c>overlap:&lt;n&gt;</c>, each numbered in the order the areas are drawn. Both are nodes. An overlap is also a region a
/// focus lights. The highlight <c>biggest</c> picks the sets of the largest size, and <c>lowest</c> those of the
/// smallest.
/// </summary>
internal static class VennAnimation
{
	public const string SetPrefix = "set:";
	public const string OverlapPrefix = "overlap:";

	private const string Hint = "write a set's id or label, an overlap's sets such as A&B or its label, set:<n>, overlap:<n>, nodes, or the highlight biggest or lowest";

	// The points of an overlap's outline its box is measured from.
	private const int OutlineSamples = 64;

	/// <summary>The animation id of the area of <paramref name="sets"/>, sorted: a set's id, or an overlap's sets joined with <c>&amp;</c>.</summary>
	public static string Id(IReadOnlyList<string> sets) => sets.Count == 1 ? sets[0] : string.Join('&', sets);

	/// <summary>The areas venn.js draws, sets and overlaps, in the order it draws them, with the sets the sizes pick and the overlaps as regions.</summary>
	public static AnimationScope Scope(VennDocument document)
	{
		var elements = new List<(string, ScopeElement)>();
		var sizes = new List<(ScopeElement Set, double Size)>();
		var overlaps = new List<ScopeElement>();
		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var area in Drawn(document))
		{
			var id = Id(area.Sets);
			if (!seen.Add(id))
			{
				continue;
			}

			var set = area.Sets.Count == 1;
			var element = new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, area.Label ?? (set ? id : ""), null, null, []);
			elements.Add((set ? SetPrefix : OverlapPrefix, element));
			if (set)
			{
				sizes.Add((element, area.Size));
			}
			else
			{
				overlaps.Add(element);
			}
		}

		IReadOnlyList<ScopeElement> Sized(double? size) => [.. sizes.Where(s => s.Size == size).Select(s => s.Set)];
		return AnimationScope.Numbered(
			"Venn diagram",
			"set",
			Hint,
			elements,
			lowest: Sized(sizes.Count > 0 ? sizes.Min(s => s.Size) : null),
			biggest: Sized(sizes.Count > 0 ? sizes.Max(s => s.Size) : null),
			regions: overlaps);
	}

	/// <summary>
	/// Each <c>set</c> or <c>union</c> statement a position, in source order, and each overlap venn.js adds for a union of
	/// three sets or more with that union.
	/// </summary>
	public static AnimationOrder Order(VennDocument document, AnimationScope scope)
	{
		var byId = scope.Elements.ToDictionary(e => e.Element.Id, StringComparer.Ordinal);
		var positions = new List<List<ScopeElement>>();
		var placed = new HashSet<string>(StringComparer.Ordinal);
		var unions = new List<(IReadOnlyList<string> Sets, List<ScopeElement> Position)>();
		foreach (var area in Drawn(document))
		{
			var id = Id(area.Sets);
			if (!byId.TryGetValue(id, out var element) || !placed.Add(id))
			{
				continue;
			}

			if (!area.Written && unions.Find(u => area.Sets.All(u.Sets.Contains)) is { Position: { } with })
			{
				with.Add(element);
				continue;
			}

			List<ScopeElement> position = [element];
			positions.Add(position);
			if (area.Sets.Count >= 3)
			{
				unions.Add((area.Sets, position));
			}
		}

		return new AnimationOrder([.. positions], []);
	}

	/// <summary>
	/// What a target can light on the <paramref name="layout"/>'s drawing: a set's circle in its fill and stroke. An
	/// overlap has no paint of its own.
	/// </summary>
	public static AnimationTarget Target(VennLayout layout, AnimationElement element)
	{
		foreach (var area in layout.Areas)
		{
			if (area.Fill is { } fill && Id(area.Sets) == element.Id)
			{
				return new AnimationTarget(fill, fill, null);
			}
		}

		return default;
	}

	/// <summary>Where a set's circle or an overlap's outline is drawn, in the root's coordinates.</summary>
	public static AttentionPlace? Place(VennLayout layout, AnimationElement element)
	{
		foreach (var area in layout.Areas)
		{
			if (Id(area.Sets) == element.Id && Box(area) is { } box)
			{
				var placed = box.Offset(new ShapePoint(0, layout.OffsetY));
				return new AttentionPlace(placed, placed);
			}
		}

		return null;
	}

	/// <summary>The box of an area's outline in the areas' group, or <c>null</c> for an area without one.</summary>
	public static ShapeBounds? Box(VennAreaDrawing area)
	{
		var arcs = area.Path.Arcs;
		if (arcs.Count == 0)
		{
			return null;
		}

		if (arcs.Count == 1)
		{
			var circle = arcs[0].Circle;
			return new ShapeBounds(circle.X - circle.Radius, circle.Y - circle.Radius, circle.X + circle.Radius, circle.Y + circle.Radius);
		}

		if (PathSampler.Read(area.Path.ToString()) is not { TotalLength: > 0 } sampler)
		{
			return null;
		}

		var (minX, minY, maxX, maxY) = (double.PositiveInfinity, double.PositiveInfinity, double.NegativeInfinity, double.NegativeInfinity);
		for (var i = 0; i <= OutlineSamples; i++)
		{
			if (sampler.PointAtLength(sampler.TotalLength * i / OutlineSamples) is { } point)
			{
				(minX, minY, maxX, maxY) = (Math.Min(minX, point.X), Math.Min(minY, point.Y), Math.Max(maxX, point.X), Math.Max(maxY, point.Y));
			}
		}

		return double.IsFinite(minX) ? new ShapeBounds(minX, minY, maxX, maxY) : null;
	}

	/// <summary>The opacity a set's fill is drawn at in a lit region, as its style's <c>fill-opacity</c> gives it.</summary>
	public static double Opacity(string? value) =>
		double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var opacity) && double.IsFinite(opacity) ? Math.Clamp(opacity, 0, 1) : 0.1;

	/// <summary>
	/// The areas venn.js draws, in its order: the db's subsets, then the overlaps it adds for unions of three sets or
	/// more, without those that name a set of size 0. <paramref name="Written"/> is whether a statement gives the area.
	/// </summary>
	private static IEnumerable<(IReadOnlyList<string> Sets, string? Label, double Size, bool Written)> Drawn(VennDocument document)
	{
		var sets = VennLayoutStep.RenderSets(document);
		var removed = sets.Where(s => s.Size == 0 && s.Sets.Count == 1).Select(s => s.Sets[0]).ToHashSet(StringComparer.Ordinal);
		for (var i = 0; i < sets.Count; i++)
		{
			var set = sets[i];
			if (!set.Sets.Any(removed.Contains))
			{
				yield return (set.Sets, string.IsNullOrEmpty(set.Label) ? null : set.Label.Trim(), set.Size, i < document.Subsets.Count);
			}
		}
	}
}
