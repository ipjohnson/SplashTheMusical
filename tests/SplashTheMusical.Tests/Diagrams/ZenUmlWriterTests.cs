using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

public class ZenUmlWriterTests
{
	[VerifyTest]
	public void WritesTheHeadThenOneStatementPerLineWithBlocksIndented()
	{
		var document = new ZenUmlDocument
		{
			DiagramTitle = "Booking",
			Declarations =
			[
				new ZenUmlParticipant("Customer") { Type = "Actor" },
				new ZenUmlParticipant("Web Shop") { Stereotype = "Front", Label = "Shop", Color = "#fff" },
				new ZenUmlGroup { Name = "Backend", Participants = [new ZenUmlParticipant("API"), new ZenUmlParticipant("if")] },
			],
			Starter = new ZenUmlStarter { Name = "Customer" },
			Statements =
			[
				new ZenUmlMessage
				{
					Comment = " reserve first",
					From = "Customer",
					To = "Web Shop",
					Signature = "checkout(cart)",
					Statements =
					[
						new ZenUmlCreation { Assignment = new ZenUmlAssignment("b"), Constructor = "Booking", Parameters = "slot" },
						new ZenUmlAlt
						{
							Condition = "ok",
							Statements = [new ZenUmlAsyncMessage { From = "API", To = "Customer", Content = " fine" }],
							ElseIfs = [new ZenUmlBranch { Condition = "late", Statements = [] }],
							Else = new ZenUmlBranch { Statements = [new ZenUmlReturn { Expression = "\"out\"" }] },
						},
						new ZenUmlTry
						{
							Statements = [new ZenUmlMessage { To = "API", Signature = "go()" }],
							Catches = [new ZenUmlBranch { Condition = "Timeout e", Statements = [] }],
							Finally = [],
						},
					],
				},
				new ZenUmlFragment(ZenUmlFragmentKind.Par) { Statements = [new ZenUmlReturnMessage("API") { To = "Customer", Content = " ok" }] },
				new ZenUmlDivider("== Phase two =="),
				new ZenUmlRef("Login, API"),
			],
		};

		Mermaid.Default.Write(document).Should().Be("""
			zenuml
			  title Booking
			  @Actor Customer
			  <<Front>> "Web Shop" as Shop #fff
			  group Backend { API "if" }
			  @Starter(Customer)
			  // reserve first
			  Customer->"Web Shop".checkout(cart) {
			    b = new Booking(slot)
			    if(ok) {
			      API->Customer: fine
			    } else if(late) {} else {
			      return "out"
			    }
			    try {
			      API.go()
			    } catch(Timeout e) {} finally {}
			  }
			  par {
			    API --> Customer: ok
			  }
			  == Phase two ==
			  ref(Login, API)

			""".ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	public void EndsAStatementTheNextCouldContinueWithASemicolon()
	{
		var document = new ZenUmlDocument
		{
			Statements =
			[
				new ZenUmlMessage { Assignment = new ZenUmlAssignment("x") },
				new ZenUmlMessage { To = "A" },
				new ZenUmlCreation(),
				new ZenUmlReturn(),
				new ZenUmlMessage { To = "B", Signature = "m()" },
			],
		};

		var written = Mermaid.Default.Write(document);

		written.Should().Be("zenuml\n  x = ;\n  A.;\n  new;\n  return;\n  B.m()\n");
		DocumentDump.Lines(Mermaid.Default.Parse(written)).Should().Equal(DocumentDump.Lines(document));
	}

	// No source parses to a message with nothing in it outside the recovery at the end of an unclosed block. A method
	// named "" draws the same self-call with an empty label.
	[VerifyTest]
	public void WritesAMessageWithNothingInItAsAMethodNamedAnEmptyString()
	{
		var document = new ZenUmlDocument
		{
			Statements = [new ZenUmlFragment(ZenUmlFragmentKind.Section) { Statements = [new ZenUmlMessage { Comment = "loop" }, new ZenUmlMessage { Signature = "go" }] }],
		};

		var written = Mermaid.Default.Write(document);

		written.Should().Be("zenuml\n  section {\n    //loop\n    \"\"\n    go\n  }\n");
		Mermaid.Default.Write(Mermaid.Default.Parse(written)).Should().Be(written);
	}

	[VerifyTest]
	public void WritesAStatementWithoutBracesBeforeTheNextBranch()
	{
		var document = new ZenUmlDocument
		{
			Statements = [new ZenUmlAlt { Condition = "x", Else = new ZenUmlBranch { Statements = [new ZenUmlMessage { To = "A", Signature = "m()" }] } }],
		};

		var written = Mermaid.Default.Write(document);

		written.Should().Be("zenuml\n  if(x)\n  else {\n    A.m()\n  }\n");
		DocumentDump.Lines(Mermaid.Default.Parse(written)).Should().Equal(DocumentDump.Lines(document));
	}

	[VerifyTest]
	public void RefusesANameAndTextItCannotWrite()
	{
		var name = new ZenUmlDocument { Declarations = [new ZenUmlParticipant("a\"b")] };
		var content = new ZenUmlDocument { Statements = [new ZenUmlAsyncMessage { To = "A", Content = "a\nb" }] };
		var accessibility = new ZenUmlDocument { AccessibilityTitle = "t" };

		Throws<ArgumentException>(() => Mermaid.Default.Write(name));
		Throws<ArgumentException>(() => Mermaid.Default.Write(content));
		Throws<ArgumentException>(() => Mermaid.Default.Write(accessibility));
	}

	[VerifyTest]
	public void TheBuilderWritesTheCommonCase()
	{
		var document = new ZenUmlBuilder()
			.Title("Checkout")
			.Participant("Customer", type: "Actor")
			.Participant("Shop", label: "Web Shop")
			.Call("Customer", "Shop", "checkout(cart)")
			.Message("Shop", "Customer", "receipt")
			.Return("done")
			.Divider("later")
			.Build();

		var written = Mermaid.Default.Write(document);

		written.Should().Be("zenuml\n  title Checkout\n  @Actor Customer\n  Shop as \"Web Shop\"\n  Customer->Shop.checkout(cart)\n  Shop->Customer: receipt\n  return done\n  == later ==\n");
		DocumentDump.Lines(Mermaid.Default.Parse(written)).Should().Equal(DocumentDump.Lines(document));
	}
}
