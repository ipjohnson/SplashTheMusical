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

/// <summary>A child of <c>g.tree-view</c>: a row's group or a line.</summary>
internal abstract record TreeViewPart
{
	/// <summary>
	/// The animation id of the node the part belongs to, as <see cref="TreeViewAnimation.Ids"/> gives it: a row and the
	/// line into it belong to its node, and the line down to a node's last child to that child.
	/// </summary>
	public string? Owner { get; set; }

	/// <summary>Whether the two parts draw the same, which <see cref="Owner"/> has no part in.</summary>
	public virtual bool Equals(TreeViewPart? other) => other is not null && EqualityContract == other.EqualityContract;

	public override int GetHashCode() => EqualityContract.GetHashCode();
}

/// <summary>A <c>line.treeView-node-line</c>.</summary>
internal sealed record TreeViewLine(double X1, double Y1, double X2, double Y2) : TreeViewPart;

/// <summary>
/// The group of a node: its highlight, icon, label and description.
/// </summary>
/// <param name="Node">The document's node, or <c>null</c> for the db's root <c>/</c>.</param>
/// <param name="Name">The label's text.</param>
/// <param name="Classes">The label's <c>class</c>.</param>
/// <param name="Box">The node's <c>BBox</c>: its indent, the top of its row, and the size of its label, padding and icon.</param>
/// <param name="LabelX">The <c>x</c> of the label.</param>
/// <param name="CenterY">The <c>y</c> of the label and the description, the middle of the row.</param>
/// <param name="Icon">The icon <c>getIconSVG</c> draws, or <c>null</c> for none.</param>
/// <param name="IconX">The <c>x</c> of the icon's group.</param>
/// <param name="IconY">The <c>y</c> of the icon's group.</param>
/// <param name="Description">The description's text, or <c>null</c> for none.</param>
/// <param name="DescriptionX">The <c>x</c> of the description, the column every description shares.</param>
/// <param name="Highlight">The <c>rect.treeView-highlight-bg</c> of a node with the class <c>highlight</c>, or <c>null</c>.</param>
/// <param name="Drawn">The box of what the group draws, as the browser measures it, or <c>null</c> when it draws nothing.</param>
internal sealed record TreeViewRow(
	TreeViewNode? Node,
	string Name,
	string Classes,
	TreeViewBox Box,
	double LabelX,
	double CenterY,
	MermaidIcon? Icon,
	double IconX,
	double IconY,
	string? Description,
	double DescriptionX,
	TreeViewBox? Highlight,
	TreeViewBox? Drawn) : TreeViewPart;

/// <summary>A box in the viewBox's space.</summary>
internal readonly record struct TreeViewBox(double X, double Y, double Width, double Height);
