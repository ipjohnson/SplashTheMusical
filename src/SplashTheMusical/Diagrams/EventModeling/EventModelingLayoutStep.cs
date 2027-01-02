// Upstream: packages/mermaid/src/diagrams/eventmodeling/db.ts
// Upstream: packages/mermaid/src/diagrams/eventmodeling/renderer.ts
using System.Text;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// <c>getState</c> of the eventmodeling <c>db.ts</c> with the sizes <c>calculateTextProps</c> measures, and the places
/// <c>draw</c> in <c>renderer.ts</c> gives them: each frame a box in its lane, placed after the box before it, each
/// lane as high as its tallest box, the lanes stacked by index, and the viewBox around what is drawn.
/// </summary>
/// <remarks>
/// mermaid.js measures a box's HTML as SVG text, tags and <c>&amp;nbsp;</c> included, and draws it as HTML in a
/// <c>foreignObject</c>. STM draws the HTML as SVG text placed as Chromium lays it out: the bold name lines centred
/// in the table cell, an empty line, and the data's lines from the cell's left, broken where the data's own line breaks
/// let a line wider than the <c>code</c> block wrap. Each line is <see cref="LineHeight"/> high, and the lines are
/// centred down the <c>foreignObject</c>. The HTML is not clipped to the <c>foreignObject</c>.
/// </remarks>
internal static class EventModelingLayoutStep
{
	private const double SwimlaneMinHeight = 70;
	private const double SwimlanePadding = 15;
	private const double SwimlaneGap = 10;
	private const double BoxPadding = 10;
	private const double BoxOverlap = 90;
	private const double BoxMinWidth = 80;
	private const double BoxMaxWidth = 450;
	private const double BoxMinHeight = 80;
	private const double BoxMaxHeight = 750;
	private const double ContentStartX = 250;
	private const double TextMaxWidth = 450 - (2 * 10);
	private const double BoxTextPadding = 10;

	/// <summary><c>calculateTextProps</c>'s font, which <c>wrapLabel</c> and <c>calculateTextDimensions</c> measure in.</summary>
	private const string MeasureFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	internal const double FontSize = 16;

	/// <summary>
	/// The height of a line of the HTML: Liberation Sans's ascent and descent at 16 pixels, each rounded, and its line
	/// gap of 67 units in 2048, rounded, as Chromium's <c>line-height: normal</c> adds them.
	/// </summary>
	private const double LineHeight = 18;

	/// <summary>The <c>code</c> element's <c>max-width</c>.</summary>
	private const double CodeMaxWidth = TextMaxWidth;

	public static EventModelingLayout Run(EventModelingDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		if (EventModelingText.Refuses(document))
		{
			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, EventModelingText.Refusal, 0, 0));
		}

		var config = context.Config;
		var measurer = context.TextMeasurer;
		var checkpoint = context.Checkpoint;
		var state = EventModelingState.Of(document);
		var frames = document.Frames;
		var measureFont = new FontSpec(MeasureFamily, FontSize, 700);
		var drawFamily = FontFamily(config);

		var lanes = new Dictionary<int, Lane>();
		var boxes = new List<Placed>(frames.Count);
		Lane? previousLane = null;
		double maxR = 0;
		for (var i = 0; i < frames.Count; i++)
		{
			checkpoint.Check();
			var frame = frames[i];
			var text = TextProps(document, frame, config, measurer, measureFont, checkpoint);
			var laneIndex = state.BoxLanes[i];
			if (!lanes.TryGetValue(laneIndex, out var lane))
			{
				lane = new Lane(laneIndex, state.Lanes.Find(l => l.Index == laneIndex)!.Label);
			}

			var width = Math.Max(BoxMinWidth, Math.Min(BoxMaxWidth, text.Width + (2 * BoxTextPadding))) + (2 * BoxPadding);
			var height = Math.Max(BoxMinHeight, Math.Min(BoxMaxHeight, text.Height + (2 * BoxTextPadding))) + (2 * BoxPadding);
			var x = previousLane is null
				? ContentStartX
				: previousLane.Index == lane.Index && lane.R != 0
					? lane.R + BoxPadding
					: boxes.Count == 0 ? ContentStartX : boxes[^1].R - BoxOverlap + BoxPadding;
			var r = x + width + BoxPadding;
			maxR = r;
			foreach (var other in lanes.Values)
			{
				maxR = Math.Max(maxR, other.R);
			}

			lane.R = x + width;
			lane.MaxHeight = Math.Max(lane.MaxHeight, height);
			lane.Height = Math.Max(SwimlaneMinHeight, lane.MaxHeight) + (2 * SwimlanePadding);
			lanes[laneIndex] = lane;
			boxes.Add(new Placed(i, x, r, width, height, lane, text.Html));
			previousLane = lane;
		}

		var sorted = new List<Lane>(lanes.Values);
		sorted.Sort((a, b) => a.Index.CompareTo(b.Index));
		double laneY = 0;
		foreach (var lane in sorted)
		{
			lane.Y = laneY;
			laneY += lane.Height + SwimlaneGap;
		}

		var laneWidth = maxR + SwimlanePadding;
		var bounds = new Bounds();
		var laneFont = new FontSpec(drawFamily, FontSize, 700);
		var laneDrawings = new List<EventModelingLaneDrawing>(sorted.Count);
		foreach (var lane in sorted)
		{
			laneDrawings.Add(new EventModelingLaneDrawing(lane.Index, lane.Label, lane.Y, lane.Height));
			bounds.Add(0, lane.Y, laneWidth, lane.Height);
			var metrics = measurer.Measure(lane.Label, laneFont);
			bounds.Add(30, lane.Y + 30 - metrics.Ascent, metrics.Width, metrics.Ascent + metrics.Descent);
		}

		var theme = config.ThemeVariables;
		var boxDrawings = new List<EventModelingBoxDrawing>(boxes.Count);
		foreach (var box in boxes)
		{
			checkpoint.Check();
			var y = box.Lane.Y + SwimlanePadding;
			var (fill, stroke) = Colours(theme, frames[box.Index].EntityType);
			var lines = Lines(box.Html, box.X + BoxPadding, y + 10, box.Width - (2 * BoxPadding), box.Height - (2 * BoxPadding), measurer, drawFamily);
			boxDrawings.Add(new EventModelingBoxDrawing(box.Index, frames[box.Index].Name, box.X, y, box.Width, box.Height, fill, stroke, lines));
			bounds.Add(box.X, y, box.Width, box.Height);
		}

		var relations = new List<EventModelingRelationDrawing>(state.Relations.Count);
		foreach (var relation in state.Relations)
		{
			var source = boxDrawings[relation.Source];
			var target = boxDrawings[relation.Target];
			var sourceX = source.X + (source.Width * 2 / 3);
			var targetX = target.X + (target.Width / 3);
			var (sourceY, targetY) = source.Y > target.Y
				? (source.Y, target.Y + target.Height)
				: (source.Y + source.Height, target.Y);
			relations.Add(new EventModelingRelationDrawing(relation.Source, relation.Target, sourceX, sourceY, targetX, targetY));
			bounds.Add(Math.Min(sourceX, targetX), Math.Min(sourceY, targetY), Math.Abs(targetX - sourceX), Math.Abs(targetY - sourceY));
		}

		var padding = config.Eventmodeling.Padding ?? 30;
		var (minX, minY, drawnWidth, drawnHeight) = bounds.Box();
		var svgWidth = drawnWidth + (padding * 2);
		var svgHeight = drawnHeight + (padding * 2);
		return new EventModelingLayout(svgWidth, config.Eventmodeling.UseMaxWidth ?? true ? null : svgHeight)
		{
			ViewBox = new SvgViewBox(minX - padding, minY - padding, svgWidth, svgHeight),
			Lanes = laneDrawings,
			LaneWidth = laneWidth,
			Boxes = boxDrawings,
			Relations = relations,
			FontFamily = drawFamily,
			MarkerId = "em-arrowhead-" + context.SvgId,
			ArrowheadFill = Paint(theme, "emArrowhead") ?? "#000000",
			RelationStroke = Paint(theme, "emRelationStroke") ?? "#000",
			LaneFill = Paint(theme, "emSwimlaneBackgroundOdd") ?? "rgb(250,250,250)",
			LaneStroke = Paint(theme, "emSwimlaneBackgroundStroke") ?? "rgb(240,240,240)",
		};
	}

	/// <summary>
	/// <c>calculateTextProps</c>: the box's HTML, and its size, a third of the measured width when the box shows data.
	/// The text is the db's, with <c>encodeEntities</c>' placeholders in it.
	/// </summary>
	private static (string Html, double Width, double Height) TextProps(
		EventModelingDocument document,
		EventModelingFrame frame,
		MermaidConfig config,
		ITextMeasurer measurer,
		FontSpec font,
		Checkpoint checkpoint)
	{
		var name = SanitizeText(ExtractName(frame.EntityIdentifier), config);
		var content = "<b>" + MermaidText.WrapLabel(name, TextMaxWidth, font, measurer, checkpoint) + "</b>";
		string? toHtml = null;
		if (frame.DataInline is { Length: > 0 } inline)
		{
			var text = Encoded(inline);
			text = JsSubstring(text, text.IndexOf('{', StringComparison.Ordinal) + 1, text.Length);
			text = JsSubstring(text, 0, text.LastIndexOf('}') - 1);
			toHtml = Data(text, config, measurer, font, checkpoint);
		}

		if (frame.DataReference is { } reference && document.Data.Find(d => d.Name == reference) is { } data)
		{
			var text = Encoded(data.Block);
			text = JsSubstring(text, text.IndexOf("{\n", StringComparison.Ordinal) + 2, text.Length);
			text = JsSubstring(text, 0, text.LastIndexOf('}') - 1);
			toHtml = Data(text, config, measurer, font, checkpoint) + "<br/>";
		}

		if (toHtml is not null)
		{
			content += "<br/><br/><code style=\"text-align: left; display: block;max-width:430px\">" + toHtml + "</code>";
		}

		var dimensions = MermaidText.CalculateTextDimensions(content, font, measurer);
		var html = toHtml is null ? content : content[..content.IndexOf("<br/><br/><code", StringComparison.Ordinal)] + "\n" + toHtml;
		return (html, toHtml is null ? dimensions.Width : dimensions.Width / 3, dimensions.Height);
	}

	private static string Data(string text, MermaidConfig config, ITextMeasurer measurer, FontSpec font, Checkpoint checkpoint)
	{
		text = SanitizeText(text, config);
		text = MermaidText.WrapLabel(text, TextMaxWidth, font, measurer, checkpoint);
		return text.Replace(" ", "&nbsp;", StringComparison.Ordinal);
	}

	/// <summary>
	/// The lines of a box's HTML as Chromium lays out the table cell in the <c>foreignObject</c> at
	/// <paramref name="x"/> and <paramref name="y"/>. <paramref name="html"/> is the bold name's HTML, and after a line
	/// feed the <c>code</c> element's when the box shows data.
	/// </summary>
	private static List<EventModelingTextLine> Lines(string html, double x, double y, double width, double height, ITextMeasurer measurer, string family)
	{
		var bold = new FontSpec(family, FontSize, 700);
		var regular = new FontSpec(family, FontSize);
		var split = html.IndexOf('\n', StringComparison.Ordinal);
		var nameHtml = split < 0 ? html : html[..split];
		var names = new List<string>();
		foreach (var line in MermaidText.SplitBreaks(nameHtml.AsSpan(3, nameHtml.Length - 7)))
		{
			names.Add(Shown(line));
		}

		var minContent = 0.0;
		foreach (var name in names)
		{
			minContent = Math.Max(minContent, Width(name, bold, measurer));
		}

		var segments = new List<List<string>>();
		if (split >= 0)
		{
			var code = html[(split + 1)..];
			var codeLines = new List<string>();
			foreach (var line in MermaidText.SplitBreaks(code))
			{
				codeLines.Add(Shown(line));
			}

			// A line break at the block's end starts no line, and an empty block has none.
			if (codeLines.Count > 0 && codeLines[^1].Length == 0)
			{
				codeLines.RemoveAt(codeLines.Count - 1);
			}

			var widest = 0.0;
			foreach (var line in codeLines)
			{
				var words = Words(line);
				foreach (var word in words)
				{
					widest = Math.Max(widest, Width(word, regular, measurer));
				}

				segments.Add(words);
			}

			minContent = Math.Max(minContent, Math.Min(widest, CodeMaxWidth));
		}

		var cellWidth = Math.Max(width, minContent);
		var codeWidth = Math.Min(cellWidth, CodeMaxWidth);
		var drawn = new List<(string Text, bool Bold)>();
		foreach (var name in names)
		{
			drawn.Add((name, true));
		}

		if (split >= 0)
		{
			drawn.Add(("", false));
			foreach (var words in segments)
			{
				if (words.Count == 0)
				{
					drawn.Add(("", false));
					continue;
				}

				var current = words[0];
				for (var i = 1; i < words.Count; i++)
				{
					var candidate = current + " " + words[i];
					if (Width(candidate, regular, measurer) <= codeWidth)
					{
						current = candidate;
					}
					else
					{
						drawn.Add((current, false));
						current = words[i];
					}
				}

				drawn.Add((current, false));
			}
		}

		var contentHeight = drawn.Count * LineHeight;
		var top = y + (Math.Max(0, height - contentHeight) / 2);
		var metrics = measurer.Measure("", regular);
		var ascent = Math.Round(metrics.Ascent, MidpointRounding.AwayFromZero);
		var descent = Math.Round(metrics.Descent, MidpointRounding.AwayFromZero);
		// Chromium gives the half leading of an odd leading's extra pixel to the bottom.
		var baseline = Math.Floor((LineHeight - ascent - descent) / 2) + ascent;
		var lines = new List<EventModelingTextLine>(drawn.Count);
		for (var i = 0; i < drawn.Count; i++)
		{
			var (text, isBold) = drawn[i];
			if (text.Length > 0)
			{
				lines.Add(new EventModelingTextLine(text, isBold ? x + (cellWidth / 2) : x, top + (i * LineHeight) + baseline, isBold));
			}
		}

		return lines;
	}

	/// <summary>The text of a line of HTML with the placeholders read as the entities they stand for.</summary>
	private static string Shown(ReadOnlySpan<char> html)
	{
		var text = html.ToString();
		if (text.Contains('ﬂ', StringComparison.Ordinal))
		{
			text = text.Replace("ﬂ°°", "&#", StringComparison.Ordinal).Replace("ﬂ°", "&", StringComparison.Ordinal).Replace("¶ß", ";", StringComparison.Ordinal);
		}

		return FlowchartLabels.HtmlText(text);
	}

	/// <summary>
	/// The pieces of a line of HTML text between runs of collapsible white space, where a line may break. Each space
	/// of the data is a <c>&amp;nbsp;</c>, which does not break.
	/// </summary>
	private static List<string> Words(string line)
	{
		var words = new List<string>();
		var start = -1;
		for (var i = 0; i <= line.Length; i++)
		{
			var space = i == line.Length || line[i] is ' ' or '\t' or '\n' or '\r' or '\f';
			if (space && start >= 0)
			{
				words.Add(line[start..i]);
				start = -1;
			}
			else if (!space && start < 0)
			{
				start = i;
			}
		}

		return words;
	}

	private static double Width(string text, FontSpec font, ITextMeasurer measurer) =>
		measurer.Measure(text.Replace(' ', ' '), font).Width;

	/// <summary><c>extractName</c>: the second part of an identifier of exactly two parts, or the identifier.</summary>
	internal static string ExtractName(string identifier)
	{
		var dot = identifier.IndexOf('.', StringComparison.Ordinal);
		return dot >= 0 && identifier.IndexOf('.', dot + 1) < 0 ? identifier[(dot + 1)..] : identifier;
	}

	/// <summary>
	/// <c>sanitizeText</c>: with HTML labels, DOMPurify for the levels <c>antiscript</c>, <c>strict</c> and
	/// <c>sandbox</c>, and the escaping of <c>&lt;</c>, <c>&gt;</c> and <c>=</c> for a level other than <c>loose</c>,
	/// then DOMPurify.
	/// </summary>
	private static string SanitizeText(string text, MermaidConfig config)
	{
		if (text.Length == 0)
		{
			return text;
		}

		if (config.HtmlLabels ?? config.Flowchart.HtmlLabels ?? true)
		{
			var level = config.SecurityLevel;
			if (level is "antiscript" or "strict" or "sandbox")
			{
				text = FlowchartLabels.Sanitized(text);
			}
			else if (level != "loose")
			{
				var escaped = new StringBuilder(text.Length);
				var lines = 0;
				foreach (var line in MermaidText.SplitBreaks(text))
				{
					if (lines++ > 0)
					{
						escaped.Append("<br/>");
					}

					foreach (var c in line)
					{
						_ = c switch
						{
							'<' => escaped.Append("&lt;"),
							'>' => escaped.Append("&gt;"),
							'=' => escaped.Append("&equals;"),
							_ => escaped.Append(c),
						};
					}
				}

				text = escaped.ToString();
			}
		}

		return FlowchartLabels.Sanitized(text);
	}

	/// <summary>The text with each <c>#name;</c> or <c>#123;</c> as <c>encodeEntities</c>' placeholder.</summary>
	internal static string Encoded(string text)
	{
		if (!text.Contains('#', StringComparison.Ordinal))
		{
			return text;
		}

		var encoded = new StringBuilder(text.Length + 8);
		var at = 0;
		while (at < text.Length)
		{
			var end = at + 1;
			while (text[at] == '#' && end < text.Length && FlowchartText.IsWordChar(text[end]))
			{
				end++;
			}

			if (text[at] == '#' && end > at + 1 && end < text.Length && text[end] == ';')
			{
				var name = text.AsSpan(at + 1, end - at - 1);
				encoded.Append(name.ContainsAnyExceptInRange('0', '9') ? "ﬂ°" : "ﬂ°°").Append(name).Append("¶ß");
				at = end + 1;
				continue;
			}

			encoded.Append(text[at]);
			at++;
		}

		return encoded.ToString();
	}

	/// <summary><c>calculateEntityVisualProps</c>: the entity type's fill and stroke from the theme, or mermaid.js's defaults.</summary>
	private static (string? Fill, string? Stroke) Colours(MermaidValue? theme, EventModelingEntityType type) => type switch
	{
		EventModelingEntityType.Ui => (Paint(theme, "emUiFill") ?? "white", Paint(theme, "emUiStroke") ?? "#dbdada"),
		EventModelingEntityType.Pcr or EventModelingEntityType.Processor => (Paint(theme, "emProcessorFill") ?? "#edb3f6", Paint(theme, "emProcessorStroke") ?? "#b88cbf"),
		EventModelingEntityType.Rmo or EventModelingEntityType.ReadModel => (Paint(theme, "emReadModelFill") ?? "#d3f1a2", Paint(theme, "emReadModelStroke") ?? "#a3b732"),
		EventModelingEntityType.Cmd or EventModelingEntityType.Command => (Paint(theme, "emCommandFill") ?? "#bcd6fe", Paint(theme, "emCommandStroke") ?? "#679ac3"),
		_ => (Paint(theme, "emEventFill") ?? "#ffb778", Paint(theme, "emEventStroke") ?? "#c19a0f"),
	};

	/// <summary>The theme variable as a paint the writer takes, or <c>null</c>.</summary>
	private static string? Paint(MermaidValue? theme, string name) =>
		theme is { Kind: MermaidValueKind.Mapping }
		&& theme[name] is { Kind: MermaidValueKind.String or MermaidValueKind.Number } value
		&& PreambleParser.ToJsString(value) is var text
		&& SvgValues.IsAllowedPaint(text)
			? text
			: null;

	private static string FontFamily(MermaidConfig config) =>
		(config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables["fontFamily"] is { Kind: MermaidValueKind.String } font
			? font.String
			: config.FontFamily ?? MeasureFamily).TrimEnd(';');

	/// <summary>JavaScript's <c>substring</c>: each end clamped to the text, and the two swapped when the start is after the end.</summary>
	private static string JsSubstring(string text, int start, int end)
	{
		start = Math.Clamp(start, 0, text.Length);
		end = Math.Clamp(end, 0, text.Length);
		return start <= end ? text[start..end] : text[end..start];
	}

	/// <summary>A swimlane of the state. Boxes share it, and it changes as frames are added, as the db's object does.</summary>
	private sealed class Lane(int index, string label)
	{
		public int Index { get; } = index;

		public string Label { get; } = label;

		public double R { get; set; }

		public double Y { get; set; }

		public double Height { get; set; } = SwimlaneMinHeight;

		public double MaxHeight { get; set; } = SwimlaneMinHeight;
	}

	/// <summary>A box of the state: its frame's index, <c>x</c>, <c>r</c>, size, lane and HTML.</summary>
	private sealed class Placed(int index, double x, double r, double width, double height, Lane lane, string html)
	{
		public int Index { get; } = index;

		public double X { get; } = x;

		public double R { get; } = r;

		public double Width { get; } = width;

		public double Height { get; } = height;

		public Lane Lane { get; } = lane;

		public string Html { get; } = html;
	}

	/// <summary>The box <c>getBBox</c> gives what is drawn.</summary>
	private sealed class Bounds
	{
		private double _minX = double.PositiveInfinity;
		private double _minY = double.PositiveInfinity;
		private double _maxX = double.NegativeInfinity;
		private double _maxY = double.NegativeInfinity;

		public void Add(double x, double y, double width, double height)
		{
			_minX = Math.Min(_minX, x);
			_minY = Math.Min(_minY, y);
			_maxX = Math.Max(_maxX, x + width);
			_maxY = Math.Max(_maxY, y + height);
		}

		public (double X, double Y, double Width, double Height) Box() =>
			double.IsInfinity(_minX) ? (0, 0, 0, 0) : (_minX, _minY, _maxX - _minX, _maxY - _minY);
	}
}
