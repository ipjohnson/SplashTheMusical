using AwesomeAssertions;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The railroad parser rents its text, tokens, values and expression stack from the array pool, so a parse allocates
/// only the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the
/// parser to no Regex.
/// </summary>
public class RailroadAllocationTests
{
	// No entity code: FlowchartText.Prepare allocates for each one.
	private const string Railroad = "railroad-beta\ntitle \"Num\\tbers\"\naccTitle: a title\nnumber = sequence(optional(terminal(\"-\")), oneOrMore(nonterminal(\"digit\"))) ;\ndigit = choice(terminal(\"0\"), terminal(\"1\"), special(\"other\")) ;\n";

	private const string Ebnf = "railroad-ebnf-beta\ntitle Numbers\nnumber ::= [ \"-\" ], digit+ - \"00\" ;\ndigit = \"0\" | ? other ? | { x } ;\n";

	private static object? Sink;

	// Tests running beside it share the array pool's per-core arrays, so a rent could allocate.
	[Test]
	[NotInParallel]
	public void ParsingAllocatesOnlyTheModel()
	{
		Check(Railroad, RailroadNotation.Railroad, RailroadModel);
		Check(Ebnf, RailroadNotation.Ebnf, EbnfModel);
	}

	private static void Check(string source, RailroadNotation notation, Func<RailroadDocument> build)
	{
		var context = new DiagramParseContext(RailroadModule.TypeOf(notation), 0, ResourceLimits.Default, []);
		RailroadDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = RailroadParser.Parse(source, context, notation));
		var model = Allocations.Measure(() => Sink = build());

		context.Diagnostics.Should().BeEmpty();
		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((RailroadDocument)Sink!));
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Railroad"/> parses to, built with the strings and lists the parser makes.</summary>
	private static RailroadDocument RailroadModel()
	{
		var document = new RailroadDocument { Notation = RailroadNotation.Railroad, DiagramTitle = Copy("Num\tbers"), AccessibilityTitle = Copy("a title") };
		var number = new RailroadSequence();
		number.Elements.Add(new RailroadOptional { Element = new RailroadTerminal { Value = Copy("-") } });
		number.Elements.Add(new RailroadRepetition { Element = new RailroadNonterminal { Name = Copy("digit") }, Min = 1 });
		document.Rules.Add(new RailroadRule { Name = Copy("number"), Definition = number });
		var digit = new RailroadChoice();
		digit.Alternatives.Add(new RailroadTerminal { Value = Copy("0") });
		digit.Alternatives.Add(new RailroadTerminal { Value = Copy("1") });
		digit.Alternatives.Add(new RailroadSpecial { Text = Copy("other") });
		document.Rules.Add(new RailroadRule { Name = Copy("digit"), Definition = digit });
		return document;
	}

	/// <summary>The document <see cref="Ebnf"/> parses to, built with the strings and lists the parser makes.</summary>
	private static RailroadDocument EbnfModel()
	{
		var document = new RailroadDocument { Notation = RailroadNotation.Ebnf, DiagramTitle = Copy("Numbers") };
		var number = new RailroadSequence();
		number.Elements.Add(new RailroadOptional { Element = new RailroadTerminal { Value = Copy("-") } });
		number.Elements.Add(new RailroadExclusion
		{
			Element = new RailroadRepetition { Element = new RailroadNonterminal { Name = Copy("digit") }, Min = 1 },
			Except = new RailroadTerminal { Value = Copy("00") },
		});
		document.Rules.Add(new RailroadRule { Name = Copy("number"), Definition = number });
		var digit = new RailroadChoice();
		digit.Alternatives.Add(new RailroadTerminal { Value = Copy("0") });
		digit.Alternatives.Add(new RailroadSpecial { Text = Copy("other") });
		digit.Alternatives.Add(new RailroadRepetition { Element = new RailroadNonterminal { Name = Copy("x") }, Min = 0 });
		document.Rules.Add(new RailroadRule { Name = Copy("digit"), Definition = digit });
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
