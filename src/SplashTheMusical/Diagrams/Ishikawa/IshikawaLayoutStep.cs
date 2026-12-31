// Upstream: packages/mermaid/src/diagrams/ishikawa/ishikawaRenderer.ts
using System.Globalization;
using System.Text;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// The arithmetic of <c>draw</c> in <c>ishikawaRenderer.ts</c> at mermaid 12.3.0: the spine as long as the larger side's
/// share of the descendants, the head, each cause's branch at 82 degrees from the spine, the causes below it on bones
/// placed by <c>flattenTree</c>, each pair of branches left of the texts of the pair before, and the viewBox round it
/// all with <c>diagramPadding</c>.
/// </summary>
/// <remarks>
/// <para>
/// <c>draw</c> places the parts by the <c>getBBox</c> of texts. Chromium boxes a line of text by its width in its font,
/// placed by <c>text-anchor</c>, and from the font's ascent above its baseline to its descent below it, each rounded to
/// a whole pixel. The styles move the baseline: <c>middle</c> puts it half the x-height below the text's y and
/// <c>hanging</c> 0.8 of the rounded ascent below it. Chromium also takes in a glyph that reaches below the descent, such
/// as a <c>y</c>, which STM leaves out.
/// </para>
/// <para>
/// mermaid.js runs on text whose entity codes <c>encodeEntities</c> turned into placeholders, such as <c>ﬂ°quot¶ß</c>
/// for <c>#quot;</c>, and <c>sanitizeText</c> cleaned. So the texts are wrapped and measured with the placeholders, and
/// the drawn text has the characters the codes name. The <c>handDrawn</c> look's rough.js lines and outlines are drawn
/// in the <c>classic</c> look. mermaid.js draws nothing for a diagram without a root, and the browser gives the SVG its
/// page's width and 150 pixels.
/// </para>
/// </remarks>
internal static class IshikawaLayoutStep
{
	private const double FontSizeDefault = 14;
	private const double SpineBaseLength = 250;
	private const double BoneStub = 30;
	private const double BoneBase = 60;
	private const double BonePerChild = 5;
	private const double HeadFontSize = 14;
	private const int HeadFontWeight = 600;

	/// <summary>The width of the oracle page's body, which an SVG without a viewBox takes.</summary>
	internal const double EmptyWidth = 784;

	/// <summary>The height a browser gives an SVG without a viewBox or a height.</summary>
	internal const double EmptyHeight = 150;

	private static readonly double Angle = 82 * Math.PI / 180;
	private static readonly double CosA = JsMath.Cos(Angle);
	private static readonly double SinA = JsMath.Sin(Angle);

	public static IshikawaLayout Run(IshikawaDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return document.Root is { } root ? new Step(context).Run(root) : new IshikawaLayout(EmptyWidth, EmptyHeight);
	}

	/// <summary>An entry of <c>flattenTree</c>: a cause below a cause, with its text wrapped at 15 characters.</summary>
	private readonly struct Entry(string text, int depth, int parentIndex, int childCount, IshikawaNode node)
	{
		public string Text { get; } = text;

		public int Depth { get; } = depth;

		public int ParentIndex { get; } = parentIndex;

		public int ChildCount { get; } = childCount;

		public IshikawaNode Node { get; } = node;
	}

	/// <summary>A bone causes below it attach to: its line and how many of its children are drawn.</summary>
	private sealed class Bone(double x0, double y0, double x1, double y1, int childCount)
	{
		public double X0 { get; } = x0;

		public double Y0 { get; } = y0;

		public double X1 { get; } = x1;

		public double Y1 { get; } = y1;

		public int ChildCount { get; } = childCount;

		public int ChildrenDrawn { get; set; }
	}

	private sealed class Step(DiagramRenderContext context)
	{
		private readonly ITextMeasurer _measurer = context.TextMeasurer;
		private readonly double _fontSize = context.Config.FontSize ?? FontSizeDefault;
		private readonly FontSpec _labelFont = new(FontFamily(context.Config), LabelFontSize(context.Config));
		private readonly FontSpec _headFont = new(FontFamily(context.Config), HeadFontSize, HeadFontWeight);

		public IshikawaLayout Run(IshikawaNode root)
		{
			var config = context.Config;
			var padding = config.Ishikawa.DiagramPadding ?? 20;
			var useMaxWidth = config.Ishikawa.UseMaxWidth ?? false;
			var causes = root.Children;

			var spineX = 0.0;
			var spineY = SpineBaseLength;
			var head = Head(DbText(root.Text), root);
			var pairs = new List<IshikawaPair>();
			if (causes.Count > 0)
			{
				spineX -= 20;
				var (upperTotal, upperMax) = SideStats(causes, 0);
				var (lowerTotal, lowerMax) = SideStats(causes, 1);
				var descendantTotal = upperTotal + lowerTotal;
				var upperLen = SpineBaseLength;
				var lowerLen = SpineBaseLength;
				if (descendantTotal > 0)
				{
					var pool = SpineBaseLength * 2;
					var minLen = SpineBaseLength * 0.3;
					upperLen = Math.Max(minLen, pool * (upperTotal / (double)descendantTotal));
					lowerLen = Math.Max(minLen, pool * (lowerTotal / (double)descendantTotal));
				}

				var minSpacing = _fontSize * 2;
				upperLen = Math.Max(upperLen, upperMax * minSpacing);
				lowerLen = Math.Max(lowerLen, lowerMax * minSpacing);
				spineY = Math.Max(upperLen, SpineBaseLength);

				var pairCount = (causes.Count + 1) / 2;
				for (var p = 0; p < pairCount; p++)
				{
					context.Checkpoint.Check();
					var branches = new List<IshikawaBranch>(2);
					branches.Add(Branch(causes[p * 2], spineX, spineY, -1, upperLen));
					if ((p * 2) + 1 < causes.Count)
					{
						branches.Add(Branch(causes[(p * 2) + 1], spineX, spineY, 1, lowerLen));
					}

					var left = double.PositiveInfinity;
					foreach (var branch in branches)
					{
						left = Math.Min(left, branch.Label.Box.X);
						foreach (var bone in branch.Bones)
						{
							left = Math.Min(left, bone.Label.Box.X);
						}
					}

					spineX = left;
					pairs.Add(new IshikawaPair(branches));
				}
			}

			var headBox = head.Box with { Y = head.Box.Y + spineY };
			head = new IshikawaHead(spineY, head.Width, head.Height, head.Label, head.LabelDx, head.LabelDy, headBox) { Node = head.Node };
			var spine = new IshikawaLine(spineX, spineY, 0, spineY);
			var bounds = IshikawaBox.Of(spine).Union(head.Box);
			foreach (var pair in pairs)
			{
				foreach (var branch in pair.Branches)
				{
					bounds = bounds.Union(IshikawaBox.Of(branch.Line)).Union(branch.LabelBox).Union(branch.Label.Box);
					foreach (var bone in branch.Bones)
					{
						bounds = bounds.Union(IshikawaBox.Of(bone.Line)).Union(bone.Label.Box);
					}
				}
			}

			var width = bounds.Width + (padding * 2);
			var height = bounds.Height + (padding * 2);
			return new IshikawaLayout(width, useMaxWidth ? null : height)
			{
				ViewBox = new SvgViewBox(bounds.X - padding, bounds.Y - padding, width, height),
				Drawing = new IshikawaDrawing("ishikawa-arrow-" + context.SvgId, spine, head, pairs),
				Root = root,
			};
		}

		/// <summary>
		/// <c>drawHead</c> at the origin: the effect's text wrapped to the characters 110 pixels hold, and the head's path
		/// round it. <see cref="Run"/> moves it down to the spine.
		/// </summary>
		private IshikawaHead Head(string text, IshikawaNode node)
		{
			var maxChars = Math.Max(6, Math.Floor(110 / (_fontSize * 0.6)));
			var label = Text("ishikawa-head-label", "start", "middle", "middle", 0, 0, Wrap(text, maxChars), _headFont);
			var tb = label.Box;
			var w = Math.Max(60, tb.Width + 6);
			var h = Math.Max(40, (tb.Height * 2) + 40);
			var dx = ((w - tb.Width) / 2) - tb.X + 3;
			var dy = -tb.Y - (tb.Height / 2);

			// The path's tight box: the curve from the bottom back to the top reaches 1.2 w at its middle.
			var path = new IshikawaBox(0, -h / 2, w * 2.4 / 2, h);
			var box = path.Union(tb with { X = tb.X + dx, Y = tb.Y + dy });
			return new IshikawaHead(0, w, h, label, dx, dy, box) { Node = node };
		}

		/// <summary><c>drawBranch</c>: a cause of the root, its label and the causes below it.</summary>
		private IshikawaBranch Branch(IshikawaNode node, double startX, double startY, int direction, double length)
		{
			var children = node.Children;
			var lineLen = length * (children.Count > 0 ? 1 : 0.2);
			var dx = -CosA * lineLen;
			var dy = SinA * lineLen * direction;
			var endX = startX + dx;
			var endY = startY + dy;
			var line = new IshikawaLine(startX, startY, endX, endY);

			var label = Text("ishikawa-label cause", "middle", "middle", "middle", endX, endY + (11 * direction), DbText(node.Text), _labelFont);
			var tb = label.Box;
			var labelBox = new IshikawaBox(tb.X - 20, tb.Y - 2, tb.Width + 40, tb.Height + 4);
			if (children.Count == 0)
			{
				return new IshikawaBranch(line, labelBox, label, []) { Node = node };
			}

			var (entries, yOrder) = FlattenTree(children, direction);
			var entryCount = entries.Count;
			var ys = new double[entryCount];
			for (var slot = 0; slot < yOrder.Count; slot++)
			{
				ys[yOrder[slot]] = startY + (dy * ((slot + 1) / (double)(entryCount + 1)));
			}

			var bones = new Dictionary<int, Bone> { [-1] = new Bone(startX, startY, endX, endY, children.Count) };
			var diagonalX = -CosA;
			var diagonalY = SinA * direction;
			var oddClass = direction < 0 ? "ishikawa-label up" : "ishikawa-label down";
			string? oddBaseline = direction < 0 ? null : "hanging";
			var drawn = new List<IshikawaBone>(entryCount);
			for (var i = 0; i < entryCount; i++)
			{
				context.Checkpoint.Check();
				var e = entries[i];
				var y = ys[i];
				var par = bones[e.ParentIndex];
				double bx0;
				double by0;
				double bx1;
				IshikawaText text;
				if (e.Depth % 2 == 0)
				{
					var dyP = par.Y1 - par.Y0;
					bx0 = Lerp(par.X0, par.X1, dyP != 0 && !double.IsNaN(dyP) ? (y - par.Y0) / dyP : 0.5);
					by0 = y;
					bx1 = bx0 - (e.ChildCount > 0 ? BoneBase + (e.ChildCount * BonePerChild) : BoneStub);
					text = Text("ishikawa-label align", "end", "end", "middle", bx1, y, e.Text, _labelFont);
					drawn.Add(new IshikawaBone(new IshikawaLine(bx0, y, bx1, y), text) { Node = e.Node });
				}
				else
				{
					var k = par.ChildrenDrawn++;
					bx0 = Lerp(par.X0, par.X1, (par.ChildCount - k) / (double)(par.ChildCount + 1));
					by0 = par.Y0;
					bx1 = bx0 + (diagonalX * ((y - by0) / diagonalY));
					text = Text(oddClass, "end", "end", oddBaseline, bx1, y, e.Text, _labelFont);
					drawn.Add(new IshikawaBone(new IshikawaLine(bx0, by0, bx1, y), text) { Node = e.Node });
				}

				if (e.ChildCount > 0)
				{
					bones[i] = new Bone(bx0, by0, bx1, y, e.ChildCount);
				}
			}

			return new IshikawaBranch(line, labelBox, label, drawn) { Node = node };
		}

		/// <summary>
		/// <c>flattenTree</c>: the causes below a cause depth first, in reverse order above the spine, and the order of
		/// their ys, where an even depth comes before the causes below it and an odd depth after them.
		/// </summary>
		private static (List<Entry> Entries, List<int> YOrder) FlattenTree(List<IshikawaNode> children, int direction)
		{
			var entries = new List<Entry>();
			var yOrder = new List<int>();

			// A frame is a list of siblings being walked; an odd-depth node's slot is taken when its frame below ends.
			var stack = new Stack<(List<IshikawaNode> Nodes, int Next, int ParentIndex, int Depth, int After)>();
			stack.Push((children, 0, -1, 2, -1));
			while (stack.TryPop(out var frame))
			{
				var (nodes, next, parentIndex, depth, after) = frame;
				if (next >= nodes.Count)
				{
					if (after >= 0)
					{
						yOrder.Add(after);
					}

					continue;
				}

				stack.Push((nodes, next + 1, parentIndex, depth, after));
				var child = nodes[direction == -1 ? nodes.Count - 1 - next : next];
				var index = entries.Count;
				var grandchildren = child.Children;
				entries.Add(new Entry(Wrap(DbText(child.Text), 15), depth, parentIndex, grandchildren.Count, child));
				if (depth % 2 == 0)
				{
					yOrder.Add(index);
					if (grandchildren.Count > 0)
					{
						stack.Push((grandchildren, 0, index, depth + 1, -1));
					}
				}
				else if (grandchildren.Count > 0)
				{
					stack.Push((grandchildren, 0, index, depth + 1, index));
				}
				else
				{
					yOrder.Add(index);
				}
			}

			return (entries, yOrder);
		}

		/// <summary>
		/// <c>drawMultilineText</c>: a line per <c>&lt;br&gt;</c> or line break, the first at <paramref name="y"/> less
		/// half the height of the lines after it, and the text's box as Chromium gives it.
		/// </summary>
		/// <param name="attributeAnchor">The <c>text-anchor</c> attribute <c>drawMultilineText</c> writes.</param>
		/// <param name="anchor">The <c>text-anchor</c> the styles give the text.</param>
		/// <param name="baseline">The <c>dominant-baseline</c> the styles give the text.</param>
		private IshikawaText Text(string className, string attributeAnchor, string anchor, string? baseline, double x, double y, string text, FontSpec font)
		{
			var lines = SplitLines(text);
			var lh = _fontSize * 1.05;
			var top = y - ((lines.Count - 1) * lh / 2);
			var shown = new List<string>(lines.Count);
			foreach (var line in lines)
			{
				shown.Add(Shown(line));
			}

			var drawn = new IshikawaText(className, attributeAnchor, anchor, baseline, x, top, lh, shown, lines, font, default);
			return drawn.WithBox(Box(drawn, _measurer, 1));
		}
	}

	/// <summary>
	/// The <c>getBBox</c> Chromium gives <paramref name="text"/> in an SVG drawn at <paramref name="scale"/> of its size:
	/// it rounds the font's ascent and descent to whole pixels at the drawn size. A line takes the width of its text
	/// with its white space collapsed, and an empty line no room. A text without a line that takes room is boxed at its
	/// first line's origin.
	/// </summary>
	internal static IshikawaBox Box(IshikawaText text, ITextMeasurer measurer, double scale)
	{
		var font = text.Font;
		var metrics = measurer.Measure("x", font);
		var ascent = Math.Floor((metrics.Ascent * scale) + 0.5) / scale;
		var descent = Math.Floor((metrics.Descent * scale) + 0.5) / scale;
		var shift = text.Baseline switch
		{
			"middle" => (metrics.XHeight > 0 ? metrics.XHeight : font.Size / 2) / 2,
			"hanging" => 0.8 * ascent,
			_ => 0,
		};

		IshikawaBox? box = null;
		for (var i = 0; i < text.Measured.Count; i++)
		{
			var line = Collapsed(text.Measured[i], first: i == 0, last: i == text.Measured.Count - 1);
			if (line.Length == 0)
			{
				continue;
			}

			var width = measurer.Measure(line, font).Width;
			var left = text.BoxAnchor switch
			{
				"middle" => text.X - (width / 2),
				"end" => text.X - width,
				_ => text.X,
			};
			var lineBox = new IshikawaBox(left, text.Y + (i * text.LineHeight) + shift - ascent, width, ascent + descent);
			box = box is { } b ? b.Union(lineBox) : lineBox;
		}

		return box ?? new IshikawaBox(text.X, text.Y, 0, 0);
	}

	/// <summary>
	/// A line as SVG text lays it out: each run of spaces, tabs and line breaks as one space, without the space at the
	/// start of the text's first line or at the end of its last.
	/// </summary>
	private static string Collapsed(string line, bool first, bool last)
	{
		if (!line.AsSpan().ContainsAny(" \t\n\r"))
		{
			return line;
		}

		var output = new StringBuilder(line.Length);
		foreach (var c in line)
		{
			var space = c is ' ' or '\t' or '\n' or '\r';
			if (!space)
			{
				output.Append(c);
			}
			else if ((output.Length > 0 || !first) && (output.Length == 0 || output[^1] != ' '))
			{
				output.Append(' ');
			}
		}

		if (last && output.Length > 0 && output[^1] == ' ')
		{
			output.Length--;
		}

		return output.ToString();
	}

	/// <summary>
	/// <c>sideStats</c> of the causes at <paramref name="first"/> and every second one after it: the sum and the largest
	/// of their counts of descendants.
	/// </summary>
	private static (int Total, int Max) SideStats(List<IshikawaNode> causes, int first)
	{
		var total = 0;
		var max = 0;
		for (var i = first; i < causes.Count; i += 2)
		{
			var descendants = Descendants(causes[i]);
			total += descendants;
			max = Math.Max(max, descendants);
		}

		return (total, max);
	}

	private static int Descendants(IshikawaNode node)
	{
		var count = 0;
		var stack = new Stack<IshikawaNode>();
		stack.Push(node);
		while (stack.TryPop(out var next))
		{
			foreach (var child in next.Children)
			{
				count++;
				stack.Push(child);
			}
		}

		return count;
	}

	private static double Lerp(double a, double b, double t) => a + ((b - a) * t);

	/// <summary>
	/// The text the db holds: <c>encodeEntities</c>'s placeholders for <c>#name;</c> and <c>#123;</c>, then
	/// <c>sanitizeText</c>.
	/// </summary>
	internal static string DbText(string text)
	{
		if (!text.Contains('#', StringComparison.Ordinal))
		{
			return FlowchartLabels.Sanitized(text);
		}

		var output = new StringBuilder(text.Length + 8);
		var i = 0;
		while (i < text.Length)
		{
			var end = i + 1;
			if (text[i] == '#')
			{
				while (end < text.Length && FlowchartText.IsWordChar(text[end]))
				{
					end++;
				}
			}

			if (text[i] == '#' && end > i + 1 && end < text.Length && text[end] == ';')
			{
				var inner = text.AsSpan(i + 1, end - i - 1);
				output.Append(inner.ContainsAnyExceptInRange('0', '9') ? "ﬂ°" : "ﬂ°°").Append(inner).Append("¶ß");
				i = end + 1;
			}
			else
			{
				output.Append(text[i]);
				i++;
			}
		}

		return FlowchartLabels.Sanitized(output.ToString());
	}

	/// <summary>
	/// The text the browser shows for <paramref name="text"/>: <c>decodeEntities</c> turns each placeholder into an
	/// entity reference, which the HTML parser reads as the character it names.
	/// </summary>
	internal static string Shown(string text)
	{
		var at = text.IndexOf('ﬂ', StringComparison.Ordinal);
		if (at < 0)
		{
			return text;
		}

		var output = new StringBuilder(text.Length);
		var i = 0;
		while (at >= 0)
		{
			var start = at + 1;
			var end = text.IndexOf("¶ß", start, StringComparison.Ordinal);
			if (start < text.Length && text[start] == '°' && end > start)
			{
				var inner = text.AsSpan(start, end - start).TrimStart('°');
				output.Append(text, i, at - i);
				output.Append(EntityCodes.Decode("#" + inner.ToString() + ";"));
				i = end + 2;
			}

			at = text.IndexOf('ﬂ', Math.Max(i, at + 1));
		}

		return output.Append(text, i, text.Length - i).ToString();
	}

	/// <summary><c>wrapText</c>: the words, split at runs of space, as many to a line as fit in <paramref name="maxChars"/>.</summary>
	internal static string Wrap(string text, double maxChars)
	{
		if (text.Length <= maxChars)
		{
			return text;
		}

		var lines = new List<StringBuilder>();
		foreach (var word in JsSpaceSplit(text))
		{
			if (lines.Count > 0 && lines[^1].Length + 1 + word.Length <= maxChars)
			{
				lines[^1].Append(' ').Append(word);
			}
			else
			{
				lines.Add(new StringBuilder(word));
			}
		}

		return string.Join('\n', lines);
	}

	/// <summary><c>text.split(/\s+/)</c>, with the empty words at the ends JavaScript gives.</summary>
	private static List<string> JsSpaceSplit(string text)
	{
		var words = new List<string>();
		var start = 0;
		var i = 0;
		while (i < text.Length)
		{
			if (!IsJsSpace(text[i]))
			{
				i++;
				continue;
			}

			words.Add(text[start..i]);
			while (i < text.Length && IsJsSpace(text[i]))
			{
				i++;
			}

			start = i;
		}

		words.Add(text[start..]);
		return words;
	}

	private static bool IsJsSpace(char c) => c == '﻿' || (c != '\u0085' && char.IsWhiteSpace(c));

	/// <summary><c>splitLines</c>: <c>text.split(/&lt;br\s*\/?&gt;|\n/)</c>.</summary>
	internal static List<string> SplitLines(string text)
	{
		var lines = new List<string>();
		var start = 0;
		var i = 0;
		while (i < text.Length)
		{
			var end = text[i] == '\n' ? i + 1 : BreakEnd(text, i);
			if (end < 0)
			{
				i++;
				continue;
			}

			lines.Add(text[start..i]);
			start = i = end;
		}

		lines.Add(text[start..]);
		return lines;
	}

	/// <summary>The end of <c>&lt;br\s*\/?&gt;</c> at <paramref name="at"/>, or -1.</summary>
	private static int BreakEnd(string text, int at)
	{
		if (!text.AsSpan(at).StartsWith("<br", StringComparison.Ordinal))
		{
			return -1;
		}

		var i = at + 3;
		while (i < text.Length && IsJsSpace(text[i]))
		{
			i++;
		}

		if (i < text.Length && text[i] == '/')
		{
			i++;
		}

		return i < text.Length && text[i] == '>' ? i + 1 : -1;
	}

	private static string FontFamily(MermaidConfig config) =>
		(ThemeString(config, "fontFamily") ?? config.FontFamily ?? "").TrimEnd(';');

	/// <summary>
	/// The <c>font-size</c> of <c>.ishikawa text</c>, the theme's <c>fontSize</c>. A value that is not a length in
	/// pixels is dropped, and the text keeps the browser's 16 pixels.
	/// </summary>
	private static double LabelFontSize(MermaidConfig config)
	{
		var text = ThemeString(config, "fontSize").AsSpan().Trim();
		return text.EndsWith("px", StringComparison.Ordinal)
			&& double.TryParse(text[..^2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels)
			? pixels
			: 16;
	}

	private static string? ThemeString(MermaidConfig config, string name) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables[name] is { Kind: MermaidValueKind.String } value ? value.String : null;
}
