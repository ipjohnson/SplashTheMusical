using SplashTheMusical.Conformance;
using SplashTheMusical.Mockups;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>The html form of a mockup's tree, <c>html</c> in place of <c>body</c>, as docs/mockup.md's "The html form" gives it.</summary>
public class MockupHtmlTests
{
	private static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module]);

	[VerifyTest]
	public void ReadsTheIssuesExample()
	{
		var document = Parse("""
			mockup
			canvas: { width: 720 }
			states: [Empty, List]
			data:
			  plans:
			    - { name: Ship the editor, steps: 12 of 14, status: ok }
			html: |
			  <style>
			    .board { padding: 16px; gap: 12px }
			  </style>
			  <header class="toolbar">
			    <h2>Plans</h2>
			    <button id="new" class="primary">New plan</button>
			  </header>
			  <main class="board">
			    <p class="empty muted" in="Empty">No plans yet. Start one with <strong>New plan</strong>.</p>
			    <table in="List">
			      <tr><th>Plan</th><th class="num">Steps</th></tr>
			      <tr each="plans" class="$status"><td>$name</td><td class="num">$steps</td></tr>
			    </table>
			  </main>
			""");

		document.HtmlForm.Should().BeTrue();
		document.StyleText.Should().Be("  .board { padding: 16px; gap: 12px }\n");
		document.Rules.Should().ContainSingle().Which.Line.Should().Be(9);
		document.Body.Select(e => (e.Tag, string.Join(' ', e.Classes))).Should().Equal([("header", "toolbar"), ("main", "board")]);
		var button = document.Body[0].Children[1];
		(button.Tag, button.Id, button.Text, button.Line, button.Column).Should().Be(("button", "new", "New plan", 13, 5));
		var p = document.Body[1].Children[0];
		p.In.Should().Equal(["empty"]);
		p.Runs!.Select(r => r.Text ?? r.Element!.Tag + ":" + r.Element.Text).Should().Equal(["No plans yet. Start one with", "strong:New plan", "."]);
		var row = document.Body[1].Children[1].Children[1];
		(row.Each, row.Raw!.Single().Name, row.Raw!.Single().Text).Should().Be(("plans", "class", "$status"));
		document.Drawn[1].Children[1].Children[1].Classes.Should().Equal(["ok"]);
	}

	[VerifyTest]
	[Row("<div><p>One<p>Two</div>", "- div:\n    - p: One\n    - p: Two")]
	[Row("<ul><li>One<li>Two</ul>", "- ul:\n    - li: One\n    - li: Two")]
	[Row("<table><tr><th>A<th>B<tr><td>1<td>2</table>", "- table:\n    - tr: [th: A, th: B]\n    - tr: [td: 1, td: 2]")]
	[Row("<select><option>A<option selected>B</select>", "- select:\n    - option: A\n    - option: { text: B, selected: true }")]
	[Row("<input type=checkbox checked><input type=radio checked=checked><hr><img alt=Logo>", "- input: { type: checkbox, checked: true }\n- input: { type: radio, checked: true }\n- hr:\n- img: { alt: Logo }")]
	[Row("<details open=\"\"><summary>More</summary><p>Text</p></details>", "- details:\n    open: true\n    children:\n      - summary: More\n      - p: Text")]
	[Row("<p>Fish &amp; chips &lt;3 &copy;</p>", "- p: \"Fish & chips <3 ©\"")]
	[Row("<p>\n  Ship the editor\n  by Friday\n</p>", "- p: Ship the editor by Friday")]
	[Row("<p>Ship by <strong>Friday</strong>, then read <a href=/notes>the notes</a>.</p>", "- p:\n    - Ship by\n    - strong: Friday\n    - \", then read\"\n    - a: { href: /notes, text: the notes }\n    - .")]
	[Row("<li-x></li-x>", null)]
	[Row("<ul><li>Run <code class=x>mise run check</code> first</ul>", "- ul:\n    - li: [Run, code.x: mise run check, first]")]
	[Row("<p>One<br>Two</p>", "- p: [One, br:, Two]")]
	[Row("<div>Loose text <b>bold</b><div>A box</div>More text</div>", "- div:\n    - span: [Loose text, b: bold]\n    - div: A box\n    - span: More text")]
	[Row("<div class=row><span>a</span> <span>b</span></div>", "- .row:\n    - span: a\n    - span: b")]
	[Row("<DIV CLASS=card><H3>Title</H3></DIV>", "- .card:\n    - h3: Title")]
	[Row("<textarea placeholder=Notes>A note</textarea><icon>search</icon>", "- textarea: { value: A note, placeholder: Notes }\n- icon: search")]
	[Row("<pre>a  b\n  c</pre>", "- pre: \"a  b\\n  c\"")]
	[Row("<p>a</p><!-- a comment --><p>b</p>", "- p: a\n- p: b")]
	[Row("<progress value=3 max=10></progress>", "- progress: { value: 3, max: 10 }")]
	[Row("<div style=\"padding: 4px; color: red\" id=main class=\"a b\">x</div>", "- div#main.a.b: { text: x, style: \"padding: 4px; color: red\" }")]
	public void TheHtmlFormGivesTheDocumentOfTheYamlForm(string html, string? yaml)
	{
		if (yaml is null)
		{
			// A hyphen makes a component's name, which the YAML form would write as its key, and no component has it.
			Stm.TryParse(Source(html), out _, out var diagnostics).Should().BeFalse();
			diagnostics.Select(d => d.Code).Should().Equal(["UnknownComponent"]);
			return;
		}

		var fromHtml = Parse(Source(html));
		var fromYaml = Parse("mockup\nbody:\n" + Indented(yaml, "  ") + "\n");
		fromHtml.HtmlForm.Should().BeTrue();
		fromHtml.HtmlForm = false;
		DocumentDump.FirstDifference(DocumentDump.Lines(fromYaml), DocumentDump.Lines(fromHtml)).Should().BeNull();
	}

	[VerifyTest]
	public void AUseOfAComponentKeepsItsCaseAndTakesItsTextAsTheProp()
	{
		var document = Parse(Source("""
			<Chip>Blocked</Chip>
			<PlanCard title="Ship" class="wide"><button slot=actions>Open</button></PlanCard>
			<BUTTON>Save</BUTTON>
			""") + """
			components:
			  Chip:
			    props: { text: }
			    body:
			      - span.chip: $text
			  PlanCard:
			    props: { title: }
			    body:
			      - .card:
			          - h3: $title
			          - slot: actions
			""");

		document.Body.Select(e => (e.Tag, e.IsUse)).Should().Equal([("Chip", true), ("PlanCard", true), ("button", false)]);
		document.Body[0].Props!.Select(p => (p.Name, p.Text)).Should().Equal([("text", "Blocked")]);
		document.Body[1].Props!.Select(p => (p.Name, p.Text)).Should().Equal([("title", "Ship")]);
		document.Body[1].Classes.Should().Equal(["wide"]);
		document.Body[1].Children.Single().Slot.Should().Be("actions");
		document.Drawn[1].Children.Select(e => e.Tag).Should().Equal(["h3", "button"]);
	}

	[VerifyTest]
	public void AnInHoldsNamesOrSlugsSeparatedBySpaces()
	{
		var document = Parse("""
			mockup
			states: [Empty, List, In Review]
			data:
			  plans:
			    - { name: a, when: List in-review }
			html: |
			  <p in="List in-review">Shown in two states</p>
			  <p each="plans" in="$when">$name</p>
			""");

		document.Body[0].In.Should().Equal(["list", "in-review"]);
		document.Drawn[1].In.Should().Equal(["list", "in-review"]);
	}

	[VerifyTest]
	public void TheRulesOfStyleComeBeforeThoseOfEachStyleBlock()
	{
		var document = Parse("""
			mockup
			html: |
			  <style>.b { gap: 2px }</style>
			  <div class="a b">x</div>
			  <style>
			    .c { gap: 3px }
			  </style>
			style: |
			  .a { gap: 1px }
			""");

		document.Rules.Select(r => (r.Declarations[0].Value, r.Line, r.Column)).Should().Equal([("1px", 9, 3), ("2px", 3, 10), ("3px", 6, 5)]);
		document.StyleText.Should().Be(".a { gap: 1px }\n.b { gap: 2px }\n  .c { gap: 3px }\n");
	}

	[VerifyTest]
	[Row("mockup\nhtml: |\n  <div>\n    <blink>x</blink>\n  </div>\n", 4, 5, "UnknownTag", "'blink' is not a tag.")]
	[Row("mockup\nhtml: |\n  <div.card>x</div.card>\n", 3, 3, "UnknownTag", "'div.card' is not a tag. In HTML an id and classes are attributes")]
	[Row("mockup\nstates: [Empty]\nhtml: |\n  <p in=\"Empty Nope\">x</p>\n", 4, 16, "UnknownState", "'Nope' is not a state. The states are Empty.")]
	[Row("mockup\nhtml: |\n  <p>x</p>\n  <script>alert(1)</script>\n", 4, 3, "UnknownTag", "'<script>' is not drawn, because a mockup runs no script.")]
	[Row("mockup\nhtml: |\n  <template><p>x</p></template>\n", 3, 3, "UnknownTag", "'<template>' is not drawn")]
	[Row("mockup\nhtml: |\n  <noscript>x</noscript>\n", 3, 3, "UnknownTag", "'<noscript>' is not drawn")]
	[Row("mockup\nhtml: |\n  <p>x</p>\nbody:\n  - p: y\n", 4, 1, "Yaml", "A mockup's element tree is 'body' or 'html', and this one has both.")]
	[Row("mockup\nhtml: |\n  <input   src=\"a.png\">\n", 3, 12, "UnknownAttribute", "'src' is not an attribute.")]
	[Row("mockup\nhtml: |\n  <p text=\"x\"></p>\n", 3, 6, "UnknownAttribute", "'text' is not an attribute of the html form.")]
	[Row("mockup\nhtml: |\n  <div>\n    <p>x</p>\n", 3, 3, "Html", "'<div>' has no end tag '</div>'.")]
	[Row("mockup\nhtml: |\n  <p>a <strong><button>x</button></strong></p>\n", 3, 16, "InvalidElement", "'button' is a box, and a box is not drawn inside a line of text.")]
	[Row("mockup\nhtml: |\n  <p>a <b id=x>b</b></p>\n", 3, 11, "InvalidElement", "A run has no id")]
	[Row("mockup\nhtml: |\n  <p id=a>x</p>\n  <p id=a>y</p>\n", 4, 9, "DuplicateId", "The id 'a' is used twice.")]
	[Row("mockup\nhtml: |\n  <progress>Half</progress>\n", 3, 13, "InvalidElement", "'progress' holds no text and no children.")]
	[Row("mockup\nhtml: |\n  <input type=\"checkbox\" checked=\"maybe\">\n", 3, 35, "InvalidValue", "'checked' is true or false.")]
	[Row("mockup\nhtml: |\n  <style>\n    p { float: left }\n  </style>\n  <p>x</p>\n", 4, 9, "UnknownProperty", "'float'")]
	[Row("mockup\nhtml: |\n  <p style=\"float: left\">x</p>\n", 3, 13, "UnknownProperty", "'float'")]
	[Row("mockup\nhtml: [a]\n", 2, 7, "InvalidValue", "'html' is the element tree as HTML text")]
	public void AProblemIsAtItsPlaceInTheHtmlWithTheCodeOfTheYamlForm(string source, int line, int column, string code, string message)
	{
		Stm.TryParse(source, out _, out var diagnostics).Should().BeFalse();

		var problem = diagnostics.First(d => d.Severity == DiagnosticSeverity.Error);
		(problem.Code, problem.Line, problem.Column).Should().Be((code, line, column));
		problem.Message.Should().Contain(message);
	}

	[VerifyTest]
	public void WritesTheHtmlFormBack()
	{
		const string Source = """
			mockup
			states: [Empty, In Review]
			html: |
			  <style>
			  .a { gap: 4px }
			  </style>
			  <DIV ID=main class=a><p>Ship by <strong>Friday</strong>, then <a href="/x?a=1&amp;b=2">read</a>.<br>Next</p>
			  <input type=checkbox checked><input placeholder='Say "hi"'>
			  <textarea>Fish &amp; chips</textarea>
			  <pre>
			  a  b
			    c</pre>
			  <details open><summary>More</summary></details>
			  <p in="Empty in-review">Both</p>
			  </DIV>
			""";

		var written = Stm.Write(Parse(Source));

		LineAssert.Equal(
			written.Split('\n'),
			"""
			mockup
			html: |
			  <style>
			  .a { gap: 4px }
			  </style>
			  <div id="main" class="a">
			    <p>Ship by <strong>Friday</strong>, then <a href="/x?a=1&amp;b=2">read</a>.<br>Next</p>
			    <input type="checkbox" checked>
			    <input placeholder="Say &quot;hi&quot;">
			    <textarea>Fish &amp; chips</textarea>
			    <pre>a  b
			    c</pre>
			    <details open>
			      <summary>More</summary>
			    </details>
			    <p in="Empty in-review">Both</p>
			  </div>
			states: [Empty, In Review]

			""".Split('\n'));
		DocumentDump.FirstDifference(DocumentDump.Lines(Parse(Source)), DocumentDump.Lines(Parse(written))).Should().BeNull();
	}

	[VerifyTest]
	public void AStyleTheHtmlCannotHoldIsWrittenAsTheKeyStyle()
	{
		const string Source = "mockup\nhtml: |\n  <p>x</p>\nstyle: |\n  /* </style> */\n  p { gap: 1px }\n";

		Stm.Write(Parse(Source)).Should().Be(Source);
	}

	private static string Source(string html) => "mockup\nhtml: |\n" + Indented(html, "  ") + "\n";

	private static string Indented(string text, string indent) => indent + text.Replace("\n", "\n" + indent, StringComparison.Ordinal);

	private static MockupDocument Parse(string source) => (MockupDocument)Stm.Parse(source);
}
