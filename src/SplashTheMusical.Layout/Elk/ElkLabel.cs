namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// A label of a node or an edge of an ELK graph, as elkjs's <c>ElkLabel</c> is. The layout sets the position of an edge's
/// label.
/// </summary>
public sealed class ElkLabel
{
	public string? Id { get; set; }

	/// <summary>The label's text. A label whose text is empty takes no space, where one of white space does.</summary>
	public string? Text { get; set; }

	public double? X { get; set; }

	public double? Y { get; set; }

	/// <summary>The label's width. 0 when null.</summary>
	public double? Width { get; set; }

	/// <summary>The label's height. 0 when null.</summary>
	public double? Height { get; set; }

	/// <summary>The ELK options of the label, such as <c>edgeLabels.placement</c>, by their keys.</summary>
	public IDictionary<string, string>? LayoutOptions { get; set; }
}
