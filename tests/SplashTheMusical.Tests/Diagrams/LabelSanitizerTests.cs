using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="LabelSanitizer.SanitizeText"/> against what DOMPurify 3.4.18 gives in Chromium for mermaid.js's
/// <c>sanitizeText</c> at <c>securityLevel: strict</c>.
/// </summary>
public class LabelSanitizerTests
{
	[Test]
	[Arguments("<<interface", "&lt;")]
	[Arguments("<<abstract", "&lt;")]
	[Arguments("<<abstract>>()", "&lt;&gt;()")]
	[Arguments("<<interface>>()", "&lt;&gt;()")]
	[Arguments("test()<<interface", "test()&lt;")]
	[Arguments("<<List)", "&lt;")]
	[Arguments("List<int>", "List")]
	public void ATagThatRunsToTheEndIsDroppedAndAnUnknownElementKeepsItsContent(string text, string expected) =>
		LabelSanitizer.SanitizeText(text).Should().Be(expected);

	[Test]
	[Arguments("\\nDo", "\\nDo")]
	[Arguments("a & b", "a & b")]
	[Arguments("", "")]
	public void ATextWithoutALessThanSignIsReturnedAsItIs(string text, string expected) =>
		LabelSanitizer.SanitizeText(text).Should().Be(expected);

	[Test]
	[Arguments("x <b>bold</b> <abstract>y</abstract> <g>z</g>", "x <b>bold</b> y ")]
	[Arguments("<my-tag>q</my-tag>()", "q()")]
	[Arguments("<br<br>debugging", "debugging")]
	[Arguments("<g>a</g>b", "b")]
	[Arguments("<style>p{}</style>t", "t")]
	[Arguments("<script>x</script>t", "t")]
	[Arguments("x<!-- c -->y", "xy")]
	[Arguments("a</>b", "ab")]
	public void ElementsAreKeptOrTakenOutAsDomPurifyDoes(string text, string expected) =>
		LabelSanitizer.SanitizeText(text).Should().Be(expected);

	[Test]
	[Arguments("a & b < c", "a &amp; b &lt; c")]
	[Arguments("<b>x", "<b>x</b>")]
	[Arguments("<B CLASS=x>y</B>", "<b class=\"x\">y</b>")]
	[Arguments("a<br/>b", "a<br>b")]
	[Arguments("</br>x", "<br>x")]
	[Arguments("a</", "a&lt;/")]
	[Arguments("t<title>x</title>", "t<title>x</title>")]
	[Arguments("<textarea><b></textarea>", "<textarea>&lt;b&gt;</textarea>")]
	[Arguments("a <i>b</i>", "a&nbsp;<i>b</i>")]
	[Arguments("&lt;b&gt;<i>x</i>", "&lt;b&gt;<i>x</i>")]
	[Arguments("<span title=\"a&quot;b\">c</span>", "<span title=\"a&quot;b\">c</span>")]
	public void TheTextIsWrittenBackAsInnerHtml(string text, string expected) =>
		LabelSanitizer.SanitizeText(text).Should().Be(expected);

	[Test]
	[Arguments("<a href=\"javascript:x\">y</a>", "<a>y</a>")]
	[Arguments("<a href=\"https://e.com\" onclick=\"z\">y</a>", "<a href=\"https://e.com\">y</a>")]
	public void AnAttributeOffTheListOrWithAScriptUriIsTakenOut(string text, string expected) =>
		LabelSanitizer.SanitizeText(text).Should().Be(expected);
}
