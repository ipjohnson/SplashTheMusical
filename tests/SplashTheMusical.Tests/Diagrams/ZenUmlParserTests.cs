using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Tests.Diagrams;

public class ZenUmlParserTests
{
	[Test]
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

	[Test]
	public void ReadsANameBeforeAStatementAsAParticipantAndANameThatContinuesAsAStatement()
	{
		var document = Parse("zenuml\n  A\n  B\n  B.m()\n  C->D: x\n");

		document.Declarations.Cast<ZenUmlParticipant>().Select(p => p.Name).Should().Equal(["A", "B"]);
		document.Statements.Select(s => s.GetType().Name).Should().Equal([nameof(ZenUmlMessage), nameof(ZenUmlAsyncMessage)]);
	}

	[Test]
	public void ReadsAParticipantTypeAloneWhenTheNameStartsAStatement()
	{
		var document = Parse("zenuml\n  @Actor\n  A.m()\n");

		var participant = (ZenUmlParticipant)document.Declarations.Should().ContainSingle().Which;
		(participant.Name, participant.Type).Should().Be((null, "Actor"));
		((ZenUmlMessage)document.Statements[0]).To.Should().Be("A");
	}

	[Test]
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

	[Test]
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

	[Test]
	public void ReadsCreations()
	{
		var document = Parse("zenuml\n  a = new A(1, b)\n  new B\n  new\n");

		var created = (ZenUmlCreation)document.Statements[0];
		(created.Assignment!.Assignee, created.Constructor, created.Parameters).Should().Be(("a", "A", "1, b"));
		var plain = (ZenUmlCreation)document.Statements[1];
		(plain.Constructor, plain.Parameters).Should().Be(("B", null));
		((ZenUmlCreation)document.Statements[2]).Constructor.Should().BeNull();
	}

	[Test]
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

	[Test]
	public void KeepsTheCommentsBeforeAStatement()
	{
		var document = Parse("zenuml\n  // on a participant\n  A\n  // one\n  //two\n  A.m()\n  // trailing\n");

		document.Statements.Single().Comment.Should().Be(" one\ntwo");
	}

	[Test]
	public void ReadsTitleOnlyAtTheStartAndKeywordsFollowedByALetterAsNames()
	{
		var document = Parse("zenuml\n  A.title()\n  iffy->B: x\n");

		document.DiagramTitle.Should().BeNull();
		((ZenUmlMessage)document.Statements[0]).Signature.Should().Be("title()");
		((ZenUmlAsyncMessage)document.Statements[1]).From.Should().Be("iffy");
	}

	[Test]
	public void LeavesOutTheModifiersAndSkipsATokenNoStatementStartsWith()
	{
		var document = Parse("zenuml\n  x = await A.load()\n  )\n  B->C: y\n");

		((ZenUmlMessage)document.Statements[0]).To.Should().Be("A");
		((ZenUmlAsyncMessage)document.Statements[1]).From.Should().Be("B");
	}

	// mermaid.js reads `SomeType a = A.m()` and `A B = x.m()` at the start as a participant and an assignment.
	[Test]
	public void ReadsTheHeadBeforeAnAssignmentAsANameAsMermaidJsDoes()
	{
		var typed = Parse("zenuml\n  SomeType a = A.m()\n");
		var named = Parse("zenuml\n  A B = x.m()\n");

		((ZenUmlParticipant)typed.Declarations.Single()).Name.Should().Be("SomeType");
		((ZenUmlMessage)typed.Statements.Single()).Assignment!.Assignee.Should().Be("a");
		((ZenUmlParticipant)named.Declarations.Single()).Name.Should().Be("A");
		((ZenUmlMessage)named.Statements.Single()).Assignment!.Assignee.Should().Be("B");
	}

	[Test]
	public void ReadsAReturnWithoutAnExpressionAndTheNextMessageAsOneReturnAsMermaidJsDoes()
	{
		var document = Parse("zenuml\n  return\n  A.m()\n");

		((ZenUmlReturn)document.Statements.Single()).Expression.Should().Be("A.m()");
	}

	[Test]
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
	[Test]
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
	[Test]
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
	[Test]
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

	[Test]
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
	[Test]
	public void RefusesAnEmptySenderReceiverOrStarterAsMermaidJsDoes()
	{
		foreach (var source in new[] { "zenuml\n  \"\".m()", "zenuml\n  A->\"\": x", "zenuml\n  @Starter(\"\")\n  A.m()", "zenuml\n  \"\" --> A: x", "zenuml\"\"-->||\n    ==" })
		{
			Mermaid.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse(source);
			diagnostics.Should().ContainSingle().Which.Message.Should().Be("Participant name is required");
		}
	}

	private static ZenUmlDocument Parse(string source) => (ZenUmlDocument)Mermaid.Default.Parse(source.ReplaceLineEndings("\n"));
}
