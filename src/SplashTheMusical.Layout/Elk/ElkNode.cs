namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// A node of an ELK graph, as elkjs's <c>ElkNode</c> is: the root of the graph, a container of other nodes, or a leaf.
/// An <see cref="IElkLayoutEngine"/> reads the sizes and options and sets the position and size of every node.
/// A position or size set to NaN reads back as null.
/// </summary>
public sealed class ElkNode
{
	private double _x = double.NaN;
	private double _y = double.NaN;
	private double _width = double.NaN;
	private double _height = double.NaN;

	/// <summary>The node's id, which no other node of the graph has.</summary>
	public required string Id { get; set; }

	/// <summary>The x of the node's corner, relative to its parent's corner. The layout sets it.</summary>
	public double? X
	{
		get => double.IsNaN(_x) ? null : _x;
		set => _x = value ?? double.NaN;
	}

	/// <summary>The y of the node's corner, relative to its parent's corner. The layout sets it.</summary>
	public double? Y
	{
		get => double.IsNaN(_y) ? null : _y;
		set => _y = value ?? double.NaN;
	}

	/// <summary>The node's width. The layout sets it on a node with children. 0 when null.</summary>
	public double? Width
	{
		get => double.IsNaN(_width) ? null : _width;
		set => _width = value ?? double.NaN;
	}

	/// <summary>The node's height. The layout sets it on a node with children. 0 when null.</summary>
	public double? Height
	{
		get => double.IsNaN(_height) ? null : _height;
		set => _height = value ?? double.NaN;
	}

	/// <summary>The ELK options of the node, such as <c>elk.direction</c>, by their keys.</summary>
	public IReadOnlyDictionary<string, string>? LayoutOptions { get; set; }

	/// <summary>The node's labels.</summary>
	public IList<ElkLabel>? Labels { get; set; }

	/// <summary>The nodes inside this one, in the model order the layout keeps among equals.</summary>
	public IList<ElkNode>? Children { get; set; }

	/// <summary>The edges this node holds, in the model order the layout keeps among equals.</summary>
	public IList<ElkEdge>? Edges { get; set; }
}
