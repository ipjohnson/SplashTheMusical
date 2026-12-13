using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The label text <see cref="FlowchartLabels"/> gives for a flowchart label. <c>&lt;11</c> and <c>&lt;**1**1</c> are
/// the text the oracle records for them with <c>htmlLabels: false</c>.
/// </summary>
public class FlowchartLabelsTests
{
	[VerifyTest]
	[Row("Start", "Start")]
	[Row("<b>bold</b> text", "bold text")]
	[Row("a<script>x</script>b", "ab")]
	[Row("a <!-- note --> b", "a  b")]
	[Row("#quot;quoted#quot;", "\"quoted\"")]
	[Row("#35; and #9829;", "# and ♥")]
	[Row("a &amp; b &lt; c", "a & b < c")]
	[Row("&nbsp", " ")]
	[Row("a &lt b &ampx c", "a < b &x c")]
	[Row("&notit; &frac34 &fracx", "¬it; ¾ &fracx")]
	public void HtmlLabelIsTheTextTheBrowserShows(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text).Should().Be(expected);

	[VerifyTest]
	[Row("one<br>two", "one two")]
	[Row("one<br/>two", "one two")]
	[Row("one\ntwo", "one two")]
	[Row("one\\ntwo", "one two")]
	public void HtmlLabelReadsALineBreakAsASpace(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text).Should().Be(expected);

	[VerifyTest]
	public void AnHtmlMarkdownLabelKeepsABackslashNAsText()
	{
		var lines = FlowchartLabelText.Lines("one\\ntwo", FlowchartLabelType.Markdown, true);

		lines.Should().ContainSingle().Which.Select(run => run.Text).Should().Equal(["one\\ntwo"]);
	}

	[VerifyTest]
	public void HtmlLabelTakesOutIcons()
	{
		var icons = new List<string>();

		var text = FlowchartLabels.Text("fa:fa-car Car fab:fa-github", FlowchartLabelType.Text, icons: icons);

		text.Should().Be(" Car ");
		SequenceAssert.Equal(icons, "fa:fa-car", "fab:fa-github");
	}

	[VerifyTest]
	[Row("**bold** and *italic*", "bold and italic")]
	[Row("__bold__ and _italic_", "bold and italic")]
	[Row("one\ntwo", "one two")]
	[Row("one\n   two", "one two")]
	[Row("a * b", "a * b")]
	public void MarkdownLabelTakesOffTheMarkers(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Markdown).Should().Be(expected);

	[VerifyTest]
	[Row("one<br>two", "onetwo")]
	[Row("one<br />two", "onetwo")]
	[Row("one\ntwo", "onetwo")]
	[Row("one\\ntwo", "onetwo")]
	public void SvgLabelRunsItsLinesTogether(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text, htmlLabels: false).Should().Be(expected);

	[VerifyTest]
	[Row("one   two", "one two")]
	[Row("<b>x</b> y", "<b> x </b> y")]
	[Row("<11", "<11")]
	[Row("a &amp; b", "a & b")]
	public void SvgLabelDrawsItsWordsAndTagsAsText(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Text, htmlLabels: false).Should().Be(expected);

	[VerifyTest]
	[Row("<**1**1", "< 1 1")]
	[Row("**bold** words", "bold words")]
	[Row("one\ntwo", "onetwo")]
	public void SvgMarkdownLabelMakesStrongAndEmphasisTheirOwnWords(string label, string expected) =>
		FlowchartLabels.Text(label, FlowchartLabelType.Markdown, htmlLabels: false).Should().Be(expected);

	/// <summary>The expected text is what DOMPurify 3.4.18 in Chromium writes for mermaid.js's <c>sanitizeText</c>.</summary>
	[VerifyTest]
	[Row("<img\n>", "<img>")]
	[Row("</", "&lt;/")]
	[Row("<br-.->", "")]
	[Row("<Line>Line", "")]
	[Row("<br/\t>", "<br>")]
	[Row("<br-->>", "&gt;")]
	[Row("a<line>b</line>c", "ac")]
	[Row("a<line>b", "a")]
	[Row("<b>x", "<b>x</b>")]
	[Row("<b/>x", "<b>x</b>")]
	[Row("<IMG SRC=a\nALT='b c'>", "<img src=\"a\" alt=\"b c\">")]
	[Row("<img src=\"a<b\">", "<img src=\"a&lt;b\">")]
	[Row("<use>x</use>", "x")]
	[Row("<desc>x</desc>y", "y")]
	[Row("<my-tag>x</my-tag>", "x")]
	[Row("<foo>x</foo>", "x")]
	[Row("<image src=a>", "<img src=\"a\">")]
	[Row("</foo>x", "x")]
	[Row("</b>x", "x")]
	[Row("<svg><line>x</line></svg>", "<svg><line>x</line></svg>")]
	[Row("<math><mi>x</mi></math>", "<math><mi>x</mi></math>")]
	[Row("<p>x", "<p>x</p>")]
	[Row("a</>b", "ab")]
	[Row("<noembed>x</noembed>y", "y")]
	[Row("<font>x</font>", "<font>x</font>")]
	[Row("<a href=x>y</a>", "<a href=\"x\">y</a>")]
	[Row("<mi>x</mi>y", "y")]
	[Row("x<feBlend>y</feBlend>z", "xz")]
	[Row("a &amp; <b>c</b>", "a &amp; <b>c</b>")]
	[Row("<b>x</b >", "<b>x</b>")]
	[Row("<rect/>x", "")]
	[Row("a<script>x</script>b", "ab")]
	[Row("<<interface", "&lt;")]
	[Row("<<abstract", "&lt;")]
	[Row("<<abstract>>()", "&lt;&gt;()")]
	[Row("<<interface>>()", "&lt;&gt;()")]
	[Row("test()<<interface", "test()&lt;")]
	[Row("<<List)", "&lt;")]
	[Row("List<int>", "List")]
	[Row("\\nDo", "\\nDo")]
	public void SanitizedIsWhatDomPurifyWrites(string text, string expected) =>
		FlowchartLabels.Sanitized(text).Should().Be(expected);

	[VerifyTest]
	[Row("List<int> x", "List x", "<int>")]
	[Row("x <abstract>y</abstract>", "x y", "<abstract>|</abstract>")]
	[Row("a<script>x</script>b", "ab", "<script>x</script>")]
	[Row("a<!-- c -->b", "ab", "<!-- c -->")]
	[Row("test()<<interface", "test()&lt;", "<interface")]
	[Row("a<foo><rect>x</rect>b</foo>", "ab", "<foo>|<rect>x</rect>|</foo>")]
	[Row("a<rect/>x", "a", "<rect/>x")]
	[Row("<b>x</b> <i>y</i><br>z</br>", "<b>x</b> <i>y</i><br>z<br>", "")]
	public void SanitizedListsWhatItRemoves(string text, string expected, string removed)
	{
		var ranges = new List<Range>();

		FlowchartLabels.Sanitized(text, ranges).Should().Be(expected);
		string.Join('|', ranges.Select(range => text[range])).Should().Be(removed);
	}

	[VerifyTest]
	[Row("  <foo> x ", "x")]
	[Row(" kept ", " kept ")]
	public void SubgraphTitleIsTrimmedAfterSanitizing(string title, string expected) =>
		FlowchartLabels.SubgraphTitle(title).Should().Be(expected);

	[VerifyTest]
	public void ImageTagWithANewlineIsAnImageWithoutText()
	{
		var node = Single(Data("flowchart\nB[<img\n>]").Nodes);

		node.Label.Should().Be("<img>");
		FlowchartLabels.Text(node.Label, node.LabelType).Should().Be("");
		FlowchartLabels.Images(node.Label).Should().Be((0, 1));
	}

	[VerifyTest]
	[Row("graph\na[\"</\"]")]
	[Row("flowchart\nC([</])")]
	public void EndTagOpenAtTheEndIsText(string source)
	{
		var node = Single(Data(source).Nodes);

		FlowchartLabels.Text(node.Label, node.LabelType).Should().Be("</");
		FlowchartLabels.Text(node.Label, node.LabelType, htmlLabels: false).Should().Be("</");
	}

	[VerifyTest]
	[Row("graph\nA1[Line]-->|<br-.->|B1(Line)", false, "")]
	[Row("graph\nE1[Line]-->|<br/\t>|F1", false, "")]
	[Row("graph\nA2[Line]-->|<br-->>|B2(Line)", false, ">")]
	[Row("graph\nA2[Multi]-->|<Line>Line|B2", true, "")]
	public void EdgeLabelIsTheSanitizedText(string source, bool htmlLabels, string expected)
	{
		var edge = Single(Data(source).Edges);

		FlowchartLabels.Text(edge.Label, edge.LabelType, htmlLabels).Should().Be(expected);
	}

	private static (List<FlowNode> Nodes, List<FlowEdge> Edges) Data(string source) =>
		FlowchartData.Get((FlowchartDocument)Mermaid.Default.Parse(source), 8, null);
}
