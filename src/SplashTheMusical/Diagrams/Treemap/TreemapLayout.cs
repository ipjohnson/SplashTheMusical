using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The layout of a treemap, as <c>draw</c> in <c>renderer.ts</c> places it: the title, then a group translated below
/// it that holds a group per section and then a group per leaf, each at its d3 treemap rectangle.
/// </summary>
public sealed class TreemapLayout : DiagramLayout
{
	private Dictionary<TreemapNode, string>? _animationIds;

	internal TreemapLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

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
internal readonly record struct TreemapBox(double X, double Y, double Width, double Height);

/// <summary>A text of a section or a leaf: its content, where it sits in its group, and its size and colour.</summary>
/// <param name="Text">The drawn text, which may be cut short with <c>...</c>.</param>
/// <param name="Y">The <c>y</c> of the text in its group.</param>
/// <param name="FontSize">The font size its style gives.</param>
/// <param name="Fill">The colour of the label scale, or <c>null</c> when it is not a paint the writer accepts.</param>
/// <param name="StyleClass">The <c>stm-style-N</c> class of the rule that stands in for its <c>style</c> attribute, or <c>null</c>.</param>
internal sealed record TreemapText(string Text, double Y, double FontSize, string? Fill, string? StyleClass);

/// <summary>A <c>g.treemapSection</c>: a node with children.</summary>
/// <param name="Node">The document's node, or <c>null</c> for the root.</param>
/// <param name="Index">The section's place among the sections, which its class and clip id carry.</param>
/// <param name="Box">The rectangle, in the treemap group's space.</param>
/// <param name="Fill">The fill of the colour scale, or <c>null</c> when it has none the writer accepts.</param>
/// <param name="Stroke">The stroke of the peer colour scale, or <c>null</c> when it has none the writer accepts.</param>
/// <param name="RectClass">The class of the rule of its classDef styles, or <c>null</c>.</param>
/// <param name="Label">The label, or <c>null</c> for the root, which mermaid.js hides.</param>
/// <param name="Value">The value's text, or <c>null</c> without <c>showValues</c> or for the root.</param>
internal sealed record TreemapSectionDrawing(
	TreemapNode? Node,
	int Index,
	TreemapBox Box,
	string? Fill,
	string? Stroke,
	string? RectClass,
	TreemapText? Label,
	TreemapText? Value);

/// <summary>A <c>g.treemapLeafGroup</c>: a node without children.</summary>
/// <param name="Node">The document's node, or <c>null</c> for a root without children.</param>
/// <param name="Index">The leaf's place among the leaves, which its class and clip id carry.</param>
/// <param name="GroupClass">The group's <c>class</c>, with mermaid.js's <c>x</c> after the class name.</param>
/// <param name="Box">The rectangle, in the treemap group's space.</param>
/// <param name="Fill">The fill and stroke of the colour scale for the parent, or <c>null</c> when the writer refuses it.</param>
/// <param name="RectClass">The class of the rule of its classDef styles, or <c>null</c>.</param>
/// <param name="Label">The label, or <c>null</c> when mermaid.js hides it. The extractor still finds it by its text.</param>
/// <param name="Value">The value, or <c>null</c> when it is hidden or <c>showValues</c> is off.</param>
internal sealed record TreemapLeafDrawing(
	TreemapNode? Node,
	int Index,
	string GroupClass,
	TreemapBox Box,
	string? Fill,
	string? RectClass,
	TreemapText? Label,
	TreemapText? Value);
