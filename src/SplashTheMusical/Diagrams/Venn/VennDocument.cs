namespace SplashTheMusical.Diagrams.Venn;

/// <summary>
/// A Venn diagram: <c>venn-beta</c>, then <c>title</c>, <c>set</c>, <c>union</c>, <c>text</c> and <c>style</c>
/// statements, as <c>packages/mermaid/src/diagrams/venn/parser/venn.jison</c> reads them and <c>vennDB.ts</c> keeps
/// them. Ids, labels and style values are kept as the db normalizes them: without their quotes, and a label trimmed.
/// Sets are kept in the order the source names them. The db sorts them.
/// </summary>
public sealed class VennDocument : MermaidDocument
{
	public override string DiagramType => "venn";

	/// <summary>The text of the last <c>title</c> statement after <c>title</c> and the one space after it, or <c>null</c> when there is none.</summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The <c>set</c> and <c>union</c> statements, in source order.</summary>
	public List<VennSubset> Subsets { get; init; } = [];

	/// <summary>The <c>text</c> statements, in source order, with the sets of the statement they are indented under.</summary>
	public List<VennText> Texts { get; init; } = [];

	/// <summary>The <c>style</c> statements, in source order.</summary>
	public List<VennStyle> Styles { get; init; } = [];
}

/// <summary>
/// A <c>set</c> statement, with one set, or a <c>union</c> statement, with two or more sets, each of which an earlier
/// <c>set</c> statement names.
/// </summary>
/// <param name="sets">The ids, in source order.</param>
/// <param name="label">The bracketed label, trimmed, or <c>null</c> when there is none or it is <c>[""]</c>.</param>
/// <param name="size">The size after <c>:</c>, or <c>null</c> when there is none. mermaid.js gives such a subset the size <c>10 / n²</c> for <c>n</c> sets.</param>
public sealed class VennSubset(List<string> sets, string? label = null, double? size = null)
{
	public List<string> Sets { get; init; } = sets;

	public string? Label { get; set; } = label;

	public double? Size { get; set; } = size;
}

/// <summary>A <c>text</c> statement: a text node drawn in the area of its sets.</summary>
/// <param name="sets">The ids of the area, in source order.</param>
/// <param name="id">The node's id, which a <c>style</c> statement names and which is drawn when it has no label.</param>
/// <param name="label">The bracketed label, trimmed, or <c>null</c> when there is none or it is <c>[""]</c>.</param>
public sealed class VennText(List<string> sets, string id, string? label = null)
{
	public List<string> Sets { get; init; } = sets;

	public string Id { get; set; } = id;

	public string? Label { get; set; } = label;
}

/// <summary>A <c>style</c> statement: properties for the area of a set, a union or a text node.</summary>
/// <param name="targets">The ids, in source order. Several ids name a union.</param>
/// <param name="properties">The properties, in source order, with repeated names.</param>
public sealed class VennStyle(List<string> targets, List<VennStyleProperty> properties)
{
	public List<string> Targets { get; init; } = targets;

	public List<VennStyleProperty> Properties { get; init; } = properties;
}

/// <summary>A <c>name:value</c> of a <c>style</c> statement.</summary>
/// <param name="name">The name, such as <c>fill</c>.</param>
/// <param name="value">The quoted text without its quotes, or the words of the value joined by one space.</param>
public sealed class VennStyleProperty(string name, string value)
{
	public string Name { get; set; } = name;

	public string Value { get; set; } = value;
}
