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
	public void ReadsTheControlsImgsAndIconsWithTheirAttributes()
	{
		var document = Parse("""
			mockup
			body:
			  - input: { placeholder: Name }
			  - input: { type: checkbox, checked: true }
			  - input: { type: radio, checked: false }
			  - select: { value: Weekly }
			  - textarea: { value: Notes, placeholder: More }
			  - img: { alt: Logo }
			  - icon: mdi:magnify
			  - icon: { name: mdi:plus, class: big }
			""");

		document.Body.Select(e => (e.Tag, e.Type, e.Checked, e.IsToggle)).Should().Equal(
		[
			("input", null, false, false), ("input", "checkbox", true, true), ("input", "radio", false, true), ("select", null, false, false),
			("textarea", null, false, false), ("img", null, false, false), ("icon", null, false, false), ("icon", null, false, false),
		]);
		document.Body.Select(e => (e.Value, e.Placeholder, e.Alt, e.Name)).Should().Equal(
		[
			(null, "Name", null, null), (null, null, null, null), (null, null, null, null), ("Weekly", null, null, null),
			("Notes", "More", null, null), (null, null, "Logo", null), (null, null, null, "mdi:magnify"), (null, null, null, "mdi:plus"),
		]);
		document.Body.TrueForAll(e => e.Text is null).Should().BeTrue();
	}

	[VerifyTest]
	[Row("header")]
	[Row("nav")]
	[Row("main")]
	[Row("section")]
	[Row("aside")]
	[Row("footer")]
	[Row("article")]
	[Row("label")]
	[Row("span")]
	[Row("a")]
	[Row("strong")]
	[Row("em")]
	[Row("small")]
	[Row("h4")]
	[Row("h5")]
	[Row("h6")]
	public void ASemanticTagIsABox(string tag)
	{
		var document = Parse($"mockup\nbody:\n  - {tag}.x: Text\n  - {tag}:\n      - p: Child\n");

		document.Body[0].Tag.Should().Be(tag);
		document.Body[0].Text.Should().Be("Text");
		document.Body[1].Children.Should().HaveCount(1);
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
	public void ATextThatYamlNeedsQuotedIsReadWhenItIsQuoted()
	{
		var document = Parse("""
			mockup
			body:
			  - p: "Due: tomorrow"
			  - p: "[x] done"
			  - p: '"Hi" she said'
			  - p: "Note #1"
			  - p: a:b
			""");

		document.Body.Select(e => e.Text).Should().Equal(["Due: tomorrow", "[x] done", "\"Hi\" she said", "Note #1", "a:b"]);
	}

	[VerifyTest]
	public void StatesAreNamedAndAnElementNamesTheOnesItIsDrawnIn()
	{
		var document = Parse("""
			mockup
			body:
			  - p: { text: one, in: In Review }
			  - p: { text: two, in: [Empty, In Review] }
			  - p: three
			states: [Empty, In Review]
			""");

		document.States.Select(s => (s.Name, s.Slug, s.Class)).Should().Equal([("Empty", "empty", "state-empty"), ("In Review", "in-review", "state-in-review")]);
		document.Body.Select(e => e.In is null ? null : string.Join(' ', e.In)).Should().Equal(["in-review", "empty in-review", null]);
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
	[Row("mockup\nbody:\n  - detials: x\n", 3, 5, "UnknownTag", "'detials' is not a tag. The tags are div, p, h1, h2, h3, h4, h5, h6, button, input, select, textarea, img, icon, hr, table, tr, th, td, header, nav, main, section, aside, footer, article, label, span, a, strong, em, small, ul, ol and li.")]
	[Row("mockup\nbody:\n  - p: x\nfoo: 1\n", 4, 1, "UnknownKey", "'foo' is not a key of a mockup. The keys are body, style, preset, canvas, states, data, components and use.")]
	[Row("mockup\nbody:\n  - p: { bold: yes }\n", 3, 10, "UnknownAttribute", null)]
	[Row("mockup\nbody:\n  - p#a: x\n  - p#a: y\n", 4, 6, "DuplicateId", "The id 'a' is used twice. An id names one element, so use a class for several.")]
	[Row("mockup\nbody:\n  - div.a#b: x\n", 3, 10, "InvalidElement", null)]
	[Row("mockup\nbody:\n  - hr: x\n", 3, 9, "InvalidElement", "'hr' holds no text and no children.")]
	[Row("mockup\nbody:\n  - table:\n", 3, 5, "NotBuilt", null)]
	[Row("mockup\nbody:\n  - input: Name\n", 3, 12, "InvalidElement", "'input' holds no text and no children. It shows its value or its placeholder, such as '- input: { placeholder: Name }'.")]
	[Row("mockup\nbody:\n  - img:\n      - p: x\n", 4, 7, "InvalidElement", "'img' holds no text and no children. It shows its alt, such as '- img: { alt: Logo }'.")]
	[Row("mockup\nbody:\n  - select: { text: x }\n", 3, 15, "InvalidElement", "'select' holds no text and no children. It shows its value or its placeholder, such as '- select: { placeholder: Name }'.")]
	[Row("mockup\nbody:\n  - p: { value: x }\n", 3, 10, "InvalidElement", "'value' is an attribute of input, select and textarea, and not of 'p'.")]
	[Row("mockup\nbody:\n  - select: { type: radio }\n", 3, 15, "InvalidElement", "'type' is an attribute of input, and not of 'select'.")]
	[Row("mockup\nbody:\n  - img: { name: x }\n", 3, 12, "InvalidElement", "'name' is an attribute of icon, and not of 'img'.")]
	[Row("mockup\nbody:\n  - icon: { alt: x }\n", 3, 13, "InvalidElement", "'alt' is an attribute of img, and not of 'icon'.")]
	[Row("mockup\nbody:\n  - input: { type: email }\n", 3, 20, "InvalidValue", "'email' is not an input's type. The types are text, checkbox and radio.")]
	[Row("mockup\nbody:\n  - input: { type: checkbox, checked: yes }\n", 3, 39, "InvalidValue", "'checked' is true or false.")]
	[Row("mockup\nbody:\n  - input: { checked: true }\n", 3, 14, "InvalidElement", "'checked' is for an input of type checkbox or radio, such as '- input: { type: checkbox, checked: true }'.")]
	[Row("mockup\nbody:\n  - input: { type: radio, placeholder: Daily }\n", 3, 27, "InvalidElement", "An input of type radio shows no text. Put its label in an element beside it, such as '- p: Remember me'.")]
	[Row("mockup\nbody:\n  - icon:\n", 3, 5, "InvalidElement", "An icon needs its name, such as '- icon: search' or '- icon: { name: search }'.")]
	[Row("mockup\nbody:\n  - icon: { class: big }\n", 3, 5, "InvalidElement", null)]
	[Row("mockup\nstyle: |\n  input[type=email] { color: red }\nbody:\n  - p: x\n", 3, 3, "UnknownSelector", "'[type=email]' is not supported. An attribute selector is [type=text], [type=checkbox], [type=radio] or [checked].")]
	[Row("mockup\nbody:\n  - li: x\n", 3, 5, "NotBuilt", "The tag 'li' is not built yet. This version draws div, p, h1, h2, h3, h4, h5, h6, button, input, select, textarea, img, icon, hr, header, nav, main, section, aside, footer, article, label, span, a, strong, em and small.")]
	[Row("mockup\nbody:\n  - PlanCard: x\n", 3, 5, "NotBuilt", "'PlanCard' is a component's name, and components are not built yet.")]
	[Row("mockup\ncomponents: {}\nbody:\n  - p: x\n", 2, 1, "NotBuilt", null)]
	[Row("mockup\nstates: [A, B]\nbody:\n  - p: { text: x, in: C }\n", 4, 23, "UnknownState", "'C' is not a state. The states are A and B.")]
	[Row("mockup\nbody:\n  - p: { text: x, in: [A] }\nstates: [B]\n", 3, 24, "UnknownState", "'A' is not a state. The states are B.")]
	[Row("mockup\nbody:\n  - p: { text: x, in: A }\n", 3, 23, "UnknownState", "'A' is not a state. The source has no states. List them in 'states', such as 'states: [Empty, List]'.")]
	[Row("mockup\nstates: [A]\nstyle: |\n  p { color: red }\n  .state-b p, .x:not(.state-c) { color: red }\nbody:\n  - p: x\n", 5, 3, "UnknownState", "The class '.state-b' names no state. The states are A.")]
	[Row("mockup\nstates: [In Review, in-review]\nbody:\n  - p: x\n", 2, 21, "InvalidValue", "The states 'In Review' and 'in-review' give the same class, state-in-review. Rename one.")]
	[Row("mockup\nstates: Empty\nbody:\n  - p: x\n", 2, 9, "InvalidValue", null)]
	[Row("mockup\npreset: shiny\nbody:\n  - p: x\n", 2, 9, "UnknownPreset", "'shiny' is not a preset. The presets are wireframe, clean and none.")]
	[Row("mockup\ncanvas: { width: wide }\nbody:\n  - p: x\n", 2, 18, "InvalidValue", "The canvas's width is a number of pixels above 0, such as 720.")]
	[Row("mockup\nstyle: |\n  .a { display: grid }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'display: grid' is not supported. A box is a flex container: use display: flex, or a table.")]
	[Row("mockup\nstyle: |\n  .a { color: red }\n  .b:hover { color: red }\nbody:\n  - p: x\n", 4, 3, "UnknownSelector", null)]
	[Row("mockup\nstyle: \".a { float: left }\"\nbody:\n  - p: x\n", 2, 14, "UnknownProperty", "'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.")]
	[Row("mockup\nstyle: |\n  @media print { .a { color: red } }\nbody:\n  - p: x\n", 3, 3, "UnknownSelector", null)]
	[Row("mockup\nstyle: |\n  .a { color: red !important }\nbody:\n  - p: x\n", 3, 15, "InvalidValue", null)]
	[Row("mockup\nstyle: |\n  .a { vertical-align: top }\nbody:\n  - p: x\n", 3, 8, "NotBuilt", "'vertical-align' is not built yet.")]
	[Row("mockup\nstyle: |\n  .a { position: fixed }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'position: fixed' is not supported. position is static, relative or absolute. fixed and sticky are not supported.")]
	[Row("mockup\nbody:\n  - p: { text: x, style: \"width: 2em\" }\n", 3, 27, "InvalidValue", null)]
	[Row("mockup\nbody:\n  - p: [unclosed\n", 3, 0, "Yaml", null)]
	[Row("mockup\nbody:\n  - p: Due: tomorrow\n", 3, 8, "Yaml", "The text 'Due: tomorrow' has ': ' in it, which YAML reads as a key and its value, so it needs quotes. Write \"Due: tomorrow\".")]
	[Row("mockup\nbody:\n  - p:\n      text: Ends:\n  - p: x\n", 4, 13, "Yaml", "The text 'Ends:' ends in ':', which YAML reads as a key, so it needs quotes. Write \"Ends:\".")]
	[Row("mockup\nbody:\n  - div:\n      - label.done: [x] done  # a comment\n", 4, 21, "Yaml", "The text '[x] done' starts with '[', which YAML reads as the start of a list, so it needs quotes. Write \"[x] done\".")]
	[Row("mockup\nbody:\n  - p: - one\n", 3, 8, "Yaml", "The text '- one' starts with '- ', which YAML reads as a list's item, so it needs quotes. Write \"- one\".")]
	[Row("mockup\nbody:\n  - p: *bold*\n", 3, 8, "Yaml", "The text '*bold*' starts with '*', which YAML reads as an alias, so it needs quotes. Write \"*bold*\".")]
	[Row("mockup\nbody:\n  - p: @mention\n", 3, 8, "Yaml", "The text '@mention' starts with '@', which YAML keeps for itself, so it needs quotes. Write \"@mention\".")]
	[Row("mockup\nbody:\n  - p: | piped\n", 3, 8, "Yaml", "The text '| piped' starts with '|', which YAML reads as the start of a block of text, so it needs quotes. Write \"| piped\".")]
	[Row("mockup\nbody:\n  - p: \"Hi\" she said\n", 3, 8, "Yaml", "The text '\"Hi\" she said' starts with a quote, which YAML reads as the start of a quoted text, so it needs quotes. Write '\"Hi\" she said'.")]
	[Row("mockup\nbody:\n  - p: { text: x\n", 3, 0, "Yaml", "The flow collection has no closing '}'.")]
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
