namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// A railroad diagram: a header that names its notation, a title, accessibility statements and grammar rules, as
/// <c>packages/parser/src/language/railroad</c>, <c>railroad-ebnf</c>, <c>railroad-abnf</c> and <c>railroad-peg</c>
/// read them. The rules hold the expressions <c>railroadDb.ts</c> keeps, which every notation shares.
/// </summary>
public sealed class RailroadDocument : MermaidDocument
{
	public override string DiagramType => RailroadModule.TypeOf(Notation);

	/// <summary>The notation of the rules, which picks the header, the parser and the writer.</summary>
	public RailroadNotation Notation { get; set; }

	/// <summary>
	/// The value of the last <c>title</c> statement, or <c>null</c> when there is none. A title in quotes is read without
	/// them, with its escapes read except in ABNF. An empty title draws no title, as when there is none.
	/// </summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The rules in source order. <c>railroadDb.ts</c> keeps every rule, also a second rule of a name.</summary>
	public List<RailroadRule> Rules { get; init; } = [];
}

/// <summary>The notations of mermaid.js's railroad diagrams that STM reads.</summary>
public enum RailroadNotation
{
	/// <summary><c>railroad-beta</c>: function calls such as <c>sequence(terminal("a"), nonterminal("b"))</c>.</summary>
	Railroad,

	/// <summary><c>railroad-ebnf-beta</c>: Extended Backus–Naur Form, ISO 14977 and W3C style.</summary>
	Ebnf,

	/// <summary><c>railroad-abnf-beta</c>: Augmented Backus–Naur Form, RFC 5234, with <c>;</c> ending each rule.</summary>
	Abnf,

	/// <summary><c>railroad-peg-beta</c>: a parsing expression grammar, with <c>&lt;-</c> and <c>;</c>.</summary>
	Peg,
}

/// <summary>A rule: its name and the expression it defines.</summary>
public sealed class RailroadRule
{
	public required string Name { get; set; }

	public required RailroadExpression Definition { get; set; }
}

/// <summary>
/// A node of a rule's expression, one of the node types of <c>railroadTypes.ts</c>. The parsers give a sequence or a
/// choice only of two or more expressions, because the parsers of mermaid.js read one of a single expression as that
/// expression.
/// </summary>
public abstract class RailroadExpression
{
	private protected RailroadExpression()
	{
	}
}

/// <summary>A terminal: text the grammar matches as it is.</summary>
public sealed class RailroadTerminal : RailroadExpression
{
	/// <summary>The text between the quotes, with its escapes read.</summary>
	public required string Value { get; set; }
}

/// <summary>A nonterminal: a reference to a rule by name.</summary>
public sealed class RailroadNonterminal : RailroadExpression
{
	public required string Name { get; set; }
}

/// <summary>A special sequence, such as EBNF's <c>? any character ?</c>, or PEG's <c>.</c>, whose text is <c>.</c>.</summary>
public sealed class RailroadSpecial : RailroadExpression
{
	/// <summary>The text between the delimiters, trimmed in EBNF.</summary>
	public required string Text { get; set; }
}

/// <summary>Expressions one after the other.</summary>
public sealed class RailroadSequence : RailroadExpression
{
	public List<RailroadExpression> Elements { get; init; } = [];
}

/// <summary>Alternative expressions.</summary>
public sealed class RailroadChoice : RailroadExpression
{
	public List<RailroadExpression> Alternatives { get; init; } = [];
}

/// <summary>An expression that may be left out.</summary>
public sealed class RailroadOptional : RailroadExpression
{
	public required RailroadExpression Element { get; set; }
}

/// <summary>An expression repeated <see cref="Min"/> times or more, and at most <see cref="Max"/> times when it has one.</summary>
public sealed class RailroadRepetition : RailroadExpression
{
	public required RailroadExpression Element { get; set; }

	/// <summary>
	/// 0 for zero or more, as <c>zeroOrMore</c>, <c>{ }</c> and <c>*</c> give, and 1 for one or more. ABNF's
	/// <c>n*m</c> and <c>n</c> give any count, and a count past <see cref="int.MaxValue"/> is read as it.
	/// </summary>
	public int Min { get; set; }

	/// <summary>
	/// The most times, or <c>null</c> for no upper bound. Only ABNF writes one, and it reads <c>0*1</c> and <c>*1</c>
	/// as an optional expression, not a repetition.
	/// </summary>
	public int? Max { get; set; }
}

/// <summary>
/// EBNF's exception <c>a - b</c>, <c>EbnfExceptionPostfix</c>: <see cref="Element"/> except what <see cref="Except"/>
/// matches. <c>ebnfParser.ts</c> gives the db the sequence of the element, the terminal <c>-</c> and the exception, and
/// the railroad notation has no way to write it.
/// </summary>
public sealed class RailroadExclusion : RailroadExpression
{
	public required RailroadExpression Element { get; set; }

	public required RailroadExpression Except { get; set; }
}

/// <summary>
/// PEG's lookahead <c>&amp;e</c> or <c>!e</c>, <c>PegPrefix</c>: <see cref="Element"/> must match, or must not, and is
/// not taken. <c>pegParser.ts</c> gives the db a special node whose text is the operator and a label of the element,
/// and the other notations have no way to write it.
/// </summary>
public sealed class RailroadLookahead : RailroadExpression
{
	/// <summary><c>true</c> for <c>!</c>, which must not match, and <c>false</c> for <c>&amp;</c>.</summary>
	public bool Negative { get; set; }

	public required RailroadExpression Element { get; set; }
}
