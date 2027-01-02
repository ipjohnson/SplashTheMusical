// Upstream: packages/mermaid/src/diagrams/user-journey/journeyRenderer.ts
// Upstream: packages/mermaid/src/diagrams/user-journey/svgDraw.js
using System.Text;
using InauguralSwim;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Diagrams.XyChart;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The arithmetic of <c>journeyRenderer.ts</c>'s <c>draw</c> at mermaid 12.3.0 and of the <c>svgDraw.js</c> functions it
/// calls: the legend of the people, sorted, with names wider than <c>maxLabelWidth</c> wrapped at spaces and long
/// words hyphenated, the left margin the widest legend line pushes out, the section headers and tasks a task width and
/// a task margin apart, each task's face at a height by its score, the bounds, the title and the activity line.
/// </summary>
/// <remarks>
/// <para>
/// mermaid.js runs on text whose entity codes <c>encodeEntities</c> turned into placeholders, such as <c>ﬂ°quot¶ß</c>
/// for <c>#quot;</c>, so the legend measures and sorts the names with the placeholders, and the drawn text has the
/// characters the codes name.
/// </para>
/// <para>
/// With the default <c>textPlacement</c>, <c>fo</c>, a label is HTML in a <c>foreignObject</c>, which the writer does
/// not write. STM draws it as SVG text in the box: the words as many to a line as fit its width, a word wider than it on
/// a line of its own with the box widened to it, and the lines as high as the font's rounded ascent and descent,
/// centred in the box's height or from its top when they are higher. The title's <c>titleFontSize</c>, <c>4ex</c> by
/// default, is written in pixels, which the measurer's x-height of the root font gives an <c>ex</c>.
/// </para>
/// </remarks>
internal static class JourneyLayoutStep
{
	/// <summary><c>drawTask</c>'s <c>maxHeight</c>: where the dashed lines end, the bottom of the faces' range.</summary>
	private const double LineBottom = 300 + (5 * 30);

	private const double FaceRadius = 15;

	public static JourneyLayout Run(JourneyDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		var layout = new Step(document, context).Run();
		layout.Sections = JourneyAnimation.Sections(document);
		return layout;
	}

	/// <summary>The db's task: its section and name, the score <c>Number</c> reads, and its people.</summary>
	private sealed class DbTask(string section, string name, double score, IReadOnlyList<string> people)
	{
		public string Section { get; } = section;

		public string Name { get; } = name;

		public double Score { get; } = score;

		public IReadOnlyList<string> People { get; } = people;
	}

	private sealed class Step(JourneyDocument document, DiagramRenderContext context)
	{
		private readonly JourneyDiagramConfig _conf = context.Config.Journey;
		private readonly ITextMeasurer _measurer = context.TextMeasurer;
		private readonly FontSpec _font = RootFont(context.Config);
		private readonly Dictionary<string, (int Position, string? Colour)> _actors = new(StringComparer.Ordinal);

		public JourneyLayout Run()
		{
			var tasks = Tasks();
			var seen = new HashSet<string>(StringComparer.Ordinal);
			var names = new List<string>();
			foreach (var t in tasks)
			{
				foreach (var person in t.People)
				{
					if (seen.Add(person))
					{
						names.Add(person);
					}
				}
			}

			names.Sort(StringComparer.Ordinal);
			var colours = _conf.ActorColours;
			for (var i = 0; i < names.Count; i++)
			{
				_actors[names[i]] = (i, colours is { Count: > 0 } ? Paint(colours[i % colours.Count]) : null);
			}

			var leftMarginConf = _conf.LeftMargin ?? 150;
			var (legend, maxWidth) = Legend(names, leftMarginConf);
			var leftMargin = leftMarginConf + maxWidth;
			var bounds = new Bounds();
			bounds.Insert(0, 0, leftMargin, _actors.Count * 50);
			var parts = Parts(tasks, leftMargin, bounds);

			var title = context.OwnTitle(document.DiagramTitle ?? document.Title);
			var diagramMarginX = _conf.DiagramMarginX ?? 50;
			var diagramMarginY = _conf.DiagramMarginY ?? 10;
			var height = bounds.StopY - bounds.StartY + (2 * diagramMarginY);
			var width = leftMargin + bounds.StopX + (2 * diagramMarginX);
			var lineY = (_conf.Height ?? 50) * 4;
			var extraVertForTitle = string.IsNullOrEmpty(title) ? 0 : 70;
			var drawing = new JourneyDrawing(
				context.SvgId + "-arrowhead",
				Placement(_conf.TextPlacement),
				_conf.TaskFontSize switch
				{
					{ Kind: MermaidValueKind.Number } size => JsNumber.ToString(size.Number),
					{ Kind: MermaidValueKind.String } size => size.String,
					_ => null,
				},
				_conf.TaskFontFamily,
				legend,
				parts,
				string.IsNullOrEmpty(title) ? null : Title(title, leftMargin),
				new JourneyActivityLine(leftMargin, lineY, width - leftMargin - 4));
			return new JourneyLayout(
				width,
				height + extraVertForTitle + 25,
				new SvgViewBox(bounds.StartX, -25, width, height + extraVertForTitle),
				drawing);
		}

		/// <summary>
		/// <c>getTasks</c>: each task with the section before it, or the empty section, and its score and people as
		/// <c>addTask</c> reads them, with the text <c>encodeEntities</c> gives the db.
		/// </summary>
		private List<DbTask> Tasks()
		{
			var tasks = new List<DbTask>();
			var section = "";
			foreach (var statement in document.Statements)
			{
				if (statement is JourneySection s)
				{
					section = XyChartEntities.Encode(s.Name);
				}
				else if (statement is JourneyTask task)
				{
					tasks.Add(new DbTask(
						section,
						XyChartEntities.Encode(task.Name),
						JsDate.ToNumber(task.Score),
						Encode(task.People)));
				}
			}

			return tasks;
		}

		private static List<string> Encode(List<string> people)
		{
			var encoded = new List<string>(people.Count);
			foreach (var person in people)
			{
				encoded.Add(XyChartEntities.Encode(person));
			}

			return encoded;
		}

		/// <summary>
		/// <c>drawActorLegend</c>: a circle and the lines of each person's name, 20 pixels a line, in the order of
		/// <c>Object.keys</c>, and the width of the widest line that is wider than the rest of the left margin.
		/// </summary>
		private (List<JourneyLegendEntry> Legend, double MaxWidth) Legend(List<string> names, double leftMargin)
		{
			var maxLabelWidth = _conf.MaxLabelWidth ?? 360;
			var textMargin = _conf.BoxTextMargin ?? 5;
			var maxWidth = 0.0;
			var yPos = 60.0;
			var legend = new List<JourneyLegendEntry>(_actors.Count);
			foreach (var person in GanttLayoutStep.JsKeyOrder(names, k => k))
			{
				context.Checkpoint.Check();
				var (position, colour) = _actors[person];
				List<string> lines = Width(person) <= maxLabelWidth ? [person] : Wrap(person, maxLabelWidth);
				var drawn = new List<JourneyLegendLine>(lines.Count);
				for (var index = 0; index < lines.Count; index++)
				{
					var text = BreaksAsSpaces(lines[index]);
					var y = yPos + 7 + (index * 20);
					var x = 40 + (textMargin * 2);
					var shown = Shown(text);
					var lineWidth = Width(text);
					if (lineWidth > maxWidth && lineWidth > leftMargin - lineWidth)
					{
						maxWidth = lineWidth;
					}

					drawn.Add(new JourneyLegendLine(shown, 40, y, x, TextBox(shown, _font, x, y)));
				}

				legend.Add(new JourneyLegendEntry(Shown(person), new JourneyActor(20, yPos, position, colour, null), drawn));
				yPos += Math.Max(20, lines.Count * 20);
			}

			return (legend, maxWidth);
		}

		/// <summary>
		/// The lines of a name wider than <paramref name="maxLabelWidth"/>: its words at single spaces, as many to a line as
		/// fit, and a word that does not fit alone broken after the last character that fits with a hyphen.
		/// </summary>
		/// <remarks>
		/// mermaid.js measures the whole line again for each word and the whole piece again for each character. STM keeps
		/// their widths as it appends, so a name of characters without width, which never fills a line, costs no more
		/// than its length.
		/// </remarks>
		private List<string> Wrap(string person, double maxLabelWidth)
		{
			var lines = new List<string>();
			var currentLine = new StringBuilder();
			var lineWidth = new CollapsedWidth(_measurer, _font);
			foreach (var word in person.Split(' '))
			{
				context.Checkpoint.Check();
				var testWidth = lineWidth;
				testWidth.Append(currentLine.Length > 0 ? " " : "");
				testWidth.Append(word);
				if (testWidth.Width <= maxLabelWidth)
				{
					_ = currentLine.Length > 0 ? currentLine.Append(' ').Append(word) : currentLine.Append(word);
					lineWidth = testWidth;
					continue;
				}

				if (currentLine.Length > 0)
				{
					lines.Add(currentLine.ToString());
				}

				_ = currentLine.Clear().Append(word);
				lineWidth = new CollapsedWidth(_measurer, _font);
				lineWidth.Append(word);
				if (lineWidth.Width > maxLabelWidth)
				{
					var brokenWord = new StringBuilder();
					var brokenWidth = new CollapsedWidth(_measurer, _font);
					foreach (var rune in word.EnumerateRunes())
					{
						context.Checkpoint.Check();
						var character = rune.ToString();
						_ = brokenWord.Append(character);
						brokenWidth.Append(character);
						if (brokenWidth.WidthWithHyphen > maxLabelWidth)
						{
							lines.Add(WithoutLastUnit(brokenWord.ToString()) + "-");
							_ = brokenWord.Clear().Append(character);
							brokenWidth = new CollapsedWidth(_measurer, _font);
							brokenWidth.Append(character);
						}
					}

					_ = currentLine.Clear().Append(brokenWord);
					lineWidth = brokenWidth;
				}
			}

			if (currentLine.Length > 0)
			{
				lines.Add(currentLine.ToString());
			}

			return lines;
		}

		/// <summary>
		/// <c>drawTasks</c>: a section header before the first task of each run of tasks of one section, wide enough for
		/// the run, and each task at its index's place, each added to the bounds.
		/// </summary>
		private List<IJourneyPart> Parts(List<DbTask> tasks, double leftMargin, Bounds bounds)
		{
			var width = _conf.Width ?? 150;
			var height = _conf.Height ?? 50;
			var taskMargin = _conf.TaskMargin ?? 50;
			var diagramMarginX = _conf.DiagramMarginX ?? 50;
			var diagramMarginY = _conf.DiagramMarginY ?? 10;
			var taskPos = (height * 2) + diagramMarginY;
			var fills = _conf.SectionFills;
			var textColours = _conf.SectionColours;
			var placement = Placement(_conf.TextPlacement);
			var parts = new List<IJourneyPart>();
			var lastSection = "";
			var sectionNumber = 0;
			string? fill = "#CCC";
			string? colour = "black";
			var num = "0";
			for (var i = 0; i < tasks.Count; i++)
			{
				context.Checkpoint.Check();
				var task = tasks[i];
				var x = (i * taskMargin) + (i * width) + leftMargin;
				if (lastSection != task.Section)
				{
					fill = fills is { Count: > 0 } ? Paint(fills[sectionNumber % fills.Count]) : null;
					num = fills is { Count: > 0 } ? JsNumber.ToString(sectionNumber % fills.Count) : "NaN";
					colour = textColours is { Count: > 0 } ? textColours[sectionNumber % textColours.Count] : null;
					var taskCount = 0;
					for (var j = i; j < tasks.Count && tasks[j].Section == task.Section; j++)
					{
						taskCount++;
					}

					var rect = new JourneyRect(x, 50, (width * taskCount) + (diagramMarginX * (taskCount - 1)), height, fill, "journey-section section-type-" + num);
					parts.Add(new JourneySectionPart(
						task.Section,
						rect,
						Label(task.Section, rect, "journey-section section-type-" + num, null, placement)));
					lastSection = task.Section;
					sectionNumber++;
				}

				var center = x + (width / 2);
				var cy = 300 + ((5 - task.Score) * 30);
				var mood = task.Score > 3 ? JourneyMood.Smile : task.Score < 3 ? JourneyMood.Sad : JourneyMood.Ambivalent;
				var card = new JourneyRect(x, taskPos, width, height, fill, "task task-type-" + num);
				var people = new List<JourneyActor>(task.People.Count);
				var xPos = x + 14;
				foreach (var person in task.People)
				{
					var (position, actorColour) = _actors[person];
					people.Add(new JourneyActor(xPos, taskPos, position, actorColour, Shown(person)));
					xPos += 10;
				}

				parts.Add(new JourneyTaskPart(
					task.Section,
					task.Name,
					context.SvgId + "-task" + JsNumber.ToString(i),
					center,
					taskPos,
					LineBottom,
					new JourneyFace(center, cy, mood),
					card,
					people,
					Label(task.Name, card, "task", colour, placement)));
				bounds.Insert(x, taskPos, x + diagramMarginX + taskMargin, LineBottom);
			}

			return parts;
		}

		/// <summary><c>_drawTextCandidateFunc</c>'s label of <paramref name="content"/> in <paramref name="box"/>.</summary>
		private JourneyLabel Label(string content, JourneyRect box, string cls, string? colour, JourneyTextPlacement placement)
		{
			var shown = Shown(content);
			var middle = box.X + (box.Width / 2);
			switch (placement)
			{
				case JourneyTextPlacement.Text:
					return new JourneyLabel(shown, middle, box.Y, box.Width, box.Height, cls, null, [new(shown, box.Y + (box.Height / 2) + 5, 0)]);
				case JourneyTextPlacement.Tspan:
					var size = _conf.TaskFontSize is { Kind: MermaidValueKind.Number } number ? number.Number : double.NaN;
					var parts = SplitBreaks(shown);
					var lines = new List<JourneyLabelLine>(parts.Count);
					for (var i = 0; i < parts.Count; i++)
					{
						lines.Add(new(parts[i], box.Y + (box.Height / 2.0), (i * size) - (size * (parts.Count - 1) / 2)));
					}

					return new JourneyLabel(shown, middle, box.Y, box.Width, box.Height, cls, colour is null ? null : Paint(colour), lines);
				default:
					return HtmlLabel(shown, box, cls);
			}
		}

		/// <summary>
		/// <c>byFo</c>'s HTML: the words of the text at its white space, as many to a line as fit the box's width, centred
		/// in a table as wide as the box or its widest word and as high as the box or its lines.
		/// </summary>
		private JourneyLabel HtmlLabel(string text, JourneyRect box, string cls)
		{
			var words = new List<string>();
			foreach (var range in text.AsSpan().SplitAny(" \t\n\f\r"))
			{
				if (text[range].Length > 0)
				{
					words.Add(text[range]);
				}
			}

			var lines = new List<string>();
			var line = "";
			var tableWidth = box.Width;
			foreach (var word in words)
			{
				tableWidth = Math.Max(tableWidth, _measurer.Measure(word, _font).Width);
				var candidate = line.Length == 0 ? word : line + " " + word;
				if (line.Length > 0 && _measurer.Measure(candidate, _font).Width > box.Width)
				{
					lines.Add(line);
					line = word;
				}
				else
				{
					line = candidate;
				}
			}

			if (line.Length > 0)
			{
				lines.Add(line);
			}

			var metrics = _measurer.Measure("", _font);
			var ascent = JsMath.Round(metrics.Ascent);
			var lineHeight = ascent + JsMath.Round(metrics.Descent);
			var top = box.Y + Math.Max(0, (box.Height - (lines.Count * lineHeight)) / 2);
			var drawn = new List<JourneyLabelLine>(lines.Count);
			for (var i = 0; i < lines.Count; i++)
			{
				drawn.Add(new(lines[i], top + (i * lineHeight) + ascent, 0));
			}

			return new JourneyLabel(text, box.X + (tableWidth / 2), box.Y, box.Width, box.Height, cls, null, drawn);
		}

		/// <summary>The title at the left margin, bold in <c>titleFontFamily</c> at <c>titleFontSize</c>, with its baseline at 25.</summary>
		private JourneyTitle Title(string title, double leftMargin)
		{
			var size = TitleFontSize(_conf.TitleFontSize);
			var family = _conf.TitleFontFamily;
			var shown = Shown(XyChartEntities.Encode(title));
			var font = new FontSpec(family ?? _font.Family, size, 700);
			var collapsed = Collapse(shown);
			var box = collapsed.Length == 0 ? default : TextBox(collapsed, font, leftMargin, 25);
			var fill = _conf.TitleColor is { Length: > 0 } color ? Paint(color) : null;
			return new JourneyTitle(shown, leftMargin, 25, size, fill, family, box);
		}

		/// <summary>
		/// The pixels of a <c>font-size</c> attribute on a child of the root: a length, a percentage, <c>em</c> and
		/// <c>ex</c> of the root font, a keyword, or the root's size for a value Chromium ignores.
		/// </summary>
		private double TitleFontSize(string? value)
		{
			if (value is null)
			{
				return _font.Size;
			}

			var text = value.Trim();
			var keyword = text.ToLowerInvariant();
			double? size = keyword switch
			{
				"xx-small" => 9,
				"x-small" => 10,
				"small" => 13,
				"medium" => 16,
				"large" => 18,
				"x-large" => 24,
				"xx-large" => 32,
				"xxx-large" => 48,
				"smaller" => _font.Size / 1.2,
				"larger" => _font.Size * 1.2,
				_ when text.EndsWith('%') => AttributeStyles.Length(text.AsSpan(0, text.Length - 1), _font.Size) is { } share ? share / 100 * _font.Size : null,
				_ when text.EndsWith("ex", StringComparison.OrdinalIgnoreCase) => AttributeStyles.Length(text.AsSpan(0, text.Length - 2), _font.Size) is { } count ? count * XHeight() : null,
				_ => AttributeStyles.Length(text, _font.Size),
			};
			return size is >= 0 ? size.Value : _font.Size;
		}

		private double XHeight()
		{
			var metrics = _measurer.Measure("", _font);
			return metrics.XHeight > 0 ? metrics.XHeight : _font.Size / 2;
		}

		/// <summary>The width Chromium gives an SVG text of <paramref name="text"/> in the root font.</summary>
		private double Width(string text) => _measurer.Measure(Collapse(text), _font).Width;

		/// <summary>The box Chromium gives a line of SVG text that starts at <paramref name="x"/>: its advance, and its ascent and descent each rounded to whole pixels.</summary>
		private JourneyBox TextBox(string text, FontSpec font, double x, double baseline)
		{
			var metrics = _measurer.Measure(Collapse(text), font);
			var ascent = JsMath.Round(metrics.Ascent);
			return new JourneyBox(x, baseline - ascent, metrics.Width, ascent + JsMath.Round(metrics.Descent));
		}
	}

	/// <summary>
	/// The <c>bounds</c> object's <c>insert</c>, which widens the box to hold each rectangle. Its <c>sequenceItems</c> stay
	/// empty, so <c>updateBounds</c> changes nothing.
	/// </summary>
	private sealed class Bounds
	{
		public double StartX { get; private set; } = double.NaN;

		public double StartY { get; private set; } = double.NaN;

		public double StopX { get; private set; } = double.NaN;

		public double StopY { get; private set; } = double.NaN;

		public void Insert(double startX, double startY, double stopX, double stopY)
		{
			StartX = Update(StartX, Math.Min(startX, stopX), Math.Min);
			StartY = Update(StartY, Math.Min(startY, stopY), Math.Min);
			StopX = Update(StopX, Math.Max(startX, stopX), Math.Max);
			StopY = Update(StopY, Math.Max(startY, stopY), Math.Max);
		}

		private static double Update(double current, double value, Func<double, double, double> pick) =>
			double.IsNaN(current) ? value : pick(value, current);
	}

	/// <summary>
	/// The width of SVG text that grows at its end, as <see cref="Collapse"/> draws it: each rune adds its own width and
	/// the kerning after the rune before it, which a measurer gives as the width of the pair less the width of the first.
	/// A run of white space counts as one space between two runes, and as nothing at either end.
	/// </summary>
	private struct CollapsedWidth(ITextMeasurer measurer, FontSpec font)
	{
		private string? _last;
		private bool _space;

		public double Width { get; private set; }

		/// <summary>The width of the text with a hyphen after it.</summary>
		public readonly double WidthWithHyphen => Width + Added("-");

		public void Append(string text)
		{
			foreach (var rune in text.EnumerateRunes())
			{
				if (rune.Value is ' ' or '\t' or '\n' or '\r')
				{
					_space = _last is not null;
					continue;
				}

				var next = rune.ToString();
				Width += Added(next);
				_last = next;
				_space = false;
			}
		}

		private readonly double Added(string next) =>
			_last is null ? Measure(next) : Measure(_space ? _last + " " + next : _last + next) - Measure(_last);

		private readonly double Measure(string text) => measurer.Measure(text, font).Width;
	}

	/// <summary>The root font: the theme's <c>fontFamily</c> and <c>fontSize</c>, which the root rule of the stylesheet sets.</summary>
	private static FontSpec RootFont(MermaidConfig config)
	{
		var variables = config.ThemeVariables;
		var family = variables?["fontFamily"] is { Kind: MermaidValueKind.String } f ? f.String : "sans-serif";
		var fontSize = variables?["fontSize"];
		var size = fontSize switch
		{
			{ Kind: MermaidValueKind.Number } n => n.Number,
			{ Kind: MermaidValueKind.String } s => AttributeStyles.Length(s.String, 16),
			_ => null,
		};
		return new FontSpec(family, size is > 0 and < double.PositiveInfinity ? size.Value : 16);
	}

	private static JourneyTextPlacement Placement(string? value) => value switch
	{
		"fo" => JourneyTextPlacement.ForeignObject,
		"old" => JourneyTextPlacement.Text,
		_ => JourneyTextPlacement.Tspan,
	};

	/// <summary>The text the browser draws for text of the db: the placeholders as the characters their entity codes name.</summary>
	private static string Shown(string text)
	{
		if (!text.Contains('ﬂ', StringComparison.Ordinal))
		{
			return EntityCodes.Decode(text);
		}

		return EntityCodes.Decode(text.Replace("ﬂ°°", "#", StringComparison.Ordinal).Replace("ﬂ°", "#", StringComparison.Ordinal).Replace("¶ß", ";", StringComparison.Ordinal));
	}

	/// <summary>A paint value the writer takes, or <c>null</c> for one the browser would ignore.</summary>
	private static string? Paint(string value) => value.Length > 0 && SvgValues.IsAllowedValue("fill", value) ? value : null;

	/// <summary>
	/// <c>slice(0, -1)</c>: the text without its last UTF-16 unit, where a high surrogate left alone becomes U+FFFD, as
	/// the SVG's serialization writes it.
	/// </summary>
	private static string WithoutLastUnit(string text)
	{
		var cut = text[..^1];
		return cut.Length > 0 && char.IsHighSurrogate(cut[^1]) ? cut[..^1] + "�" : cut;
	}

	/// <summary>The text with each <c>/&lt;br\s*\/?&gt;/gi</c> as a space, as <c>drawText</c> writes it.</summary>
	private static string BreaksAsSpaces(string text) => string.Join(' ', SplitBreaks(text));

	/// <summary>The lines between the <c>/&lt;br\s*\/?&gt;/gi</c> tags of the text.</summary>
	private static List<string> SplitBreaks(string text)
	{
		var lines = new List<string>();
		var start = 0;
		var at = 0;
		while (at < text.Length)
		{
			var length = BreakLength(text, at);
			if (length > 0)
			{
				lines.Add(text[start..at]);
				at += length;
				start = at;
			}
			else
			{
				at++;
			}
		}

		lines.Add(text[start..]);
		return lines;
	}

	/// <summary>The length of <c>/&lt;br\s*\/?&gt;/i</c> at <paramref name="at"/>, or 0.</summary>
	private static int BreakLength(string text, int at)
	{
		if (at + 3 > text.Length || text[at] != '<' || char.ToLowerInvariant(text[at + 1]) != 'b' || char.ToLowerInvariant(text[at + 2]) != 'r')
		{
			return 0;
		}

		var end = at + 3;
		while (end < text.Length && PreambleParser.IsSpace(text[end]))
		{
			end++;
		}

		if (end < text.Length && text[end] == '/')
		{
			end++;
		}

		return end < text.Length && text[end] == '>' ? end + 1 - at : 0;
	}

	/// <summary>The text SVG draws: runs of white space as one space, without the space at the ends.</summary>
	private static string Collapse(string text)
	{
		var builder = new System.Text.StringBuilder(text.Length);
		var space = false;
		foreach (var c in text)
		{
			if (c is ' ' or '\t' or '\n' or '\r')
			{
				space = builder.Length > 0;
				continue;
			}

			if (space)
			{
				builder.Append(' ');
				space = false;
			}

			builder.Append(c);
		}

		return builder.ToString();
	}
}
