using SplashTheMusical.Icons;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The layout of a tree view, as <c>drawTree</c> in <c>renderer.ts</c> places it: a row per node, the db's root
/// <c>/</c> first and then the document's nodes depth first, each with the line from its parent's line, and the line
/// down to a node's last child.
/// </summary>
public sealed class TreeViewLayout : DiagramLayout
{
	internal TreeViewLayout(double width, double? height, SvgViewBox viewBox)
		: base(width, height)
	{
		ViewBox = viewBox;
	}

	/// <summary>
	/// The rows and lines in the order <c>drawTree</c> appends them to <c>g.tree-view</c>, except that the line down to a
	/// node's last child comes right after that child's row and the line into it, not after the rows below the child.
	/// </summary>
	internal IReadOnlyList<TreeViewPart> Parts { get; init; } = [];

	/// <summary>The <c>stroke-width</c> of every line, the config's <c>lineThickness</c>.</summary>
	internal double LineThickness { get; init; }
}

/// <summary>
/// A child of <c>g.tree-view</c>: a row's group or a line. Two parts are equal when they draw the same, which
/// <see cref="Owner"/> has no part in.
/// </summary>
internal abstract class TreeViewPart
{
	/// <summary>
	/// The animation id of the node the part belongs to, as <see cref="TreeViewAnimation.Ids"/> gives it: a row and the
	/// line into it belong to its node, and the line down to a node's last child to that child.
	/// </summary>
	public string? Owner { get; set; }
}

/// <summary>A <c>line.treeView-node-line</c>.</summary>
internal sealed class TreeViewLine(double x1, double y1, double x2, double y2) : TreeViewPart
{
	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	public override bool Equals(object? obj) =>
		obj is TreeViewLine other && X1.Equals(other.X1) && Y1.Equals(other.Y1) && X2.Equals(other.X2) && Y2.Equals(other.Y2);

	public override int GetHashCode() => HashCode.Combine(X1, Y1, X2, Y2);
}

/// <summary>
/// The group of a node: its highlight, icon, label and description.
/// </summary>
/// <param name="node">The document's node, or <c>null</c> for the db's root <c>/</c>.</param>
/// <param name="name">The label's text.</param>
/// <param name="classes">The label's <c>class</c>.</param>
/// <param name="box">The node's <c>BBox</c>: its indent, the top of its row, and the size of its label, padding and icon.</param>
/// <param name="labelX">The <c>x</c> of the label.</param>
/// <param name="centerY">The <c>y</c> of the label and the description, the middle of the row.</param>
/// <param name="icon">The icon <c>getIconSVG</c> draws, or <c>null</c> for none.</param>
/// <param name="iconX">The <c>x</c> of the icon's group.</param>
/// <param name="iconY">The <c>y</c> of the icon's group.</param>
/// <param name="description">The description's text, or <c>null</c> for none.</param>
/// <param name="descriptionX">The <c>x</c> of the description, the column every description shares.</param>
/// <param name="highlight">The <c>rect.treeView-highlight-bg</c> of a node with the class <c>highlight</c>, or <c>null</c>.</param>
/// <param name="drawn">The box of what the group draws, as the browser measures it, or <c>null</c> when it draws nothing.</param>
internal sealed class TreeViewRow(
	TreeViewNode? node,
	string name,
	string classes,
	TreeViewBox box,
	double labelX,
	double centerY,
	MermaidIcon? icon,
	double iconX,
	double iconY,
	string? description,
	double descriptionX,
	TreeViewBox? highlight,
	TreeViewBox? drawn) : TreeViewPart
{
	public TreeViewNode? Node { get; } = node;

	public string Name { get; } = name;

	public string Classes { get; } = classes;

	public TreeViewBox Box { get; } = box;

	public double LabelX { get; } = labelX;

	public double CenterY { get; } = centerY;

	public MermaidIcon? Icon { get; } = icon;

	public double IconX { get; } = iconX;

	public double IconY { get; } = iconY;

	public string? Description { get; } = description;

	public double DescriptionX { get; } = descriptionX;

	public TreeViewBox? Highlight { get; } = highlight;

	public TreeViewBox? Drawn { get; } = drawn;

	/// <summary>The box of the label's text, and of the description's when the row has one.</summary>
	public IReadOnlyList<TreeViewBox> Texts { get; init; } = [];

	public override bool Equals(object? obj) =>
		obj is TreeViewRow other
		&& Equals(Node, other.Node)
		&& string.Equals(Name, other.Name, StringComparison.Ordinal)
		&& string.Equals(Classes, other.Classes, StringComparison.Ordinal)
		&& Box.Equals(other.Box)
		&& LabelX.Equals(other.LabelX)
		&& CenterY.Equals(other.CenterY)
		&& Equals(Icon, other.Icon)
		&& IconX.Equals(other.IconX)
		&& IconY.Equals(other.IconY)
		&& string.Equals(Description, other.Description, StringComparison.Ordinal)
		&& DescriptionX.Equals(other.DescriptionX)
		&& Nullable.Equals(Highlight, other.Highlight)
		&& Nullable.Equals(Drawn, other.Drawn);

	public override int GetHashCode()
	{
		var hash = default(HashCode);
		hash.Add(Node);
		hash.Add(Name);
		hash.Add(Classes);
		hash.Add(Box);
		hash.Add(LabelX);
		hash.Add(CenterY);
		hash.Add(Icon);
		hash.Add(IconX);
		hash.Add(IconY);
		hash.Add(Description);
		hash.Add(DescriptionX);
		hash.Add(Highlight);
		hash.Add(Drawn);
		return hash.ToHashCode();
	}
}

/// <summary>A box in the viewBox's space.</summary>
internal readonly record struct TreeViewBox(double X, double Y, double Width, double Height);
