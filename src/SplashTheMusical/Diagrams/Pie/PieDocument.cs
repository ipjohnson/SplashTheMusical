namespace SplashTheMusical.Diagrams.Pie;

/// <summary>
/// A pie chart: <c>pie</c>, <c>showData</c> if given, then sections, a title and accessibility statements, as
/// <c>packages/parser/src/language/pie/pie.langium</c> reads them.
/// </summary>
public sealed class PieDocument : MermaidDocument
{
	public override string DiagramType => "pie";

	/// <summary>Whether the source has the <c>showData</c> keyword, which draws each value beside its legend label.</summary>
	public bool ShowData { get; set; }

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. An empty title draws no title, as
	/// when there is none.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>
	/// The sections in source order, with repeated labels. <c>pieDb.ts</c> keeps the value of a label's first section
	/// only.
	/// </summary>
	public List<PieSection> Sections { get; init; } = [];
}

/// <summary>A <c>"label" : value</c> statement.</summary>
/// <param name="label">The text between the quotes, with its escapes read.</param>
/// <param name="value">The value. mermaid.js refuses a negative value.</param>
public sealed class PieSection(string label, double value)
{
	public string Label { get; set; } = label;

	public double Value { get; set; } = value;
}
