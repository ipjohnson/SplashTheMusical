using AwesomeAssertions;

namespace SplashTheMusical.Tests.Generation;

public class GenTextTests
{
	[Test]
	[Arguments("x<br> <br>y", "x<br><br>y")]
	[Arguments("x<br>\t<br/>y", "x<br><br/>y")]
	[Arguments("x<br/>  \n <br>y", "x<br/><br>y")]
	[Arguments("<br>\n<br>", "<br><br>")]
	[Arguments("x<br> <br> <br>y", "x<br><br><br>y")]
	[Arguments("x<br> <br>", "x<br><br>")]
	[Arguments("x<br> a <br>y", "x<br> a <br>y")]
	[Arguments("x<br><br>y", "x<br><br>y")]
	[Arguments("x<br> <br>y", "x<br> <br>y")]
	[Arguments(" <br>y", " <br>y")]
	[Arguments("x<br> ", "x<br> ")]
	[Arguments("a  b", "a  b")]
	public void WithoutBlankBreakLinesEmptiesTheBlankLinesBetweenBreaks(string text, string expected) =>
		GenText.WithoutBlankBreakLines(text).Should().Be(expected);
}
