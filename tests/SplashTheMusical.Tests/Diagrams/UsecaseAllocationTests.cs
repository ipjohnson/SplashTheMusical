using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Usecase;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The use case parser rents its text, tokens and lists from the array pool, interns each id once, and checks the
/// statements as <c>usecaseModelBuilder.ts</c> does over pooled arrays, so a parse allocates only the document it
/// returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/> holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class UsecaseAllocationTests
{
	private const string Source = """
		usecase-beta
		  accTitle: Shop
		  actor User("A user")@{ type: hollow } <<Person>>:::ext
		  systemBoundary S["Shop"]
		    Pay[Pay bill]
		  end
		  json D @ {"a": [1, {"b": "c"}]}
		  User e1@-- "buys" --> Pay
		  note for Pay "note"
		  classDef ext fill:red, stroke:#333
		  e1@{ animate: true }
		""";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("usecase", 0, ResourceLimits.Default, []);
		UsecaseDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = UsecaseParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((UsecaseDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static UsecaseDocument Model()
	{
		var user = Copy("User");
		var pay = Copy("Pay");
		var e1 = Copy("e1");
		var ext = Copy("ext");
		var document = new UsecaseDocument { AccessibilityTitle = Copy("Shop") };

		var actor = new UsecaseNode { Id = user, Label = new UsecaseText(Copy("A user")) };
		actor.Metadata = List<UsecaseProperty>([new UsecaseProperty(Copy("type"), Copy("hollow"))]);
		actor.Stereotype = Copy("Person");
		Add(actor.Classes, ext);
		var actors = new UsecaseActorStatement { Relation = null };
		Add(actors.Actors, actor);

		var boundary = new UsecaseBoundaryStatement { Boundary = new UsecaseNode { Id = Copy("S"), Label = new UsecaseText(Copy("Shop")), Square = true } };
		Add<UsecaseStatement>(boundary.Children, new UsecaseNodeStatement { Node = new UsecaseNode { Id = pay, Label = new UsecaseText(Copy("Pay bill")), Square = true } });

		var json = new UsecaseJsonStatement { Id = Copy("D"), Json = Copy("{\"a\": [1, {\"b\": \"c\"}]}") };

		var relation = new UsecaseRelation { Id = e1, Label = new UsecaseText(Copy("buys")), Target = new UsecaseNode { Id = pay } };
		var association = new UsecaseNodeStatement { Node = new UsecaseNode { Id = user }, Relation = relation };

		var note = new UsecaseNoteStatement { Target = pay, Text = new UsecaseText(Copy("note")) };

		var classDef = new UsecaseClassDefStatement();
		Add(classDef.Names, ext);
		Add(classDef.Styles, Copy("fill:red"), Copy("stroke:#333"));

		var metadata = new UsecaseMetadataStatement { Id = e1 };
		Add(metadata.Properties, new UsecaseProperty(Copy("animate"), true));

		Add(document.Statements, actors, boundary, json, association, note, classDef, metadata);
		return document;
	}

	/// <summary>Adds the items from a span, as the parser adds them from its pooled lists.</summary>
	private static void Add<T>(List<T> list, params ReadOnlySpan<T> items) => list.AddRange(items);

	private static List<T> List<T>(ReadOnlySpan<T> items)
	{
		var list = new List<T>(items.Length);
		list.AddRange(items);
		return list;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
