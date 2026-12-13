using CsCheck;
using SplashTheMusical.Diagrams.TreeView;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// <see cref="TreeViewGenerator"/> reaches files and directories, bare, double-quoted and single-quoted names, empty and
/// multi-line names, every annotation, nesting three levels deep, the title and accessibility statements, and box-drawn
/// rows.
/// </summary>
public class TreeViewGeneratorTests
{
	[VerifyTest]
	public void ReachesEveryPartOfTheModel()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		TreeViewGenerator.Document.Sample(
			document =>
			{
				var parts = new List<string>();
				var stack = new Stack<(TreeViewNode Node, int Depth)>(document.Nodes.Select(n => (n, 0)));
				while (stack.TryPop(out var item))
				{
					var (node, depth) = item;
					parts.Add(node.NodeType.ToString());
					var token = node.NodeType == TreeViewNodeType.Directory ? node.Name + "/" : node.Name;
					parts.Add(TreeViewWriter.IsBare(token) ? "bare name" : token.Contains('"', StringComparison.Ordinal) ? "single-quoted name" : "double-quoted name");
					if (node.Name.Length == 0)
					{
						parts.Add("empty name");
					}

					if (node.Name.Contains('\n', StringComparison.Ordinal))
					{
						parts.Add("multi-line name");
					}

					if (node.CssClass is not null)
					{
						parts.Add("class");
					}

					if (node.Icon is { } icon)
					{
						parts.Add(icon == "none" ? "no icon" : "icon");
					}

					if (node.Description is not null)
					{
						parts.Add("description");
					}

					if (depth >= 3)
					{
						parts.Add("depth 3");
					}

					foreach (var child in node.Children)
					{
						stack.Push((child, depth + 1));
					}
				}

				if (document.DiagramTitle is not null)
				{
					parts.Add("title");
				}

				if (document.AccessibilityTitle is not null)
				{
					parts.Add("accTitle");
				}

				if (document.AccessibilityDescription is not null)
				{
					parts.Add("accDescr");
				}

				if (document.Nodes.Count == 0)
				{
					parts.Add("empty");
				}

				if (Mermaid.Default.Write(document).Contains("├── ", StringComparison.Ordinal))
				{
					parts.Add("box-drawn");
				}

				lock (seen)
				{
					seen.UnionWith(parts);
				}
			},
			iter: 3_000);

		VerifyEquivalent(seen, new HashSet<string>
		{
			"File", "Directory", "bare name", "double-quoted name", "single-quoted name", "empty name", "multi-line name", "class", "icon",
			"no icon", "description", "depth 3", "title", "accTitle", "accDescr", "empty", "box-drawn",
		});
	}
}
