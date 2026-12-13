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
	public void Decodes(string text, string expected) => EntityCodes.Decode(text).Should().Be(expected);

	[VerifyTest]
	public void DecodesTextLongerThanTheStackBuffer()
	{
		var text = string.Concat(Enumerable.Repeat("ab #quot;", 100));
		EntityCodes.Decode(text).Should().Be(string.Concat(Enumerable.Repeat("ab \"", 100)));
	}
}
