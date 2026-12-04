using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Ishikawa;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="IshikawaGenerator"/> reaches a document without an effect, an effect without causes, causes nested four
/// levels deep, and texts with entity codes, HTML line breaks, <c>%%</c> and the word <c>ishikawa</c> after their start.
/// </summary>
public class IshikawaGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		IshikawaGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				if (document.Root is not { } root)
				{
					parts.Add("no effect");
				}
				else
				{
					if (root.Children.Count == 0)
					{
						parts.Add("no causes");
					}

					var stack = new Stack<(IshikawaNode Node, int Depth)>([(root, 0)]);
					while (stack.TryPop(out var item))
					{
						var (node, depth) = item;
						if (depth >= 4)
						{
							parts.Add("depth 4");
						}

						if (node.Text.Contains('#', StringComparison.Ordinal) && node.Text.Contains(';', StringComparison.Ordinal))
						{
							parts.Add("entity code");
						}

						if (node.Text.Contains("<br", StringComparison.Ordinal))
						{
							parts.Add("HTML line break");
						}

						if (node.Text.Contains("%%", StringComparison.Ordinal))
						{
							parts.Add("%%");
						}

						if (node.Text.Contains("ishikawa", StringComparison.OrdinalIgnoreCase))
						{
							parts.Add("keyword");
						}

						foreach (var child in node.Children)
						{
							stack.Push((child, depth + 1));
						}
					}
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		seen.Should().BeEquivalentTo("no effect", "no causes", "depth 4", "entity code", "HTML line break", "%%", "keyword");
	}
}
