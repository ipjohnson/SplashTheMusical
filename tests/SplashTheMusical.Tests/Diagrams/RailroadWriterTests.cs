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
	public void WritesAbnf()
	{
		var document = new RailroadBuilder(RailroadNotation.Abnf, "\"q\"")
			.Rule("r", Choice(
				Sequence(Nonterminal("a"), Terminal("b\\"), Sequence(Nonterminal("c"), Nonterminal("d"))),
				Choice(Nonterminal("e"), Nonterminal("f")),
				Optional(Choice(Nonterminal("g"), Nonterminal("h"))),
				Sequence(ZeroOrMore(Nonterminal("i")), OneOrMore(Terminal("j")), Repeat(Nonterminal("k"), 3, 3), Repeat(Nonterminal("l"), 0, 5)),
				Sequence(Repeat(Nonterminal("m"), 2, 7), Repeat(Choice(Nonterminal("n"), Nonterminal("o")), 0, 0), ZeroOrMore(Optional(Nonterminal("p")))),
				OneOrMore(ZeroOrMore(Nonterminal("q")))))
			.Build();

		var written = Mermaid.Default.Write(document);

		Verify(() => written ==
			"railroad-abnf-beta\ntitle \"\"q\"\"\n"
			+ "r = a \"b\\\" ( c d ) / ( e / f ) / [ g / h ] / *i 1*\"j\" 3k *5l / 2*7m 0( n / o ) *[ p ] / 1*( *q ) ;\n");
		Verify(() => Mermaid.Default.Write(Mermaid.Default.Parse(written)) == written);
	}

	[Test]
	public void WritesPeg()
	{
		var document = new RailroadBuilder(RailroadNotation.Peg, "Lists")
			.Rule("r", Choice(
				Sequence(Not(Terminal("a\"")), And(Nonterminal("b")), Special("."), Optional(Nonterminal("c"))),
				Choice(Nonterminal("d"), Nonterminal("e")),
				Sequence(ZeroOrMore(Choice(Nonterminal("f"), Nonterminal("g"))), OneOrMore(Optional(Nonterminal("h"))), Sequence(Nonterminal("i"), Nonterminal("j"))),
				Sequence(Not(Not(Nonterminal("k"))), And(OneOrMore(Nonterminal("l"))), Not(Sequence(Nonterminal("m"), Nonterminal("n"))))))
			.Build();

		var written = Mermaid.Default.Write(document);

		Verify(() => written ==
			"railroad-peg-beta\ntitle Lists\n"
			+ "r <- !\"a\\\"\" &b . c? / ( d / e ) / ( f / g )* ( h? )+ ( i j ) / !( !k ) &l+ !( m n ) ;\n");
		Verify(() => Mermaid.Default.Write(Mermaid.Default.Parse(written)) == written);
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
		Refused(new RailroadBuilder().Rule("r", Not(Terminal("a"))).Build());
		Refused(new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", And(Terminal("a"))).Build());
		Refused(new RailroadBuilder(RailroadNotation.Ebnf).Rule("r", Repeat(Terminal("a"), 1, 3)).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("r", Repeat(Terminal("a"), 0, 1)).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("r", Repeat(Terminal("a"), -1, null)).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("r", Terminal("a\"b")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("r", Terminal("a\n%% b")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("r", Special("x")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("r", Except(Terminal("a"), Terminal("b"))).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("my_rule", Terminal("a")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf).Rule("railroad-abnf-beta", Terminal("a")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf, "a  b").Build());
		Refused(new RailroadBuilder(RailroadNotation.Abnf, "a %% b").Build());
		Refused(new RailroadBuilder(RailroadNotation.Peg).Rule("r", Special("any")).Build());
		Refused(new RailroadBuilder(RailroadNotation.Peg).Rule("r", Repeat(Terminal("a"), 2, null)).Build());
		Refused(new RailroadBuilder(RailroadNotation.Peg).Rule("titles", Terminal("a")).Build());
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
