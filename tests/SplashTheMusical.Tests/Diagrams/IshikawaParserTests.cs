using AwesomeAssertions;
using SplashTheMusical.Diagrams.Ishikawa;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The cases of <c>ishikawa.jison</c> and <c>ishikawaDb.ts</c> at mermaid 12.3.0, run through jison's generated parser.
/// The <c>stm-ishikawa-*</c> cases of the corpus hold the edges to the oracle.
/// </summary>
public class IshikawaParserTests
{
	[Test]
	[Arguments("ishikawa-beta\n  Problem\n")]
	[Arguments("ishikawa\n  Problem\n")]
	[Arguments("ISHIKAWA-BETA\n  Problem\n")]
	[Arguments("ishikawa-beta\n")]
	[Arguments("ishikawa-beta\n\n")]
	[Arguments("ishikawa-beta Root\n  A\n")]
	[Arguments("ishikawa-betaX\n  A\n")]
	[Arguments("ishikawa %% c\n  R\n")]
	[Arguments("ishikawa\n  R %% c\n  A\n")]
	[Arguments("ishikawa\n  R\n  %%\n    A\n")]
	[Arguments("ishikawa\n  R\n  Ishikawa_x\n")]
	[Arguments("ishikawa\n  R\n\n  A\n\n\n    B\n  \n  C\n")]
	[Arguments("ishikawa-beta\r\n  R\r\n  A\r\n")]
	public void AcceptsWhatTheGrammarAccepts(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeTrue();

	[Test]
	[Arguments("ishikawa-beta")]
	[Arguments("ishikawa-beta\n\n  Problem\n")]
	[Arguments("ishikawa\n\n\n  R\n\n  A\n")]
	[Arguments("ishikawa\n  R\n  ishikawa x\n")]
	[Arguments("ishikawa\n  R\nishikawa-beta\n")]
	[Arguments("ishikawa\n  R\n  Ishikawa-x\n")]
	public void RefusesWhatTheGrammarRefuses(string source) =>
		Mermaid.Default.TryParse(source, out _, out _).Should().BeFalse();

	[Test]
	public void TheFirstLineIsTheRootAndTheFirstCauseSetsTheBaseLevel()
	{
		var document = Parse("ishikawa-beta\n        Effect\n  Cause A\n    Subcause A1\n  Cause B\n");

		document.Root!.Text.Should().Be("Effect");
		Lines(document).Should().Equal("Cause A", "Cause A / Subcause A1", "Cause B");
	}

	[Test]
	public void ALineLessIndentedThanTheBaseIsACauseOfTheRoot()
	{
		var document = Parse("ishikawa-beta\n  Effect\n      A\n    B\n  C\n        C1\n      C2\n    D\n");

		Lines(document).Should().Equal("A", "B", "C", "C / C1", "C2", "D");
	}

	[Test]
	public void ComparesIndentationsByLengthWithATabAsOne()
	{
		Lines(Parse("ishikawa\n\tEffect\n\tA\n\t\tA1\n  \tA2\n\tB\n")).Should().Equal("A", "A / A1", "A / A1 / A2", "B");
	}

	[Test]
	public void TheRootMayFollowTheKeywordOnItsLine()
	{
		var document = Parse("ishikawa-beta Effect\n  A\n");

		document.Root!.Text.Should().Be("Effect");
		Lines(document).Should().Equal("A");
	}

	[Test]
	public void KeepsTheTextOfALineWithoutTheSpaceAtItsEnds()
	{
		var document = Parse("ishikawa-beta\n  #quot;Effect#quot; &amp; <b>bold</b>  \n  a %% b\t\n  Line<br>break\n");

		document.Root!.Text.Should().Be("#quot;Effect#quot; &amp; <b>bold</b>");
		Lines(document).Should().Equal("a %% b", "Line<br>break");
	}

	[Test]
	public void ADocumentWithoutTextHasNoRoot()
	{
		Parse("ishikawa-beta\n").Root.Should().BeNull();
	}

	[Test]
	public void RefusesWithJisonsMessage()
	{
		Mermaid.Default.TryParse("ishikawa\n  R\n  ishikawa x\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Should().ContainSingle().Which.Message.Should().Be("Parse error on line 3:\n  ishikawa x\n--^\nExpecting 'SPACELINE', 'NL', 'EOF', 'TEXT', got 'ISHIKAWA'");
	}

	private static IshikawaDocument Parse(string source)
	{
		Mermaid.Default.TryParse(source, out var document, out _).Should().BeTrue();
		return (IshikawaDocument)document!;
	}

	/// <summary>Each cause by its path of texts below the root, depth first.</summary>
	private static List<string> Lines(IshikawaDocument document)
	{
		var lines = new List<string>();
		var stack = new Stack<(IshikawaNode Node, string? Parent)>();
		for (var i = document.Root!.Children.Count - 1; i >= 0; i--)
		{
			stack.Push((document.Root.Children[i], null));
		}

		while (stack.TryPop(out var item))
		{
			var path = item.Parent is null ? item.Node.Text : item.Parent + " / " + item.Node.Text;
			lines.Add(path);
			for (var i = item.Node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((item.Node.Children[i], path));
			}
		}

		return lines;
	}
}
