using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Sankey;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="SankeyGenerator"/> reaches both headers, every form of field and shared nodes, and never a cycle.</summary>
public class SankeyGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		var cycles = 0;
		SankeyGenerator.Document.Sample(
			document =>
			{
				var cycle = SankeyDb.From(document).HasCircularLink();
				lock (seen)
				{
					cycles += cycle ? 1 : 0;
					Visit(document, seen);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"beta True", "beta False", "bare text", "quote", "comma", "line break", "empty text", "shared node", "many links",
			"fraction", "negative zero",
		];
		expected.Should().BeSubsetOf(seen);
		cycles.Should().Be(0);
	}

	private static void Visit(SankeyDocument document, HashSet<string> seen)
	{
		_ = seen.Add($"beta {document.Beta}");
		if (document.Links.Count > 5)
		{
			_ = seen.Add("many links");
		}

		var sources = new HashSet<string>(StringComparer.Ordinal);
		foreach (var link in document.Links)
		{
			Text(link.Source, seen);
			Text(link.Target, seen);
			if (sources.Contains(link.Target))
			{
				_ = seen.Add("shared node");
			}

			_ = sources.Add(link.Source);
			if (link.Value != Math.Floor(link.Value))
			{
				_ = seen.Add("fraction");
			}

			if (link.Value == 0 && double.IsNegative(link.Value))
			{
				_ = seen.Add("negative zero");
			}
		}
	}

	private static void Text(string text, HashSet<string> seen)
	{
		if (text.Length == 0)
		{
			_ = seen.Add("empty text");
		}
		else if (text.All(SankeyLexer.IsTextData))
		{
			_ = seen.Add("bare text");
		}

		if (text.Contains('"', StringComparison.Ordinal))
		{
			_ = seen.Add("quote");
		}

		if (text.Contains(',', StringComparison.Ordinal))
		{
			_ = seen.Add("comma");
		}

		if (text.Contains('\n', StringComparison.Ordinal))
		{
			_ = seen.Add("line break");
		}
	}
}
