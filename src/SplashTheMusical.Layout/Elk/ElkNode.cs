namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// A node of an ELK graph, as elkjs's <c>ElkNode</c> is: the root of the graph, a container of other nodes, or a leaf.
/// An <see cref="IElkLayoutEngine"/> reads the sizes and options and sets the position and size of every node.
/// </summary>
public sealed class ElkNode
{
	/// <summary>The node's id, which no other node of the graph has.</summary>
	public required string Id { get; set; }

	/// <summary>The x of the node's corner, relative to its parent's corner. The layout sets it.</summary>
	public double? X { get; set; }

	/// <summary>The y of the node's corner, relative to its parent's corner. The layout sets it.</summary>
	public double? Y { get; set; }

	/// <summary>The node's width. The layout sets it on a node with children. 0 when null.</summary>
	public double? Width { get; set; }

	/// <summary>The node's height. The layout sets it on a node with children. 0 when null.</summary>
	public double? Height { get; set; }

	/// <summary>The ELK options of the node, such as <c>elk.direction</c>, by their keys.</summary>
	public IDictionary<string, string>? LayoutOptions { get; set; }

	/// <summary>The node's labels.</summary>
	public IList<ElkLabel>? Labels { get; set; }

	/// <summary>The nodes inside this one, in the model order the layout keeps among equals.</summary>
	public IList<ElkNode>? Children { get; set; }

	/// <summary>The edges this node holds, in the model order the layout keeps among equals.</summary>
	public IList<ElkEdge>? Edges { get; set; }
}
