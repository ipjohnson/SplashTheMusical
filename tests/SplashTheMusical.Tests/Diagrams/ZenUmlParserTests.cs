using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Tests.Diagrams;

public class ZenUmlParserTests
{
	[VerifyTest]
	public void ReadsTheTitleAndTheParticipantsOfTheHead()
	{
		var document = Parse("""
			zenuml
			  title  Demo of it
			  @Actor Alice
			  <<Repo>> [db] "Book  Service" 200 as "BS label" #ff0000
			  group Backend { API Worker }
			  @Starter(Alice)
			  Alice->API: hi
			""");

		document.DiagramType.Should().Be("zenuml");
		document.DiagramTitle.Should().Be("Demo of it");
		var alice = (ZenUmlParticipant)document.Declarations[0];
		(alice.Name, alice.Type).Should().Be(("Alice", "Actor"));
		var service = (ZenUmlParticipant)document.Declarations[1];
		(service.Name, service.Stereotype, service.Emoji, service.Width, service.Label, service.Color).Should().Be(("Book Service", "Repo", "db", "200", "BS label", "#ff0000"));
		var group = (ZenUmlGroup)document.Declarations[2];
		group.Name.Should().Be("Backend");
		group.Participants!.Select(p => p.Name).Should().Equal(["API", "Worker"]);
		document.Starter!.Name.Should().Be("Alice");
		document.Statements.Should().ContainSingle().Which.Should().BeOfType<ZenUmlAsyncMessage>();
	}

	[VerifyTest]
	public void ReadsANameBeforeAStatementAsAParticipantAndANameThatContinuesAsAStatement()
	{
		var document = Parse("zenuml\n  A\n  B\n  B.m()\n  C->D: x\n");

		document.Declarations.Cast<ZenUmlParticipant>().Select(p => p.Name).Should().Equal(["A", "B"]);
		document.Statements.Select(s => s.GetType().Name).Should().Equal([nameof(ZenUmlMessage), nameof(ZenUmlAsyncMessage)]);
	}

	[VerifyTest]
	public void ReadsAParticipantTypeAloneWhenTheNameStartsAStatement()
	{
		var document = Parse("zenuml\n  @Actor\n  A.m()\n");

		var participant = (ZenUmlParticipant)document.Declarations.Should().ContainSingle().Which;
		(participant.Name, participant.Type).Should().Be((null, "Actor"));
		((ZenUmlMessage)document.Statements[0]).To.Should().Be("A");
	}

	[VerifyTest]
	public void ReadsSyncMessagesWithAssignmentsAndBlocks()
	{
		var document = Parse("""
			zenuml
			  ret = Client->A.method(x, y + 1).next() {
			    SomeType b = B.load()
			    selfCall()
			  }
			""");

		var message = (ZenUmlMessage)document.Statements[0];
		(message.Assignment!.Assignee, message.From, message.To, message.Signature).Should().Be(("ret", "Client", "A", "method(x, y + 1).next()"));
		var inner = (ZenUmlMessage)message.Statements![0];
		(inner.Assignment!.Type, inner.Assignment.Assignee, inner.To, inner.Signature).Should().Be(("SomeType", "b", "B", "load()"));
		var self = (ZenUmlMessage)message.Statements[1];
		(self.To, self.Signature).Should().Be((null, "selfCall()"));
	}

	[VerifyTest]
	public void ReadsAsyncMessagesRepliesAndReturns()
	{
		var document = Parse("""
			zenuml
			  A->B: How are you?
			  B: inner
			  A - B
			  @return
			  B->A: fine
			  B --> A: done
			  return "out of stock"
			  return
			""");

		var async = (ZenUmlAsyncMessage)document.Statements[0];
		(async.From, async.To, async.Content).Should().Be(("A", "B", " How are you?"));
		var toOnly = (ZenUmlAsyncMessage)document.Statements[1];
		(toOnly.From, toOnly.To, toOnly.Content).Should().Be((null, "B", " inner"));
		var dash = (ZenUmlAsyncMessage)document.Statements[2];
		(dash.From, dash.To, dash.Content).Should().Be(("A", "B", null));
		((ZenUmlAsyncMessage)document.Statements[3]).Reply.Should().BeTrue();
		var arrow = (ZenUmlReturnMessage)document.Statements[4];
		(arrow.From, arrow.To, arrow.Content).Should().Be(("B", "A", " done"));
		((ZenUmlReturn)document.Statements[5]).Expression.Should().Be("\"out of stock\"");
		((ZenUmlReturn)document.Statements[6]).Expression.Should().BeNull();
	}

	[VerifyTest]
	public void ReadsCreations()
	{
		var document = Parse("zenuml\n  a = new A(1, b)\n  new B\n  new\n");

		var created = (ZenUmlCreation)document.Statements[0];
		(created.Assignment!.Assignee, created.Constructor, created.Parameters).Should().Be(("a", "A", "1, b"));
		var plain = (ZenUmlCreation)document.Statements[1];
		(plain.Constructor, plain.Parameters).Should().Be(("B", null));
		((ZenUmlCreation)document.Statements[2]).Constructor.Should().BeNull();
	}

	[VerifyTest]
	public void ReadsEveryFragment()
	{
		var document = Parse("""
			zenuml
			  if(x > 1) {
			    A->B: one
			  } else if (y) {
			    A->B: two
			  } else {
			  }
			  while(i < 10) { A.go() }
			  for { A.go() }
			  opt
			  par { A->B: x
			  A->C: y
			  }
			  critical(now) { A.go() }
			  section(s1) { A.go() }
			  { A.go() }
			  try { A.go() } catch(Timeout e) { A.no() } finally { }
			  ref(Login, A, B)
			  == Phase two ==
			""");

		var alt = (ZenUmlAlt)document.Statements[0];
		(alt.Condition, alt.ElseIfs.Single().Condition, alt.Else!.Statements!.Count).Should().Be(("x > 1", "y", 0));
		var fragments = document.Statements.Skip(1).Take(7).Cast<ZenUmlFragment>().Select(f => (f.Kind, f.Condition, f.Statements?.Count));
		fragments.Should().Equal(
			[(ZenUmlFragmentKind.Loop, "i < 10", 1),
			(ZenUmlFragmentKind.Loop, null, 1),
			(ZenUmlFragmentKind.Opt, null, null),
			(ZenUmlFragmentKind.Par, null, 2),
			(ZenUmlFragmentKind.Critical, "now", 1),
			(ZenUmlFragmentKind.Section, "s1", 1),
			(ZenUmlFragmentKind.Section, null, 1)]);
		var @try = (ZenUmlTry)document.Statements[8];
		(@try.Statements.Count, @try.Catches.Single().Condition, @try.Finally!.Count).Should().Be((1, "Timeout e", 0));
		((ZenUmlRef)document.Statements[9]).Text.Should().Be("Login, A, B");
		((ZenUmlDivider)document.Statements[10]).Text.Should().Be("== Phase two ==");
	}

	[VerifyTest]
	public void KeepsTheCommentsBeforeAStatement()
	{
		var document = Parse("zenuml\n  // on a participant\n  A\n  // one\n  //two\n  A.m()\n  // trailing\n");

		document.Statements.Single().Comment.Should().Be(" one\ntwo");
	}

	[VerifyTest]
	public void ReadsTitleOnlyAtTheStartAndKeywordsFollowedByALetterAsNames()
	{
		var document = Parse("zenuml\n  A.title()\n  iffy->B: x\n");

		document.DiagramTitle.Should().BeNull();
		((ZenUmlMessage)document.Statements[0]).Signature.Should().Be("title()");
		((ZenUmlAsyncMessage)document.Statements[1]).From.Should().Be("iffy");
	}

	[VerifyTest]
	public void LeavesOutTheModifiersAndSkipsATokenNoStatementStartsWith()
	{
		var document = Parse("zenuml\n  x = await A.load()\n  )\n  B->C: y\n");

		((ZenUmlMessage)document.Statements[0]).To.Should().Be("A");
		((ZenUmlAsyncMessage)document.Statements[1]).From.Should().Be("B");
	}

	// mermaid.js reads `SomeType a = A.m()` and `A B = x.m()` at the start as a participant and an assignment.
	[VerifyTest]
	public void ReadsTheHeadBeforeAnAssignmentAsANameAsMermaidJsDoes()
	{
		var typed = Parse("zenuml\n  SomeType a = A.m()\n");
		var named = Parse("zenuml\n  A B = x.m()\n");

		((ZenUmlParticipant)typed.Declarations.Single()).Name.Should().Be("SomeType");
		((ZenUmlMessage)typed.Statements.Single()).Assignment!.Assignee.Should().Be("a");
		((ZenUmlParticipant)named.Declarations.Single()).Name.Should().Be("A");
		((ZenUmlMessage)named.Statements.Single()).Assignment!.Assignee.Should().Be("B");
	}

	[VerifyTest]
	public void ReadsAReturnWithoutAnExpressionAndTheNextMessageAsOneReturnAsMermaidJsDoes()
	{
		var document = Parse("zenuml\n  return\n  A.m()\n");

		((ZenUmlReturn)document.Statements.Single()).Expression.Should().Be("A.m()");
	}

	[VerifyTest]
	public void AcceptsSourcesTheGrammarDoesNotMatchAsMermaidJsDoes()
	{
		foreach (var source in new[] { "zenuml", "zenuml\n  ((({{{", "zenuml\n  \"unclosed\n  A->", "zenuml\n  if(x { A.m(", "zenuml\n  \"\"\n  A.m()" })
		{
			Mermaid.Default.TryParse(source, out var document, out var diagnostics).Should().BeTrue(source);
			document.Should().BeOfType<ZenUmlDocument>();
			diagnostics.Should().BeEmpty();
		}
	}

	// The sync before prog's decision throws on a first token prog cannot start with, and prog's recovery consumes the
	// rest, so mermaid.js draws only the starter.
	[VerifyTest]
	public void ReadsNothingWhenNeitherOfTheFirstTwoTokensCanStartTheDiagramAsMermaidJsDoes()
	{
		foreach (var source in new[] { "zenuml(){", "zenuml-->|\n    ==", "zenuml\n  )(\n  A.m()" })
		{
			var document = Parse(source);

			document.Declarations.Should().BeEmpty(source);
			document.Statements.Should().BeEmpty(source);
		}
	}

	// The sync deletes the first token when the second can start the diagram.
	[VerifyTest]
	public void DeletesAFirstTokenTheDiagramCannotStartWithAsMermaidJsDoes()
	{
		var participant = Parse("zenuml%A");
		var message = Parse("zenuml\n  )\n  A.m()");

		((ZenUmlParticipant)participant.Declarations.Single()).Name.Should().Be("A");
		participant.Statements.Should().BeEmpty();
		((ZenUmlMessage)message.Statements.Single()).To.Should().Be("A");
	}

	// prog's prediction fails at the first token no head holds that neither starts nor continues a statement, and
	// prog's recovery consumes the input, title included.
	[VerifyTest]
	public void ReadsNothingWhenTheTokenAfterTheHeadCannotContinueAsMermaidJsDoes()
	{
		foreach (var source in new[]
		{
			"zenuml\n  title T\n  )A.m()",
			"zenuml\n  A\n  )\n  B.m()",
			"zenuml\n  @Starter(A)\n  :x",
			"zenuml\n  group G { A }\n  )",
			"zenuml\n  [x\n  A.m()",
		})
		{
			var document = Parse(source);

			document.DiagramTitle.Should().BeNull(source);
			document.Declarations.Should().BeEmpty(source);
			document.Starter.Should().BeNull(source);
			document.Statements.Should().BeEmpty(source);
		}
	}

	[VerifyTest]
	public void ReadsTheHeadAndTheBlockWhenTheTokenAfterTheHeadStartsOrContinuesAStatement()
	{
		var invocation = Parse("zenuml\n  A\n  (){");
		var participant = Parse("zenuml\n  <<S>> A 30 as \"L\" #ff0000\n  A.m()");
		var starter = Parse("zenuml\n  @Starter(A)\n  A.m()");

		((ZenUmlMessage)invocation.Statements[0]).Signature.Should().Be("A\n  ()");
		((ZenUmlParticipant)participant.Declarations.Single()).Label.Should().Be("L");
		((ZenUmlMessage)participant.Statements.Single()).To.Should().Be("A");
		starter.Starter!.Name.Should().Be("A");
		((ZenUmlMessage)starter.Statements.Single()).To.Should().Be("A");
	}

	// @zenuml/core's Participants.Add throws "Participant name is required", so mermaid.js refuses these.
	[VerifyTest]
	public void RefusesAnEmptySenderReceiverOrStarterAsMermaidJsDoes()
	{
		foreach (var source in new[] { "zenuml\n  \"\".m()", "zenuml\n  A->\"\": x", "zenuml\n  @Starter(\"\")\n  A.m()", "zenuml\n  \"\" --> A: x", "zenuml\"\"-->||\n    ==" })
		{
			Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse(source);
			diagnostics.Should().ContainSingle().Which.Message.Should().Be("Participant name is required");
		}
	}

	// In an unclosed braceBlock, messageBody's prediction of `B.go` stays open to the end between `fromTo func?` and
	// `func`, and fails there. The first failure reads an empty message. The second, at the same token, consumes `B .`
	// into another empty message, and `go` is read again. Both empty messages start at `B`, so both carry its comment.
	[VerifyTest]
	public void ReadsAMessageWhosePredictionFailsAtTheEndOfAnUnclosedBlockAsMermaidJsDoes()
	{
		var document = Parse("zenuml{//loop\nB.go");

		document.Declarations.Should().BeEmpty();
		var section = (ZenUmlFragment)document.Statements.Single();
		section.Kind.Should().Be(ZenUmlFragmentKind.Section);
		var messages = section.Statements!.Cast<ZenUmlMessage>().ToList();
		messages.Select(m => (m.Comment, m.Assignment, m.From, m.To, m.Signature, m.Statements)).Should().Equal(
			[(Comment: "loop", Assignment: null, From: null, To: null, Signature: null, Statements: null),
			("loop", null, null, null, null, null),
			(null, null, null, null, "go", null)]);
	}

	// The expected values are @zenuml/core 3.50.1's trees. A failed messageBody's tokens are error nodes, which draw
	// nothing, and a failed stat, such as the two of `A->B.go`, has no statement of STM's model.
	[VerifyTest]
	[Row("{\nB.go()", "section{message[], message[], message[go()]}")]
	[Row("{\nB.go\n", "section{message[], message[], message[go]}")]
	[Row("{\nx = B.go", "section{message[x=], message[], message[], message[go]}")]
	[Row("{\nint x = B.go", "section{message[intx=], message[], message[], message[go]}")]
	[Row("{\nA->B.go", "section{message[], message[], message[go]}")]
	[Row("{\nA->B.", "section{message[B.]}")]
	[Row("{\nB.go()\nC.x", "section{message[B.go()], message[], message[], message[x]}")]
	[Row("{\nB.x.y", "section{message[], message[], message[], message[], message[y]}")]
	[Row("{\nB.go().x", "section{message[], message[], message[go().x]}")]
	[Row("{\ngo.x", "section{message[], message[], message[x]}")]
	[Row("{\nA.m()\n  .go", "section{message[], message[], message[m().go]}")]
	[Row("{\nA->B.go()", "section{message[A->B.], message[go()]}")]
	[Row("{\nA->B.go.x", "section{message[A->B.], message[], message[], message[x]}")]
	[Row("{\nx = go", "section{message[x=], message[go]}")]
	[Row("{\nx = go().x", "section{message[x=], message[go().x]}")]
	[Row("{\nx = A->B.go()", "section{message[x=], message[A->B.], message[go()]}")]
	[Row("{\nif(x) B.go", "section{alt[if(x)], message[], message[], message[go]}")]
	[Row("{\n{\nB.go", "section{section{message[], message[], message[go]}}")]
	public void ReadsTheRecoveryAtTheEndOfAnUnclosedBlockAsMermaidJsDoes(string source, string expected)
	{
		Describe(Parse("zenuml\n" + source).Statements).Should().Be(expected);
	}

	// A token after the message that both alternatives read, or the end of the diagram outside a block, decides it.
	[VerifyTest]
	[Row("{\nB.go;", "section{message[B.go]}")]
	[Row("{\nB.go\n}", "section{message[B.go]}")]
	[Row("{\nB.go\nreturn", "section{message[B.go], return}")]
	[Row("{\nB.", "section{message[B.]}")]
	[Row("B.go", "message[B.go]")]
	[Row("A->B.go", "message[A->B.go]")]
	[Row("x = B.go", "message[x=B.go]")]
	[Row("{\nA.m(){\n}", "section{message[A.m()]{}}")]
	[Row("{\nif(x){}else if(y){}", "section{alt[if(x)]{}elseif(y){}}")]
	public void ReadsAMessageThatEndsBeforeTheEndOfAnUnclosedBlockAsBefore(string source, string expected)
	{
		Describe(Parse("zenuml\n" + source).Statements).Should().Be(expected);
	}

	// The prediction of an optional braceBlock whose `{` is never closed fails at the end in both alternatives, and
	// ANTLR takes the one that leaves the rule, so the `{` starts a section.
	[VerifyTest]
	[Row("A.m(){\nB.go", "message[A.m()], section{message[], message[], message[go]}")]
	[Row("A.m() {\n  B.n()", "message[A.m()], section{message[], message[], message[n()]}")]
	[Row("A.m(){", "message[A.m()], section{}")]
	[Row("A.m()\n{", "message[A.m()], section{}")]
	[Row("A.m(){\nB.n(){", "message[A.m()], section{message[B.n()], section{}}")]
	[Row("{\nB.go {", "section{message[B.go], section{}}")]
	[Row("new A(){", "creation[newA()], section{}")]
	[Row("if(x){\nB.go", "alt[if(x)], section{message[], message[], message[go]}")]
	[Row("if(x){A.m()}else{", "alt[if(x)]{message[A.m()]}else, section{}")]
	[Row("while(x){\nA.m()", "while(x), section{message[], message[], message[m()]}")]
	[Row("while{", "while, section{}")]
	[Row("par{", "par, section{}")]
	[Row("opt\n{", "opt, section{}")]
	[Row("section{", "section, section{}")]
	[Row("critical(x){", "critical(x){}")]
	[Row("section(x){", "section(x){}")]
	[Row("try{", "try{}")]
	public void ReadsAnUnclosedBraceAfterAStatementAsASectionAsMermaidJsDoes(string source, string expected)
	{
		Describe(Parse("zenuml\n" + source).Statements).Should().Be(expected);
	}

	// The prediction of `else if` fails when its block is never closed, or when it reaches the end of an unclosed
	// block. The alt's recovery consumes `else`, and `if` starts another alt.
	[VerifyTest]
	[Row("if(x){A.m()}else if(y){A.m()", "alt[if(x)]{message[A.m()]}, alt[if(y)], section{message[], message[], message[m()]}")]
	[Row("if(x){}else if(y){", "alt[if(x)]{}, alt[if(y)], section{}")]
	[Row("{\nif(x){}else if(y)", "section{alt[if(x)]{}, alt[if(y)]}")]
	[Row("if(x){}else if(y)", "alt[if(x)]{}elseif(y)")]
	public void ReadsAnElseIfWhosePredictionFailsAsMermaidJsDoes(string source, string expected)
	{
		Describe(Parse("zenuml\n" + source).Statements).Should().Be(expected);
	}

	/// <summary>The statements as the text of their tokens, as <c>getText</c> gives a parse tree's, without spaces.</summary>
	private static string Describe(IEnumerable<ZenUmlStatement> statements) => string.Join(", ", statements.Select(Describe));

	private static string Describe(ZenUmlStatement statement) => statement switch
	{
		ZenUmlMessage m => $"message[{Assigned(m.Assignment)}{(m.From is null ? "" : m.From + "->")}{(m.To is null ? "" : m.To + ".")}{Compact(m.Signature)}]{Block(m.Statements)}",
		ZenUmlCreation c => $"creation[{Assigned(c.Assignment)}new{c.Constructor}{(c.Parameters is null ? "" : $"({c.Parameters})")}]{Block(c.Statements)}",
		ZenUmlAlt a => $"alt[if({a.Condition})]{Block(a.Statements)}{string.Concat(a.ElseIfs.Select(b => $"elseif({b.Condition}){Block(b.Statements)}"))}{(a.Else is null ? "" : "else" + Block(a.Else.Statements))}",
		ZenUmlFragment f => $"{Keyword(f.Kind)}{(f.Condition is null ? "" : $"({f.Condition})")}{Block(f.Statements)}",
		ZenUmlTry t => $"try{Block(t.Statements)}",
		ZenUmlReturn r => $"return{r.Expression}",
		_ => statement.GetType().Name,
	};

	private static string Assigned(ZenUmlAssignment? assignment) => assignment is null ? "" : $"{assignment.Type}{assignment.Assignee}=";

	private static string Block(List<ZenUmlStatement>? statements) => statements is null ? "" : $"{{{Describe(statements)}}}";

	private static string? Compact(string? text) => text?.Replace(" ", "", StringComparison.Ordinal).Replace("\n", "", StringComparison.Ordinal);

	private static string Keyword(ZenUmlFragmentKind kind) => kind switch
	{
		ZenUmlFragmentKind.Loop => "while",
		ZenUmlFragmentKind.Opt => "opt",
		ZenUmlFragmentKind.Par => "par",
		ZenUmlFragmentKind.Critical => "critical",
		_ => "section",
	};

	private static ZenUmlDocument Parse(string source) => (ZenUmlDocument)Mermaid.Default.Parse(source.ReplaceLineEndings("\n"));
}
