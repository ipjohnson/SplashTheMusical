using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The ZenUML parser rents its text, tokens and lists from the array pool and interns names, so a parse allocates only
/// the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the
/// parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class ZenUmlAllocationTests
{
	private const string Source = "zenuml\n  title Demo\n  @Actor A\n  group G { B }\n  // c\n  x = A.m(1) {\n    B->A: hi\n    return x\n  }\n  if(ok) {\n    new C()\n  } else {\n    A->B.n()\n  }\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("zenuml", 0, ResourceLimits.Default, []);
		ZenUmlDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = ZenUmlParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((ZenUmlDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static ZenUmlDocument Model()
	{
		var a = Copy("A");
		var b = Copy("B");
		var document = new ZenUmlDocument { DiagramTitle = Copy("Demo") };
		ReadOnlySpan<ZenUmlDeclaration> declarations =
		[
			new ZenUmlParticipant(a) { Type = Copy("Actor") },
			new ZenUmlGroup { Name = Copy("G"), Participants = ListOf(new ZenUmlParticipant(b)) },
		];
		ReadOnlySpan<ZenUmlStatement> statements =
		[
			new ZenUmlMessage
			{
				Comment = Copy(" c"),
				Assignment = new ZenUmlAssignment(Copy("x")),
				To = a,
				Signature = Copy("m(1)"),
				Statements = ListOf<ZenUmlStatement>(
					new ZenUmlAsyncMessage { From = b, To = a, Content = Copy(" hi") },
					new ZenUmlReturn { Expression = Copy("x") }),
			},
			new ZenUmlAlt
			{
				Condition = Copy("ok"),
				Statements = ListOf<ZenUmlStatement>(new ZenUmlCreation { Constructor = Copy("C"), Parameters = "" }),
				ElseIfs = ListOf<ZenUmlBranch>(),
				Else = new ZenUmlBranch { Statements = ListOf<ZenUmlStatement>(new ZenUmlMessage { From = a, To = b, Signature = Copy("n()") }) },
			},
		];
		document.Declarations.AddRange(declarations);
		document.Statements.AddRange(statements);
		return document;
	}

	private static List<T> ListOf<T>(params ReadOnlySpan<T> items)
	{
		var list = new List<T>(items.Length);
		list.AddRange(items);
		return list;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
