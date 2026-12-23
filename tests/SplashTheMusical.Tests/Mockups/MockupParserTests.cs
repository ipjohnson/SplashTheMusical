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
	[Row("ul")]
	[Row("ol")]
	[Row("b")]
	[Row("i")]
	[Row("u")]
	[Row("s")]
	[Row("mark")]
	[Row("kbd")]
	[Row("code")]
	[Row("pre")]
	[Row("blockquote")]
	[Row("figure")]
	[Row("figcaption")]
	[Row("form")]
	[Row("fieldset")]
	[Row("dialog")]
	public void ASemanticTagIsABox(string tag)
	{
		// A list holds items and no text, and an item is a box as div is. A heading's list is the runs of its text.
		var list = tag is "ul" or "ol";
		var heading = tag is "h4" or "h5" or "h6";
		var document = list
			? Parse($"mockup\nbody:\n  - {tag}.x:\n      - li: Text\n  - {tag}:\n      - li:\n          - p: Child\n")
			: Parse($"mockup\nbody:\n  - {tag}.x: Text\n  - {tag}:\n      - {(heading ? "em" : "p")}: Child\n");

		document.Body[0].Tag.Should().Be(tag);
		var (text, parent) = list ? (document.Body[0].Children[0], document.Body[1].Children[0]) : (document.Body[0], document.Body[1]);
		text.Text.Should().Be("Text");
		(heading ? NotNull(parent.Runs).Count : parent.Children.Count).Should().Be(1);
	}

	[VerifyTest]
	public void ReadsTheWidgetTagsWithTheirAttributes()
	{
		var document = Parse("""
			mockup
			body:
			  - fieldset:
			      - legend: Account
			      - select:
			          - option: Free
			          - option: { text: Team, selected: true }
			  - table:
			      - caption: Plans
			      - tr:
			          - td: x
			  - progress: { value: 7, max: 10 }
			  - progress:
			  - details:
			      open: true
			      children:
			        - summary: Advanced
			        - p: More
			  - dialog: { open: true, text: Saved }
			  - dialog: { open: false, text: Closed }
			""");

		var select = document.Body[0].Children[1];
		select.Children.Select(o => (o.Tag, o.Text, o.Selected)).Should().Equal([("option", "Free", false), ("option", "Team", true)]);
		MockupRenderer.ShownText(select).Should().Be("Team");
		document.Body[1].Children[0].Text.Should().Be("Plans");
		(document.Body[2].Value, document.Body[2].Max, document.Body[2].Filled).Should().Be(("7", "10", 0.7));
		document.Body[3].Filled.Should().Be(0);
		(document.Body[4].Open, document.Body[4].Children.Count).Should().Be((true, 2));
		(document.Body[5].Open, document.Body[6].Open).Should().Be((true, false));
	}

	[VerifyTest]
	public void ASelectWithoutASelectedOptionShowsItsFirstAndABarIsFilledUpToItsMax()
	{
		var document = Parse("mockup\nbody:\n  - select:\n      - option: Monthly\n      - option: Yearly\n  - progress: { value: 2 }\n  - progress: { value: 0.25 }\n");

		MockupRenderer.ShownText(document.Body[0]).Should().Be("Monthly");
		(document.Body[1].Filled, document.Body[2].Filled).Should().Be((1, 0.25));
	}

	[VerifyTest]
	[Row("password")]
	[Row("email")]
	[Row("search")]
	[Row("url")]
	[Row("tel")]
	[Row("number")]
	[Row("date")]
	public void ATextInputTypeIsAField(string type)
	{
		var document = Parse($"mockup\nstyle: |\n  input[type={type}] {{ width: 240px }}\nbody:\n  - input: {{ type: {type}, value: x }}\n");

		document.Body[0].Type.Should().Be(type);
		document.Body[0].IsToggle.Should().BeFalse();
		MockupRenderer.ShownText(document.Body[0]).Should().Be(type == "password" ? "\u2022" : "x");
	}

	[VerifyTest]
	public void APasswordShowsItsPlaceholderUnmasked()
	{
		var document = Parse("mockup\nbody:\n  - input: { type: password, placeholder: Password }\n  - input: { type: password, value: hunter2 }\n");

		MockupRenderer.ShownText(document.Body[0]).Should().Be("Password");
		MockupRenderer.ShownText(document.Body[1]).Should().Be("\u2022\u2022\u2022\u2022\u2022\u2022\u2022");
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
	[Row("mockup\nbody:\n  - detials: x\n", 3, 5, "UnknownTag", "'detials' is not a tag. The tags are div, p, h1, h2, h3, h4, h5, h6, pre, header, nav, main, section, aside, footer, article, ul, ol, li, label, span, a, strong, em, small, button, input, select, textarea, img, icon, hr, table, tr, th, td, b, i, u, s, mark, kbd, code, blockquote, figure, figcaption, form, thead, tbody, tfoot, fieldset, legend, option, caption, progress, details, summary and dialog.")]
	[Row("mockup\nbody:\n  - p: x\nfoo: 1\n", 4, 1, "UnknownKey", "'foo' is not a key of a mockup. The keys are body, html, style, preset, canvas, states, data, fill, components and use.")]
	[Row("mockup\nbody:\n  - p: { bold: yes }\n", 3, 10, "UnknownAttribute", null)]
	[Row("mockup\nbody:\n  - p#a: x\n  - p#a: y\n", 4, 6, "DuplicateId", "The id 'a' is used twice. An id names one element, so use a class for several.")]
	[Row("mockup\nbody:\n  - div.a#b: x\n", 3, 10, "InvalidElement", null)]
	[Row("mockup\nbody:\n  - hr: x\n", 3, 9, "InvalidElement", "'hr' holds no text and no children.")]
	[Row("mockup\nbody:\n  - td: x\n", 3, 5, "InvalidElement", "A 'td' is a cell of a row, and its parent is the canvas. Put it under a row, such as '- tr:' with '- td: Plan' under it.")]
	[Row("mockup\nbody:\n  - table:\n      - th: x\n", 4, 9, "InvalidElement", "A 'th' is a cell of a row, and its parent is 'table'. Put it under a row, such as '- tr:' with '- th: Plan' under it.")]
	[Row("mockup\nbody:\n  - div:\n      - tr:\n", 4, 9, "InvalidElement", "A 'tr' is a row of a table, and its parent is 'div'. Put it under a table, such as '- table:' with '- tr:' under it.")]
	[Row("mockup\nbody:\n  - table:\n      - div: x\n", 4, 9, "InvalidElement", "A table holds only a 'caption', 'tr' rows and the groups 'thead', 'tbody' and 'tfoot', and 'div' is not one. Put it in a cell, such as '- tr:' with '- td:' under it and the 'div' under that.")]
	[Row("mockup\nbody:\n  - table:\n      - tr:\n          - p: x\n", 5, 13, "InvalidElement", "A row holds only 'th' and 'td' cells, and 'p' is not one. Put it in a cell, such as '- td:' with the 'p' under it.")]
	[Row("mockup\nbody:\n  - table: Plans\n", 3, 5, "InvalidElement", "A 'table' holds no text. Put the text in a cell, such as '- td: Plans'.")]
	[Row("mockup\nbody:\n  - thead:\n      - tr:\n          - th: x\n", 3, 5, "InvalidElement", "A 'thead' groups the rows of a table, and its parent is the canvas. Put it under a table, such as '- table:' with '- thead:' under it.")]
	[Row("mockup\nbody:\n  - table:\n      - tbody:\n          - td: x\n", 5, 13, "InvalidElement", "A 'td' is a cell of a row, and its parent is 'tbody'. Put it under a row, such as '- tr:' with '- td: Plan' under it.")]
	[Row("mockup\nbody:\n  - table:\n      - tbody:\n          - div: x\n", 5, 13, "InvalidElement", "A 'tbody' holds only 'tr' rows, and 'div' is not one. Put it in a cell, such as '- tr:' with '- td:' under it and the 'div' under that.")]
	[Row("mockup\nbody:\n  - table:\n      - tr:\n          - td: x\n      - thead:\n          - tr:\n              - th: x\n", 6, 9, "InvalidElement", "A 'thead' is drawn at the top of its table, so it comes first. Move it above the table's rows and groups.")]
	[Row("mockup\nbody:\n  - table:\n      - tfoot:\n          - tr:\n              - td: x\n      - tr:\n          - td: x\n", 7, 9, "InvalidElement", "A 'tfoot' is drawn at the bottom of its table, so it comes last. Move it below the table's rows and groups.")]
	[Row("mockup\nbody:\n  - table:\n      - tbody: x\n", 4, 9, "InvalidElement", "A 'tbody' holds no text. Put the text in a cell, such as '- td: x'.")]
	[Row("mockup\nbody:\n  - table:\n      - tr:\n          - td: { text: x, rowspan: 2 }\n", 5, 28, "UnknownAttribute", "'rowspan' is not supported. A cell spans one row, so write a cell in each row it would span, and leave the ones under the first empty.")]
	[Row("mockup\nbody:\n  - table:\n      - tr:\n          - td: { text: x, colspan: 0 }\n", 5, 37, "InvalidValue", "'colspan' is a whole number of columns from 1 to 1000, such as 'colspan: 2'.")]
	[Row("mockup\nbody:\n  - p: { text: x, colspan: 2 }\n", 3, 19, "InvalidElement", "'colspan' is an attribute of th and td, and not of 'p'.")]
	[Row("mockup\nstyle: |\n  table { border-collapse: collapse }\nbody:\n  - p: x\n", 3, 11, "UnknownProperty", "'border-collapse' is not supported. A cell's borders are drawn as written with no space between cells, so a ruled table is a bottom border on each cell, such as 'td { border-bottom: 1px solid #ccc }'.")]
	[Row("mockup\nbody:\n  - input: Name\n", 3, 12, "InvalidElement", "'input' holds no text and no children. It shows its value or its placeholder, such as '- input: { placeholder: Name }'.")]
	[Row("mockup\nbody:\n  - img:\n      - p: x\n", 4, 7, "InvalidElement", "'img' holds no text and no children. It shows its alt, such as '- img: { alt: Logo }'.")]
	[Row("mockup\nbody:\n  - select: { text: x }\n", 3, 15, "InvalidElement", "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.")]
	[Row("mockup\nbody:\n  - p: { value: x }\n", 3, 10, "InvalidElement", "'value' is an attribute of input, select, textarea and progress, and not of 'p'.")]
	[Row("mockup\nbody:\n  - select: { type: radio }\n", 3, 15, "InvalidElement", "'type' is an attribute of input, and not of 'select'.")]
	[Row("mockup\nbody:\n  - img: { name: x }\n", 3, 12, "InvalidElement", "'name' is an attribute of icon, and not of 'img'.")]
	[Row("mockup\nbody:\n  - icon: { alt: x }\n", 3, 13, "InvalidElement", "'alt' is an attribute of img, and not of 'icon'.")]
	[Row("mockup\nbody:\n  - input: { type: color }\n", 3, 20, "InvalidValue", "'color' is not an input's type. The types are text, password, email, search, url, tel, number, date, checkbox and radio.")]
	[Row("mockup\nbody:\n  - input: { type: checkbox, checked: yes }\n", 3, 39, "InvalidValue", "'checked' is true or false.")]
	[Row("mockup\nbody:\n  - input: { checked: true }\n", 3, 14, "InvalidElement", "'checked' is for an input of type checkbox or radio, such as '- input: { type: checkbox, checked: true }'.")]
	[Row("mockup\nbody:\n  - input: { type: radio, placeholder: Daily }\n", 3, 27, "InvalidElement", "An input of type radio shows no text. Put its label in an element beside it, such as '- p: Remember me'.")]
	[Row("mockup\nbody:\n  - icon:\n", 3, 5, "InvalidElement", "An icon needs its name, such as '- icon: search' or '- icon: { name: search }'.")]
	[Row("mockup\nbody:\n  - icon: { class: big }\n", 3, 5, "InvalidElement", null)]
	[Row("mockup\nstyle: |\n  input[type=color] { color: red }\nbody:\n  - p: x\n", 3, 3, "UnknownSelector", "'[type=color]' is not supported. An attribute selector is [checked] or [type=...] with an input's type, such as [type=checkbox].")]
	[Row("mockup\nbody:\n  - li: x\n", 3, 5, "InvalidElement", "An 'li' is an item of a list, and its parent is the canvas. Put it under a list, such as '- ul:' with '- li: x' under it.")]
	[Row("mockup\nbody:\n  - div:\n      - li:\n          - p: x\n", 4, 9, "InvalidElement", "An 'li' is an item of a list, and its parent is 'div'. Put it under a list, such as '- ul:' with '- li: Plan' under it.")]
	[Row("mockup\nbody:\n  - ol:\n      - p: x\n", 4, 9, "InvalidElement", "A list holds only 'li' items, and 'p' is not one. Put it in an item, such as '- li:' with the 'p' under it.")]
	[Row("mockup\nbody:\n  - ul: Plans\n", 3, 5, "InvalidElement", "A 'ul' holds no text. Put the text in an item, such as '- li: Plans'.")]
	[Row("mockup\nstyle: |\n  ul { list-style: square }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'list-style: square' is not supported. list-style is disc, decimal or none.")]
	[Row("mockup\nuse: [app]\nbody:\n  - p: x\n", 2, 7, "UnknownLibrary", "'app' is not a library. The libraries are standard.")]
	[Row("mockup\nuse: { app: true }\nbody:\n  - p: x\n", 2, 6, "InvalidValue", "'use' is a list of the names of libraries, such as 'use: [app]'.")]
	[Row("mockup\nuse: [app, app]\nbody:\n  - p: x\n", 2, 12, "InvalidValue", "'use' names the library 'app' twice. Name each library once.")]
	[Row("mockup\nuse: [design/app.mockup]\nbody:\n  - p: x\n", 2, 7, "InvalidValue", "'design/app.mockup' is not a library's name. 'use' names libraries the host gives, such as 'use: [app]', and never a path.")]
	[Row("mockup\nstates: [A, B]\nbody:\n  - p: { text: x, in: C }\n", 4, 23, "UnknownState", "'C' is not a state. The states are A and B.")]
	[Row("mockup\nbody:\n  - p: { text: x, in: [A] }\nstates: [B]\n", 3, 24, "UnknownState", "'A' is not a state. The states are B.")]
	[Row("mockup\nbody:\n  - p: { text: x, in: A }\n", 3, 23, "UnknownState", "'A' is not a state. The source has no states. List them in 'states', such as 'states: [Empty, List]'.")]
	[Row("mockup\nstates: [A]\nstyle: |\n  p { color: red }\n  .state-b p, .x:not(.state-c) { color: red }\nbody:\n  - p: x\n", 5, 3, "UnknownState", "The class '.state-b' names no state. The states are A.")]
	[Row("mockup\nstates: [In Review, in-review]\nbody:\n  - p: x\n", 2, 21, "InvalidValue", "The states 'In Review' and 'in-review' give the same class, state-in-review. Rename one.")]
	[Row("mockup\nstates: Empty\nbody:\n  - p: x\n", 2, 9, "InvalidValue", null)]
	[Row("mockup\npreset: shiny\nbody:\n  - p: x\n", 2, 9, "UnknownPreset", "'shiny' is not a preset. The presets are wireframe, clean and none.")]
	[Row("mockup\ncanvas: { width: wide }\nbody:\n  - p: x\n", 2, 18, "InvalidValue", "The canvas's width is a number of pixels above 0, such as 720.")]
	[Row("mockup\nstyle: |\n  .a { grid-template-columns: repeat(auto-fill, minmax(200px, 1fr)) }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'grid-template-columns: repeat(auto-fill, minmax(200px, 1fr))' is not supported. A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content.")]
	[Row("mockup\nstyle: |\n  .a { grid-template-rows: 1fr 1fr }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'grid-template-rows: 1fr 1fr' is not supported. A grid's columns are lengths, percentages and fr, such as 'repeat(3, 1fr)' or '200px 1fr', and an item spans them with 'grid-column: span 2'. Its rows are as tall as their content.")]
	[Row("mockup\nstyle: |\n  .a { display: inline-grid }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'display: inline-grid' is not supported. display is flex, block, inline-flex, inline-block, grid or none.")]
	[Row("mockup\nstyle: |\n  .a { color: red }\n  .b:focus-within { color: red }\nbody:\n  - p: x\n", 4, 3, "UnknownSelector", null)]
	[Row("mockup\nstyle: |\n  .a { box-shadow: 0 2px 8px #000000; float: left }\nbody:\n  - p: x\n", 3, 39, "UnknownProperty", "'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.")]
	[Row("mockup\nstyle: \".a { float: left }\"\nbody:\n  - p: x\n", 2, 14, "UnknownProperty", "'float' is not supported. A box is a flex container: use flex-direction: row and justify-content.")]
	[Row("mockup\nstyle: |\n  @media print { .a { color: red } }\nbody:\n  - p: x\n", 3, 3, "UnknownSelector", null)]
	[Row("mockup\nstyle: |\n  .a { color: red !important }\nbody:\n  - p: x\n", 3, 15, "InvalidValue", null)]
	[Row("mockup\nstyle: |\n  .a { vertical-align: baseline }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'vertical-align: baseline' is not supported. vertical-align is top, middle or bottom, and places what a cell holds in its row.")]
	[Row("mockup\nstyle: |\n  .a { table-layout: fit }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'table-layout: fit' is not supported. table-layout is auto or fixed.")]
	[Row("mockup\nstyle: |\n  .a { position: fixed }\nbody:\n  - p: x\n", 3, 8, "InvalidValue", "'position: fixed' is not supported. position is static, relative or absolute. fixed and sticky are not supported.")]
	[Row("mockup\nbody:\n  - p: { text: x, style: \"width: 2vw\" }\n", 3, 27, "InvalidValue", null)]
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
	[Row("mockup\n", 2, 1, "Yaml", "A mockup needs the key 'body' with its elements, or 'html' with them as HTML.")]
	[Row("mockup\nbody:\n  - select:\n      - option: a\n      - p: b\n", 5, 9, "InvalidElement", "A select holds only 'option' children, and 'p' is not one. Put it beside the select.")]
	[Row("mockup\nbody:\n  - option: Monthly\n", 3, 5, "InvalidElement", "An 'option' is a choice of a select, and its parent is the canvas. Put it under a select, such as '- select:' with '- option: Monthly' under it.")]
	[Row("mockup\nbody:\n  - select:\n      - option:\n          - p: x\n", 4, 9, "InvalidElement", "An 'option' holds its text alone, which is the value its select shows, such as '- option: Monthly'.")]
	[Row("mockup\nbody:\n  - select:\n      value: Free\n      children:\n        - option: Free\n", 3, 5, "InvalidElement", "A select with options shows the selected one, and this one has a value too. Pick one: drop the value and write 'selected: true' on the option to show, or drop the options.")]
	[Row("mockup\nbody:\n  - select:\n      - option: { text: a, selected: true }\n      - option: { text: b, selected: true }\n", 5, 9, "InvalidElement", "A select shows one option, and a second one is selected. Write 'selected: true' on one option only.")]
	[Row("mockup\nbody:\n  - select: Monthly\n", 3, 13, "InvalidElement", "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.")]
	[Row("mockup\nbody:\n  - p: { text: x, selected: true }\n", 3, 19, "InvalidElement", "'selected' is an attribute of option, and not of 'p'.")]
	[Row("mockup\nbody:\n  - select:\n      - option: { text: a, selected: yes }\n", 4, 38, "InvalidValue", "'selected' is true or false.")]
	[Row("mockup\nbody:\n  - fieldset:\n      - p: x\n      - legend: Account\n", 5, 9, "InvalidElement", "A 'legend' is the title of a fieldset, drawn on its top border, so it is the first child of a fieldset, and its parent is 'fieldset'. Put it first under a fieldset, such as '- fieldset:' with '- legend: Account' under it.")]
	[Row("mockup\nbody:\n  - legend: Account\n", 3, 5, "InvalidElement", "A 'legend' is the title of a fieldset, drawn on its top border, so it is the first child of a fieldset, and its parent is the canvas. Put it first under a fieldset, such as '- fieldset:' with '- legend: Account' under it.")]
	[Row("mockup\nbody:\n  - table:\n      - tr:\n          - td: x\n      - caption: Plans\n", 6, 9, "InvalidElement", "A 'caption' is the title of a table, drawn above its rows, so it is the first child of a table, and its parent is 'table'. Put it first under a table, such as '- table:' with '- caption: Plans' under it.")]
	[Row("mockup\nbody:\n  - div:\n      - summary: More\n", 4, 9, "InvalidElement", "A 'summary' is the line a details shows when it is closed, so it is the first child of a details, and its parent is 'div'. Put it first under a details, such as '- details:' with '- summary: More' under it.")]
	[Row("mockup\nbody:\n  - details:\n      - p: x\n", 3, 5, "InvalidElement", "A details needs a 'summary' as its first child, the line it shows when it is closed, such as '- summary: Advanced'. What it shows when it is open comes after.")]
	[Row("mockup\nbody:\n  - details: More\n", 3, 5, "InvalidElement", "A details needs a 'summary' as its first child, the line it shows when it is closed, such as '- summary: Advanced'. What it shows when it is open comes after.")]
	[Row("mockup\nbody:\n  - p: { text: x, open: true }\n", 3, 19, "InvalidElement", "'open' is an attribute of details and dialog, and not of 'p'.")]
	[Row("mockup\nbody:\n  - dialog: { open: 1 }\n", 3, 21, "InvalidValue", "'open' is true or false.")]
	[Row("mockup\nbody:\n  - progress: { value: half }\n", 3, 24, "InvalidValue", "A progress bar's 'value' is a number from 0, such as 'value: 0.4'.")]
	[Row("mockup\nbody:\n  - progress: { value: 1, max: 0 }\n", 3, 32, "InvalidValue", "A progress bar's 'max' is a number above 0, such as 'max: 10'.")]
	[Row("mockup\nbody:\n  - progress: Loading\n", 3, 15, "InvalidElement", "'progress' holds no text and no children. It is filled to its value over its max, such as '- progress: { value: 3, max: 10 }'.")]
	[Row("mockup\nbody:\n  - input: { max: 3 }\n", 3, 14, "InvalidElement", "'max' is an attribute of progress, and not of 'input'.")]
	[Row("mockup\nbody:\n  - progress: { placeholder: x }\n", 3, 17, "InvalidElement", "'placeholder' is an attribute of input, select and textarea, and not of 'progress'.")]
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

		diagnostics.Select(d => (d.Line, d.Column, d.Code)).Should().Equal([(3, 8, "UnknownProperty"), (3, 21, "UnknownProperty"), (5, 5, "UnknownTag"), (6, 10, "InvalidElement")]);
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
