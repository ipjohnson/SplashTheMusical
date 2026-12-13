using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The railroad parser rents its text, tokens, values and expression stack from the array pool, so a parse allocates
/// only the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the
/// parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class RailroadAllocationTests
{
	// No entity code: FlowchartText.Prepare allocates for each one.
	private const string Railroad = "railroad-beta\ntitle \"Num\\tbers\"\naccTitle: a title\nnumber = sequence(optional(terminal(\"-\")), oneOrMore(nonterminal(\"digit\"))) ;\ndigit = choice(terminal(\"0\"), terminal(\"1\"), special(\"other\")) ;\n";

	private const string Ebnf = "railroad-ebnf-beta\ntitle Numbers\nnumber ::= [ \"-\" ], digit+ - \"00\" ;\ndigit = \"0\" | ? other ? | { x } ;\n";

	private const string Abnf = "railroad-abnf-beta\ntitle \"Num bers\"\nnumber = [ \"-\" ] 1*digit / 2*3%x41 ;\ndigit = \"0\" / ( x y ) ;\n";

	private const string Peg = "railroad-peg-beta\ntitle Numbers\nnumber <- !\"-\" &digit+ . / x? ;\ndigit <- '0' / ( x y )* ;\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		Check(Railroad, RailroadNotation.Railroad, RailroadModel);
		Check(Ebnf, RailroadNotation.Ebnf, EbnfModel);
		Check(Abnf, RailroadNotation.Abnf, AbnfModel);
		Check(Peg, RailroadNotation.Peg, PegModel);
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

	/// <summary>The document <see cref="Abnf"/> parses to, built with the strings and lists the parser makes.</summary>
	private static RailroadDocument AbnfModel()
	{
		var document = new RailroadDocument { Notation = RailroadNotation.Abnf, DiagramTitle = Copy("Num bers") };
		var first = new RailroadSequence();
		first.Elements.Add(new RailroadOptional { Element = new RailroadTerminal { Value = Copy("-") } });
		first.Elements.Add(new RailroadRepetition { Element = new RailroadNonterminal { Name = Copy("digit") }, Min = 1 });
		var number = new RailroadChoice();
		number.Alternatives.Add(first);
		number.Alternatives.Add(new RailroadRepetition { Element = new RailroadTerminal { Value = Copy("%x41") }, Min = 2, Max = 3 });
		document.Rules.Add(new RailroadRule { Name = Copy("number"), Definition = number });
		var group = new RailroadSequence();
		group.Elements.Add(new RailroadNonterminal { Name = Copy("x") });
		group.Elements.Add(new RailroadNonterminal { Name = Copy("y") });
		var digit = new RailroadChoice();
		digit.Alternatives.Add(new RailroadTerminal { Value = Copy("0") });
		digit.Alternatives.Add(group);
		document.Rules.Add(new RailroadRule { Name = Copy("digit"), Definition = digit });
		return document;
	}

	/// <summary>The document <see cref="Peg"/> parses to, built with the strings and lists the parser makes.</summary>
	private static RailroadDocument PegModel()
	{
		var document = new RailroadDocument { Notation = RailroadNotation.Peg, DiagramTitle = Copy("Numbers") };
		var first = new RailroadSequence();
		first.Elements.Add(new RailroadLookahead { Element = new RailroadTerminal { Value = Copy("-") }, Negative = true });
		first.Elements.Add(new RailroadLookahead { Element = new RailroadRepetition { Element = new RailroadNonterminal { Name = Copy("digit") }, Min = 1 } });
		first.Elements.Add(new RailroadSpecial { Text = "." });
		var number = new RailroadChoice();
		number.Alternatives.Add(first);
		number.Alternatives.Add(new RailroadOptional { Element = new RailroadNonterminal { Name = Copy("x") } });
		document.Rules.Add(new RailroadRule { Name = Copy("number"), Definition = number });
		var group = new RailroadSequence();
		group.Elements.Add(new RailroadNonterminal { Name = Copy("x") });
		group.Elements.Add(new RailroadNonterminal { Name = Copy("y") });
		var digit = new RailroadChoice();
		digit.Alternatives.Add(new RailroadTerminal { Value = Copy("0") });
		digit.Alternatives.Add(new RailroadRepetition { Element = group, Min = 0 });
		document.Rules.Add(new RailroadRule { Name = Copy("digit"), Definition = digit });
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
