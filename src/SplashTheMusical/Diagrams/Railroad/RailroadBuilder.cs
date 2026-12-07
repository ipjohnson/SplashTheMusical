namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// A short fluent way to build a <see cref="RailroadDocument"/>: a notation, a title and the rules, with static methods
/// for the expressions.
/// </summary>
/// <example>
/// <code>
/// var document = new RailroadBuilder(RailroadNotation.Ebnf, "Numbers")
///     .Rule("number", RailroadBuilder.Sequence(
///         RailroadBuilder.Optional(RailroadBuilder.Terminal("-")),
///         RailroadBuilder.OneOrMore(RailroadBuilder.Nonterminal("digit"))))
///     .Rule("digit", RailroadBuilder.Choice(RailroadBuilder.Terminal("0"), RailroadBuilder.Terminal("1")))
///     .Build();
/// </code>
/// </example>
public sealed class RailroadBuilder
{
	private readonly RailroadDocument _document;

	/// <param name="notation">The notation the document is written in.</param>
	/// <param name="title">The title, or <c>null</c> for none.</param>
	public RailroadBuilder(RailroadNotation notation = RailroadNotation.Railroad, string? title = null) =>
		_document = new RailroadDocument { Notation = notation, DiagramTitle = title };

	/// <summary>Adds the rule <c>name = definition ;</c>.</summary>
	public RailroadBuilder Rule(string name, RailroadExpression definition)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(definition);
		_document.Rules.Add(new RailroadRule { Name = name, Definition = definition });
		return this;
	}

	public RailroadDocument Build() => _document;

	public static RailroadTerminal Terminal(string value) => new() { Value = value ?? throw new ArgumentNullException(nameof(value)) };

	public static RailroadNonterminal Nonterminal(string name) => new() { Name = name ?? throw new ArgumentNullException(nameof(name)) };

	public static RailroadSpecial Special(string text) => new() { Text = text ?? throw new ArgumentNullException(nameof(text)) };

	public static RailroadSequence Sequence(params RailroadExpression[] elements)
	{
		var sequence = new RailroadSequence();
		sequence.Elements.AddRange(Checked(elements));
		return sequence;
	}

	public static RailroadChoice Choice(params RailroadExpression[] alternatives)
	{
		var choice = new RailroadChoice();
		choice.Alternatives.AddRange(Checked(alternatives));
		return choice;
	}

	public static RailroadOptional Optional(RailroadExpression element) =>
		new() { Element = element ?? throw new ArgumentNullException(nameof(element)) };

	public static RailroadRepetition ZeroOrMore(RailroadExpression element) =>
		new() { Element = element ?? throw new ArgumentNullException(nameof(element)), Min = 0 };

	public static RailroadRepetition OneOrMore(RailroadExpression element) =>
		new() { Element = element ?? throw new ArgumentNullException(nameof(element)), Min = 1 };

	/// <summary>ABNF's <c>min*max element</c>, with <c>null</c> for no upper bound.</summary>
	public static RailroadRepetition Repeat(RailroadExpression element, int min, int? max) =>
		new() { Element = element ?? throw new ArgumentNullException(nameof(element)), Min = min, Max = max };

	/// <summary>PEG's <c>&amp;element</c>.</summary>
	public static RailroadLookahead And(RailroadExpression element) =>
		new() { Element = element ?? throw new ArgumentNullException(nameof(element)) };

	/// <summary>PEG's <c>!element</c>.</summary>
	public static RailroadLookahead Not(RailroadExpression element) =>
		new() { Element = element ?? throw new ArgumentNullException(nameof(element)), Negative = true };

	/// <summary>EBNF's <c>element - except</c>.</summary>
	public static RailroadExclusion Except(RailroadExpression element, RailroadExpression except) =>
		new()
		{
			Element = element ?? throw new ArgumentNullException(nameof(element)),
			Except = except ?? throw new ArgumentNullException(nameof(except)),
		};

	private static RailroadExpression[] Checked(RailroadExpression[] items)
	{
		ArgumentNullException.ThrowIfNull(items);
		foreach (var item in items)
		{
			ArgumentNullException.ThrowIfNull(item, nameof(items));
		}

		return items;
	}
}
