using AwesomeAssertions;
using SplashTheMusical.Diagrams.EventModeling;

namespace SplashTheMusical.Tests.Diagrams;

public class EventModelingWriterTests
{
	[Test]
	public void WritesOneStatementPerLine()
	{
		var document = new EventModelingBuilder()
			.TimeFrame("01", EventModelingEntityType.Ui, "CartUI")
			.TimeFrame("02", EventModelingEntityType.Command, "Cart.AddItem")
			.ResetFrame("03", EventModelingEntityType.Evt, "ItemAdded", "02", "01")
			.Data("D", "{\n  price: 1\n}")
			.Build();
		document.Entities.Add("Cart.Item");
		document.Frames[1].DataReference = "D";
		document.Frames[1].DataType = EventModelingDataType.Json;
		document.Frames[1].DataInline = "{ a: #35; }";
		document.Notes.Add(new EventModelingNote { Frame = "02", DataType = EventModelingDataType.Md, Block = "{\n# head\n}" });
		var gwt = new EventModelingGwt { Frame = "03" };
		gwt.Given.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Evt, Entity = "A" });
		gwt.When.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Cmd, Entity = "B" });
		gwt.Then.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Event, Entity = "C" });
		document.Gwts.Add(gwt);

		var text = Mermaid.Default.Write(document);

		text.Should().Be("""
			eventmodeling
			    entity Cart.Item
			    tf 01 ui CartUI
			    tf 02 command Cart.AddItem [[D]] `json` { a: #35; }
			    rf 03 evt ItemAdded ->> 02 ->> 01
			    data D {
			  price: 1
			}
			    note 02 `md` {
			# head
			}
			    gwt 03
			        given
			            evt A
			        when
			            cmd B
			        then
			            event C

			""".Replace("\r\n", "\n", StringComparison.Ordinal));
		Mermaid.Default.Write(Mermaid.Default.Parse(text)).Should().Be(text);
	}

	[Test]
	public void LeavesOutAnEmptyWhen()
	{
		var document = new EventModelingDocument();
		var gwt = new EventModelingGwt { Frame = "1" };
		gwt.Given.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Ui, Entity = "A" });
		gwt.Then.Add(new EventModelingGwtStatement { EntityType = EventModelingEntityType.Ui, Entity = "B" });
		document.Gwts.Add(gwt);

		Mermaid.Default.Write(document).Should().Be("eventmodeling\n    gwt 1\n        given\n            ui A\n        then\n            ui B\n");
	}

	[Test]
	[Arguments("1234", "A", null)]
	[Arguments("a", "A", null)]
	[Arguments("01", "tf", null)]
	[Arguments("01", "Cart.event", null)]
	[Arguments("01", "A B", null)]
	[Arguments("01", "A", "{ x")]
	[Arguments("01", "A", "x")]
	[Arguments("01", "A", "{ x }\n{ y }")]
	[Arguments("01", "A", "{ x } y")]
	[Arguments("01", "A", "\"x\" %%{init: {}}%%")]
	[Arguments("01", "A", "{ ﬂ°35¶ß }")]
	public void RefusesAFrameThatDoesNotReadBack(string name, string entity, string? inline)
	{
		var document = new EventModelingBuilder().TimeFrame(name, EventModelingEntityType.Ui, entity).Build();
		document.Frames[0].DataInline = inline;

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[Test]
	[Arguments("{ x }")]
	[Arguments("{\nx")]
	[Arguments("{\na\n}\nb")]
	[Arguments("x\n}")]
	public void RefusesABlockThatDoesNotReadBack(string block)
	{
		var document = new EventModelingBuilder().Data("D", block).Build();

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[Test]
	public void RefusesADataTypeWithoutInlineData()
	{
		var document = new EventModelingBuilder().TimeFrame("01", EventModelingEntityType.Ui, "A").Build();
		document.Frames[0].DataType = EventModelingDataType.Json;

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[Test]
	public void RefusesTwoFramesOfOneName()
	{
		var document = new EventModelingBuilder()
			.TimeFrame("01", EventModelingEntityType.Ui, "A")
			.TimeFrame("01", EventModelingEntityType.Cmd, "B")
			.Build();

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}

	[Test]
	public void RefusesAccessibility()
	{
		var document = new EventModelingBuilder().Build();
		document.AccessibilityTitle = "a";

		Throws<ArgumentException>(() => Mermaid.Default.Write(document));
	}
}
