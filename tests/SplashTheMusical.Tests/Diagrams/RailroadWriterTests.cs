using AwesomeAssertions;
using SplashTheMusical.Diagrams.Railroad;
using static SplashTheMusical.Diagrams.Railroad.RailroadBuilder;

namespace SplashTheMusical.Tests.Diagrams;

public class RailroadWriterTests
{
	[Test]
	public void WritesTheRailroadNotation()
	{
		var document = new RailroadBuilder(RailroadNotation.Railroad, "Numbers")
			.Rule("number", Sequence(Optional(Terminal("-")), OneOrMore(Nonterminal("digit")), ZeroOrMore(Special("x"))))
			.Rule("digit", Choice(Terminal("0"), Terminal("1")))
			.Build();

		Verify(() => Mermaid.Default.Write(document) ==
			"railroad-beta\ntitle Numbers\n"
			+ "number = sequence(optional(terminal(\"-\")), oneOrMore(nonterminal(\"digit\")), zeroOrMore(special(\"x\"))) ;\n"
			+ "digit = choice(terminal(\"0\"), terminal(\"1\")) ;\n");
	}

	[Test]
	public void WritesEbnf()
	{
		var document = new RailroadBuilder(RailroadNotation.Ebnf)
			.Rule("r", Choice(
				Sequence(Nonterminal("a"), Terminal("b")),
				Sequence(Choice(Nonterminal("c"), Nonterminal("d")), Sequence(Nonterminal("e"), Nonterminal("f"))),
				Choice(Nonterminal("g"), Nonterminal("h")),
				Optional(Choice(Nonterminal("i"), Nonterminal("j"))),
				ZeroOrMore(Nonterminal("k")),
				OneOrMore(Choice(Nonterminal("l"), Nonterminal("m"))),
				Except(OneOrMore(Nonterminal("n")), OneOrMore(Nonterminal("o"))),
				OneOrMore(Except(Nonterminal("p"), Special("any q")))))
			.Build();

		Verify(() => Mermaid.Default.Write(document) ==
			"railroad-ebnf-beta\n"
			+ "r = a, \"b\" | ( c | d ), ( e, f ) | ( g | h ) | [ i | j ] | { k } | ( l | m )+ | n+ - ( o+ ) | p - ? any q ?+ ;\n");
	}

	[Test]
	[Arguments("a  b", "title \"a \\ b\"")]
	[Arguments("x", "title x")]
	[Arguments("", "title")]
	[Arguments(" x", "title \" x\"")]
	[Arguments("\"q\"", "title \"\\\"q\\\"\"")]
	[Arguments("a %% b", "title \"a %\\% b\"")]
	[Arguments("a\tb\nc", "title \"a\\tb\\nc\"")]
	public void WritesATitleThatReadsBack(string title, string line)
	{
		var document = new RailroadBuilder(RailroadNotation.Railroad, title).Build();

		var written = Mermaid.Default.Write(document);

		Verify(() => written == "railroad-beta\n" + line + "\n");
		Verify(() => ((RailroadDocument)Mermaid.Default.Parse(written)).DiagramTitle == title);
	}

	[Test]
	public void EscapesStrings()
	{
		var document = new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", Terminal("a\"b\\c\nd%%{e} style: #f;")).Build();

		var written = Mermaid.Default.Write(document);

		Verify(() => written == "railroad-ebnf-beta\nr = \"a\\\"b\\\\c\\nd%\\%{e} st\\yle: #f;\" ;\n");
		Verify(() => ((RailroadTerminal)((RailroadDocument)Mermaid.Default.Parse(written)).Rules[0].Definition).Value == "a\"b\\c\nd%%{e} style: #f;");
	}

	[Test]
	public void RefusesWhatDoesNotReadBack()
	{
		Refused(new RailroadBuilder().Rule("r", Sequence(Terminal("a"))).Build());
		Refused(new RailroadBuilder().Rule("r", Choice()).Build());
		Refused(new RailroadBuilder().Rule("r", Except(Terminal("a"), Terminal("b"))).Build());
		Refused(new RailroadBuilder().Rule("r", new RailroadRepetition { Element = Terminal("a"), Min = 2 }).Build());
		Refused(new RailroadBuilder().Rule("titles", Terminal("a")).Build());
		Refused(new RailroadBuilder().Rule("sequence", Terminal("a")).Build());
		Refused(new RailroadBuilder().Rule("a b", Terminal("a")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", Nonterminal("x y")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", Special("a?")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", Special(" a")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", Special("")).Build());
		Refused(new RailroadDocument { AccessibilityTitle = " a" });
	}

	[Test]
	public void WritesWhatTheParserReads()
	{
		const string Source = "railroad-ebnf-beta\ntitle Edge cases\nrule ::= ? letters ? , other-rule? x* y+ ;\nexcept = a - b c ;\ngroup = ( a | b ) [ c ] { d } ;\n";

		var written = Mermaid.Default.Write(Mermaid.Default.Parse(Source));

		Verify(() => written == "railroad-ebnf-beta\ntitle Edge cases\nrule = ? letters ?, [ other-rule ], { x }, y+ ;\nexcept = a - b, c ;\ngroup = ( a | b ), [ c ], { d } ;\n");
	}

	private static void Refused(RailroadDocument document)
	{
		var write = () => Mermaid.Default.Write(document);
		write.Should().Throw<ArgumentException>();
	}
}
