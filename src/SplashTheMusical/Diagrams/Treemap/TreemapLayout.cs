using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The layout of a treemap, as <c>draw</c> in <c>renderer.ts</c> places it: the title, then a group translated below
/// it that holds a group per section and then a group per leaf, each at its d3 treemap rectangle. With
/// <c>%% @view bars</c> in an enhanced look it holds <see cref="Bars"/> instead.
/// </summary>
public sealed class TreemapLayout : DiagramLayout
{
	private Dictionary<TreemapNode, string>? _animationIds;

	internal TreemapLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>The treemap as bars, whose <see cref="Sections"/> and <see cref="Leaves"/> are empty, or <c>null</c>.</summary>
	internal TreemapBarsDrawing? Bars { get; init; }

	/// <summary>The title's text, or <c>null</c> when the diagram has none.</summary>
	internal string? Title { get; init; }

	/// <summary>The <c>x</c> of the title, the middle of the treemap.</summary>
	internal double TitleX { get; init; }

	/// <summary>The height of the band above the treemap, 30 with a title and 0 without.</summary>
	internal double TitleHeight { get; init; }

	/// <summary>The nodes with children, in d3's <c>descendants</c> order, the root first.</summary>
	internal IReadOnlyList<TreemapSectionDrawing> Sections { get; init; } = [];

	/// <summary>The nodes without children, in d3's <c>leaves</c> order.</summary>
	internal IReadOnlyList<TreemapLeafDrawing> Leaves { get; init; } = [];

	/// <summary>The box of the title's text in the viewBox's space, or <c>null</c> when it has no text.</summary>
	internal TreemapBox? TitleBox { get; init; }

	internal IReadOnlyList<StyleClass> StyleClasses { get; init; } = [];

	internal IReadOnlyList<CssRule> Rules { get; init; } = [];

	internal override IReadOnlyList<StyleClass> Classes => StyleClasses;

	internal override IReadOnlyList<CssRule> ElementRules => Rules;

	/// <summary>The document laid out, whose nodes the animation ids number.</summary>
	internal TreemapDocument? Document { get; set; }

	/// <summary>The animation id of each node of <see cref="Document"/>, made when first asked for.</summary>
	internal IReadOnlyDictionary<TreemapNode, string> AnimationIds =>
		_animationIds ??= Document is null ? new Dictionary<TreemapNode, string>(ReferenceEqualityComparer.Instance) : TreemapAnimation.Ids(Document);
}

/// <summary>A box in the viewBox's space.</summary>
internal readonly struct TreemapBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>A text of a section or a leaf: its content, where it sits in its group, and its size and colour.</summary>
internal sealed class TreemapText(string text, double y, double fontSize, string? fill, string? styleClass)
{
	/// <summary>The drawn text, which may be cut short with <c>...</c>.</summary>
	public string Text { get; } = text;

	/// <summary>The <c>y</c> of the text in its group.</summary>
	public double Y { get; } = y;

	/// <summary>The font size its style gives.</summary>
	public double FontSize { get; } = fontSize;

	/// <summary>The colour of the label scale, or <c>null</c> when it is not a paint the writer accepts.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The <c>stm-style-N</c> class of the rule that stands in for its <c>style</c> attribute, or <c>null</c>.</summary>
	public string? StyleClass { get; } = styleClass;
}

/// <summary>A <c>g.treemapSection</c>: a node with children.</summary>
internal sealed class TreemapSectionDrawing(
	TreemapNode? node,
	int index,
	TreemapBox box,
	string? fill,
	string? stroke,
	string? rectClass,
	TreemapText? label,
	TreemapText? value)
{
	/// <summary>The document's node, or <c>null</c> for the root.</summary>
	public TreemapNode? Node { get; } = node;

	/// <summary>The section's place among the sections, which its class and clip id carry.</summary>
	public int Index { get; } = index;

	/// <summary>The rectangle, in the treemap group's space.</summary>
	public TreemapBox Box { get; } = box;

	/// <summary>The fill of the colour scale, or <c>null</c> when it has none the writer accepts.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The stroke of the peer colour scale, or <c>null</c> when it has none the writer accepts.</summary>
	public string? Stroke { get; } = stroke;

	/// <summary>The class of the rule of its classDef styles, or <c>null</c>.</summary>
	public string? RectClass { get; } = rectClass;

	/// <summary>The label, or <c>null</c> for the root, which mermaid.js hides.</summary>
	public TreemapText? Label { get; } = label;

	/// <summary>The value's text, or <c>null</c> without <c>showValues</c> or for the root.</summary>
	public TreemapText? Value { get; } = value;
}

/// <summary>A <c>g.treemapLeafGroup</c>: a node without children.</summary>
internal sealed class TreemapLeafDrawing(
	TreemapNode? node,
	int index,
	string groupClass,
	TreemapBox box,
	string? fill,
	string? rectClass,
	TreemapText? label,
	TreemapText? value)
{
	/// <summary>The document's node, or <c>null</c> for a root without children.</summary>
	public TreemapNode? Node { get; } = node;

	/// <summary>The leaf's place among the leaves, which its class and clip id carry.</summary>
	public int Index { get; } = index;

	/// <summary>The group's <c>class</c>, with mermaid.js's <c>x</c> after the class name.</summary>
	public string GroupClass { get; } = groupClass;

	/// <summary>The rectangle, in the treemap group's space.</summary>
	public TreemapBox Box { get; } = box;

	/// <summary>The fill and stroke of the colour scale for the parent, or <c>null</c> when the writer refuses it.</summary>
	public string? Fill { get; } = fill;

	/// <summary>The class of the rule of its classDef styles, or <c>null</c>.</summary>
	public string? RectClass { get; } = rectClass;

	/// <summary>The label, or <c>null</c> when mermaid.js hides it. The extractor still finds it by its text.</summary>
	public TreemapText? Label { get; } = label;

	/// <summary>The value, or <c>null</c> when it is hidden or <c>showValues</c> is off.</summary>
	public TreemapText? Value { get; } = value;
}
