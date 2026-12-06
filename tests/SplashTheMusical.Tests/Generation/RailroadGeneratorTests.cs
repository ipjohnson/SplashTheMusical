using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="RailroadGenerator"/> reaches every notation, every statement, every expression type each notation writes,
/// both open repetitions, ABNF's counted ones, both lookaheads, nested sequences, choices, repetitions and lookaheads,
/// empty strings and names that start with a keyword.
/// </summary>
public class RailroadGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		RailroadGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string> { document.Notation.ToString() };
				parts.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				parts.Add(document.Rules.Count == 0 ? "no rules" : "rules");
				foreach (var rule in document.Rules)
				{
					if (rule.Name == "sequenceX")
					{
						parts.Add("keyword prefix");
					}

					Walk(rule.Definition, null, document.Notation, parts);
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000,
			threads: 1);

		seen.Should().Contain([
			"Railroad", "Ebnf", "Abnf", "Peg", "no title", "empty title", "title", "accTitle", "accDescr", "accDescr block",
			"no rules", "rules", "keyword prefix", "empty string", "escaped string",
		]);
		foreach (var notation in new[] { "Railroad", "Ebnf", "Abnf", "Peg" })
		{
			seen.Should().Contain([
				$"{notation} RailroadTerminal", $"{notation} RailroadNonterminal",
				$"{notation} RailroadSequence", $"{notation} RailroadChoice", $"{notation} RailroadOptional",
				$"{notation} zero or more", $"{notation} one or more",
				$"{notation} RailroadSequence in RailroadSequence", $"{notation} RailroadChoice in RailroadChoice",
				$"{notation} RailroadChoice in RailroadSequence", $"{notation} RailroadRepetition in RailroadRepetition",
			]);
		}

		seen.Should().Contain(["Railroad RailroadSpecial", "Ebnf RailroadSpecial", "Peg RailroadSpecial", "Ebnf RailroadExclusion"]);
		seen.Should().Contain(["Abnf bounded", "Abnf exactly", "Abnf zero times", "Peg RailroadLookahead", "Peg negative lookahead", "Peg RailroadLookahead in RailroadLookahead"]);
		seen.Should().NotContain(["Railroad RailroadExclusion", "Abnf RailroadExclusion", "Peg RailroadExclusion", "Abnf RailroadSpecial"]);
		seen.Should().NotContain(["Railroad RailroadLookahead", "Ebnf RailroadLookahead", "Abnf RailroadLookahead"]);
	}

	private static void Walk(RailroadExpression expression, RailroadExpression? parent, RailroadNotation notation, List<string> parts)
	{
		var type = expression.GetType().Name;
		parts.Add($"{notation} {type}");
		if (parent is not null)
		{
			parts.Add($"{notation} {type} in {parent.GetType().Name}");
		}

		switch (expression)
		{
			case RailroadTerminal terminal:
				if (terminal.Value.Length == 0)
				{
					parts.Add("empty string");
				}

				if (terminal.Value.AsSpan().IndexOfAny("\"\\\n") >= 0)
				{
					parts.Add("escaped string");
				}

				break;
			case RailroadSequence sequence:
				sequence.Elements.ForEach(e => Walk(e, expression, notation, parts));
				break;
			case RailroadChoice choice:
				choice.Alternatives.ForEach(e => Walk(e, expression, notation, parts));
				break;
			case RailroadOptional optional:
				Walk(optional.Element, expression, notation, parts);
				break;
			case RailroadRepetition repetition:
				parts.Add(repetition switch
				{
					{ Max: null, Min: 0 } => $"{notation} zero or more",
					{ Max: null, Min: 1 } => $"{notation} one or more",
					{ Max: null } => $"{notation} n or more",
					{ Max: 0 } => $"{notation} zero times",
					_ when repetition.Max == repetition.Min => $"{notation} exactly",
					_ => $"{notation} bounded",
				});
				Walk(repetition.Element, expression, notation, parts);
				break;
			case RailroadLookahead lookahead:
				if (lookahead.Negative)
				{
					parts.Add($"{notation} negative lookahead");
				}

				Walk(lookahead.Element, expression, notation, parts);
				break;
			case RailroadExclusion exclusion:
				Walk(exclusion.Element, expression, notation, parts);
				Walk(exclusion.Except, expression, notation, parts);
				break;
		}
	}
}
