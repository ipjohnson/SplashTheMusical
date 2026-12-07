using AwesomeAssertions;
using SplashTheMusical.Diagrams.Railroad;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The grammars <c>railroad.langium</c>, <c>railroad-ebnf.langium</c>, <c>railroad-abnf.langium</c> and
/// <c>railroad-peg.langium</c> and the transforms of <c>railroadParser.ts</c>, <c>ebnfParser.ts</c>,
/// <c>abnfParser.ts</c> and <c>pegParser.ts</c> of mermaid 12.3.0.
/// </summary>
public class RailroadParserTests
{
	[Test]
	[Arguments("railroad-beta")]
	[Arguments("railroad-beta%% comment\nr = terminal(\"a\") ;")]
	[Arguments("  railroad-beta\nr=terminal('a');")]
	[Arguments("railroad-beta\ntitle\naccTitle: a\naccDescr {\nb\n}\ntitle x\nr = terminal(\"a\") ;")]
	[Arguments("railroad-beta r = sequence(terminal(\"a\")) ; s = choice(terminal(\"a\"), special(\"b\")) ;")]
	[Arguments("railroad-beta\nr = zeroOrMore(oneOrMore(optional(nonterminal(\"x\")))) ;")]
	[Arguments("railroad-beta\n/* comment */ r = terminal(\"a\\\"b\") ; /* another\n one */")]
	[Arguments("railroad-beta\nsequenceX = terminal(\"a\") ;")]
	[Arguments("railroad-beta\nr = terminal(\"a\nb\") ;")]
	[Arguments("railroad-ebnf-beta")]
	[Arguments("railroad-ebnf-beta\nr ::= a , b c | d ;")]
	[Arguments("railroad-ebnf-beta\nr = ( a ) [ b | c ] { d } a? b* c+ ;")]
	[Arguments("railroad-ebnf-beta\nr = ? letters ? a - b - \"c\" ;")]
	[Arguments("railroad-ebnf-beta\n(* iso *) r = a ; /* w3c */ %% mermaid\ns = 'b' ;")]
	[Arguments("railroad-ebnf-beta\nr = a?? ;")]
	[Arguments("railroad-ebnf-beta\ntitles = \"x\" ;")]
	[Arguments("railroad-ebnf-beta\nr = accDescr , { a } ;")]
	[Arguments("railroad-abnf-beta")]
	[Arguments("railroad-abnf-beta\nr = a ; a comment\n/ b\n;")]
	[Arguments("railroad-abnf-beta\nr = a /*b ;")]
	[Arguments("railroad-abnf-beta\nr = 2 a %x30-39.41 \"x\ny\" ;")]
	[Arguments("railroad-abnf-beta\nr=a;")]
	[Arguments("railroad-peg-beta")]
	[Arguments("railroad-peg-beta\n_r-1<-a/b c;# comment\ns<-'a\\'b'(c/d)+.;")]
	[Arguments("railroad-peg-beta\nr <- !(&a) &. !a? ;")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	[Arguments("railroad-beta\nr = \"a\" ;")]
	[Arguments("railroad-beta\nr = terminal(\"a\")")]
	[Arguments("railroad-beta\nr = terminal(\"unclosed) ;")]
	[Arguments("railroad-beta\nr = sequence() ;")]
	[Arguments("railroad-beta\nr = terminal(a) ;")]
	[Arguments("railroad-beta\nsequence = terminal(\"x\") ;")]
	[Arguments("railroad-beta\nr = terminal(\"a\") ;\ntitle x")]
	[Arguments("railroad-beta\nr ::= terminal(\"a\") ;")]
	[Arguments("railroad-beta\nr = terminal(\"a\") ; /* open")]
	[Arguments("railroad-betax\nr = terminal(\"a\") ;")]
	[Arguments("RAILROAD-BETA\nr = terminal(\"a\") ;")]
	[Arguments("railroad-ebnf-beta\nr = \"a\"")]
	[Arguments("railroad-ebnf-beta\nr = a , ;")]
	[Arguments("railroad-ebnf-beta\nr = a | ;")]
	[Arguments("railroad-ebnf-beta\nr = ( a ;")]
	[Arguments("railroad-ebnf-beta\nr = a - ;")]
	[Arguments("railroad-ebnf-beta\nr = ? ? ;")]
	[Arguments("railroad-ebnf-beta\nr = ? a ; ? ;")]
	[Arguments("railroad-ebnf-beta\nr : a ;")]
	[Arguments("railroad-ebnf-beta\nr = title ;")]
	[Arguments("railroad-ebnf-beta\nr = terminal(a) - ;")]
	[Arguments("railroad-abnf-beta\nr = b ; comment\nnext = \"x\" ;")]
	[Arguments("railroad-abnf-beta\nr = a ; ")]
	[Arguments("railroad-abnf-beta\nmy_rule = a ;")]
	[Arguments("railroad-abnf-beta\nr = 'a' ;")]
	[Arguments("railroad-abnf-beta\nr = %x30-z ;")]
	[Arguments("railroad-abnf-beta\nr = a /* b */ ;")]
	[Arguments("railroad-abnf-beta\nr ::= a ;")]
	[Arguments("railroad-abnf-beta\nr = 3 ;")]
	[Arguments("railroad-abnf-beta\nr = ( a ;")]
	[Arguments("RAILROAD-ABNF-BETA\nr = a ;")]
	[Arguments("railroad-peg-beta\nr <- a** ;")]
	[Arguments("railroad-peg-beta\nr <- !!a ;")]
	[Arguments("railroad-peg-beta\nr <- a /* b */ ;")]
	[Arguments("railroad-peg-beta\nr = a ;")]
	[Arguments("railroad-peg-beta\nr <- a")]
	[Arguments("railroad-peg-beta\nr <- < a ;")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[Test]
	public void ReadsTheRailroadNotation()
	{
		var document = Parse("railroad-beta\nr = sequence(terminal(\"a\\nb\"), choice(nonterminal('x'), special(\"y\")), optional(terminal(\"c\")), oneOrMore(terminal(\"d\")), zeroOrMore(terminal(\"e\"))) ;\n");

		document.Notation.Should().Be(RailroadNotation.Railroad);
		document.DiagramType.Should().Be("railroad");
		var rule = document.Rules.Should().ContainSingle().Subject;
		rule.Name.Should().Be("r");
		var sequence = rule.Definition.Should().BeOfType<RailroadSequence>().Subject;
		sequence.Elements.Should().HaveCount(5);
		((RailroadTerminal)sequence.Elements[0]).Value.Should().Be("a\nb");
		var choice = sequence.Elements[1].Should().BeOfType<RailroadChoice>().Subject;
		((RailroadNonterminal)choice.Alternatives[0]).Name.Should().Be("x");
		((RailroadSpecial)choice.Alternatives[1]).Text.Should().Be("y");
		((RailroadTerminal)((RailroadOptional)sequence.Elements[2]).Element).Value.Should().Be("c");
		((RailroadRepetition)sequence.Elements[3]).Min.Should().Be(1);
		((RailroadRepetition)sequence.Elements[4]).Min.Should().Be(0);
	}

	[Test]
	public void ReadsASequenceOrChoiceOfOneAsItsExpression()
	{
		var document = Parse("railroad-beta\na = sequence(terminal(\"x\")) ;\nb = choice(sequence(nonterminal(\"y\"))) ;\n");

		((RailroadTerminal)document.Rules[0].Definition).Value.Should().Be("x");
		((RailroadNonterminal)document.Rules[1].Definition).Name.Should().Be("y");
	}

	[Test]
	public void ReadsEbnf()
	{
		var document = Parse("railroad-ebnf-beta\nr ::= a , \"b\" | ( c | d ) [ e ] { f } ? any ? g? h* i+ ;\n");

		document.Notation.Should().Be(RailroadNotation.Ebnf);
		document.DiagramType.Should().Be("railroadEbnf");
		var choice = document.Rules.Should().ContainSingle().Subject.Definition.Should().BeOfType<RailroadChoice>().Subject;
		choice.Alternatives.Should().HaveCount(2);
		var first = choice.Alternatives[0].Should().BeOfType<RailroadSequence>().Subject;
		((RailroadNonterminal)first.Elements[0]).Name.Should().Be("a");
		((RailroadTerminal)first.Elements[1]).Value.Should().Be("b");
		var second = choice.Alternatives[1].Should().BeOfType<RailroadSequence>().Subject;
		second.Elements.Should().HaveCount(7);
		second.Elements[0].Should().BeOfType<RailroadChoice>();
		second.Elements[1].Should().BeOfType<RailroadOptional>();
		((RailroadRepetition)second.Elements[2]).Min.Should().Be(0);
		((RailroadSpecial)second.Elements[3]).Text.Should().Be("any");
		second.Elements[4].Should().BeOfType<RailroadOptional>();
		((RailroadRepetition)second.Elements[5]).Min.Should().Be(0);
		((RailroadRepetition)second.Elements[6]).Min.Should().Be(1);
	}

	[Test]
	public void ReadsAbnf()
	{
		var document = Parse("railroad-abnf-beta\ntitle \"a\\tb\"\nr = a \"x\\\" / ( b / c ) [ d e ] %d65.66 ;\n");

		document.Notation.Should().Be(RailroadNotation.Abnf);
		document.DiagramType.Should().Be("railroadAbnf");
		document.DiagramTitle.Should().Be("a\\tb");
		var choice = document.Rules.Single().Definition.Should().BeOfType<RailroadChoice>().Subject;
		var first = choice.Alternatives[0].Should().BeOfType<RailroadSequence>().Subject;
		((RailroadNonterminal)first.Elements[0]).Name.Should().Be("a");
		((RailroadTerminal)first.Elements[1]).Value.Should().Be("x\\");
		var second = choice.Alternatives[1].Should().BeOfType<RailroadSequence>().Subject;
		second.Elements[0].Should().BeOfType<RailroadChoice>();
		second.Elements[1].Should().BeOfType<RailroadOptional>().Which.Element.Should().BeOfType<RailroadSequence>();
		((RailroadTerminal)second.Elements[2]).Value.Should().Be("%d65.66");
	}

	[Test]
	[Arguments("*", 0, null)]
	[Arguments("1*", 1, null)]
	[Arguments("007*010", 7, 10)]
	[Arguments("*3", 0, 3)]
	[Arguments("5*3", 5, 3)]
	[Arguments("0", 0, 0)]
	[Arguments("1", 1, 1)]
	[Arguments("99999999999*", int.MaxValue, null)]
	public void ReadsAbnfCounts(string repeat, int min, int? max)
	{
		var repetition = Parse($"railroad-abnf-beta\nr = {repeat}a ;\n").Rules[0].Definition.Should().BeOfType<RailroadRepetition>().Subject;

		repetition.Min.Should().Be(min);
		repetition.Max.Should().Be(max);
	}

	[Test]
	[Arguments("0*1")]
	[Arguments("*1")]
	[Arguments("00*001")]
	public void ReadsAbnfZeroToOneAsOptional(string repeat) =>
		Parse($"railroad-abnf-beta\nr = {repeat}a ;\n").Rules[0].Definition.Should().BeOfType<RailroadOptional>();

	[Test]
	public void ReadsPeg()
	{
		var document = Parse("railroad-peg-beta\ntitle 'a\\tb'\nr <- !a &\"b\\\"c\"? . (d / e)* f+ / g ;\n");

		document.Notation.Should().Be(RailroadNotation.Peg);
		document.DiagramType.Should().Be("railroadPeg");
		document.DiagramTitle.Should().Be("a\tb");
		var choice = document.Rules.Single().Definition.Should().BeOfType<RailroadChoice>().Subject;
		var sequence = choice.Alternatives[0].Should().BeOfType<RailroadSequence>().Subject;
		var not = sequence.Elements[0].Should().BeOfType<RailroadLookahead>().Subject;
		not.Negative.Should().BeTrue();
		((RailroadNonterminal)not.Element).Name.Should().Be("a");
		var and = sequence.Elements[1].Should().BeOfType<RailroadLookahead>().Subject;
		and.Negative.Should().BeFalse();
		((RailroadTerminal)((RailroadOptional)and.Element).Element).Value.Should().Be("b\"c");
		((RailroadSpecial)sequence.Elements[2]).Text.Should().Be(".");
		var repeated = sequence.Elements[3].Should().BeOfType<RailroadRepetition>().Subject;
		repeated.Min.Should().Be(0);
		repeated.Max.Should().BeNull();
		repeated.Element.Should().BeOfType<RailroadChoice>();
		((RailroadRepetition)sequence.Elements[4]).Min.Should().Be(1);
	}

	[Test]
	[Arguments("&\"a\"", "&\"a\"")]
	[Arguments("!a", "!a")]
	[Arguments("&.", "&.")]
	[Arguments("!(&a)", "!&a")]
	[Arguments("&(a b)", "&(...)")]
	[Arguments("!a*", "!(...)")]
	[Arguments("&(a)", "&a")]
	public void LabelsALookaheadAsPegParserDoes(string expression, string text)
	{
		var lookahead = Parse($"railroad-peg-beta\nr <- {expression} ;\n").Rules[0].Definition.Should().BeOfType<RailroadLookahead>().Subject;

		RailroadText.LookaheadText(lookahead).Should().Be(text);
	}

	[Test]
	public void AppliesEachPostfixToTheTermSoFar()
	{
		var definition = Parse("railroad-ebnf-beta\nr = a? - b + ;\n").Rules[0].Definition;

		var repetition = definition.Should().BeOfType<RailroadRepetition>().Subject;
		var exclusion = repetition.Element.Should().BeOfType<RailroadExclusion>().Subject;
		exclusion.Element.Should().BeOfType<RailroadOptional>();
		((RailroadNonterminal)exclusion.Except).Name.Should().Be("b");
	}

	[Test]
	public void ReadsAQuestionMarkBeforeASpecialSequenceAsOne()
	{
		var definition = Parse("railroad-ebnf-beta\nr = a? b? ;\n").Rules[0].Definition;

		var sequence = definition.Should().BeOfType<RailroadSequence>().Subject;
		((RailroadNonterminal)sequence.Elements[0]).Name.Should().Be("a");
		((RailroadSpecial)sequence.Elements[1]).Text.Should().Be("b");
	}

	[Test]
	public void ReadsTheStartOfANameAfterTitleAsTheTitle()
	{
		var document = Parse("railroad-ebnf-beta\ntitles = \"x\" ;\n");

		document.DiagramTitle.Should().Be("");
		document.Rules.Single().Name.Should().Be("s");
	}

	[Test]
	public void ReadsAQuotedTitleWithItsEscapes()
	{
		Parse("railroad-beta\ntitle \"a\\\"b\\tc\"\n").DiagramTitle.Should().Be("a\"b\tc");
		Parse("railroad-beta\ntitle 'x'  %% c\n").DiagramTitle.Should().Be("x");
		Parse("railroad-beta\ntitle   a   b  \n").DiagramTitle.Should().Be("a b");
		Parse("railroad-beta\ntitle \"\n").DiagramTitle.Should().Be("");
		Parse("railroad-beta\ntitle a\ntitle b\n").DiagramTitle.Should().Be("b");
		Parse("railroad-beta\n").DiagramTitle.Should().BeNull();
	}

	[Test]
	public void KeepsEveryRuleOfAName()
	{
		var document = Parse("railroad-ebnf-beta\nr = a ;\nr = b ;\n");

		document.Rules.Select(r => ((RailroadNonterminal)r.Definition).Name).Should().Equal("a", "b");
	}

	[Test]
	public void KeepsEntityCodesAsTheSourceWroteThem()
	{
		var document = Parse("railroad-ebnf-beta\nr = \"#amp; #9829;\" ? a #quot; b ? ;\n");

		var sequence = (RailroadSequence)document.Rules[0].Definition;
		((RailroadTerminal)sequence.Elements[0]).Value.Should().Be("#amp; #9829;");
		((RailroadSpecial)sequence.Elements[1]).Text.Should().Be("a #quot; b");
	}

	[Test]
	public void ReportsARefusalAsAParseError()
	{
		var parsed = Mermaid.Default.TryParse("railroad-beta\nr = terminal(\"a\")", out _, out var diagnostics);

		parsed.Should().BeFalse();
		diagnostics.Should().ContainSingle().Which.Message.Should().Be("Parsing failed:  Parse error on line ?, column ?: Expecting token of type ';' but found ``.");
	}

	[Test]
	public void StopsAtTheRecursionLimit()
	{
		var source = "railroad-beta\nr = " + string.Concat(Enumerable.Repeat("optional(", 100)) + "terminal(\"a\")" + new string(')', 100) + " ;\n";

		var parse = () => Mermaid.Default.Parse(source);

		parse.Should().Throw<MermaidResourceLimitException>();
	}

	private static RailroadDocument Parse(string source) => (RailroadDocument)Mermaid.Default.Parse(source);
}
