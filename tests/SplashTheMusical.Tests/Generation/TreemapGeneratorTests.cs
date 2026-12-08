using CsCheck;
using SplashTheMusical.Diagrams.Treemap;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="TreemapGenerator"/> reaches every statement, nesting, quoted names and every kind of value.</summary>
public class TreemapGeneratorTests
{
	[Test]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		TreemapGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string> { document.Beta ? "treemap-beta" : "treemap" };
				parts.Add(document.DiagramTitle switch { null => "no title", "" => "empty title", _ => "title" });
				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is { } description)
				{
					parts.Add(description.Contains('\n', StringComparison.Ordinal) ? "accDescr block" : "accDescr");
				}

				parts.Add(document.Nodes.Count == 0 ? "no nodes" : "nodes");
				foreach (var node in document.Nodes)
				{
					Node(node, 1, parts);
				}

				foreach (var classDef in document.ClassDefs)
				{
					parts.Add(classDef.Styles.Length == 0 ? "classDef without styles" : "classDef");
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		string[] expected =
		[
			"treemap", "treemap-beta", "no title", "empty title", "title", "accTitle", "accDescr", "accDescr block", "no nodes",
			"nodes", "section", "empty section", "nested section", "leaf", "class", "empty name", "double quote",
			"single quote", "line break", "zero", "exponent", "decimal", "whole", "classDef", "classDef without styles",
		];
		expected.Except(seen).Should().BeEmpty();
	}

	/// <summary>Taking out the single quotes of seed <c>a8xMVWmaB8e8</c>'s label joined two <c>%</c>.</summary>
	[Test]
	[Arguments("\"مرحبا \n %'%")]
	[Arguments("a %% b")]
	public void MakesNoNameWithTwoPercentSigns(string label) =>
		TreemapGenerator.NameFrom(label).Should().NotContain("%%");

	private static void Node(TreemapNode node, int depth, List<string> parts)
	{
		if (node.Value is { } value)
		{
			parts.Add("leaf");
			parts.Add(value switch
			{
				0 => "zero",
				> 1e21 or < 1e-6 => "exponent",
				_ when value % 1 != 0 => "decimal",
				_ => "whole",
			});
		}
		else
		{
			parts.Add(node.Children.Count == 0 ? "empty section" : depth > 1 ? "nested section" : "section");
		}

		if (node.ClassName is not null)
		{
			parts.Add("class");
		}

		if (node.Name.Length == 0)
		{
			parts.Add("empty name");
		}

		if (node.Name.Contains('"', StringComparison.Ordinal))
		{
			parts.Add("double quote");
		}

		if (node.Name.Contains('\'', StringComparison.Ordinal))
		{
			parts.Add("single quote");
		}

		if (node.Name.Contains('\n', StringComparison.Ordinal))
		{
			parts.Add("line break");
		}

		foreach (var child in node.Children)
		{
			Node(child, depth + 1, parts);
		}
	}
}
