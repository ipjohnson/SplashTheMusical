using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Mindmap;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="MindmapGenerator"/> reaches every shape, ids, icons, classes, quoted and bare labels, uneven levels and
/// the empty mindmap.
/// </summary>
public class MindmapGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		MindmapGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				if (document.Root is not { } root)
				{
					parts.Add("empty");
				}
				else
				{
					var stack = new Stack<(MindmapNode Node, int Depth)>([(root, 0)]);
					while (stack.TryPop(out var item))
					{
						var (node, depth) = item;
						parts.Add(node.Shape.ToString());
						parts.Add(MindmapLexer.IsBareDescription(node.Label) || MindmapLexer.IdLength(node.Label) == node.Label.Length ? "bare label" : "quoted label");
						parts.Add(node.Id == node.Label ? "no id" : "id");
						if (node.Icon is not null)
						{
							parts.Add("icon");
						}

						if (node.Class is not null)
						{
							parts.Add("class");
						}

						if (depth >= 3)
						{
							parts.Add("depth 3");
						}

						if (node.Label.Contains('\n', StringComparison.Ordinal))
						{
							parts.Add("line break");
						}

						foreach (var child in node.Children)
						{
							parts.Add(child.Level == node.Level + 2 ? "usual level" : child.Level > node.Level + 2 ? "deeper level" : "shallower level");
							stack.Push((child, depth + 1));
						}

						if (node.Children.Count > 1 && node.Children[^1].Level < node.Children[0].Level)
						{
							parts.Add("siblings going down");
						}
					}
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"empty", "quoted label", "bare label", "id", "no id", "icon", "class", "depth 3", "line break", "usual level",
			"deeper level", "shallower level", "siblings going down", .. Enum.GetNames<MindmapShape>(),
		];
		expected.Should().BeSubsetOf(seen);
	}
}
