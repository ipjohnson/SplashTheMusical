// Upstream: packages/mermaid/src/diagrams/treeView/renderer.ts
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Icons;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The arithmetic of <c>draw</c> and <c>drawTree</c> in <c>renderer.ts</c>. Each row is as tall as its label's
/// <c>getBBox</c> and the config's <c>paddingY</c> above and below, and is indented by <c>rowIndent</c> and
/// <c>paddingX</c> per level. The descriptions share the column 16 past the right end of the widest label, and a
/// highlighted row's background reaches 8 past the widest row, each one 10 wider than the one before.
/// </summary>
/// <remarks>
/// mermaid.js measures a label with <c>getBBox</c> before it places it. Chromium gives an SVG text the box of its line,
/// the font's ascent and descent each rounded to whole pixels about the baseline <c>dominant-baseline: middle</c> sets,
/// widened to 64ths of a pixel, united with the box of the glyphs' outlines. <see cref="Box"/> computes it, with the
/// outlines the measurer knows through <see cref="FontTableTextMeasurer"/>.
/// </remarks>
internal static class TreeViewLayoutStep
{
	private const double IconSize = 14;
	private const double IconGap = 4;
	private const double DescriptionGap = 16;

	public static TreeViewLayout Run(TreeViewDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var config = context.Config;
		var tree = config.TreeView;
		var rowIndent = tree.RowIndent ?? 10;
		var paddingX = tree.PaddingX ?? 5;
		var paddingY = tree.PaddingY ?? 5;
		var lineThickness = tree.LineThickness ?? 1;
		var family = TreeViewStyles.FontFamily(config);
		var fontSize = TreeViewStyles.FontSize(config);
		var measurer = context.TextMeasurer;

		var parts = new List<TreeViewPart>();
		var rows = new List<Row>();
		var ids = TreeViewAnimation.Ids(document);
		double totalHeight = 0;
		double totalWidth = 0;

		Row Draw(TreeViewNode? node, int depth)
		{
			context.Checkpoint.Check();
			var name = node is null ? "/" : Shown(node.Name);
			var nodeType = node?.NodeType ?? TreeViewNodeType.Directory;
			var classes = "treeView-node-label";
			if (nodeType == TreeViewNodeType.Directory)
			{
				classes += " treeView-node-dir";
			}

			if (!string.IsNullOrEmpty(node?.CssClass))
			{
				classes += " " + node.CssClass;
			}

			var indent = depth * (rowIndent + paddingX);
			var y = totalHeight;
			var dbName = node is null ? "/" : XyChartEntities.Encode(node.Name);
			var iconName = TreeViewIcons.For(node?.Icon, dbName, nodeType, tree);
			var icon = iconName is null ? null : Icon(iconName, name, context);
			var iconOffset = icon is null ? 0 : IconSize + IconGap;
			var label = Box(measurer, Pre(dbName), new FontSpec(family, fontSize, nodeType == TreeViewNodeType.Directory ? 700 : 400), 0, 0);
			var height = label.Height + (paddingY * 2);
			var labelX = indent + paddingX + iconOffset;
			var width = label.Width + (paddingX * 2) + iconOffset;
			var row = new Row(node, name, classes, new TreeViewBox(indent, y, width, height), labelX, y + (height / 2), labelX + label.Width)
			{
				Icon = icon,
				IconX = indent + paddingX,
				IconY = y + paddingY,
				Highlighted = node?.CssClass is { } cssClass && cssClass.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Contains("highlight"),
			};
			var owner = node is null ? TreeViewAnimation.RootId : ids[node];
			row.Owner = owner;
			rows.Add(row);
			parts.Add(row);
			parts.Add(new TreeViewLine(indent - rowIndent, y + (height / 2), indent, y + (height / 2)) { Owner = owner });
			totalWidth = Math.Max(totalWidth, indent + width);
			totalHeight += height;
			return row;
		}

		// processNode, depth first. mermaid.js draws the line down to a node's last child after the rows below that child.
		// It is drawn here right after the child's row and the line into it, which draws the same, so that an animated
		// tree view has it in the child's group. Chromium draws a run of only that line, between composited groups, half a
		// pixel off and grey.
		var stack = new Stack<(Row Row, List<TreeViewNode> Children, int Next)>();
		stack.Push((Draw(null, 0), document.Nodes, 0));
		while (stack.TryPop(out var frame))
		{
			if (frame.Next < frame.Children.Count)
			{
				var child = frame.Children[frame.Next];
				var drawn = Draw(child, stack.Count + 1);
				if (frame.Next == frame.Children.Count - 1)
				{
					var box = frame.Row.Box;
					parts.Add(new TreeViewLine(
						box.X + paddingX,
						box.Y + box.Height,
						box.X + paddingX,
						drawn.Box.Y + (drawn.Box.Height / 2) + (lineThickness / 2))
					{
						Owner = drawn.Owner,
					});
				}

				stack.Push((frame.Row, frame.Children, frame.Next + 1));
				stack.Push((drawn, child.Children, 0));
			}
		}

		var labelRight = rows[0].LabelRight;
		for (var i = 1; i < rows.Count; i++)
		{
			if (rows[i].LabelRight > labelRight || double.IsNaN(labelRight))
			{
				labelRight = rows[i].LabelRight;
			}
		}

		var descriptionX = labelRight + DescriptionGap;
		var descriptionFont = new FontSpec(family, fontSize, 400, FontStyle.Italic);
		foreach (var row in rows)
		{
			if (row.Node?.Description is { Length: > 0 } description)
			{
				context.Checkpoint.Check();
				var sanitized = FlowchartLabels.Sanitized(description);
				row.Description = Shown(sanitized);
				var box = Box(measurer, Pre(XyChartEntities.Encode(sanitized)), descriptionFont, 0, 0);
				totalWidth = Math.Max(totalWidth, descriptionX + box.Width + paddingX);
			}
		}

		foreach (var row in rows)
		{
			if (row.Highlighted)
			{
				var rectWidth = totalWidth - row.Box.X + 8;
				row.Highlight = new TreeViewBox(row.Box.X, row.Box.Y + 1, rectWidth, row.Box.Height - 2);
				totalWidth = Math.Max(totalWidth, row.Box.X + rectWidth + 2);
			}
		}

		for (var i = 0; i < parts.Count; i++)
		{
			if (parts[i] is Row row)
			{
				parts[i] = row.Finish(measurer, family, fontSize, descriptionX);
			}
		}

		var viewBox = new SvgViewBox(-(lineThickness / 2), 0, totalWidth, totalHeight);
		return new TreeViewLayout(totalWidth, !(tree.UseMaxWidth ?? true) ? totalHeight : null, viewBox)
		{
			Parts = parts,
			LineThickness = lineThickness,
		};
	}

	/// <summary>
	/// The <c>getBBox</c> Chromium gives an SVG <c>text</c> of one line at <paramref name="x"/> and
	/// <paramref name="y"/> with <c>dominant-baseline: middle</c>, and an empty box for an empty text.
	/// </summary>
	internal static TreeViewBox Box(ITextMeasurer measurer, string text, FontSpec font, double x, double y)
	{
		if (text.Length == 0)
		{
			return new TreeViewBox(x, y, 0, 0);
		}

		var metrics = measurer.Measure(text, font);
		var shift = (metrics.XHeight > 0 ? metrics.XHeight : font.Size / 2) / 2;
		var baseline = y + shift;
		var left = x;
		var right = x + (Math.Ceiling(metrics.Width * 64) / 64);
		var top = Math.Floor((baseline - Math.Floor(metrics.Ascent + 0.5)) * 64) / 64;
		var bottom = Math.Ceiling((baseline + Math.Floor(metrics.Descent + 0.5)) * 64) / 64;
		if (measurer is FontTableTextMeasurer inkMeasurer && inkMeasurer.Ink(text, font) is { } ink)
		{
			var line = Math.Floor(baseline * 64) / 64;
			left = Math.Min(left, x + ink.Left);
			right = Math.Max(right, x + ink.Right);
			top = Math.Min(top, line + ink.Top);
			bottom = Math.Max(bottom, line + ink.Bottom);
		}

		return new TreeViewBox(left, top, right - left, bottom - top);
	}

	/// <summary>A db text as the SVG shows it, with mermaid.js's entity codes as the characters they name.</summary>
	internal static string Shown(string text) => text.Length == 0 ? text : EntityCodes.Decode(text);

	/// <summary>
	/// The text as the stylesheet's <c>white-space: pre</c> lays it out: each tab and line end as a space, and every
	/// space kept.
	/// </summary>
	private static string Pre(string text) => text.AsSpan().IndexOfAny('\t', '\n', '\r') < 0 ? text : text.Replace('\t', ' ').Replace('\n', ' ').Replace('\r', ' ');

	/// <summary>
	/// The icon <c>getIconSVG</c> draws for a qualified name: the host's, else the <c>mermaid-treeview</c> pack's, which
	/// mermaid.js registers when the renderer loads. An icon no pack has is mermaid's unknown icon, with a warning.
	/// </summary>
	private static MermaidIcon Icon(string name, string node, DiagramRenderContext context)
	{
		var (prefix, icon) = IconRegistry.Split(name) ?? (TreeViewIcons.Prefix, name);
		var found = context.Icons.GetIcon(prefix + ":" + icon)
			?? (prefix == TreeViewIcons.Prefix ? TreeViewIcons.Pack.GetIcon(icon) : null);
		if (found is not null)
		{
			return found;
		}

		context.Report(new MermaidDiagnostic(
			DiagnosticSeverity.Warning,
			$"The icon '{name}' of the tree view row '{node}' is in no registered icon pack, so it is drawn as mermaid's unknown icon.",
			0,
			0));
		return MermaidIcons.Unknown;
	}

	/// <summary>A row while the tree is laid out: <c>positionLabel</c>'s <c>RenderInfo</c> and what the later phases add.</summary>
	private sealed class Row(TreeViewNode? node, string name, string classes, TreeViewBox box, double labelX, double centerY, double labelRight) : TreeViewPart
	{
		public TreeViewNode? Node { get; } = node;

		public string Name { get; } = name;

		public string Classes { get; } = classes;

		public TreeViewBox Box { get; } = box;

		public double LabelX { get; } = labelX;

		public double CenterY { get; } = centerY;

		public double LabelRight { get; } = labelRight;

		public MermaidIcon? Icon { get; init; }

		public double IconX { get; init; }

		public double IconY { get; init; }

		public bool Highlighted { get; init; }

		public string? Description { get; set; }

		public TreeViewBox? Highlight { get; set; }

		/// <summary>The row to draw, with the box of what its group draws at its place.</summary>
		public TreeViewRow Finish(ITextMeasurer measurer, string family, double fontSize, double descriptionX)
		{
			double minX = double.PositiveInfinity, minY = double.PositiveInfinity, maxX = double.NegativeInfinity, maxY = double.NegativeInfinity;
			void Add(TreeViewBox box)
			{
				if (box.Width == 0 && box.Height == 0)
				{
					return;
				}

				minX = Math.Min(minX, box.X);
				minY = Math.Min(minY, box.Y);
				maxX = Math.Max(maxX, box.X + box.Width);
				maxY = Math.Max(maxY, box.Y + box.Height);
			}

			if (Highlight is { } highlight)
			{
				Add(highlight);
			}

			if (Icon is not null)
			{
				// The nested svg fits its view box into the icon's square, centred, as preserveAspectRatio's default does.
				var (x, y, width, height) = TreeViewIcons.Outline(Icon);
				var (_, _, boxWidth, boxHeight, _) = Icon.Drawing();
				if (boxWidth > 0 && boxHeight > 0)
				{
					var (left, top, _, _, _) = Icon.Drawing();
					var scale = Math.Min(IconSize / boxWidth, IconSize / boxHeight);
					var dx = ((IconSize - (boxWidth * scale)) / 2) - (left * scale);
					var dy = ((IconSize - (boxHeight * scale)) / 2) - (top * scale);
					Add(new TreeViewBox(IconX + dx + (x * scale), IconY + dy + (y * scale), width * scale, height * scale));
				}
			}

			var nodeType = Node?.NodeType ?? TreeViewNodeType.Directory;
			var texts = new List<TreeViewBox> { TreeViewLayoutStep.Box(measurer, Pre(Name), new FontSpec(family, fontSize, nodeType == TreeViewNodeType.Directory ? 700 : 400), LabelX, CenterY) };
			Add(texts[0]);
			if (Description is { } description)
			{
				texts.Add(TreeViewLayoutStep.Box(measurer, Pre(description), new FontSpec(family, fontSize, 400, FontStyle.Italic), descriptionX, CenterY));
				Add(texts[1]);
			}

			return new TreeViewRow(
				Node,
				Name,
				Classes,
				Box,
				LabelX,
				CenterY,
				Icon,
				IconX,
				IconY,
				Description,
				descriptionX,
				Highlight,
				minX > maxX ? null : new TreeViewBox(minX, minY, maxX - minX, maxY - minY))
			{
				Owner = Owner,
				Texts = texts,
			};
		}
	}
}
