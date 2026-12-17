using SplashTheMusical.Mockups;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Mockups;

/// <summary><see cref="MockupParser"/> on the syntax docs/mockup.md gives, and the problems of what it refuses.</summary>
public class MockupParserTests
{
	[VerifyTest]
	public void ReadsTheFourFormsOfAnElementsValue()
	{
		var document = Parse("""
			mockup
			canvas: { width: 720, height: 400 }
			preset: none
			body:
			  - div#main.board.wide:
			      - h2: Backlog
			      - .card: Draft the plan
			  - button: { text: Save, class: primary large, style: "padding: 4px; color: #fff" }
			  - hr:
			  - hr
			""");

		(document.CanvasWidth, document.CanvasHeight, document.Preset).Should().Be((720, 400, "none"));
		document.Body.Select(e => e.Tag).Should().Equal(["div", "button", "hr", "hr"]);
		var board = document.Body[0];
		(board.Id, string.Join(' ', board.Classes), board.Line, board.Column).Should().Be(("main", "board wide", 5, 5));
		board.Children.Select(e => (e.Tag, e.Text, string.Join(' ', e.Classes))).Should().Equal([("h2", "Backlog", ""), ("div", "Draft the plan", "card")]);
		var button = document.Body[1];
		(button.Text, string.Join(' ', button.Classes)).Should().Be(("Save", "primary large"));
		button.Style.Select(d => (d.Property, d.Value)).Should().Equal([("padding", "4px"), ("color", "#fff")]);
	}

	[VerifyTest]
	public void ATextIsShownAsItIsWritten()
	{
		var document = Parse("""
			mockup
			body:
			  - p: 1.50
			  - p: true
			  - p: null
			  - p: ~
			  - p:
			""");

		document.Body.Select(e => e.Text).Should().Equal(["1.50", "true", "null", "~", null]);
	}

	[VerifyTest]
	public void TheFrontMatterIsReadAsForEveryType()
	{
		var document = Parse("---\ntitle: Plans\nconfig:\n  theme: dark\n---\nmockup\nbody:\n  - p: Hello\n");

		document.Title.Should().Be("Plans");
		NotNull(document.FrontMatterConfig);
		document.Body[0].Line.Should().Be(8);
	}

	[VerifyTest]
	public void MermaidDefaultRefusesTheKeyword()
	{
		Mermaid.Default.TryParse("mockup\nbody:\n  - p: Hello\n", out var document, out var diagnostics).Should().BeFalse();

		document.Should().BeNull();
		diagnostics[0].Message.Should().StartWith("No diagram type detected");
	}

	[VerifyTest]
	[Row("mockup\nbody:\n  - detials: x\n", 3, 5, "UnknownTag", "'detials' is not a tag. The tags are div, p, h1, h2, h3, button, input, select, textarea, img, icon, hr, table, tr, th and td.")]
	[Row("mockup\nbody:\n  - p: x\nfoo: 1\n", 4, 1, "UnknownKey", "'foo' is not a key of a mockup. The keys are body, style, preset, canvas, states, data, components and use.")]
	[Row("mockup\nbody:\n  - p: { bold: yes }\n", 3, 10, "UnknownAttribute", null)]
	[Row("mockup\nbody:\n  - p#a: x\n  - p#a: y\n", 4, 6, "DuplicateId", "The id 'a' is used twice. An id names one element, so use a class for several.")]
	[Row("mockup\nbody:\n  - div.a#b: x\n", 3, 10, "InvalidElement", null)]
	[Row("mockup\nbody:\n  - hr: x\n", 3, 9, "InvalidElement", "'hr' holds no text and no children.")]
	[Row("mockup\nbody:\n  - table:\n", 3, 5, "NotBuilt", null)]
	[Row("mockup\nbody:\n  - PlanCard: x\n", 3, 5, "NotBuilt", "'PlanCard' is a component's name, and components are not built yet.")]
	[Row("mockup\nstates: [A, B]\nbody:\n  - p: x\n", 2, 1, "NotBuilt", null)]
	[Row("mockup\npreset: shiny\nbody:\n  - p: x\n", 2, 9, "UnknownPreset", "'shiny' is not a preset. The presets are wireframe and none.")]
	[Row("mockup\ncanvas: { width: wide }\nbody:\n  - p: x\n", 2, 18, "InvalidValue", "The canvas's width is a number of pixels above 0, such as 720.")]
	[Row("mockup\nstyle: |\n  .a { display: grid }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'display: grid' is not supported. A box is a flex container: use display: flex, or a table.")]
	[Row("mockup\nstyle: |\n  .a { color: red }\n  .b:hover { color: red }\nbody:\n  - p: x\n", 4, 3, "UnknownSelector", null)]
	[Row("mockup\nstyle: \".a { float: left }\"\nbody:\n  - p: x\n", 2, 14, "UnknownProperty", "'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.")]
	[Row("mockup\nstyle: |\n  @media print { .a { color: red } }\nbody:\n  - p: x\n", 3, 3, "UnknownSelector", null)]
	[Row("mockup\nstyle: |\n  .a { color: red !important }\nbody:\n  - p: x\n", 3, 15, "InvalidValue", null)]
	[Row("mockup\nstyle: |\n  .a { position: absolute }\nbody:\n  - p: x\n", 3, 8, "NotBuilt", "'position' is not built yet.")]
	[Row("mockup\nbody:\n  - p: { text: x, style: \"width: 2em\" }\n", 3, 27, "InvalidValue", null)]
	[Row("mockup\nbody:\n  - p: [unclosed\n", 3, 0, "Yaml", null)]
	[Row("mockup\n", 2, 1, "Yaml", "A mockup needs the key 'body' with its elements.")]
	public void AProblemHasItsPlaceItsCodeAndWhatToWrite(string source, int line, int column, string code, string? message)
	{
		Mockup.Default.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics[0];
		(problem.Severity, problem.Code, problem.Line).Should().Be((DiagnosticSeverity.Error, code, line));
		if (column > 0)
		{
			problem.Column.Should().Be(column);
		}

		if (message is not null)
		{
			problem.Message.Should().Be(message);
		}
	}

	[VerifyTest]
	public void EveryProblemOfASourceIsReportedAtOnce()
	{
		Mockup.Default.TryParse("mockup\nstyle: |\n  .a { colour: red; float: left }\nbody:\n  - detials: x\n  - p: { colspan: 2 }\n", out _, out var diagnostics);

		diagnostics.Select(d => (d.Line, d.Column, d.Code)).Should().Equal([(3, 8, "UnknownProperty"), (3, 21, "UnknownProperty"), (5, 5, "UnknownTag"), (6, 10, "NotBuilt")]);
	}

	[VerifyTest]
	public void TheTextModeOfTheYamlReaderKeepsPlainScalars()
	{
		var value = YamlReader.Read("a: 1.50\nb: true\nc: ~\nd:\ne: \"quoted\"\nf: [null, 2]\n", [], plainText: true);

		NotNull(value);
		(value["a"]!.String, value["b"]!.String, value["c"]!.String, value["e"]!.String).Should().Be(("1.50", "true", "~", "quoted"));
		value["d"]!.Kind.Should().Be(MermaidValueKind.Null);
		value["f"]!.Items.Select(i => i.String).Should().Equal(["null", "2"]);
	}

	internal static MockupDocument Parse(string source) => (MockupDocument)Mockup.Default.Parse(source);
}
