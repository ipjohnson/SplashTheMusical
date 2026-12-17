using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// What an animation names on a Cynefin diagram: each of the five domains as a node, by its name such as
/// <c>complex</c> or its label such as <c>Complex</c>, which draws its label and descriptions; each item the diagram
/// draws as a node, by its text or as <c>&lt;domain&gt;/&lt;text&gt;</c>; confusion's <c>+N more</c> badge as the node
/// <c>confusion/more</c>; and each transition as an edge from its domain to the other, with its label as its text.
/// </summary>
internal static class CynefinAnimation
{
	/// <summary>The id of confusion's badge of the items past its third, which the diagram does not draw.</summary>
	public const string OverflowId = "confusion/more";

	private static ScopeWords Words => new("domain", "transition", "domain, item or transition");

	/// <summary>The domains in the order the diagram draws their labels.</summary>
	public static readonly CynefinDomain[] DrawnDomains = [CynefinDomain.Complex, CynefinDomain.Complicated, CynefinDomain.Chaotic, CynefinDomain.Clear, CynefinDomain.Confusion];

	/// <summary>A domain's id, its name as the source writes it.</summary>
	public static string DomainId(CynefinDomain domain) => CynefinLexer.Name(domain);

	/// <summary>The id of the <paramref name="number"/>th transition the diagram draws, from 1.</summary>
	public static string TransitionId(int number) => "transition-" + number.ToString(CultureInfo.InvariantCulture);

	/// <summary>
	/// The items the diagram draws, by domain in the order <c>setDomains</c> keeps them: each item's id and text, and the
	/// text of confusion's <c>+N more</c> badge, or <c>null</c>.
	/// </summary>
	public static List<(CynefinDomain Domain, List<(string Id, string Text)> Items, string? Overflow)> Items(CynefinDocument document)
	{
		var blocks = new List<(CynefinDomain, List<(string, string)>, string?)>();
		foreach (var block in CynefinLayoutStep.Domains(document))
		{
			var shown = block.Domain == CynefinDomain.Confusion ? Math.Min(block.Items.Count, CynefinLayoutStep.MaxConfusionItems) : block.Items.Count;
			var taken = new HashSet<string>(StringComparer.Ordinal);
			var items = new List<(string, string)>(shown);
			for (var i = 0; i < shown; i++)
			{
				var path = DomainId(block.Domain) + "/" + block.Items[i];
				var id = path;
				for (var n = 2; !taken.Add(id); n++)
				{
					id = $"{path} ({n})";
				}

				items.Add((id, block.Items[i]));
			}

			var overflow = block.Items.Count > shown ? CynefinLayoutStep.OverflowText(block.Items.Count - shown) : null;
			blocks.Add((block.Domain, items, overflow));
		}

		return blocks;
	}

	/// <summary>The domains, then the items, then the transitions the diagram draws.</summary>
	public static AnimationScope Scope(CynefinDocument document)
	{
		var elements = new List<ScopeElement>();
		foreach (var domain in DrawnDomains)
		{
			var id = DomainId(domain);
			elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, CynefinLayoutStep.DomainLabel(domain), null, null, []));
		}

		foreach (var (_, items, overflow) in Items(document))
		{
			foreach (var (id, text) in items)
			{
				elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), id, text, null, null, []));
			}

			if (overflow is not null)
			{
				elements.Add(new ScopeElement(new AnimationElement(OverflowId, AnimationElementKind.Node), OverflowId, overflow, null, null, []));
			}
		}

		var number = 0;
		foreach (var transition in document.Transitions)
		{
			if (transition.From != transition.To)
			{
				elements.Add(new ScopeElement(
					new AnimationElement(TransitionId(++number), AnimationElementKind.Edge),
					null,
					transition.Label ?? "",
					DomainId(transition.From),
					DomainId(transition.To),
					[]));
			}
		}

		return AnimationScope.Graph("Cynefin diagram", elements, new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal), Words);
	}

	/// <summary>
	/// The items of each domain in one position, in the order <c>setDomains</c> keeps the domains, then each transition
	/// in a position of its own. The domains are visible from the start.
	/// </summary>
	public static AnimationOrder Order(CynefinDocument document, AnimationScope scope)
	{
		var positions = new List<IReadOnlyList<ScopeElement>>();
		foreach (var (_, items, overflow) in Items(document))
		{
			var position = new List<ScopeElement>(items.Count);
			foreach (var (id, _) in items)
			{
				if (scope.Find(id) is { } element)
				{
					position.Add(element);
				}
			}

			if (overflow is not null && scope.Find(OverflowId) is { } more)
			{
				position.Add(more);
			}

			if (position.Count > 0)
			{
				positions.Add(position);
			}
		}

		var edges = new List<ScopeElement>();
		foreach (var element in scope.Elements)
		{
			if (element.Element.Kind == AnimationElementKind.Edge)
			{
				edges.Add(element);
				positions.Add([element]);
			}
		}

		return new AnimationOrder(positions, edges);
	}

	/// <summary>The path of a transition's arrow as <see cref="CynefinRenderer"/> draws it.</summary>
	public static string PathData(CynefinArrow arrow) => $"M{N(arrow.X1)},{N(arrow.Y1)} Q{N(arrow.ControlX)},{N(arrow.ControlY)} {N(arrow.X2)},{N(arrow.Y2)}";

	/// <summary>An arrow's path with the theme's <c>arrowColor</c> and <c>arrowWidth</c>. A domain and an item paint themselves.</summary>
	public static AnimationTarget Target(CynefinLayout layout, MermaidConfig config, AnimationElement element) =>
		element.Kind == AnimationElementKind.Edge && ArrowOf(layout, element.Id) is { } arrow
			? new(null, CynefinStyles.Paint(CynefinStyles.Variables(config), "arrowColor"), PathData(arrow), ArrowWidth(config))
			: default;

	/// <summary>The stroke width of <c>.cynefinArrowLine</c>, the theme's <c>arrowWidth</c>, or 1 when the browser drops it.</summary>
	public static double ArrowWidth(MermaidConfig config)
	{
		var variables = CynefinStyles.Variables(config);
		return double.TryParse(CynefinStyles.Text(variables?["arrowWidth"]), NumberStyles.Float, CultureInfo.InvariantCulture, out var width) && double.IsFinite(width) && width > 0
			? width
			: 1;
	}

	/// <summary>
	/// Where an element is drawn, in the root's coordinates: a domain's label and descriptions, an item's badge, and a
	/// transition's arrow and label, anchored at the middle of its curve.
	/// </summary>
	public static AttentionPlace? Place(CynefinLayout layout, AnimationElement element)
	{
		var shift = layout.Padding;
		if (layout.DomainExtents.TryGetValue(element.Id, out var domain))
		{
			var box = Shift(domain, shift);
			return new AttentionPlace(box, box);
		}

		if (ItemOf(layout, element.Id) is { } item)
		{
			var box = Shift(Badge(item), shift);
			return new AttentionPlace(box, box);
		}

		if (ArrowOf(layout, element.Id) is { } arrow)
		{
			// The middle of a quadratic curve, at t = 0.5.
			var x = (0.25 * arrow.X1) + (0.5 * arrow.ControlX) + (0.25 * arrow.X2);
			var y = (0.25 * arrow.Y1) + (0.5 * arrow.ControlY) + (0.25 * arrow.Y2);
			var box = new ShapeBounds(Math.Min(arrow.X1, arrow.X2), Math.Min(arrow.Y1, arrow.Y2), Math.Max(arrow.X1, arrow.X2), Math.Max(arrow.Y1, arrow.Y2)).Add(x, y);
			return new AttentionPlace(Shift(box, shift), Shift(new ShapeBounds(x, y, x, y), shift));
		}

		return null;
	}

	/// <summary>An item's badge in the diagram's group.</summary>
	public static ShapeBounds Badge(CynefinItemDrawing item) => new(item.X, item.Y, item.X + item.Width, item.Y + CynefinLayoutStep.ItemHeight);

	private static CynefinArrow? ArrowOf(CynefinLayout layout, string id)
	{
		foreach (var arrow in layout.Arrows)
		{
			if (arrow.Owner == id)
			{
				return arrow;
			}
		}

		return null;
	}

	private static CynefinItemDrawing? ItemOf(CynefinLayout layout, string id)
	{
		foreach (var item in layout.Items)
		{
			if (item.Owner == id)
			{
				return item;
			}
		}

		return null;
	}

	private static ShapeBounds Shift(ShapeBounds box, double by) => new(box.MinX + by, box.MinY + by, box.MaxX + by, box.MaxY + by);

	private static string N(double value) => JsNumber.ToString(value);
}
