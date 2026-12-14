namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// An edge of an ELK graph, as elkjs's <c>ElkExtendedEdge</c> is. An <see cref="IElkLayoutEngine"/> sets its
/// <see cref="Sections"/>, its <see cref="Container"/> and the position and size of its labels.
/// </summary>
public sealed class ElkEdge
{
	/// <summary>The edge's id, which no other edge of the graph has.</summary>
	public required string Id { get; set; }

	/// <summary>The ids of the nodes the edge leaves.</summary>
	public required IList<string> Sources { get; set; }

	/// <summary>The ids of the nodes the edge enters.</summary>
	public required IList<string> Targets { get; set; }

	/// <summary>The ELK options of the edge by their keys.</summary>
	public IDictionary<string, string>? LayoutOptions { get; set; }

	/// <summary>
	/// The edge's labels. Each label's options, such as <c>edgeLabels.placement</c>, say where it goes. The layout sets
	/// each label's position, in the coordinates of <see cref="Container"/>.
	/// </summary>
	public IList<ElkLabel>? Labels { get; set; }

	/// <summary>The edge's route, which the layout sets, in the coordinates of <see cref="Container"/>.</summary>
	public IList<ElkEdgeSection>? Sections { get; set; }

	/// <summary>The id of the node whose corner the route and the labels are relative to. The layout sets it.</summary>
	public string? Container { get; set; }
}

/// <summary>A section of an edge's route, as elkjs's <c>ElkEdgeSection</c> is: its start, its bends and its end.</summary>
public sealed class ElkEdgeSection
{
	public required string Id { get; set; }

	public ElkPoint StartPoint { get; set; }

	public ElkPoint EndPoint { get; set; }

	/// <summary>The bends between the start and the end, in order.</summary>
	public IList<ElkPoint>? BendPoints { get; set; }
}

/// <summary>A point of an ELK graph, as elkjs's <c>ElkPoint</c> is.</summary>
public readonly record struct ElkPoint(double X, double Y);
