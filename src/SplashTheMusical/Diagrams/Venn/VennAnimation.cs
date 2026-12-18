using System.Globalization;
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

		IReadOnlyList<ScopeElement> Sized(double? size)
		{
			var picked = new List<ScopeElement>();
			foreach (var (set, setSize) in sizes)
			{
				if (size.HasValue && setSize == size.Value)
				{
					picked.Add(set);
				}
			}

			return picked;
		}

		return AnimationScope.Numbered(
			"Venn diagram",
			"set",
			Hint,
			elements,
			lowest: Sized(sizes.Count > 0 ? Smallest(sizes) : null),
			biggest: Sized(sizes.Count > 0 ? Largest(sizes) : null),
			regions: overlaps);
	}

	/// <summary>The smallest size, or NaN when any size is NaN.</summary>
	private static double Smallest(List<(ScopeElement Set, double Size)> sizes)
	{
		var min = sizes[0].Size;
		for (var i = 1; i < sizes.Count && !double.IsNaN(min); i++)
		{
			var size = sizes[i].Size;
			if (size < min || double.IsNaN(size))
			{
				min = size;
			}
		}

		return min;
	}

	/// <summary>The largest size, skipping NaN unless every size is NaN.</summary>
	private static double Largest(List<(ScopeElement Set, double Size)> sizes)
	{
		var max = sizes[0].Size;
		for (var i = 1; i < sizes.Count; i++)
		{
			var size = sizes[i].Size;
			if (size > max || double.IsNaN(max))
			{
				max = size;
			}
		}

		return max;
	}

	/// <summary>
	/// Each <c>set</c> or <c>union</c> statement a position, in source order, and each overlap venn.js adds for a union of
	/// three sets or more with that union.
	/// </summary>
	public static AnimationOrder Order(VennDocument document, AnimationScope scope)
	{
		var byId = new Dictionary<string, ScopeElement>(scope.Elements.Count, StringComparer.Ordinal);
		foreach (var e in scope.Elements)
		{
			byId.Add(e.Element.Id, e);
		}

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

			if (!area.Written)
			{
				var union = unions.Find(u => Within(area.Sets, u.Sets));
				if (union.Position is not null)
				{
					union.Position.Add(element);
					continue;
				}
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

		if (PathSampler.Read(Rendering.SvgText.Format(area.Path)) is not { TotalLength: > 0 } sampler)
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
	private static List<(IReadOnlyList<string> Sets, string? Label, double Size, bool Written)> Drawn(VennDocument document)
	{
		var drawn = new List<(IReadOnlyList<string> Sets, string? Label, double Size, bool Written)>();
		var sets = VennLayoutStep.RenderSets(document);
		var removed = VennLayoutStep.Removed(sets);
		for (var i = 0; i < sets.Count; i++)
		{
			var set = sets[i];
			if (!VennLayoutStep.NamesAny(set.Sets, removed))
			{
				drawn.Add((set.Sets, string.IsNullOrEmpty(set.Label) ? null : set.Label.Trim(), set.Size, i < document.Subsets.Count));
			}
		}

		return drawn;
	}

	/// <summary>Whether each of <paramref name="sets"/> is one of <paramref name="union"/>.</summary>
	private static bool Within(IReadOnlyList<string> sets, IReadOnlyList<string> union)
	{
		foreach (var set in sets)
		{
			var found = false;
			foreach (var member in union)
			{
				if (member == set)
				{
					found = true;
					break;
				}
			}

			if (!found)
			{
				return false;
			}
		}

		return true;
	}
}
