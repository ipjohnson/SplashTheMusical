namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// A label of a node or an edge of an ELK graph, as elkjs's <c>ElkLabel</c> is. The layout sets the position of an edge's
/// label.
/// A position or size set to NaN reads back as null.
/// </summary>
public sealed class ElkLabel
{
	private double _x = double.NaN;
	private double _y = double.NaN;
	private double _width = double.NaN;
	private double _height = double.NaN;

	public string? Id { get; set; }

	/// <summary>The label's text. A label whose text is empty takes no space, where one of white space does.</summary>
	public string? Text { get; set; }

	public double? X
	{
		get => double.IsNaN(_x) ? null : _x;
		set => _x = value ?? double.NaN;
	}

	public double? Y
	{
		get => double.IsNaN(_y) ? null : _y;
		set => _y = value ?? double.NaN;
	}

	/// <summary>The label's width. 0 when null.</summary>
	public double? Width
	{
		get => double.IsNaN(_width) ? null : _width;
		set => _width = value ?? double.NaN;
	}

	/// <summary>The label's height. 0 when null.</summary>
	public double? Height
	{
		get => double.IsNaN(_height) ? null : _height;
		set => _height = value ?? double.NaN;
	}

	/// <summary>The ELK options of the label, such as <c>edgeLabels.placement</c>, by their keys.</summary>
	public IReadOnlyDictionary<string, string>? LayoutOptions { get; set; }
}
