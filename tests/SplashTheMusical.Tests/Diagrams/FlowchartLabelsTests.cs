using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The label text <see cref="FlowchartLabels"/> gives for a flowchart label. <c>&lt;11</c> and <c>&lt;**1**1</c> are
/// the text the oracle records for them with <c>htmlLabels: false</c>.
/// </summary>
public class FlowchartLabelsTests
{
	[Test]
	[Arguments("Start", "Start")]
	[Arguments("<b>bold</b> text", "bold text")]
	[Arguments("a<script>x</script>b", "ab")]
	[Arguments("a <!-- note --> b", "a  b")]
	[Arguments("#quot;quoted#quot;", "\"quoted\"")]
	[Arguments("#35; and #9829;", "# and ♥")]
	[Arguments("a &amp; b &lt; c", "a & b < c")]
	[Arguments("&nbsp", " ")]
	[Arguments("a &lt b &ampx c", "a < b &x c")]
	[Arguments("&notit; &frac34 &fracx", "¬it; ¾ &fracx")]
	public void HtmlLabelIsTheTextTheBrowserShows(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text).Should().Be(expected);

	[Test]
	[Arguments("one<br>two", "one two")]
	[Arguments("one<br/>two", "one two")]
	[Arguments("one\ntwo", "one two")]
	[Arguments("one\\ntwo", "one two")]
	public void HtmlLabelReadsALineBreakAsASpace(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text).Should().Be(expected);

	[Test]
	public void AnHtmlMarkdownLabelKeepsABackslashNAsText()
	{
		var lines = FlowchartLabelText.Lines("one\\ntwo", FlowchartLabelType.Markdown, true);

		lines.Should().ContainSingle().Which.Select(run => run.Text).Should().Equal(["one\\ntwo"]);
	}

	[Test]
	public void HtmlLabelTakesOutIcons()
	{
		var icons = new List<string>();

		var text = FlowchartLabels.Text("fa:fa-car Car fab:fa-github", FlowchartLabelType.Text, icons: icons);

		text.Should().Be(" Car ");
		SequenceAssert.Equal(icons, "fa:fa-car", "fab:fa-github");
	}

	[Test]
	[Arguments("**bold** and *italic*", "bold and italic")]
	[Arguments("__bold__ and _italic_", "bold and italic")]
	[Arguments("one\ntwo", "one two")]
	[Arguments("one\n   two", "one two")]
	[Arguments("a * b", "a * b")]
	public void MarkdownLabelTakesOffTheMarkers(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Markdown).Should().Be(expected);

	[Test]
	[Arguments("one<br>two", "onetwo")]
	[Arguments("one<br />two", "onetwo")]
	[Arguments("one\ntwo", "onetwo")]
	[Arguments("one\\ntwo", "onetwo")]
	public void SvgLabelRunsItsLinesTogether(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text, htmlLabels: false).Should().Be(expected);

	[Test]
	[Arguments("one   two", "one two")]
	[Arguments("<b>x</b> y", "<b> x </b> y")]
	[Arguments("<11", "<11")]
	[Arguments("a &amp; b", "a & b")]
	public void SvgLabelDrawsItsWordsAndTagsAsText(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text, htmlLabels: false).Should().Be(expected);

	[Test]
	[Arguments("<**1**1", "< 1 1")]
	[Arguments("**bold** words", "bold words")]
	[Arguments("one\ntwo", "onetwo")]
	public void SvgMarkdownLabelMakesStrongAndEmphasisTheirOwnWords(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Markdown, htmlLabels: false).Should().Be(expected);

	/// <summary>The expected text is what DOMPurify 3.4.18 in Chromium writes for mermaid.js's <c>sanitizeText</c>.</summary>
	[Test]
	[Arguments("<img\n>", "<img>")]
	[Arguments("</", "&lt;/")]
	[Arguments("<br-.->", "")]
	[Arguments("<Line>Line", "")]
	[Arguments("<br/\t>", "<br>")]
	[Arguments("<br-->>", "&gt;")]
	[Arguments("a<line>b</line>c", "ac")]
	[Arguments("a<line>b", "a")]
	[Arguments("<b>x", "<b>x</b>")]
	[Arguments("<b/>x", "<b>x</b>")]
	[Arguments("<IMG SRC=a\nALT='b c'>", "<img src=\"a\" alt=\"b c\">")]
	[Arguments("<img src=\"a<b\">", "<img src=\"a&lt;b\">")]
	[Arguments("<use>x</use>", "x")]
	[Arguments("<desc>x</desc>y", "y")]
	[Arguments("<my-tag>x</my-tag>", "x")]
	[Arguments("<foo>x</foo>", "x")]
	[Arguments("<image src=a>", "<img src=\"a\">")]
	[Arguments("</foo>x", "x")]
	[Arguments("</b>x", "x")]
	[Arguments("<svg><line>x</line></svg>", "<svg><line>x</line></svg>")]
	[Arguments("<math><mi>x</mi></math>", "<math><mi>x</mi></math>")]
	[Arguments("<p>x", "<p>x</p>")]
	[Arguments("a</>b", "ab")]
	[Arguments("<noembed>x</noembed>y", "y")]
	[Arguments("<font>x</font>", "<font>x</font>")]
	[Arguments("<a href=x>y</a>", "<a href=\"x\">y</a>")]
	[Arguments("<mi>x</mi>y", "y")]
	[Arguments("x<feBlend>y</feBlend>z", "xz")]
	[Arguments("a &amp; <b>c</b>", "a &amp; <b>c</b>")]
	[Arguments("<b>x</b >", "<b>x</b>")]
	[Arguments("<rect/>x", "")]
	[Arguments("a<script>x</script>b", "ab")]
	[Arguments("<<interface", "&lt;")]
	[Arguments("<<abstract", "&lt;")]
	[Arguments("<<abstract>>()", "&lt;&gt;()")]
	[Arguments("<<interface>>()", "&lt;&gt;()")]
	[Arguments("test()<<interface", "test()&lt;")]
	[Arguments("<<List)", "&lt;")]
	[Arguments("List<int>", "List")]
	[Arguments("\\nDo", "\\nDo")]
	public void SanitizedIsWhatDomPurifyWrites(string text, string expected) =>
		FlowchartLabels.Sanitized(text).Should().Be(expected);

	[Test]
	[Arguments("List<int> x", "List x", "<int>")]
	[Arguments("x <abstract>y</abstract>", "x y", "<abstract>|</abstract>")]
	[Arguments("a<script>x</script>b", "ab", "<script>x</script>")]
	[Arguments("a<!-- c -->b", "ab", "<!-- c -->")]
	[Arguments("test()<<interface", "test()&lt;", "<interface")]
	[Arguments("a<foo><rect>x</rect>b</foo>", "ab", "<foo>|<rect>x</rect>|</foo>")]
	[Arguments("a<rect/>x", "a", "<rect/>x")]
	[Arguments("<b>x</b> <i>y</i><br>z</br>", "<b>x</b> <i>y</i><br>z<br>", "")]
	public void SanitizedListsWhatItRemoves(string text, string expected, string removed)
	{
		var ranges = new List<Range>();

		FlowchartLabels.Sanitized(text, ranges).Should().Be(expected);
		string.Join('|', ranges.Select(range => text[range])).Should().Be(removed);
	}

	[Test]
	[Arguments("  <foo> x ", "x")]
	[Arguments(" kept ", " kept ")]
	public void SubgraphTitleIsTrimmedAfterSanitizing(string title, string expected) =>
		FlowchartLabels.SubgraphTitle(title).Should().Be(expected);

	[Test]
	public void ImageTagWithANewlineIsAnImageWithoutText()
	{
		var node = Single(Data("flowchart\nB[<img\n>]").Nodes);

		node.Label.Should().Be("<img>");
		FlowchartLabels.Text(node.Label, node.LabelType).Should().Be("");
		FlowchartLabels.Images(node.Label).Should().Be((0, 1));
	}

	[Test]
	[Arguments("graph\na[\"</\"]")]
	[Arguments("flowchart\nC([</])")]
	public void EndTagOpenAtTheEndIsText(string source)
	{
		var node = Single(Data(source).Nodes);

		FlowchartLabels.Text(node.Label, node.LabelType).Should().Be("</");
		FlowchartLabels.Text(node.Label, node.LabelType, htmlLabels: false).Should().Be("</");
	}

	[Test]
	[Arguments("graph\nA1[Line]-->|<br-.->|B1(Line)", false, "")]
	[Arguments("graph\nE1[Line]-->|<br/\t>|F1", false, "")]
	[Arguments("graph\nA2[Line]-->|<br-->>|B2(Line)", false, ">")]
	[Arguments("graph\nA2[Multi]-->|<Line>Line|B2", true, "")]
	public void EdgeLabelIsTheSanitizedText(string source, bool htmlLabels, string expected)
	{
		var edge = Single(Data(source).Edges);

		FlowchartLabels.Text(edge.Label, edge.LabelType, htmlLabels).Should().Be(expected);
	}

	private static (List<FlowNode> Nodes, List<FlowEdge> Edges) Data(string source) =>
		FlowchartData.Get((FlowchartDocument)Mermaid.Default.Parse(source), 8, null);
}
