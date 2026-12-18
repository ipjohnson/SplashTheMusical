// Upstream: packages/mermaid/src/diagrams/railroad/railroadRenderer.ts
// Upstream: packages/mermaid/src/diagrams/railroad/railroadDb.ts
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// The arithmetic of <c>RailroadRenderer</c> in <c>railroadRenderer.ts</c>: each expression is laid out from its
/// children's dimensions, each rule below the one before, and the canvas from the widest rule.
/// </summary>
/// <remarks>
/// <para>
/// mermaid.js measures a text with the <c>getBBox</c> of a <c>text</c> in the options' font, on the alphabetic baseline.
/// Chromium gives it the font's ascent and descent rounded to whole pixels, the advance widened to 64ths of a pixel,
/// united with the box of the glyphs' outlines, as floats. The rule name is measured in the regular weight, though the
/// stylesheet draws it bold.
/// </para>
/// <para>
/// The db keeps each text through <c>sanitizeText</c>, and the SVG shows it with mermaid's entity codes as the
/// characters they name. The text is measured before <c>decodeEntities</c> puts the codes back, so a code is measured
/// as <c>encodeEntities</c>' placeholder.
/// </para>
/// <para>
/// An exception <c>a - b</c> is drawn as the sequence <c>ebnfParser.ts</c> gives the db: the element, the terminal
/// <c>-</c> and the exception. A PEG lookahead is drawn as the special node <c>pegParser.ts</c> gives it, of
/// <see cref="RailroadText.LookaheadText"/>.
/// </para>
/// </remarks>
internal static class RailroadLayoutStep
{
	private const double EmptyWidth = 200;

	private const double EmptyHeight = 100;

	public static RailroadLayout Run(RailroadDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var options = RailroadStyleOptions.From(context.Config);
		var useMaxWidth = context.Config.Railroad.UseMaxWidth ?? true;
		var font = new FontSpec(options.FontFamily, options.FontSize);
		var cornerRadius = context.Look.CornerRadius;
		if (document.Rules.Count == 0)
		{
			return new RailroadLayout(EmptyWidth, useMaxWidth ? null : EmptyHeight, new SvgViewBox(0, 0, EmptyWidth, EmptyHeight))
			{
				Font = font,
				CornerRadius = cornerRadius,
			};
		}

		var builder = new Builder(options, context.TextMeasurer, font, context.Checkpoint);
		var ids = RailroadAnimation.Ids(document);
		var rules = new List<RailroadRuleDrawing>(document.Rules.Count);
		var y = options.Padding;
		double maxWidth = 0;
		for (var i = 0; i < document.Rules.Count; i++)
		{
			var (drawing, height, width) = builder.Rule(document.Rules[i], y);
			var boxes = 0;
			Own(drawing.Definition, ids[i].Boxes, ref boxes);
			rules.Add(drawing with { Owner = ids[i].Id });
			y += height + options.VerticalSeparation;
			maxWidth = Math.Max(maxWidth, width);
		}

		var totalWidth = maxWidth + (options.Padding * 2);
		var totalHeight = y + options.Padding;
		return new RailroadLayout(totalWidth, useMaxWidth ? null : totalHeight, new SvgViewBox(0, 0, totalWidth, totalHeight))
		{
			Rules = rules,
			Font = font,
			CornerRadius = cornerRadius,
		};
	}

	/// <summary>Gives each box of <paramref name="item"/>, depth first, the next of <paramref name="ids"/>.</summary>
	private static void Own(RailroadItem item, IReadOnlyList<(string Id, string Text)> ids, ref int next)
	{
		if (item.Kind is RailroadItemKind.Terminal or RailroadItemKind.Nonterminal or RailroadItemKind.Special)
		{
			item.Owner = ids[next++].Id;
			return;
		}

		foreach (var child in item.Children)
		{
			Own(child, ids, ref next);
		}
	}

	/// <summary>
	/// The width and height of the <c>getBBox</c> Chromium gives a <c>text</c> of <paramref name="text"/> in
	/// <paramref name="font"/>, with its white space collapsed as the SVG lays it out, and 0 by 0 for a text that shows
	/// nothing.
	/// </summary>
	internal static (double Width, double Height) Measure(ITextMeasurer measurer, string text, FontSpec font)
	{
		var shown = Collapse(text);
		if (shown.Length == 0)
		{
			return (0, 0);
		}

		var metrics = measurer.Measure(shown, font);
		double left = 0;
		var right = Math.Ceiling(metrics.Width * 64) / 64;
		var top = -Math.Floor(metrics.Ascent + 0.5);
		var bottom = Math.Floor(metrics.Descent + 0.5);
		if (measurer is FontTableTextMeasurer inkMeasurer && inkMeasurer.Ink(shown, font) is { } ink)
		{
			left = Math.Min(left, ink.Left);
			right = Math.Max(right, ink.Right);
			top = Math.Min(top, ink.Top);
			bottom = Math.Max(bottom, ink.Bottom);
		}

		return ((float)(right - left), (float)(bottom - top));
	}

	/// <summary>The text of a db value as the SVG shows it: sanitized, with mermaid's entity codes as their characters.</summary>
	internal static string Shown(string text) => EntityCodes.Decode(FlowchartLabels.Sanitized(text));

	/// <summary>The text of a db value as <c>measureText</c> measures it, with <c>encodeEntities</c>' placeholders.</summary>
	internal static string Measured(string text) => Encoded(FlowchartLabels.Sanitized(text));

	private static string Collapse(string text) =>
		text.AsSpan().IndexOfAny(" \t\n\r") < 0 ? text : string.Join(' ', text.Split([' ', '\t', '\n', '\r'], StringSplitOptions.RemoveEmptyEntries));

	/// <summary>
	/// The text as the DOM holds it when <c>measureText</c> measures it: each <c>#name;</c> or <c>#123;</c> as
	/// <c>encodeEntities</c>' placeholder, <c>ﬂ°name¶ß</c> or <c>ﬂ°°123¶ß</c>.
	/// </summary>
	private static string Encoded(string text)
	{
		if (!text.Contains('#', StringComparison.Ordinal))
		{
			return text;
		}

		var builder = new StringBuilder(text.Length + 8);
		var i = 0;
		while (i < text.Length)
		{
			var end = i + 1;
			while (text[i] == '#' && end < text.Length && IsWord(text[end]))
			{
				end++;
			}

			if (text[i] != '#' || end == i + 1 || end >= text.Length || text[end] != ';')
			{
				builder.Append(text[i]);
				i++;
				continue;
			}

			var inner = text.AsSpan(i + 1, end - i - 1);
			builder.Append(IsInteger(inner) ? "ﬂ°°" : "ﬂ°").Append(inner).Append("¶ß");
			i = end + 1;
		}

		return builder.ToString();
	}

	private static bool IsWord(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

	private static bool IsInteger(ReadOnlySpan<char> text)
	{
		foreach (var c in text)
		{
			if (!char.IsAsciiDigit(c))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The methods of <c>RailroadRenderer</c> that lay out, with its <c>textCache</c>.</summary>
	private sealed class Builder(RailroadStyleOptions options, ITextMeasurer measurer, FontSpec font, Checkpoint checkpoint)
	{
		private readonly Dictionary<string, (double Width, double Height)> _textCache = new(StringComparer.Ordinal);

		private (double Width, double Height) MeasureText(string text)
		{
			if (!_textCache.TryGetValue(text, out var dimensions))
			{
				dimensions = Measure(measurer, text, font);
				_textCache[text] = dimensions;
			}

			return dimensions;
		}

		/// <summary><c>renderRule</c>: the drawing, the height the next rule is moved down by and the rule's width.</summary>
		public (RailroadRuleDrawing Drawing, double Height, double Width) Rule(RailroadRule rule, double y)
		{
			checkpoint.Check();
			var nameWidth = MeasureText(Measured(rule.Name) + " =").Width + 20;
			var definitionX = nameWidth + 20;
			var result = Expression(rule.Definition);
			var baselineY = Math.Max(20, result.Up);
			var definitionY = baselineY - result.Up;
			var endX = definitionX + result.Width + 10;
			var drawing = new RailroadRuleDrawing(Shown(rule.Name) + " =", y, definitionX, definitionY, baselineY, nameWidth, endX, options.MarkerRadius, result);
			var height = Math.Max(40, definitionY + result.Height + (options.Padding * 2));
			return (drawing, height, endX + options.MarkerRadius);
		}

		private RailroadItem Expression(RailroadExpression expression) => expression switch
		{
			RailroadTerminal terminal => Box(RailroadItemKind.Terminal, Shown(terminal.Value), Measured(terminal.Value)),
			RailroadNonterminal nonterminal => Box(RailroadItemKind.Nonterminal, Shown(nonterminal.Name), Measured(nonterminal.Name)),
			RailroadSpecial special => Box(RailroadItemKind.Special, "? " + Shown(special.Text) + " ?", "? " + Measured(special.Text) + " ?"),
			RailroadSequence sequence => Sequence(sequence.Elements),
			RailroadChoice choice => Choice(choice.Alternatives),
			RailroadOptional optional => Optional(optional.Element),
			RailroadRepetition repetition => Repetition(repetition.Element, repetition.Min),
			RailroadExclusion exclusion => Sequence([exclusion.Element, NewTerminal("-"), exclusion.Except]),
			RailroadLookahead lookahead => Expression(NewSpecial(RailroadText.LookaheadText(lookahead))),
			_ => throw new InvalidOperationException($"Unknown node type: {expression.GetType().Name}"),
		};

		private static RailroadTerminal NewTerminal(string value) => new() { Value = value };

		private static RailroadSpecial NewSpecial(string text) => new() { Text = text };

		/// <summary><c>renderTerminal</c>, <c>renderNonTerminal</c> and <c>renderSpecial</c>: the text and the padding round it.</summary>
		private RailroadItem Box(RailroadItemKind kind, string shown, string measured)
		{
			var (textWidth, textHeight) = MeasureText(measured);
			var width = textWidth + (options.Padding * 2);
			var height = textHeight + (options.Padding * 2);
			return new RailroadItem(kind, width, height, height / 2, height / 2) { Text = shown };
		}

		private RailroadItem Sequence(List<RailroadExpression> elements)
		{
			checkpoint.Check();
			var rendered = new RailroadItem[elements.Count];
			for (var i = 0; i < elements.Count; i++)
			{
				rendered[i] = Expression(elements[i]);
			}

			double totalWidth = 0;
			double maxUp = 0;
			double maxDown = 0;
			foreach (var r in rendered)
			{
				totalWidth += r.Width;
				maxUp = Math.Max(maxUp, r.Up);
				maxDown = Math.Max(maxDown, r.Down);
			}

			totalWidth += (rendered.Length - 1) * options.HorizontalSeparation;
			var paths = new List<RailroadPath>(Math.Max(0, rendered.Length - 1));
			double x = 0;
			for (var i = 0; i < rendered.Length; i++)
			{
				var r = rendered[i];
				Place(r, x, maxUp - r.Up);
				if (i < rendered.Length - 1)
				{
					var lineX1 = x + r.Width;
					var lineX2 = lineX1 + options.HorizontalSeparation;
					paths.Add(new RailroadPath(i, new PathBuilder().MoveTo(lineX1, maxUp).LineTo(lineX2, maxUp).Build()));
				}

				x += r.Width + options.HorizontalSeparation;
			}

			return new RailroadItem(RailroadItemKind.Sequence, totalWidth, maxUp + maxDown, maxUp, maxDown) { Children = rendered, Paths = paths };
		}

		private RailroadItem Choice(List<RailroadExpression> alternatives)
		{
			checkpoint.Check();
			var rendered = new RailroadItem[alternatives.Count];
			for (var i = 0; i < alternatives.Count; i++)
			{
				rendered[i] = Expression(alternatives[i]);
			}

			double maxWidth = 0;
			double totalHeight = 0;
			foreach (var r in rendered)
			{
				maxWidth = Math.Max(maxWidth, r.Width);
				totalHeight += r.Height;
			}

			totalHeight += (rendered.Length - 1) * options.VerticalSeparation;
			var arcRadius = options.ArcRadius;
			var totalWidth = maxWidth + (arcRadius * 4);
			var centerY = totalHeight / 2;
			var paths = new List<RailroadPath>(rendered.Length * 2);
			double y = 0;
			for (var i = 0; i < rendered.Length; i++)
			{
				var r = rendered[i];
				var elemY = y;
				var elemCenterY = elemY + r.Up;
				var elemX = (arcRadius * 2) + ((maxWidth - r.Width) / 2);
				Place(r, elemX, elemY);

				var left = new PathBuilder();
				var isBelowCenter = elemCenterY > centerY;
				if (elemCenterY == centerY)
				{
					left.MoveTo(0, centerY).LineTo(elemX, elemCenterY);
				}
				else
				{
					left.MoveTo(0, centerY)
						.ArcTo(arcRadius, false, isBelowCenter, arcRadius, centerY + (isBelowCenter ? arcRadius : -arcRadius))
						.LineTo(arcRadius, elemCenterY - (isBelowCenter ? arcRadius : -arcRadius))
						.ArcTo(arcRadius, false, !isBelowCenter, arcRadius * 2, elemCenterY)
						.LineTo(elemX, elemCenterY);
				}

				paths.Add(new RailroadPath(i, left.Build()));

				var right = new PathBuilder();
				var rightStart = elemX + r.Width;
				var rightLaneX = totalWidth - (arcRadius * 2);
				if (elemCenterY == centerY)
				{
					right.MoveTo(rightStart, elemCenterY).LineTo(totalWidth, centerY);
				}
				else
				{
					right.MoveTo(rightStart, elemCenterY)
						.LineTo(rightLaneX, elemCenterY)
						.ArcTo(arcRadius, false, !isBelowCenter, totalWidth - arcRadius, elemCenterY + (isBelowCenter ? -arcRadius : arcRadius))
						.LineTo(totalWidth - arcRadius, centerY + (isBelowCenter ? arcRadius : -arcRadius))
						.ArcTo(arcRadius, false, isBelowCenter, totalWidth, centerY);
				}

				paths.Add(new RailroadPath(i, right.Build()));
				y += r.Height + options.VerticalSeparation;
			}

			return new RailroadItem(RailroadItemKind.Choice, totalWidth, totalHeight, centerY, totalHeight - centerY) { Children = rendered, Paths = paths };
		}

		private RailroadItem Optional(RailroadExpression element)
		{
			checkpoint.Check();
			var inner = Expression(element);
			var arcRadius = options.ArcRadius;
			var arcHeight = arcRadius * 2;
			var totalWidth = inner.Width + (arcRadius * 4);
			var totalHeight = inner.Height + arcHeight;
			var elemX = arcRadius * 2;
			var elemY = arcHeight;
			Place(inner, elemX, elemY);
			var centerY = elemY + inner.Up;
			RailroadPath[] paths =
			[
				new(0, new PathBuilder().MoveTo(0, centerY).LineTo(arcRadius * 2, centerY).Build()),
				new(0, new PathBuilder().MoveTo(elemX + inner.Width, centerY).LineTo(totalWidth, centerY).Build()),
				new(0, Bypass(arcRadius, centerY, totalWidth)),
			];
			return new RailroadItem(RailroadItemKind.Optional, totalWidth, totalHeight, centerY, totalHeight - centerY) { Children = [inner], Paths = paths };
		}

		private RailroadItem Repetition(RailroadExpression element, int min)
		{
			checkpoint.Check();
			var inner = Expression(element);
			var arcRadius = options.ArcRadius;
			var arcHeight = arcRadius * 2;
			var totalWidth = inner.Width + (arcRadius * 4);
			var hasBypass = min == 0;
			var totalHeight = inner.Height + arcHeight + (hasBypass ? arcHeight : 0);
			var elemX = arcRadius * 2;
			var elemY = hasBypass ? arcHeight : 0;
			Place(inner, elemX, elemY);
			var centerY = elemY + inner.Up;
			var paths = new List<RailroadPath>(4)
			{
				new(0, new PathBuilder().MoveTo(0, centerY).LineTo(arcRadius * 2, centerY).Build()),
				new(0, new PathBuilder().MoveTo(elemX + inner.Width, centerY).LineTo(totalWidth, centerY).Build()),
			};
			var loopY = elemY + inner.Height + arcRadius;
			var end = elemX + inner.Width;
			paths.Add(new(0, new PathBuilder()
				.MoveTo(end, centerY)
				.ArcTo(arcRadius, false, true, end + arcRadius, centerY + arcRadius)
				.LineTo(end + arcRadius, loopY)
				.ArcTo(arcRadius, false, true, end, loopY + arcRadius)
				.LineTo(arcRadius * 2, loopY + arcRadius)
				.ArcTo(arcRadius, false, true, arcRadius, loopY)
				.LineTo(arcRadius, centerY + arcRadius)
				.ArcTo(arcRadius, false, true, arcRadius * 2, centerY)
				.Build()));
			if (hasBypass)
			{
				paths.Add(new(0, Bypass(arcRadius, centerY, totalWidth)));
			}

			return new RailroadItem(RailroadItemKind.Repetition, totalWidth, totalHeight, centerY, totalHeight - centerY) { Children = [inner], Paths = paths };
		}

		/// <summary>The upper path of <c>renderOptional</c> and <c>renderRepetition</c>, round the element.</summary>
		private static RailroadPathData Bypass(double arcRadius, double centerY, double totalWidth) => new PathBuilder()
			.MoveTo(0, centerY)
			.ArcTo(arcRadius, false, false, arcRadius, centerY - arcRadius)
			.LineTo(arcRadius, arcRadius)
			.ArcTo(arcRadius, false, true, arcRadius * 2, 0)
			.LineTo(totalWidth - (arcRadius * 2), 0)
			.ArcTo(arcRadius, false, true, totalWidth - arcRadius, arcRadius)
			.LineTo(totalWidth - arcRadius, centerY - arcRadius)
			.ArcTo(arcRadius, false, false, totalWidth, centerY)
			.Build();

		private static void Place(RailroadItem item, double x, double y)
		{
			item.Placed = true;
			item.X = x;
			item.Y = y;
		}
	}

	/// <summary><c>PathBuilder</c>: <c>M</c>, <c>L</c> and arcs of one radius without rotation.</summary>
	private sealed class PathBuilder
	{
		private readonly StringBuilder _commands = new(9);
		private readonly List<double> _values = new(40);

		public PathBuilder MoveTo(double x, double y)
		{
			_commands.Append('M');
			_values.Add(x);
			_values.Add(y);
			return this;
		}

		public PathBuilder LineTo(double x, double y)
		{
			_commands.Append('L');
			_values.Add(x);
			_values.Add(y);
			return this;
		}

		public PathBuilder ArcTo(double radius, bool largeArc, bool sweep, double x, double y)
		{
			_commands.Append('A');
			_values.Add(radius);
			_values.Add(radius);
			_values.Add(0);
			_values.Add(largeArc ? 1 : 0);
			_values.Add(sweep ? 1 : 0);
			_values.Add(x);
			_values.Add(y);
			return this;
		}

		public RailroadPathData Build() => new(_commands.ToString(), [.. _values]);
	}
}
