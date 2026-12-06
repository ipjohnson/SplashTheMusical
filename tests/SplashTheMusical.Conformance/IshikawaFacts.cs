using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.Ishikawa;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>extract.mjs</c>'s Ishikawa extractor over the document: the root's text as <c>head</c>, and each cause by its
/// path of texts below the root, depth first. A text is what the extractor's <c>decode</c> makes of the db's, which
/// keeps it after <c>sanitizeText</c>: entity codes and HTML read as HTML.
/// </summary>
internal static class IshikawaFacts
{
	/// <summary>
	/// The width of the oracle page's body. With <c>useMaxWidth</c> a wider SVG is drawn at this width, and Chromium boxes
	/// its texts with the font's ascent and descent rounded at the drawn size.
	/// </summary>
	private const double PageWidth = 784;

	public static void Add(List<string> facts, IshikawaDocument document, string svg)
	{
		if (document.Root is not { } root)
		{
			return;
		}

		var head = Text(root);
		facts.Add(ConfigLines.Line("head", head));
		var shown = new List<string> { head };
		foreach (var (_, path, text) in Causes(root))
		{
			facts.Add(ConfigLines.Line("cause", path));
			shown.Add(text);
		}

		ErFacts.Labels(facts, shown, svg);
	}

	/// <summary>
	/// The boxes the extractor writes from the layout: the head's group, and each cause's label by its path. The
	/// extractor finds a cause's label as the first <c>text.ishikawa-label</c> in document order whose letters and digits
	/// are the cause's and that no cause before it took, and boxes a root cause's label with its <c>rect</c>.
	/// </summary>
	public static string Boxes(List<string> boxes, IshikawaDocument document, IshikawaLayout layout)
	{
		if (layout.Drawing is { } drawing && document.Root is { } root)
		{
			var scale = layout.Height is null && layout.Width > PageWidth ? PageWidth / layout.Width : 1;
			IshikawaBox Drawn(IshikawaText text) => IshikawaLayoutStep.Box(text, TextMeasurer.Default, scale);

			var head = drawing.Head;
			var headText = Drawn(head.Label);
			var headBox = new IshikawaBox(0, head.Y - (head.Height / 2), head.Width * 2.4 / 2, head.Height)
				.Union(headText with { X = headText.X + head.LabelDx, Y = headText.Y + head.LabelDy + head.Y });
			boxes.Add(StmFactsProvider.Box("head", Text(root), headBox.X, headBox.Y, headBox.Width, headBox.Height));

			var labels = new List<(string Key, IshikawaBox Box)>();
			foreach (var pair in drawing.Pairs)
			{
				foreach (var branch in pair.Branches)
				{
					labels.Add((Key(branch.Label.Key), branch.LabelBox.Union(Drawn(branch.Label))));
					labels.AddRange(branch.Bones.Select(bone => (Key(bone.Label.Key), Drawn(bone.Label))));
				}
			}

			var taken = new bool[labels.Count];
			var names = new Dictionary<string, int>(StringComparer.Ordinal);
			foreach (var (_, path, text) in Causes(root))
			{
				var want = Key(text);
				var at = want.Length == 0 ? -1 : labels.FindIndex(l => l.Key == want);
				while (at >= 0 && taken[at])
				{
					at = labels.FindIndex(at + 1, l => l.Key == want);
				}

				if (at < 0)
				{
					continue;
				}

				taken[at] = true;
				var box = labels[at].Box;
				if (box.Width == 0 && box.Height == 0)
				{
					continue;
				}

				var name = Norm(path);
				var n = names.GetValueOrDefault(name) + 1;
				names[name] = n;
				boxes.Add(StmFactsProvider.Box("cause", n > 1 ? $"{name} #{n}" : name, box.X, box.Y, box.Width, box.Height));
			}
		}

		if (layout.ViewBox is not { } viewBox)
		{
			return string.Join('\t', "canvas", "0", "0", StmFactsProvider.Number(layout.Width), StmFactsProvider.Number(layout.Height ?? 0));
		}

		return string.Join('\t', "canvas", StmFactsProvider.Number(viewBox.X), StmFactsProvider.Number(viewBox.Y), StmFactsProvider.Number(viewBox.Width), StmFactsProvider.Number(viewBox.Height));
	}

	/// <summary>Each cause below the root, depth first: the node, its path of texts and its text.</summary>
	private static IEnumerable<(IshikawaNode Node, string Path, string Text)> Causes(IshikawaNode root)
	{
		var stack = new Stack<(IshikawaNode Node, string? Parent)>();
		for (var i = root.Children.Count - 1; i >= 0; i--)
		{
			stack.Push((root.Children[i], null));
		}

		while (stack.TryPop(out var item))
		{
			var (node, parent) = item;
			var text = Text(node);
			var path = parent is null ? text : parent + " / " + text;
			yield return (node, path, text);
			for (var i = node.Children.Count - 1; i >= 0; i--)
			{
				stack.Push((node.Children[i], path));
			}
		}
	}

	private static string Text(IshikawaNode node) => FlowchartLabels.HtmlTextOf(FlowchartLabels.Sanitized(node.Text));

	/// <summary>The extractor's <c>key</c>: letters and digits, case-folded.</summary>
	private static string Key(string text)
	{
		var builder = new StringBuilder(text.Length);
		foreach (var rune in Norm(text).ToLowerInvariant().EnumerateRunes())
		{
			if (Rune.IsLetter(rune) || Rune.IsNumber(rune))
			{
				builder.Append(rune.ToString());
			}
		}

		return builder.ToString();
	}

	private static string Norm(string text) => string.Join(' ', text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
}
