namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// A radar chart: <c>radar-beta</c>, then axes, curves, options, a title and accessibility statements, as
/// <c>packages/parser/src/language/radar/radar.langium</c> reads them. mermaid.js's <c>db.ts</c> reads the axes before
/// the curves, so the order of the statements does not change the chart.
/// </summary>
public sealed class RadarDocument : MermaidDocument
{
	public override string DiagramType => "radar";

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. An empty title draws no title, as
	/// when there is none.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The axes of every <c>axis</c> statement, in source order.</summary>
	public List<RadarAxis> Axes { get; init; } = [];

	/// <summary>The curves of every <c>curve</c> statement, in source order.</summary>
	public List<RadarCurve> Curves { get; init; } = [];

	/// <summary>The last <c>showLegend</c> option, or <c>null</c> for the default, which draws the legend.</summary>
	public bool? ShowLegend { get; set; }

	/// <summary>The last <c>ticks</c> option, or <c>null</c> for the default of 5. mermaid.js draws at most 32.</summary>
	public double? Ticks { get; set; }

	/// <summary>The last <c>max</c> option, or <c>null</c> for the largest value of the curves.</summary>
	public double? Max { get; set; }

	/// <summary>The last <c>min</c> option, or <c>null</c> for the default of 0.</summary>
	public double? Min { get; set; }

	/// <summary>The last <c>graticule</c> option, or <c>null</c> for the default, <see cref="RadarGraticule.Circle"/>.</summary>
	public RadarGraticule? Graticule { get; set; }
}

/// <summary>An axis of an <c>axis</c> statement: <c>name</c> or <c>name["label"]</c>.</summary>
/// <param name="name">The axis's <c>ID</c>, which a curve's entries name.</param>
/// <param name="label">The text between the quotes, with its escapes read, or <c>null</c> to show the name.</param>
public sealed class RadarAxis(string name, string? label = null)
{
	public string Name { get; set; } = name;

	public string? Label { get; set; } = label;
}

/// <summary>A curve of a <c>curve</c> statement: <c>name{1, 2}</c>, <c>name["label"]{a 1, b 2}</c>.</summary>
/// <param name="name">The curve's <c>ID</c>.</param>
/// <param name="label">The text between the quotes, with its escapes read, or <c>null</c> to show the name.</param>
public sealed class RadarCurve(string name, string? label = null)
{
	public string Name { get; set; } = name;

	public string? Label { get; set; } = label;

	/// <summary>
	/// The entries between the braces, in source order. Either none names an axis, and the values are the axes' in
	/// order, or every one does, and each axis takes the value of the first entry that names it.
	/// </summary>
	public List<RadarEntry> Entries { get; init; } = [];
}

/// <summary>An entry of a curve: <c>value</c>, or <c>axis value</c> with an optional colon between them.</summary>
/// <param name="axis">The name of the axis the entry gives a value for, or <c>null</c> for an entry by position.</param>
/// <param name="value">The value. The grammar's <c>NUMBER</c> has no sign, so it is not negative.</param>
public sealed class RadarEntry(string? axis, double value)
{
	public string? Axis { get; set; } = axis;

	public double Value { get; set; } = value;
}

/// <summary>The values of the <c>graticule</c> option.</summary>
public enum RadarGraticule
{
	/// <summary><c>circle</c>: circles through the ticks.</summary>
	Circle,

	/// <summary><c>polygon</c>: polygons through the ticks on the axes.</summary>
	Polygon,
}
