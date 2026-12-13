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
	[VerifyTest]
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

		seen.ToList().Should().Contain("Railroad").And.Contain("Ebnf").And.Contain("Abnf").And.Contain("Peg").And.Contain("no title").And.Contain("empty title").And.Contain("title").And.Contain("accTitle").And.Contain("accDescr").And.Contain("accDescr block").And.Contain("no rules").And.Contain("rules").And.Contain("keyword prefix").And.Contain("empty string").And.Contain("escaped string");
		foreach (var notation in new[] { "Railroad", "Ebnf", "Abnf", "Peg" })
		{
			seen.ToList().Should().Contain($"{notation} RailroadTerminal").And.Contain($"{notation} RailroadNonterminal").And.Contain($"{notation} RailroadSequence").And.Contain($"{notation} RailroadChoice").And.Contain($"{notation} RailroadOptional").And.Contain($"{notation} zero or more").And.Contain($"{notation} one or more").And.Contain($"{notation} RailroadSequence in RailroadSequence").And.Contain($"{notation} RailroadChoice in RailroadChoice").And.Contain($"{notation} RailroadChoice in RailroadSequence").And.Contain($"{notation} RailroadRepetition in RailroadRepetition");
		}

		seen.ToList().Should().Contain("Railroad RailroadSpecial").And.Contain("Ebnf RailroadSpecial").And.Contain("Peg RailroadSpecial").And.Contain("Ebnf RailroadExclusion");
		seen.ToList().Should().Contain("Abnf bounded").And.Contain("Abnf exactly").And.Contain("Abnf zero times").And.Contain("Peg RailroadLookahead").And.Contain("Peg negative lookahead").And.Contain("Peg RailroadLookahead in RailroadLookahead");
		seen.ToList().Should().NotContain("Railroad RailroadExclusion").And.NotContain("Abnf RailroadExclusion").And.NotContain("Peg RailroadExclusion").And.NotContain("Abnf RailroadSpecial");
		seen.ToList().Should().NotContain("Railroad RailroadLookahead").And.NotContain("Ebnf RailroadLookahead").And.NotContain("Abnf RailroadLookahead");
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
