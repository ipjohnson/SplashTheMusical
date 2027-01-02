using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// What an animation names on a treemap: each tile, a node without children, by its name or <c>tile:&lt;n&gt;</c>, and
/// each section, a node with children, by its name or <c>section:&lt;n&gt;</c>, each numbered in source order. A
/// section is a group of what it holds. The highlight <c>biggest</c> picks the tiles of the largest value, and
/// <c>lowest</c> those of the smallest. With <c>%% @view bars</c> a tile and a section are each a bar with its texts.
/// </summary>
internal static class TreemapAnimation
{
	public const string TilePrefix = "tile:";
	public const string SectionPrefix = "section:";

	private const string Hint = "write a tile's or a section's name, tile:<n>, section:<n>, a range such as tile:1..tile:3, nodes, or the highlight biggest or lowest";

	/// <summary>The animation id of each node of <paramref name="document"/>, a tile's <c>tile:&lt;n&gt;</c> and a section's <c>section:&lt;n&gt;</c>.</summary>
	public static Dictionary<TreemapNode, string> Ids(TreemapDocument document)
	{
		var ids = new Dictionary<TreemapNode, string>(ReferenceEqualityComparer.Instance);
		var (tiles, sections) = (0, 0);
		foreach (var node in Walk(document))
		{
			ids[node] = node.Children.Count > 0 ? Id(SectionPrefix, ++sections) : Id(TilePrefix, ++tiles);
		}

		return ids;
	}

	/// <summary>The tiles and sections in source order, then the tiles the largest and the smallest value pick.</summary>
	public static AnimationScope Scope(TreemapDocument document)
	{
		var ids = Ids(document);
		var elements = new List<(string, ScopeElement)>();
		var values = new List<(ScopeElement Tile, double Value)>();
		foreach (var node in Walk(document))
		{
			var section = node.Children.Count > 0;
			var element = new ScopeElement(
				new AnimationElement(ids[node], section ? AnimationElementKind.Group : AnimationElementKind.Node),
				null,
				node.Name.Trim(),
				null,
				null,
				node.ClassName is { } cls ? [cls] : []);
			elements.Add((section ? SectionPrefix : TilePrefix, element));
			if (!section && node.Value is { } value && double.IsFinite(value))
			{
				values.Add((element, value));
			}
		}

		IReadOnlyList<ScopeElement> Valued(double? value)
		{
			var valued = new List<ScopeElement>();
			foreach (var (tile, tileValue) in values)
			{
				if (value.HasValue && tileValue == value.Value)
				{
					valued.Add(tile);
				}
			}

			return valued;
		}

		double? lowest = null;
		double? biggest = null;
		foreach (var (_, tileValue) in values)
		{
			lowest = lowest is { } low && low <= tileValue ? low : tileValue;
			biggest = biggest is { } high && high >= tileValue ? high : tileValue;
		}

		return AnimationScope.Numbered(
			"treemap",
			"tile",
			Hint,
			elements,
			lowest: Valued(lowest),
			biggest: Valued(biggest));
	}

	/// <summary>Each tile a position, in source order, and each section with its first tile.</summary>
	public static AnimationOrder Order(TreemapDocument document, AnimationScope scope)
	{
		var ids = Ids(document);
		var byId = new Dictionary<string, ScopeElement>(StringComparer.Ordinal);
		foreach (var element in scope.Elements)
		{
			byId.Add(element.Element.Id, element);
		}

		var positions = new List<IReadOnlyList<ScopeElement>>();
		var waiting = new List<ScopeElement>();
		foreach (var node in Walk(document))
		{
			var element = byId[ids[node]];
			if (node.Children.Count > 0)
			{
				waiting.Add(element);
				continue;
			}

			positions.Add([element, .. waiting]);
			waiting.Clear();
		}

		return new AnimationOrder(positions, []);
	}

	/// <summary>Where a tile or a shown section is drawn, in the root's coordinates.</summary>
	public static AttentionPlace? Place(TreemapLayout layout, AnimationElement element)
	{
		if (layout.Bars is { } bars)
		{
			return bars.ById.TryGetValue(element.Id, out var bar) ? new AttentionPlace(bar.Row, bar.Box, beside: bar.Numbers.IsEmpty ? null : bar.Numbers) : null;
		}

		if (Box(layout, element) is not { } box)
		{
			return null;
		}

		var bounds = new ShapeBounds(box.X, box.Y + layout.TitleHeight, box.X + box.Width, box.Y + layout.TitleHeight + box.Height);
		return new AttentionPlace(bounds, bounds);
	}

	/// <summary>The room that the badges and the counts at the ends of the bars take.</summary>
	public static ShapeBounds StatesBox(TreemapBarsDrawing drawing, AnimationStates states, Func<string, double> pillWidth)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(states);
		var box = ShapeBounds.None;
		List<ShapeBounds>? texts = null;
		foreach (var (id, bar) in drawing.ById)
		{
			var overlays = states.Of(id);
			if (overlays.Count > 0)
			{
				texts ??= drawing.TextBoxes();
				var at = bar.Marked;
				box = box.Union(new StatePills(overlays, (at.MinX + at.MaxX) / 2, (at.MinY + at.MaxY) / 2, at.Width, at.Height, texts, StateStack.Beside, pillWidth).Bounds);
			}
		}

		return box;
	}

	/// <summary>A tile's or a section's fill and stroke, as the colour scales or the series of the bars give them.</summary>
	public static AnimationTarget Target(TreemapLayout layout, AnimationElement element)
	{
		if (layout.Bars is { } bars)
		{
			return !bars.ById.TryGetValue(element.Id, out var bar) ? default
				: bar.Paint.Texture == BarTexture.Solid ? new(bar.Paint.Color, null, null)
				: new(bar.Paint.Pale, bar.Paint.Color, null);
		}

		var ids = layout.AnimationIds;
		foreach (var leaf in layout.Leaves)
		{
			if (leaf.Node is { } node && ids.GetValueOrDefault(node) == element.Id)
			{
				return new AnimationTarget(leaf.Fill, leaf.Fill, null);
			}
		}

		foreach (var section in layout.Sections)
		{
			if (section is { Node: not null, Label: not null } && ids.GetValueOrDefault(section.Node) == element.Id)
			{
				return new AnimationTarget(section.Fill, section.Stroke, null);
			}
		}

		return default;
	}

	/// <summary>The box of a tile or a shown section in the treemap group's coordinates, or <c>null</c>.</summary>
	private static TreemapBox? Box(TreemapLayout layout, AnimationElement element)
	{
		var ids = layout.AnimationIds;
		foreach (var leaf in layout.Leaves)
		{
			if (leaf.Node is { } node && ids.GetValueOrDefault(node) == element.Id)
			{
				return leaf.Box;
			}
		}

		foreach (var section in layout.Sections)
		{
			if (section is { Node: not null, Label: not null } && ids.GetValueOrDefault(section.Node) == element.Id)
			{
				return section.Box;
			}
		}

		return null;
	}

	/// <summary>The document's nodes in source order, each before the nodes it holds.</summary>
	private static List<TreemapNode> Walk(TreemapDocument document)
	{
		var walked = new List<TreemapNode>();
		var stack = new Stack<TreemapNode>();
		for (var i = document.Nodes.Count - 1; i >= 0; i--)
		{
			stack.Push(document.Nodes[i]);
		}

		while (stack.TryPop(out var node))
		{
			walked.Add(node);
			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push(node.Children[i]);
			}
		}

		return walked;
	}

	private static string Id(string prefix, int number) => prefix + number.ToString(CultureInfo.InvariantCulture);
}
