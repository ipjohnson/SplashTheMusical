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
		Verify(Mermaid.Default.TryParse(source, out _, out _));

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
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	public void ReadsTheRailroadNotation()
	{
		var document = Parse("railroad-beta\nr = sequence(terminal(\"a\\nb\"), choice(nonterminal('x'), special(\"y\")), optional(terminal(\"c\")), oneOrMore(terminal(\"d\")), zeroOrMore(terminal(\"e\"))) ;\n");

		Verify(() => document.Notation == RailroadNotation.Railroad);
		Verify(() => document.DiagramType == "railroad");
		var rule = document.Rules.Should().ContainSingle().Subject;
		Verify(() => rule.Name == "r");
		var sequence = rule.Definition.Should().BeOfType<RailroadSequence>().Subject;
		sequence.Elements.Should().HaveCount(5);
		Verify(() => ((RailroadTerminal)sequence.Elements[0]).Value == "a\nb");
		var choice = sequence.Elements[1].Should().BeOfType<RailroadChoice>().Subject;
		Verify(() => ((RailroadNonterminal)choice.Alternatives[0]).Name == "x");
		Verify(() => ((RailroadSpecial)choice.Alternatives[1]).Text == "y");
		Verify(() => ((RailroadTerminal)((RailroadOptional)sequence.Elements[2]).Element).Value == "c");
		Verify(() => ((RailroadRepetition)sequence.Elements[3]).Min == 1);
		Verify(() => ((RailroadRepetition)sequence.Elements[4]).Min == 0);
	}

	[Test]
	public void ReadsASequenceOrChoiceOfOneAsItsExpression()
	{
		var document = Parse("railroad-beta\na = sequence(terminal(\"x\")) ;\nb = choice(sequence(nonterminal(\"y\"))) ;\n");

		Verify(() => ((RailroadTerminal)document.Rules[0].Definition).Value == "x");
		Verify(() => ((RailroadNonterminal)document.Rules[1].Definition).Name == "y");
	}

	[Test]
	public void ReadsEbnf()
	{
		var document = Parse("railroad-ebnf-beta\nr ::= a , \"b\" | ( c | d ) [ e ] { f } ? any ? g? h* i+ ;\n");

		Verify(() => document.Notation == RailroadNotation.Ebnf);
		Verify(() => document.DiagramType == "railroadEbnf");
		var choice = document.Rules.Should().ContainSingle().Subject.Definition.Should().BeOfType<RailroadChoice>().Subject;
		choice.Alternatives.Should().HaveCount(2);
		var first = choice.Alternatives[0].Should().BeOfType<RailroadSequence>().Subject;
		Verify(() => ((RailroadNonterminal)first.Elements[0]).Name == "a");
		Verify(() => ((RailroadTerminal)first.Elements[1]).Value == "b");
		var second = choice.Alternatives[1].Should().BeOfType<RailroadSequence>().Subject;
		second.Elements.Should().HaveCount(7);
		second.Elements[0].Should().BeOfType<RailroadChoice>();
		second.Elements[1].Should().BeOfType<RailroadOptional>();
		Verify(() => ((RailroadRepetition)second.Elements[2]).Min == 0);
		Verify(() => ((RailroadSpecial)second.Elements[3]).Text == "any");
		second.Elements[4].Should().BeOfType<RailroadOptional>();
		Verify(() => ((RailroadRepetition)second.Elements[5]).Min == 0);
		Verify(() => ((RailroadRepetition)second.Elements[6]).Min == 1);
	}

	[Test]
	public void ReadsAbnf()
	{
		var document = Parse("railroad-abnf-beta\ntitle \"a\\tb\"\nr = a \"x\\\" / ( b / c ) [ d e ] %d65.66 ;\n");

		Verify(() => document.Notation == RailroadNotation.Abnf);
		Verify(() => document.DiagramType == "railroadAbnf");
		Verify(() => document.DiagramTitle == "a\\tb");
		var choice = document.Rules.Single().Definition.Should().BeOfType<RailroadChoice>().Subject;
		var first = choice.Alternatives[0].Should().BeOfType<RailroadSequence>().Subject;
		Verify(() => ((RailroadNonterminal)first.Elements[0]).Name == "a");
		Verify(() => ((RailroadTerminal)first.Elements[1]).Value == "x\\");
		var second = choice.Alternatives[1].Should().BeOfType<RailroadSequence>().Subject;
		second.Elements[0].Should().BeOfType<RailroadChoice>();
		second.Elements[1].Should().BeOfType<RailroadOptional>().Which.Element.Should().BeOfType<RailroadSequence>();
		Verify(() => ((RailroadTerminal)second.Elements[2]).Value == "%d65.66");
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

		Verify(() => repetition.Min == min);
		Verify(() => repetition.Max == max);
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

		Verify(() => document.Notation == RailroadNotation.Peg);
		Verify(() => document.DiagramType == "railroadPeg");
		Verify(() => document.DiagramTitle == "a\tb");
		var choice = document.Rules.Single().Definition.Should().BeOfType<RailroadChoice>().Subject;
		var sequence = choice.Alternatives[0].Should().BeOfType<RailroadSequence>().Subject;
		var not = sequence.Elements[0].Should().BeOfType<RailroadLookahead>().Subject;
		Verify(() => not.Negative && ((RailroadNonterminal)not.Element).Name == "a");
		var and = sequence.Elements[1].Should().BeOfType<RailroadLookahead>().Subject;
		Verify(() => !and.Negative);
		Verify(() => ((RailroadTerminal)((RailroadOptional)and.Element).Element).Value == "b\"c");
		Verify(() => ((RailroadSpecial)sequence.Elements[2]).Text == ".");
		var repeated = sequence.Elements[3].Should().BeOfType<RailroadRepetition>().Subject;
		Verify(() => repeated.Min == 0 && repeated.Max == null);
		repeated.Element.Should().BeOfType<RailroadChoice>();
		Verify(() => ((RailroadRepetition)sequence.Elements[4]).Min == 1);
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

		Verify(() => RailroadText.LookaheadText(lookahead) == text);
	}

	[Test]
	public void AppliesEachPostfixToTheTermSoFar()
	{
		var definition = Parse("railroad-ebnf-beta\nr = a? - b + ;\n").Rules[0].Definition;

		var repetition = definition.Should().BeOfType<RailroadRepetition>().Subject;
		var exclusion = repetition.Element.Should().BeOfType<RailroadExclusion>().Subject;
		exclusion.Element.Should().BeOfType<RailroadOptional>();
		Verify(() => ((RailroadNonterminal)exclusion.Except).Name == "b");
	}

	[Test]
	public void ReadsAQuestionMarkBeforeASpecialSequenceAsOne()
	{
		var definition = Parse("railroad-ebnf-beta\nr = a? b? ;\n").Rules[0].Definition;

		var sequence = definition.Should().BeOfType<RailroadSequence>().Subject;
		Verify(() => ((RailroadNonterminal)sequence.Elements[0]).Name == "a");
		Verify(() => ((RailroadSpecial)sequence.Elements[1]).Text == "b");
	}

	[Test]
	public void ReadsTheStartOfANameAfterTitleAsTheTitle()
	{
		var document = Parse("railroad-ebnf-beta\ntitles = \"x\" ;\n");

		Verify(() => document.DiagramTitle == "");
		Verify(() => document.Rules.Single().Name == "s");
	}

	[Test]
	public void ReadsAQuotedTitleWithItsEscapes()
	{
		Verify(() => Parse("railroad-beta\ntitle \"a\\\"b\\tc\"\n").DiagramTitle == "a\"b\tc");
		Verify(() => Parse("railroad-beta\ntitle 'x'  %% c\n").DiagramTitle == "x");
		Verify(() => Parse("railroad-beta\ntitle   a   b  \n").DiagramTitle == "a b");
		Verify(() => Parse("railroad-beta\ntitle \"\n").DiagramTitle == "");
		Verify(() => Parse("railroad-beta\ntitle a\ntitle b\n").DiagramTitle == "b");
		Verify(() => Parse("railroad-beta\n").DiagramTitle == null);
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
		Verify(() => ((RailroadTerminal)sequence.Elements[0]).Value == "#amp; #9829;");
		Verify(() => ((RailroadSpecial)sequence.Elements[1]).Text == "a #quot; b");
	}

	[Test]
	public void ReportsARefusalAsAParseError()
	{
		var parsed = Mermaid.Default.TryParse("railroad-beta\nr = terminal(\"a\")", out _, out var diagnostics);

		Verify(() => !parsed);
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
