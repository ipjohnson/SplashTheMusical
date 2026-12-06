using CsCheck;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random railroad diagrams in both notations: a title, the accessibility statements and rules whose expressions nest
/// three deep, with every node type, sequences and choices of two to four expressions, and EBNF's exception. Strings
/// have quotes, backslashes, line breaks, <c>%%</c> and entity codes, which the writer escapes or keeps, and no HTML tag
/// but <c>&lt;br&gt;</c>. Names include ones that start with a keyword, as <c>sequenceX</c>, and <c>accTitle</c> and
/// <c>accDescr</c>, and leave out names that start with <c>title</c>, which the lexer reads as a title, and the
/// railroad notation's keywords. An EBNF special sequence has no <c>?</c> or <c>;</c> and no space at its ends.
/// </summary>
public static class RailroadGenerator
{
	private static readonly Gen<string> Text = Gen.Frequency(
		(8, GenText.Label.Select(GenText.WithoutTags)),
		(1, Gen.Const("")));

	private static readonly Gen<string> Name = Gen.Frequency(
		(3, Gen.OneOf("a", "rule", "digit", "my-rule", "_x", "X1", "sequenceX", "special-case", "terminals", "accTitle", "accDescr", "choice_2", "rule-", "railroad")),
		(1, Gen.Select(Gen.OneOf("r", "Expr", "_", "n-"), Gen.Int[0, 99], (prefix, number) => prefix + number)));

	private static readonly Gen<string> SpecialText = GenText.Line.Select(t => GenText.Without(t, "?;"));

	public static Gen<RailroadDocument> Document { get; } =
		Gen.Enum<RailroadNotation>().SelectMany(notation =>
			Gen.Select(
				Gen.Frequency((1, Gen.Const("")), (3, GenText.Label.Select(GenText.WithoutTags))).OrNull(),
				GenText.Line.Select(GenText.Folded).OrNull(),
				Gen.OneOf<string>(GenText.Line, GenText.Lines).Select(GenText.Folded).OrNull(),
				Rule(notation).List[0, 6],
				(title, accTitle, accDescr, rules) => new RailroadDocument
				{
					Notation = notation,
					DiagramTitle = title,
					AccessibilityTitle = accTitle,
					AccessibilityDescription = accDescr,
					Rules = rules,
				}));

	private static Gen<RailroadRule> Rule(RailroadNotation notation) =>
		Gen.Select(Name, Expression(notation, 3), (name, definition) => new RailroadRule { Name = name, Definition = definition });

	private static Gen<RailroadExpression> Expression(RailroadNotation notation, int depth)
	{
		var ebnf = notation == RailroadNotation.Ebnf;
		var leaf = Gen.OneOf(
			Text.Select(t => (RailroadExpression)new RailroadTerminal { Value = t }),
			(ebnf ? Name : Text).Select(n => (RailroadExpression)new RailroadNonterminal { Name = n }),
			(ebnf ? SpecialText : Text).Select(t => (RailroadExpression)new RailroadSpecial { Text = t }));
		if (depth == 0)
		{
			return leaf;
		}

		var inner = Expression(notation, depth - 1);
		var parts = new List<(int, IGen<RailroadExpression>)>
		{
			(3, leaf),
			(2, inner.List[2, 4].Select(items => (RailroadExpression)new RailroadSequence { Elements = items })),
			(2, inner.List[2, 4].Select(items => (RailroadExpression)new RailroadChoice { Alternatives = items })),
			(1, inner.Select(element => (RailroadExpression)new RailroadOptional { Element = element })),
			(1, Gen.Select(inner, Gen.Int[0, 1], (element, min) => (RailroadExpression)new RailroadRepetition { Element = element, Min = min })),
		};
		if (ebnf)
		{
			parts.Add((1, Gen.Select(inner, inner, (element, except) => (RailroadExpression)new RailroadExclusion { Element = element, Except = except })));
		}

		return Gen.Frequency([.. parts]);
	}
}
