using SplashTheMusical.Parsing;

namespace SplashTheMusical.Tests.Parsing;

public class EntityCodesTests
{
	[VerifyTest]
	[Row("#35;", "#")]
	[Row("#quot;", "\"")]
	[Row("#9829;", "♥")]
	[Row("#128512;", "\U0001F600")]
	[Row("#lt;b#gt; #amp; #nbsp;", "<b> &  ")]
	[Row("#0;", "�")]
	[Row("#1114112;", "�")]
	[Row("#99999999999;", "�")]
	[Row("#unknown;", "#unknown;")]
	[Row("#35", "#35")]
	[Row("a # b", "a # b")]
	[Row("end#", "end#")]
	[Row("##35;", "##")]
	[Row("#x2665;", "#x2665;")]
	[Row("no codes", "no codes")]
	[Row("#euro;#ldquo;#check;", "€\u201C✓")]
	[Row("&amp;", "&amp;")]
	public void Decodes(string text, string expected) => EntityCodes.Decode(text).Should().Be(expected);

	[VerifyTest]
	[Row("&amp;", "&")]
	[Row("&lt;b&gt; &nbsp;", "<b> \u00A0")]
	[Row("&#35; &#x23; &#X23;", "# # #")]
	[Row("&#128512; &#x1F600;", "\U0001F600 \U0001F600")]
	[Row("&#0; &#xD800; &#99999999999; &#xFFFFFFFFF;", "\uFFFD \uFFFD \uFFFD \uFFFD")]
	[Row("&euro; &pound; &ldquo;x&rdquo; &rsquo; &check; &starf;", "€ £ \u201Cx\u201D \u2019 ✓ ★")]
	[Row("AT&T", "AT&T")]
	[Row("&amp &unknown; &#; &#x; &#12a; &#xG;", "&amp &unknown; &#; &#x; &#12a; &#xG;")]
	[Row("&35;", "&35;")]
	[Row("#quot;", "#quot;")]
	[Row("end&", "end&")]
	public void DecodesHtml(string text, string expected) => EntityCodes.DecodeHtml(text).Should().Be(expected);

	[VerifyTest]
	public void DecodesHtmlIntoADestination()
	{
		Span<char> destination = stackalloc char[16];
		var written = EntityCodes.DecodeHtml("a &lt; b", destination);
		destination[..written].ToString().Should().Be("a < b");
	}

	[VerifyTest]
	public void DecodesTextLongerThanTheStackBuffer()
	{
		var text = string.Concat(Enumerable.Repeat("ab #quot;", 100));
		EntityCodes.Decode(text).Should().Be(string.Concat(Enumerable.Repeat("ab \"", 100)));
	}
}
