using AwesomeAssertions;
using SplashTheMusical.Diagrams.EventModeling;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>@mermaid-js/parser</c> 2.0.1's <c>parse("eventmodeling", ...)</c>, the parser of mermaid 12.3.0, and
/// of the db's <c>setAst</c>.
/// </summary>
public class EventModelingParserTests
{
	[Test]
	[Arguments("eventmodeling")]
	[Arguments("eventmodeling tf 01 ui A")]
	[Arguments("eventmodeling%%x\ntf 01 ui A")]
	[Arguments("eventmodeling\ntf 01ui A")]
	[Arguments("eventmodeling\ntf 01 ui A.b.c")]
	[Arguments("eventmodeling\ntf 01 ui A . b")]
	[Arguments("eventmodeling\ntf 01 ui a1._b")]
	[Arguments("eventmodeling\ntf 01 ui eventmodeling.x")]
	[Arguments("eventmodeling\ntf 01 ui A->>02")]
	[Arguments("eventmodeling\ntf 001 ui A ->> 1")]
	[Arguments("eventmodeling\ntf 01 ui A\ntf 02 evt B ->> 01 ->> 07 [[Nope]]")]
	[Arguments("eventmodeling\ntf 01 ui A ` json ` {x}")]
	[Arguments("eventmodeling\ntf 01 ui A { a } b }")]
	[Arguments("eventmodeling\ntf 01 ui A \"x\" y \"")]
	[Arguments("eventmodeling\ntf 01 ui A 'x'")]
	[Arguments("eventmodeling\ntf 01 ui A {}")]
	[Arguments("eventmodeling\ntf 01 ui A [[ D ]] \"x\"")]
	[Arguments("eventmodeling\ntf 01 ui A { x } %% c")]
	[Arguments("eventmodeling\n\ntf 01 ui A // c\n/* x */ tf 02 cmd B %% x")]
	[Arguments("eventmodeling\ngwt 01 given ui A when evt C then cmd B")]
	[Arguments("eventmodeling\nnote 01 {\n x\n}\ndata D `md` {\n}")]
	[Arguments("eventmodeling\ndata D {  \r\n a\r\n}\r\ntf 01 ui A")]
	[Arguments("eventmodeling\ndata D {\n%% x\n  }\n}")]
	[Arguments("eventmodeling\ndata D {\n}\nfoo\n}\n")]
	[Arguments("eventmodeling\nentity A.b\nentity A.b")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Verify(Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	[Arguments("eventmodeling\ntitle Hello world\ntf 01 ui A")]
	[Arguments("eventmodeling\naccTitle: x\ntf 01 ui A")]
	[Arguments("eventmodeling\naccDescr: y\ntf 01 ui A")]
	[Arguments("eventmodeling\ntf 1234 ui A")]
	[Arguments("eventmodeling\ntf 01 ui A {\n}")]
	[Arguments("eventmodeling\ntf 01 ui A { x }\n{ y }")]
	[Arguments("eventmodeling\ntf01 ui A")]
	[Arguments("eventmodeling\ntf 01 uiA")]
	[Arguments("eventmodeling\ntf 01 ui tf")]
	[Arguments("eventmodeling\ntf 01 ui A.tf")]
	[Arguments("eventmodeling\ntf 01 ui eventmodeling")]
	[Arguments("eventmodeling\ntf 01 ui text")]
	[Arguments("eventmodeling\ntf 01 ui A `jsonx` {x}")]
	[Arguments("eventmodeling\ntf 01 ui A `json`")]
	[Arguments("eventmodeling\ntf 01 ui A /* x")]
	[Arguments("eventmodeling\ndata D {\n}}")]
	[Arguments("eventmodeling\ndata D {\n}x")]
	[Arguments("eventmodeling\ngwt 01 given ui A then cmd B when evt C")]
	[Arguments("eventmodeling\ngwt 01 then cmd B")]
	[Arguments("eventmodeling\ntf 01 ui A\ntf 01 cmd B")]
	[Arguments("eventmodeling\n        tf 01 ui UI\n        %% This comment occupies a source line.\n        rf 01 evt Event")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Verify(!Mermaid.Default.TryParse(source, out _, out _));

	[Test]
	public void ReadsTheStatementsAsWritten()
	{
		var document = Parse("eventmodeling\n  entity Cart . Item\n  tf 01 ui CartUI\n  rf 02 command AddItem ->> 01 ->> 09 [[D]] `json` { a: #35; }\n  data D `md` {\n  x\n}\n  note 02 {\n#quot;\n}\n  gwt 02\n    given evt A evt B\n    then cmd C\n");

		document.Entities.Should().Equal("Cart.Item");
		document.Frames.Select(f => (f.Kind, f.Name, f.EntityType, f.EntityIdentifier, string.Join('|', f.SourceFrames), f.DataReference, f.DataType, f.DataInline)).Should().Equal(
			(EventModelingFrameKind.TimeFrame, "01", EventModelingEntityType.Ui, "CartUI", "", (string?)null, (EventModelingDataType?)null, (string?)null),
			(EventModelingFrameKind.ResetFrame, "02", EventModelingEntityType.Command, "AddItem", "01|09", "D", EventModelingDataType.Json, "{ a: #35; }"));
		document.Data.Select(d => (d.Name, d.DataType, d.Block)).Should().Equal(("D", (EventModelingDataType?)EventModelingDataType.Md, "{\n  x\n}"));
		document.Notes.Select(n => (n.Frame, n.DataType, n.Block)).Should().Equal(("02", (EventModelingDataType?)null, "{\n#quot;\n}"));
		var gwt = document.Gwts.Should().ContainSingle().Subject;
		Verify(() => gwt.Frame == "02");
		gwt.Given.Select(s => (s.EntityType, s.Entity)).Should().Equal((EventModelingEntityType.Evt, "A"), (EventModelingEntityType.Evt, "B"));
		gwt.When.Should().BeEmpty();
		gwt.Then.Select(s => (s.EntityType, s.Entity)).Should().Equal((EventModelingEntityType.Cmd, "C"));
	}

	[Test]
	public void ReportsADuplicateFrameAsTheDbDoes()
	{
		Verify(!Mermaid.Default.TryParse("eventmodeling\ntf 01 ui A\ntf 02 cmd B\nrf 01 evt C", out _, out var diagnostics));

		diagnostics.Should().ContainSingle().Which.Message.Should().Be("Duplicate event modeling frame ID \"01\" on line 4");
	}

	[Test]
	public void ReportsAParseErrorWithItsPlace()
	{
		Verify(!Mermaid.Default.TryParse("eventmodeling\ntitle a", out _, out var diagnostics));

		diagnostics.Should().ContainSingle().Which.Message.Should().Be("Parsing failed:  Parse error on line 2, column 1: Expecting end of file but found `title`.");
	}

	[Test]
	[Arguments("eventmodeling\ntf 01 ui A { a \t b }", true)]
	[Arguments("eventmodeling\ntf 01 ui A { a <br>\t<br> b }", true)]
	[Arguments("eventmodeling\ntf 01 ui A [[D]]\ndata D {  \n  x\n}", true)]
	[Arguments("eventmodeling\ntf 01 ui A [[D]]\ndata D {\n a<br>\t\n}", true)]
	[Arguments("eventmodeling\ntf 01 ui A [[D]] { x }\ndata D {\n a \n b\n}", true)]
	[Arguments("eventmodeling\ntf 01 ui A { a \t<br> b }", false)]
	[Arguments("eventmodeling\ntf 01 ui A { a \t}\ntf 02 ui B \"x \t y\"", false)]
	[Arguments("eventmodeling\ntf 01 ui A [[D]]\ndata D {\n a\n}\ndata D {\n \t \n}", false)]
	[Arguments("eventmodeling\ntf 01 ui A [[D]]\ndata D {\n a\n\n b\n}", false)]
	public void RefusesToDrawTheDataTextMermaidJsCannotMeasure(string source, bool refused)
	{
		var render = () => Mermaid.Default.RenderSvg(source);

		if (refused)
		{
			render.Should().Throw<MermaidParseException>().Which.Diagnostics.Should().ContainSingle().Which.Message.Should().Be("svg element not in render tree");
		}
		else
		{
			render.Should().Throw<NotSupportedException>().WithMessage("STM parses and writes the eventmodeling diagram but does not draw it yet.");
		}
	}

	[Test]
	public void ComputesTheDbsLanesAndRelations()
	{
		var document = Parse("eventmodeling\ntf 01 ui A\ntf 02 cmd Cart.B\ntf 03 evt Cart.C\ntf 04 evt Cart.D\nrf 05 rmo E\ntf 06 ui F ->> 07 ->> 05 ->> 01\ntf 07 evt G\n");

		var state = EventModelingState.Of(document);

		state.Lanes.Select(l => (l.Index, l.Label)).Should().Equal((0, "UI/Automation"), (100, "Command/Read Model"), (101, "C/RM: Cart"), (200, "Events"), (201, "Stream: Cart"), (202, "Stream: Cart"));
		state.BoxLanes.Should().Equal(0, 101, 201, 202, 100, 0, 200);
		state.Relations.Select(r => (r.Source, r.Target)).Should().Equal((0, 1), (1, 2), (2, 3), (0, 5), (4, 5), (5, 6));
	}

	private static EventModelingDocument Parse(string source) => (EventModelingDocument)Mermaid.Default.Parse(source);
}
