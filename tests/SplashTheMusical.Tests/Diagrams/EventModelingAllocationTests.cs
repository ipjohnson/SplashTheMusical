using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.EventModeling;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The event modeling parser rents its text, tokens, values and name tables from the array pool and interns names, so a
/// parse allocates only the document it returns. <see cref="AssemblyReferenceTests.CoreDoesNotReferenceRegularExpressions"/>
/// holds the parser to no Regex.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class EventModelingAllocationTests
{
	// No #name; entity code: FlowchartText.Prepare's ContainsAnyExceptInRange call allocates 96 bytes for each one.
	private const string Source = "eventmodeling\n  entity Cart.Item\n  tf 01 ui CartUI %% c\n  tf 02 cmd Cart . AddItem ->> 01 [[D]] `json` { a: 1 }\n  rf 03 evt ItemAdded ->> 02\n  data D {\n  x\n}\n  note 02 `md` {\n y\n}\n  gwt 02\n    given evt ItemAdded\n    when cmd AddItem\n    then evt ItemAdded\n";

	private static object? Sink;

	[VerifyTest]
	public void ParsingAllocatesOnlyTheModel()
	{
		var context = new DiagramParseContext("eventmodeling", 0, ResourceLimits.Default, []);
		EventModelingDocument? parsed = null;
		var parse = Allocations.Measure(() => parsed = EventModelingParser.Parse(Source, context));
		var model = Allocations.Measure(() => Sink = Model());

		DocumentDump.Lines(parsed!).Should().Equal(DocumentDump.Lines((EventModelingDocument)Sink!));
		context.Diagnostics.Should().BeEmpty();
		parse.Should().Be(model);
	}

	/// <summary>The document <see cref="Source"/> parses to, built with the strings and lists the parser makes.</summary>
	private static EventModelingDocument Model()
	{
		var one = Copy("01");
		var two = Copy("02");
		var data = Copy("D");
		var itemAdded = Copy("ItemAdded");
		var document = new EventModelingDocument();
		document.Entities.Add(Copy("Cart.Item"));
		document.Frames.Add(new EventModelingFrame { Name = one, EntityType = EventModelingEntityType.Ui, EntityIdentifier = Copy("CartUI") });
		var addItem = new EventModelingFrame
		{
			Name = two,
			EntityType = EventModelingEntityType.Cmd,
			EntityIdentifier = Copy("Cart.AddItem"),
			DataReference = data,
			DataType = EventModelingDataType.Json,
			DataInline = Copy("{ a: 1 }"),
		};
		addItem.SourceFrames.Add(one);
		document.Frames.Add(addItem);
		var added = new EventModelingFrame { Kind = EventModelingFrameKind.ResetFrame, Name = Copy("03"), EntityType = EventModelingEntityType.Evt, EntityIdentifier = itemAdded };
		added.SourceFrames.Add(two);
		document.Frames.Add(added);
		document.Data.Add(new EventModelingData { Name = data, Block = Copy("{\n  x\n}") });
		document.Notes.Add(new EventModelingNote { Frame = two, DataType = EventModelingDataType.Md, Block = Copy("{\n y\n}") });
		var gwt = new EventModelingGwt { Frame = two };
		gwt.Given.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Evt, Entity = itemAdded });
		gwt.When.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Cmd, Entity = Copy("AddItem") });
		gwt.Then.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Evt, Entity = itemAdded });
		document.Gwts.Add(gwt);
		return document;
	}

	private static string Copy(string text) => new(text.AsSpan());
}
