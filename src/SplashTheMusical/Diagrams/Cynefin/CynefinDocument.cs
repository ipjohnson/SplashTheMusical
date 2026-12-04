namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// A Cynefin diagram: <c>cynefin-beta</c>, then domain blocks, transitions, a title and accessibility statements, as
/// <c>packages/parser/src/language/cynefin/cynefin.langium</c> reads them.
/// </summary>
public sealed class CynefinDocument : MermaidDocument
{
	public override string DiagramType => "cynefin";

	/// <summary>
	/// The text of the last <c>title</c> statement, or <c>null</c> when there is none. An empty title draws no title, as
	/// when there is none.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>
	/// The domain blocks in source order. <c>cynefinDb.ts</c> keeps one entry per domain: a later block of a domain
	/// replaces the items of the earlier one and keeps its place.
	/// </summary>
	public List<CynefinDomainBlock> Domains { get; init; } = [];

	/// <summary>
	/// The transitions in source order. <c>cynefinDb.ts</c> drops a transition from a domain to itself, which the
	/// document keeps.
	/// </summary>
	public List<CynefinTransition> Transitions { get; init; } = [];
}

/// <summary>The five domains of the grammar's <c>DOMAIN_NAME</c>.</summary>
public enum CynefinDomain
{
	Complex,
	Complicated,
	Clear,
	Chaotic,
	Confusion,
}

/// <summary>A domain block: the domain's name, then its items, each a quoted string.</summary>
public sealed class CynefinDomainBlock
{
	public required CynefinDomain Domain { get; set; }

	/// <summary>The text of each item between the quotes, with its escapes read, in source order.</summary>
	public List<string> Items { get; init; } = [];
}

/// <summary>A transition statement: <c>from --&gt; to</c>, with <c>: "label"</c> or without.</summary>
public sealed class CynefinTransition
{
	public required CynefinDomain From { get; set; }

	public required CynefinDomain To { get; set; }

	/// <summary>
	/// The text between the quotes, with its escapes read, or <c>null</c> when the statement has no label.
	/// <c>cynefinDb.ts</c> reads an empty label as none.
	/// </summary>
	public string? Label { get; set; }
}
