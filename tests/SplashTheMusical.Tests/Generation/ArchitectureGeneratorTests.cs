using AwesomeAssertions;
using CsCheck;
using SplashTheMusical.Diagrams.Architecture;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="ArchitectureGenerator"/> reaches every statement, nested groups, icons and icon texts, every side,
/// arrowhead and <c>{group}</c> end, titles that need quotes, both alignments, and no document mermaid.js refuses.
/// </summary>
public class ArchitectureGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		ArchitectureGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string> { document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" } };
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				var titles = new List<string?>();
				foreach (var group in document.Groups)
				{
					parts.Add(group.Parent is null ? "group" : "nested group");
					parts.Add(group.Icon is null ? "group without icon" : "group icon");
					titles.Add(group.Title);
				}

				foreach (var service in document.Services)
				{
					parts.Add(service.Parent is null ? "service" : "service in group");
					parts.Add(service.Icon is not null ? "service icon" : service.IconText is not null ? "icon text" : "service without icon");
					titles.Add(service.Title);
				}

				foreach (var junction in document.Junctions)
				{
					parts.Add(junction.Parent is null ? "junction" : "junction in group");
				}

				foreach (var edge in document.Edges)
				{
					parts.Add($"side {edge.LhsDir}");
					parts.Add($"side {edge.RhsDir}");
					parts.Add(edge.LhsInto ? "left arrow" : "no left arrow");
					parts.Add(edge.RhsInto ? "right arrow" : "no right arrow");
					if (edge.LhsGroup || edge.RhsGroup)
					{
						parts.Add("group end");
					}

					titles.Add(edge.Title);
					parts.Add(edge.Title is null ? "edge" : "edge title");
				}

				foreach (var title in titles.OfType<string>())
				{
					parts.Add(title.AsSpan().IndexOfAny("[]\n\"'") >= 0 ? "quoted title" : "plain title");
				}

				foreach (var alignment in document.Alignments)
				{
					parts.Add($"align {alignment.Direction}");
				}

				Verify(() => ArchitectureModule.DuplicateElementId(document) == null);
				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"no title", "empty title", "title", "accTitle", "accDescr", "accDescr block", "group", "nested group", "group icon",
			"group without icon", "service", "service in group", "service icon", "icon text", "service without icon", "junction",
			"junction in group", "side Left", "side Right", "side Top", "side Bottom", "left arrow", "no left arrow", "right arrow",
			"no right arrow", "group end", "edge", "edge title", "quoted title", "plain title", "align Row", "align Column",
		];
		expected.Should().BeSubsetOf(seen);
	}
}
