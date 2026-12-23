using System.Text;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

public class HtmlReaderTests
{
	[VerifyTest]
	public void ReadsNestedElementsAttributesAndText() =>
		Markup("""<header class="toolbar"><h2>Plans</h2><button id="new" class="primary">New plan</button></header>""")
			.Should().Be("""<header class="toolbar"><h2>Plans</h2><button id="new" class="primary">New plan</button></header>""");

	[VerifyTest]
	[Row("<p>a<br>b</p>", "<p>a<br/>b</p>")]
	[Row("""<p>a<img src=cat.png alt="A cat">b</p>""", """<p>a<img src="cat.png" alt="A cat"/>b</p>""")]
	[Row("<div><input><hr><input></div>", "<div><input/><hr/><input/></div>")]
	[Row("<div><br/><wbr /></div>", "<div><br/><wbr/></div>")]
	public void VoidElementsHoldNothing(string html, string expected) => Markup(html).Should().Be(expected);

	[VerifyTest]
	public void AnEndTagOfAVoidElementIsIgnoredWithoutAProblem() =>
		Markup("<div><input></input><br></br></div>").Should().Be("<div><input/><br/></div>");

	[VerifyTest]
	[Row("""<PlanCard text="Blocked" />after""", """<PlanCard text="Blocked"/>after""")]
	[Row("<div/><span>x</span>", "<div/><span>x</span>")]
	public void ASelfClosingTagClosesItsElement(string html, string expected) => Markup(html).Should().Be(expected);

	[VerifyTest]
	[Row("<ul><li>One<li>Two</ul>", "<ul><li>One</li><li>Two</li></ul>")]
	[Row("<ul><li><p>One<li>Two</ul>", "<ul><li><p>One</p></li><li>Two</li></ul>")]
	[Row("<ol>\n<li>One\n<li>Two\n</ol>", "<ol>\n<li>One\n</li><li>Two\n</li></ol>")]
	[Row("<p>One<p>Two", "<p>One</p><p>Two</p>")]
	[Row("<p>Text<div>Box</div>", "<p>Text</p><div>Box</div>")]
	[Row("<p>Text<table></table>", "<p>Text</p><table/>")]
	[Row("<p>Text<span>inline</span>", "<p>Text<span>inline</span></p>")]
	[Row("<table><tr><th>A<th>B<tr><td>1<td>2</table>", "<table><tr><th>A</th><th>B</th></tr><tr><td>1</td><td>2</td></tr></table>")]
	[Row("<table><thead><tr><th>A<tbody><tr><td>1</table>", "<table><thead><tr><th>A</th></tr></thead><tbody><tr><td>1</td></tr></tbody></table>")]
	[Row("<select><option>A<option>B</select>", "<select><option>A</option><option>B</option></select>")]
	[Row("<dl><dt>Term<dd>Meaning<dt>Next</dl>", "<dl><dt>Term</dt><dd>Meaning</dd><dt>Next</dt></dl>")]
	[Row("<html><head><title>T</title><body><p>x", "<html><head><title>T</title></head><body><p>x</p></body></html>")]
	public void ImpliedEndTagsCloseTheirElements(string html, string expected) => Markup(html).Should().Be(expected);

	[VerifyTest]
	public void TagNamesMatchInAnyCaseAndKeepTheirCase()
	{
		var nodes = Read("<DIV><PlanCard><Td>x</td></plancard></Div>");
		var div = (HtmlElement)nodes.Should().ContainSingle().Which;
		div.Name.Should().Be("DIV");
		div.Is("div").Should().BeTrue();
		var card = (HtmlElement)div.Children.Should().ContainSingle().Which;
		card.Name.Should().Be("PlanCard");
		((HtmlElement)card.Children[0]).Name.Should().Be("Td");
	}

	[VerifyTest]
	public void ImpliedEndTagsMatchInAnyCase() =>
		Markup("<UL><LI>One<li>Two</Ul>").Should().Be("<UL><LI>One</LI><li>Two</li></UL>");

	[VerifyTest]
	public void ReadsQuotedUnquotedAndValuelessAttributes()
	{
		var input = Element("<input type=checkbox checked value='a &amp; b' placeholder=\"\" data-x = \"1\">");
		input.Attributes.Select(a => (a.Name, a.Value, a.HasValue)).Should().Equal(
		[
			("type", "checkbox", true),
			("checked", "", false),
			("value", "a & b", true),
			("placeholder", "", true),
			("data-x", "1", true),
		]);
		input.Attribute("CHECKED").Should().BeSameAs(input.Attributes[1]);
		input.Attribute("missing").Should().BeNull();
	}

	[VerifyTest]
	public void AnUnquotedValueRunsToSpaceOrTheTagsEnd() =>
		Element("<a href=/plans/new class=link>New</a>").Attributes.Select(a => a.Value).Should().Equal(["/plans/new", "link"]);

	[VerifyTest]
	public void AttributeNamesKeepTheirCase() =>
		Element("<PlanCard Text=\"x\" onClick=\"y\"/>").Attributes.Select(a => a.Name).Should().Equal(["Text", "onClick"]);

	[VerifyTest]
	public void ARepeatedAttributeKeepsTheFirstWithAWarning()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read("<div class=\"a\"\n     CLASS=\"b\">x</div>", diagnostics);
		var div = (HtmlElement)nodes[0];
		div.Attributes.Should().ContainSingle().Which.Value.Should().Be("a");
		diagnostics.Should().Equal(
		[
			new MermaidDiagnostic(DiagnosticSeverity.Warning, "The attribute 'CLASS' is repeated on '<div>'. The first one is kept.", 2, 6) { Length = 5 },
		]);
	}

	[VerifyTest]
	[Row("<p>Fish &amp; chips</p>", "Fish & chips")]
	[Row("<p>&lt;b&gt; is bold</p>", "<b> is bold")]
	[Row("<p>&copy; &#169; &#xA9; &#XA9;</p>", "© © © ©")]
	[Row("<p>&ldquo;Ship&rdquo; &ndash; 12&nbsp;of&nbsp;14 &rarr; &check;</p>", "“Ship” – 12 of 14 → ✓")]
	[Row("<p>&#128512;</p>", "\U0001F600")]
	[Row("<p>&#0; &#x110000;</p>", "� �")]
	[Row("<p>AT&T &nosuch; &amp &#; &#x;</p>", "AT&T &nosuch; &amp &#; &#x;")]
	[Row("<p>#quot; stays</p>", "#quot; stays")]
	public void DecodesCharacterReferencesInText(string html, string expected) =>
		Text(((HtmlElement)Read(html)[0]).Children[0]).Should().Be(expected);

	[VerifyTest]
	public void DecodesTextLongerThanAnyStackBuffer()
	{
		var text = string.Concat(Enumerable.Repeat("a &lt; b ", 100));
		Text(((HtmlElement)Read($"<p>{text}</p>")[0]).Children[0]).Should().Be(string.Concat(Enumerable.Repeat("a < b ", 100)));
	}

	[VerifyTest]
	public void StyleAndScriptHoldTheirTextAsWritten()
	{
		const string css = "\n  .a > b { content: \"&amp;\" }\n  </div> <p>\n";
		Markup($"<style>{css}</style><script>if (a < b && c) {{ x = '</scripts>'; }}</SCRIPT ><p>after</p>")
			.Should().Be($"<style>{css}</style><script>if (a < b && c) {{ x = '</scripts>'; }}</script><p>after</p>");
	}

	[VerifyTest]
	public void TextareaAndTitleDecodeTheirTextButReadNoTags() =>
		Markup("<textarea>\n&lt;b&gt; <i>x</i></textarea><title>A &amp; <b></title>")
			.Should().Be("<textarea><b> <i>x</i></textarea><title>A & <b></title>");

	[VerifyTest]
	[Row("<pre>\nline one\n  line two</pre>", "<pre>line one\n  line two</pre>")]
	[Row("<pre>\r\n\nkept</pre>", "<pre>\nkept</pre>")]
	[Row("<pre>first</pre>", "<pre>first</pre>")]
	public void PreDropsOneLeadingLineBreak(string html, string expected) => Markup(html).Should().Be(expected);

	[VerifyTest]
	[Row("<!DOCTYPE html><!-- the screen --><p>a</p>", "<p>a</p>")]
	[Row("<?xml version=\"1.0\"?><p>a</p>", "<p>a</p>")]
	[Row("<p>a<!-- <b>not a tag</b> -->b</p>", "<p>ab</p>")]
	[Row("<p>a<!-->b<!--->c</p>", "<p>abc</p>")]
	[Row("<p>a</>b</p>", "<p>ab</p>")]
	public void CommentsAndTheDoctypeAreSkipped(string html, string expected) => Markup(html).Should().Be(expected);

	[VerifyTest]
	public void ACommentDoesNotSplitText()
	{
		var p = Element("<p>a<!-- x -->b</p>");
		var text = (HtmlText)p.Children.Should().ContainSingle().Which;
		text.Text.Should().Be("ab");
		text.Length.Should().Be(12);
	}

	[VerifyTest]
	[Row("<p>a < b</p>", "a < b")]
	[Row("<p>1 <2</p>", "1 <2")]
	[Row("<p>x <</p>", "x <")]
	public void ALessThanSignThatStartsNoTagIsText(string html, string expected) =>
		Text(Element(html).Children[0]).Should().Be(expected);

	[VerifyTest]
	public void TextBesideInlineTagsIsKeptInOrder()
	{
		var p = Element("<p class=\"empty\">No plans yet. Start one with <strong>New plan</strong>.</p>");
		p.Children.Select(Markup).Should().Equal(["No plans yet. Start one with ", "<strong>New plan</strong>", "."]);
	}

	[VerifyTest]
	public void WhitespaceIsKeptAsWritten() =>
		Markup("<main>\n  <p>a  b</p>\n</main>\n").Should().Be("<main>\n  <p>a  b</p>\n</main>\n");

	[VerifyTest]
	public void NodesHaveTheirPlaces()
	{
		const string html = """
			<main class="board">
			  <p in="Empty">No plans, <strong>yet</strong>.</p>
			  <input
			    value=12 checked>
			</main>
			""";
		var main = Element(html);
		Place(main).Should().Be((1, 1, 20));
		var board = main.Attributes[0];
		(board.Line, board.Column, board.ValueLine, board.ValueColumn, board.ValueLength).Should().Be((1, 7, 1, 14, 5));

		var p = (HtmlElement)main.Children[1];
		Place(p).Should().Be((2, 3, 14));
		Place(p.Children[0]).Should().Be((2, 17, 10));
		Place(p.Children[1]).Should().Be((2, 27, 8));
		Place(((HtmlElement)p.Children[1]).Children[0]).Should().Be((2, 35, 3));

		var input = (HtmlElement)main.Children[3];
		Place(input).Should().Be((3, 3, 28));
		var value = input.Attributes[0];
		(value.Line, value.Column, value.ValueLine, value.ValueColumn, value.ValueLength).Should().Be((4, 5, 4, 11, 2));
		var isChecked = input.Attributes[1];
		(isChecked.Line, isChecked.Column, isChecked.ValueLine, isChecked.ValueColumn, isChecked.ValueLength).Should().Be((4, 14, 4, 21, 0));
	}

	[VerifyTest]
	public void PlacesAreOffsetByThePlaceOfTheSource()
	{
		// As the text of a block scalar whose first line is at 5:9 and whose lines were indented by 4.
		var diagnostics = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read("<p>\n<b>x</b>\n<span>y</p>", diagnostics, firstLine: 5, firstColumn: 9, indent: 4);
		var p = (HtmlElement)nodes[0];
		Place(p).Should().Be((5, 9, 3));
		Place(p.Children[1]).Should().Be((6, 5, 3));
		diagnostics.Should().Equal([new MermaidDiagnostic(DiagnosticSeverity.Error, "'<span>' has no end tag '</span>'.", 7, 5) { Length = 6 }]);
	}

	[VerifyTest]
	[Row("<div><span>a</div>", "<div><span>a</span></div>", "1:6: error: '<span>' has no end tag '</span>'.", 6)]
	[Row("<div>a", "<div>a</div>", "1:1: error: '<div>' has no end tag '</div>'.", 5)]
	[Row("<main>\n  <p>a</p>\n  <section>b\n</main>", "<main>\n  <p>a</p>\n  <section>b\n</section></main>", "3:3: error: '<section>' has no end tag '</section>'.", 9)]
	[Row("<p>a</span>b</p>", "<p>ab</p>", "1:5: error: The end tag '</span>' closes no open element.", 7)]
	[Row("<p>a</p>\n</div >", "<p>a</p>\n", "2:1: error: The end tag '</div>' closes no open element.", 7)]
	[Row("<p>a</p><div class=\"a>text", "<p>a</p>", "1:20: error: The value of 'class' has no closing quote.", 1)]
	[Row("<p>a</p><div class=a", "<p>a</p>", "1:9: error: The tag '<div' has no closing '>'.", 4)]
	[Row("<p>a</p></div", "<p>a</p>", "1:9: error: The end tag '</div' has no closing '>'.", 5)]
	[Row("<p>a</p><!-- open", "<p>a</p>", "1:9: error: The comment has no closing '-->'.", 4)]
	[Row("<!DOCTYPE html", "", "1:1: error: '<!' has no closing '>'.", 2)]
	[Row("<style>.a { padding: 4px }", "<style>.a { padding: 4px }</style>", "1:1: error: '<style>' has no end tag '</style>'.", 7)]
	public void MalformedHtmlIsAProblemWithItsPlace(string html, string expected, string problem, int length)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read(html, diagnostics);
		Markup(nodes).Should().Be(expected);
		var only = diagnostics.Should().ContainSingle().Which;
		only.ToString().Should().Be(problem);
		only.Length.Should().Be(length);
	}

	[VerifyTest]
	public void AMissingEndTagIsReportedForEachUnclosedElement()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		HtmlReader.Read("<div><section><span>a", diagnostics);
		diagnostics.Select(d => d.ToString()).Should().Equal(
		[
			"1:15: error: '<span>' has no end tag '</span>'.",
			"1:6: error: '<section>' has no end tag '</section>'.",
			"1:1: error: '<div>' has no end tag '</div>'.",
		]);
	}

	[VerifyTest]
	[Row("")]
	[Row("plain text")]
	[Row("<ul><li>a</ul>")]
	[Row("<html><body><p>x")]
	[Row("<table><tr><td>1</table>")]
	public void WellFormedHtmlHasNoProblems(string html) => Read(html);

	[VerifyTest]
	public void NestingDeeperThanTheLimitThrows()
	{
		var limits = new ResourceLimits { MaxRecursionDepth = 3 };
		Markup(HtmlReader.Read("<div><div><div><br></div></div></div>", [], limits)).Should().Be("<div><div><div><br/></div></div></div>");

		Action act = () => HtmlReader.Read("<div><div><div><div>", [], limits);
		act.Should().Throw<MermaidResourceLimitException>()
			.Which.LimitName.Should().Be(nameof(ResourceLimits.MaxRecursionDepth));
	}

	[VerifyTest]
	public void DeepNestingThrowsBeforeTheStackOverflows()
	{
		var deep = string.Concat(Enumerable.Repeat("<div>", 100_000));
		Action act = () => HtmlReader.Read(deep, []);
		act.Should().Throw<MermaidResourceLimitException>();
	}

	private static List<HtmlNode> Read(string html)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read(html, diagnostics);
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		return nodes;
	}

	private static HtmlElement Element(string html) => (HtmlElement)Read(html).Should().ContainSingle().Which;

	private static string Text(HtmlNode node) => ((HtmlText)node).Text;

	private static (int Line, int Column, int Length) Place(HtmlNode node) => (node.Line, node.Column, node.Length);

	private static string Markup(string html) => Markup(Read(html));

	/// <summary>The tree as markup: an element with no children as <c>&lt;x/&gt;</c>, and text as it was decoded.</summary>
	private static string Markup(List<HtmlNode> nodes)
	{
		var builder = new StringBuilder();
		foreach (var node in nodes)
		{
			builder.Append(Markup(node));
		}

		return builder.ToString();
	}

	private static string Markup(HtmlNode node)
	{
		if (node is HtmlText text)
		{
			return text.Text;
		}

		var element = (HtmlElement)node;
		var builder = new StringBuilder().Append('<').Append(element.Name);
		foreach (var attribute in element.Attributes)
		{
			builder.Append(' ').Append(attribute.Name);
			if (attribute.HasValue)
			{
				builder.Append("=\"").Append(attribute.Value).Append('"');
			}
		}

		if (element.Children.Count == 0)
		{
			return builder.Append("/>").ToString();
		}

		builder.Append('>').Append(Markup(element.Children)).Append("</").Append(element.Name).Append('>');
		return builder.ToString();
	}
}
