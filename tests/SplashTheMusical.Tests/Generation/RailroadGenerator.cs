using CsCheck;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random railroad diagrams in every notation: a title, the accessibility statements and rules whose expressions nest
/// three deep, with every node type the notation writes, sequences and choices of two to four expressions, EBNF's
/// exception, ABNF's counted repetitions and PEG's lookaheads and <c>.</c>. Strings have quotes, backslashes, line
/// breaks, <c>%%</c> and entity codes, which the writer escapes or keeps, and no HTML tag but <c>&lt;br&gt;</c>. ABNF,
/// which reads no escapes, has no <c>"</c> or <c>%</c> in its strings, and a one-line title. Names include ones that
/// start with a keyword, as <c>sequenceX</c>, and <c>accTitle</c> and <c>accDescr</c>, and leave out names that start
/// with <c>title</c>, which the lexer reads as a title, and the railroad notation's keywords. ABNF's names have no
/// <c>_</c>. An EBNF special sequence has no <c>?</c> or <c>;</c> and no space at its ends.
/// </summary>
public static class RailroadGenerator
{
	private static readonly Gen<string> Text = Gen.Frequency(
		(8, GenText.Label.Select(GenText.WithoutTags)),
		(1, Gen.Const("")));

	private static readonly Gen<string> AbnfText = Gen.Frequency(
		(8, GenText.Label.Select(t => GenText.Without(t, "\"%"))),
		(1, Gen.Const("")));

	private static readonly Gen<string> Name = Gen.Frequency(
		(3, Gen.OneOf("a", "rule", "digit", "my-rule", "_x", "X1", "sequenceX", "special-case", "terminals", "accTitle", "accDescr", "choice_2", "rule-", "railroad")),
		(1, Gen.Select(Gen.OneOf("r", "Expr", "_", "n-"), Gen.Int[0, 99], (prefix, number) => prefix + number)));

	private static readonly Gen<string> AbnfName = Name.Select(n => n.Replace('_', 'u'));

	private static readonly Gen<string> SpecialText = GenText.Line.Select(t => GenText.Without(t, "?;"));

	public static Gen<RailroadDocument> Document { get; } =
		Gen.Enum<RailroadNotation>().SelectMany(notation =>
			Gen.Select(
				notation == RailroadNotation.Abnf
					? Gen.Frequency((1, Gen.Const("")), (3, GenText.Line.Select(GenText.Folded))).OrNull()
					: Gen.Frequency((1, Gen.Const("")), (3, GenText.Label.Select(GenText.WithoutTags))).OrNull(),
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
		Gen.Select(notation == RailroadNotation.Abnf ? AbnfName : Name, Expression(notation, 3), (name, definition) => new RailroadRule { Name = name, Definition = definition });

	private static Gen<RailroadExpression> Expression(RailroadNotation notation, int depth)
	{
		var leaf = Leaf(notation);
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
		};
		if (notation == RailroadNotation.Abnf)
		{
			parts.Add((2, Gen.Select(inner, Gen.Int[0, 12], Gen.Frequency((1, Gen.Const((int?)null)), (2, Gen.Int[0, 12].Select(m => (int?)m))), (element, min, max) =>
				(RailroadExpression)new RailroadRepetition { Element = element, Min = min, Max = min == 0 && max == 1 ? null : max })));
		}
		else
		{
			parts.Add((1, Gen.Select(inner, Gen.Int[0, 1], (element, min) => (RailroadExpression)new RailroadRepetition { Element = element, Min = min })));
		}

		if (notation == RailroadNotation.Ebnf)
		{
			parts.Add((1, Gen.Select(inner, inner, (element, except) => (RailroadExpression)new RailroadExclusion { Element = element, Except = except })));
		}

		if (notation == RailroadNotation.Peg)
		{
			parts.Add((1, Gen.Select(inner, Gen.Bool, (element, negative) => (RailroadExpression)new RailroadLookahead { Element = element, Negative = negative })));
		}

		return Gen.Frequency([.. parts]);
	}

	private static Gen<RailroadExpression> Leaf(RailroadNotation notation) => notation switch
	{
		RailroadNotation.Railroad => Gen.OneOf(
			Text.Select(t => (RailroadExpression)new RailroadTerminal { Value = t }),
			Text.Select(n => (RailroadExpression)new RailroadNonterminal { Name = n }),
			Text.Select(t => (RailroadExpression)new RailroadSpecial { Text = t })),
		RailroadNotation.Ebnf => Gen.OneOf(
			Text.Select(t => (RailroadExpression)new RailroadTerminal { Value = t }),
			Name.Select(n => (RailroadExpression)new RailroadNonterminal { Name = n }),
			SpecialText.Select(t => (RailroadExpression)new RailroadSpecial { Text = t })),
		RailroadNotation.Abnf => Gen.OneOf(
			AbnfText.Select(t => (RailroadExpression)new RailroadTerminal { Value = t }),
			AbnfName.Select(n => (RailroadExpression)new RailroadNonterminal { Name = n })),
		_ => Gen.Frequency(
			(2, Text.Select(t => (RailroadExpression)new RailroadTerminal { Value = t })),
			(2, Name.Select(n => (RailroadExpression)new RailroadNonterminal { Name = n })),
			(1, Gen.Const(0).Select(_ => (RailroadExpression)new RailroadSpecial { Text = "." }))),
	};
}
