using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Er;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The ER parser rents its text, tokens and tables from the array pool, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class ErAllocationTests
{
	private const string Source = "erDiagram\n  CUSTOMER ||--o{ ORDER : places\n  ORDER {\n    int id PK\n  }\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("er", 0, ResourceLimits.Default, []);
		ErDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = ErParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((ErDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	[VerifyTest]
	public void CommentsThatAreNoAnnotationsAllocateNothing()
	{
		const string Commented = "%% a comment\nerDiagram\n  CUSTOMER ||--o{ ORDER : places\n  %% @2 is no word\n  ORDER {\n    %% mail ada@example.org\n    int id PK\n  }\n";
		var context = new DiagramParseContext("er", 0, ResourceLimits.Default, []);
		var commented = new DiagramParseContext("er", Commented.IndexOf("erDiagram", StringComparison.Ordinal), ResourceLimits.Default, []);

		var without = Allocations.Measure(() => Sink = ErParser.Parse(Source, context));
		var with = Allocations.Measure(() => Sink = ErParser.Parse(Commented, commented));

		commented.Diagnostics.Should().BeEmpty();
		with.Should().Be(without);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static ErDocument Model()
	{
		var customer = Copy("CUSTOMER");
		var order = Copy("ORDER");
		var attribute = new ErAttribute(Copy("int"), Copy("id"));
		attribute.Keys.Add(Copy("PK"));
		var attributes = new List<ErAttribute>();
		attributes.Add(attribute);
		var document = new ErDocument();
		ReadOnlySpan<ErStatement> statements =
		[
			new ErRelationship(customer, order, Copy("places")) { CardinalityB = ErCardinality.ZeroOrMore },
			new ErEntity(order) { Attributes = attributes },
		];
		document.Statements.AddRange(statements);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
