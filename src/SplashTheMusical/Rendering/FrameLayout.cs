using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Rendering;

/// <summary>
/// Places a <see cref="DiagramFrame"/> around a measured picture and draws it. From top to bottom stand the title, the
/// subtitle, the legend, the picture, the texts of the numbered marks and the notes in one to three columns, the sources
/// and what was left out.
/// </summary>
/// <remarks>
/// A module's layout step calls <see cref="Of(DiagramFrame, double, double, DiagramRenderContext, FrameRoom?)"/> with the
/// size of its picture, takes its canvas from <see cref="Width"/> and <see cref="Height"/>, and draws the picture moved by
/// <see cref="PictureX"/> and <see cref="PictureY"/>. Then it calls <see cref="Write"/>, after the picture, because notes
/// may stand in the picture's free room. A frame with no part has the picture's canvas and writes nothing.
/// </remarks>
internal sealed class FrameLayout
{
	/// <summary>The room between the canvas and what stands on it.</summary>
	public const double Margin = 16;

	/// <summary>The width a narrower picture's frame gets, without the margins.</summary>
	public const double LeastWidth = 320;

	/// <summary>The least width of a free room that takes the notes.</summary>
	public const double LeastRoomWidth = 160;

	private const int MostColumns = 3;
	private const double LeastColumnWidth = 220;
	private const double ColumnGap = 28;
	private const double ItemGap = 12;
	private const double PartGap = 16;
	private const double LineGap = 6;
	private const double EntryGap = 20;
	private const double SampleGap = 7;
	private const double SampleWidth = 28;
	private const double SampleHeight = 16;
	private const double BarHeight = 10;
	private const double LineWidth = 34;
	private const double SignRadius = 6;
	private const double PillPadding = 7;
	private const double MarkGap = 8;

	private readonly DiagramTones _tones;
	private readonly string _fontFamily;
	private readonly ITextMeasurer _measurer;
	private readonly Checkpoint _checkpoint;
	private readonly FigureTexts? _marked;
	private readonly List<PlacedLine> _lines = [];
	private readonly List<PlacedSample> _samples = [];
	private readonly List<PlacedMark> _marks = [];

	private FrameLayout(double width, double height, DiagramTones tones, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, bool isMarked)
	{
		Width = width;
		Height = height;
		_tones = tones;
		_fontFamily = fontFamily;
		_measurer = measurer;
		_checkpoint = checkpoint;
		_marked = isMarked ? new FigureTexts(measurer, fontFamily, checkpoint) : null;
	}

	/// <summary>The width of the canvas.</summary>
	public double Width { get; private set; }

	/// <summary>The height of the canvas.</summary>
	public double Height { get; private set; }

	/// <summary>The left of the picture on the canvas.</summary>
	public double PictureX { get; private set; }

	/// <summary>The top of the picture on the canvas.</summary>
	public double PictureY { get; private set; }

	/// <summary>The height the notes take in the picture's free room, or <c>null</c> when they stand under the picture or there are none.</summary>
	public double? NotesHeight { get; private set; }

	/// <summary>The frame around a picture, in the tones and the font of the render.</summary>
	/// <param name="width">The width of the picture.</param>
	/// <param name="height">The height of the picture.</param>
	/// <param name="room">
	/// A part of the picture with nothing in it. The notes stand there when they fit, and under the picture when they do not.
	/// </param>
	public static FrameLayout Of(DiagramFrame frame, double width, double height, DiagramRenderContext context, FrameRoom? room = null)
	{
		ArgumentNullException.ThrowIfNull(context);
		return Of(frame, width, height, DiagramTones.Of(context), Mermaid.FontFamily(context.Config), context.TextMeasurer, context.Checkpoint, room);
	}

	/// <inheritdoc cref="Of(DiagramFrame, double, double, DiagramRenderContext, FrameRoom?)"/>
	public static FrameLayout Of(
		DiagramFrame frame,
		double width,
		double height,
		DiagramTones tones,
		string fontFamily,
		ITextMeasurer measurer,
		Checkpoint checkpoint = default,
		FrameRoom? room = null)
	{
		ArgumentNullException.ThrowIfNull(frame);
		ArgumentNullException.ThrowIfNull(tones);
		ArgumentNullException.ThrowIfNull(fontFamily);
		ArgumentNullException.ThrowIfNull(measurer);
		var layout = new FrameLayout(width, height, tones, fontFamily, measurer, checkpoint, frame.IsMarked);
		layout.Place(frame, room);
		return layout;
	}

	/// <summary>Writes every part but the picture, in the coordinates of the canvas.</summary>
	public void Write(SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(svg);
		if (_lines.Count == 0 && _samples.Count == 0)
		{
			return;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-frame");
		foreach (var sample in _samples)
		{
			WriteSample(svg, sample);
		}

		foreach (var mark in _marks)
		{
			NumberedMark.Write(svg, _tones, mark.Number, mark.X, mark.Y, _fontFamily, _measurer);
		}

		foreach (var line in _lines)
		{
			WriteLine(svg, line);
		}

		svg.EndElement();
	}

	/// <summary>The box of every line of text on the canvas, with what it says.</summary>
	internal List<(string Text, double X, double Y, double Width, double Height)> TextBoxes()
	{
		var boxes = new List<(string Text, double X, double Y, double Width, double Height)>(_lines.Count);
		foreach (var line in _lines)
		{
			var height = LineHeight(line.Kind);
			boxes.Add((string.Concat(line.Text.Runs.ConvertAll(static run => run.Text)), line.X, line.Middle - (height / 2), line.Text.Width, height));
		}

		return boxes;
	}

	internal static double Round(double value) => Math.Round(value * 100) / 100;

	private void Place(DiagramFrame frame, FrameRoom? room)
	{
		var width = Math.Max(Width, LeastWidth);
		var title = Wrap(frame.Title, width, TextKind.Title);
		var subtitle = Wrap(frame.Subtitle, width, TextKind.Subtitle);
		var legend = Entries(frame.Legend);
		var sources = Wrap(Joined("Source: ", frame.Sources), width, TextKind.Source);
		var leftOut = Wrap(Joined("Left out: ", frame.LeftOut), width, TextKind.LeftOut);
		var marks = Given(frame.Marks);
		var notes = Given(frame.Notes);
		if (title.Count + subtitle.Count + legend.Count + sources.Count + leftOut.Count + marks + notes == 0)
		{
			return;
		}

		var y = Margin;
		y = PlaceLines(title, Margin, y, TextKind.Title);
		if (subtitle.Count > 0)
		{
			y = PlaceLines(subtitle, Margin, After(y, LineGap), TextKind.Subtitle);
		}

		if (legend.Count > 0)
		{
			y = PlaceLegend(legend, After(y, PartGap), width);
		}

		y = After(y, PartGap);
		PictureX = Margin;
		PictureY = y;
		y += Height;

		if (notes > 0 && room is { } free && PlaceNotes([], frame.Notes, PictureX + free.X, PictureY + free.Y, free.Width, free.Height) is { } bottom)
		{
			NotesHeight = bottom - PictureY - free.Y;
		}

		var inRoom = NotesHeight is not null;
		if (marks > 0 || (notes > 0 && !inRoom))
		{
			y = PlaceNotes(frame.Marks, inRoom ? [] : frame.Notes, Margin, y + PartGap, width, null) ?? y;
		}

		if (sources.Count > 0)
		{
			y = PlaceLines(sources, Margin, y + PartGap, TextKind.Source);
		}

		if (leftOut.Count > 0)
		{
			y = PlaceLines(leftOut, Margin, y + (sources.Count > 0 ? LineGap : PartGap), TextKind.LeftOut);
		}

		Width = width + (2 * Margin);
		Height = y + Margin;
	}

	// The gap before a part, which the first part on the canvas has none of.
	private static double After(double y, double gap) => y > Margin ? y + gap : y;

	private double PlaceLines(List<FigureTextLine> lines, double x, double y, TextKind kind)
	{
		var height = LineHeight(kind);
		foreach (var line in lines)
		{
			_lines.Add(new PlacedLine(x, y + (height / 2), line, kind));
			y += height;
		}

		return y;
	}

	private double PlaceLegend(List<LegendEntry> entries, double top, double width)
	{
		var line = Math.Max(LineHeight(TextKind.Legend), SampleHeight);
		var pillLine = LineHeight(TextKind.MarkName);
		var x = 0.0;
		var y = top;
		var rowHeight = 0.0;
		foreach (var entry in entries)
		{
			// A mark's name may take half of the row, so its words have room beside it.
			var name = entry.Sample == LegendSample.Mark ? Wrap(entry.Name, (width / 2) - (2 * PillPadding), TextKind.MarkName) : [];
			var sampleWidth = entry.Sample switch
			{
				LegendSample.Line => LineWidth + (entry.Paint is { Sign: not ToneSign.None } ? 4 + (2 * SignRadius) : 0),
				LegendSample.Sign => 2 * SignRadius,
				LegendSample.Diamond => SampleHeight,
				LegendSample.Drawing => entry.Width,
				LegendSample.Bar => SampleWidth + (entry.Paint is null ? 0 : 4 + (2 * SignRadius)),
				LegendSample.Mark => Math.Ceiling(Widest(name)) + (2 * PillPadding),
				_ => SampleWidth,
			};
			var sampleHeight = entry.Sample switch
			{
				LegendSample.Bar => BarHeight,
				LegendSample.Mark => Math.Max(SampleHeight, (name.Count * pillLine) + 2),
				_ => SampleHeight,
			};
			var text = Wrap(entry.Text, width - sampleWidth - SampleGap, TextKind.Legend);
			var entryWidth = sampleWidth + SampleGap + Widest(text);
			var overhang = Math.Max(0, (line - LineHeight(TextKind.Legend)) / 2);
			var sampleTop = sampleHeight > line ? 0 : (line - sampleHeight) / 2;
			var entryHeight = Math.Max(sampleTop + sampleHeight, (2 * overhang) + (text.Count * LineHeight(TextKind.Legend)));
			if (x > 0 && x + entryWidth > width)
			{
				x = 0;
				y += rowHeight + LineGap;
				rowHeight = 0;
			}

			_samples.Add(new PlacedSample(entry, Margin + x, y + sampleTop, sampleWidth, sampleHeight));
			var nameTop = y + sampleTop + ((sampleHeight - (name.Count * pillLine)) / 2);
			PlaceLines(name, Margin + x + PillPadding, nameTop, TextKind.MarkName);
			PlaceLines(text, Margin + x + sampleWidth + SampleGap, y + overhang, TextKind.Legend);
			x += entryWidth + EntryGap;
			rowHeight = Math.Max(rowHeight, entryHeight);
		}

		return y + rowHeight;
	}

	/// <summary>
	/// Places the marks' texts and then the notes in columns, each filled from top to bottom before the next. Returns the
	/// bottom of the tallest, or <c>null</c> with nothing placed when they do not fit in <paramref name="most"/>.
	/// </summary>
	private double? PlaceNotes(IReadOnlyList<FrameNote> marks, IReadOnlyList<FrameNote> notes, double x, double y, double width, double? most)
	{
		if (most is not null && !(width >= LeastRoomWidth))
		{
			return null;
		}

		var columns = Math.Clamp((int)Math.Floor((width + ColumnGap) / (LeastColumnWidth + ColumnGap)), 1, MostColumns);
		var columnWidth = (width - ((columns - 1) * ColumnGap)) / columns;
		var indent = marks.Count == 0 ? 0 : NumberedMark.Width(marks.Count, _fontFamily, _measurer) + MarkGap;
		var items = new List<NoteItem>(marks.Count + notes.Count);
		for (var i = 0; i < marks.Count; i++)
		{
			AddItem(items, marks[i], i + 1, indent, columnWidth);
		}

		foreach (var note in notes)
		{
			AddItem(items, note, 0, 0, columnWidth);
		}

		var limit = ColumnHeight(items, columns, out var tallest);
		if (most is { } room && tallest > room)
		{
			return null;
		}

		var left = x;
		var used = 0.0;
		foreach (var item in items)
		{
			if (used > 0 && used + ItemGap + item.Height > limit)
			{
				left += columnWidth + ColumnGap;
				used = 0;
			}

			var top = used > 0 ? used + ItemGap : 0;
			PlaceItem(item, left, y + top);
			used = top + item.Height;
		}

		return y + tallest;
	}

	private void AddItem(List<NoteItem> items, FrameNote note, int number, double indent, double width)
	{
		var heading = Wrap(note.Heading, width - indent, TextKind.NoteHeading);
		var text = Wrap(note.Text, width - indent, TextKind.Note);
		if (heading.Count + text.Count == 0)
		{
			return;
		}

		var height = (heading.Count * LineHeight(TextKind.NoteHeading)) + (text.Count * LineHeight(TextKind.Note));
		items.Add(new NoteItem(number, indent, heading, text, height + (2 * Overhang(number))));
	}

	private void PlaceItem(NoteItem item, double x, double y)
	{
		var top = y + Overhang(item.Number);
		if (item.Number > 0)
		{
			var width = NumberedMark.Width(item.Number, _fontFamily, _measurer);
			var line = LineHeight(item.Heading.Count > 0 ? TextKind.NoteHeading : TextKind.Note);
			_marks.Add(new PlacedMark(item.Number, x + (width / 2), top + (line / 2)));
		}

		top = PlaceLines(item.Heading, x + item.Indent, top, TextKind.NoteHeading);
		PlaceLines(item.Text, x + item.Indent, top, TextKind.Note);
	}

	// How far a numbered mark reaches over the line it stands before.
	private double Overhang(int number) => number == 0 ? 0 : Math.Max(0, (NumberedMark.Height - LineHeight(TextKind.Note)) / 2);

	/// <summary>
	/// The least height at which the items, in their order, fill no more than <paramref name="columns"/> columns.
	/// <paramref name="tallest"/> is the height of the tallest column.
	/// </summary>
	private double ColumnHeight(List<NoteItem> items, int columns, out double tallest)
	{
		var limit = 0.0;
		foreach (var item in items)
		{
			limit = Math.Max(limit, item.Height);
		}

		while (true)
		{
			_checkpoint.Check();
			var count = 1;
			var used = 0.0;
			var next = double.PositiveInfinity;
			tallest = 0;
			foreach (var item in items)
			{
				var height = used > 0 ? used + ItemGap + item.Height : item.Height;
				if (used > 0 && height > limit)
				{
					next = Math.Min(next, height);
					count++;
					height = item.Height;
				}

				used = height;
				tallest = Math.Max(tallest, used);
			}

			if (count <= columns)
			{
				return limit;
			}

			limit = next;
		}
	}

	private static List<LegendEntry> Entries(IReadOnlyList<LegendEntry> legend)
	{
		var entries = new List<LegendEntry>(legend.Count);
		foreach (var entry in legend)
		{
			if (!string.IsNullOrWhiteSpace(entry.Text))
			{
				entries.Add(entry);
			}
		}

		return entries;
	}

	private static int Given(IReadOnlyList<FrameNote> notes)
	{
		var count = 0;
		foreach (var note in notes)
		{
			if (!string.IsNullOrWhiteSpace(note.Text) || !string.IsNullOrWhiteSpace(note.Heading))
			{
				count++;
			}
		}

		return count;
	}

	/// <summary>The texts on one line after <paramref name="label"/>, with a semicolon after a text that does not end a sentence.</summary>
	private static string? Joined(string label, IReadOnlyList<string> texts)
	{
		string? joined = null;
		foreach (var text in texts)
		{
			if (string.IsNullOrWhiteSpace(text))
			{
				continue;
			}

			var trimmed = text.Trim();
			joined = joined is null ? label + trimmed : joined + (joined[^1] is '.' or '!' or '?' ? " " : "; ") + trimmed;
		}

		return joined;
	}

	private List<FigureTextLine> Wrap(string? text, double width, TextKind kind)
	{
		var font = Font(kind);
		if (_marked is not null)
		{
			return _marked.Wrap(font, FigureTexts.Runs(text), width);
		}

		var lines = new List<FigureTextLine>();
		foreach (var line in WrappedText.Lines(text, width, font, _measurer, _checkpoint))
		{
			lines.Add(new FigureTextLine([new FigureRun(line)], _measurer.Measure(line, font).Width));
		}

		return lines;
	}

	private static double Widest(List<FigureTextLine> lines)
	{
		var widest = 0.0;
		foreach (var line in lines)
		{
			widest = Math.Max(widest, line.Width);
		}

		return widest;
	}

	private double LineHeight(TextKind kind)
	{
		var font = Font(kind);
		return Math.Ceiling(Math.Max(font.Size * 1.4, _measurer.Measure("x", font).Height));
	}

	private FontSpec Font(TextKind kind) => new(_fontFamily, Size(kind), Weight(kind));

	private static double Size(TextKind kind) => kind switch
	{
		TextKind.Title => 18,
		TextKind.Subtitle => 13,
		TextKind.MarkName or TextKind.Source or TextKind.LeftOut => 11,
		_ => 12,
	};

	private static int Weight(TextKind kind) => kind is TextKind.Title or TextKind.NoteHeading ? 700 : 400;

	private static string ClassOf(TextKind kind) => kind switch
	{
		TextKind.Title => "stm-frame-title",
		TextKind.Subtitle => "stm-frame-subtitle",
		TextKind.Legend => "stm-frame-legend",
		TextKind.MarkName => "stm-frame-mark-name",
		TextKind.NoteHeading => "stm-frame-note-heading",
		TextKind.Note => "stm-frame-note",
		TextKind.Source => "stm-frame-source",
		_ => "stm-frame-left-out",
	};

	private void WriteLine(SvgWriter svg, PlacedLine line) => FigureTextDrawing.Write(
		svg,
		[line.Text],
		line.X,
		line.Middle,
		LineHeight(line.Kind),
		FigureAnchor.Start,
		Font(line.Kind),
		_measurer,
		_tones[line.Kind is TextKind.Subtitle or TextKind.Source or TextKind.LeftOut ? DiagramTone.Muted : DiagramTone.Plain].Text,
		ClassOf(line.Kind));

	private static void WriteSample(SvgWriter svg, PlacedSample sample)
	{
		var entry = sample.Entry;
		var middle = sample.Y + (sample.Height / 2);
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-frame-sample");
		switch (entry.Sample)
		{
			case LegendSample.Line:
				WriteStroke(svg, entry.Stroke!, entry.Dash, 2, sample.X, LineWidth, middle);
				if (entry.Paint is { } edge)
				{
					ToneDrawing.WriteSign(svg, edge, sample.X + sample.Width - SignRadius, middle, SignRadius);
				}

				break;
			case LegendSample.Bar:
				WriteBar(svg, entry, sample);
				if (entry.Paint is { } sign)
				{
					ToneDrawing.WriteSign(svg, sign, sample.X + sample.Width - SignRadius, middle, SignRadius);
				}

				break;
			case LegendSample.Series:
				var series = entry.Drawn!;
				if (series.Texture is not null)
				{
					SeriesDrawing.WriteBar(svg, series, sample.X, sample.Y, sample.Width, sample.Height, 2);
				}
				else
				{
					WriteStroke(svg, series.Color, null, SeriesDrawing.LineWidth, sample.X, sample.Width, middle);
					SeriesDrawing.WriteMarker(svg, series, sample.X + (sample.Width / 2), middle);
				}

				break;
			case LegendSample.Diamond:
				Diamond.Write(svg, sample.X + (sample.Width / 2), middle, (SampleHeight / 2) - 1, entry.Fill!, entry.Stroke!, 1);
				break;
			case LegendSample.Drawing:
				entry.Draw!(svg, sample.X, middle);
				break;
			case LegendSample.Sign:
				ToneDrawing.WriteSign(svg, entry.Paint!, sample.X + SignRadius, middle, SignRadius);
				break;
			default:
				var paint = entry.Paint!;
				var radius = entry.Sample == LegendSample.Mark || entry.IsPill ? SampleHeight / 2 : 3;
				WriteBox(svg, sample.X, sample.Y, sample.Width, sample.Height, radius, paint.Fill, paint.Outline, null);
				if (entry.Sample == LegendSample.Hatch)
				{
					ToneDrawing.WriteHatch(svg, paint, sample.X + 0.5, sample.Y + 0.5, sample.Width - 1, sample.Height - 1, radius);
				}
				else if (entry.Sample == LegendSample.Box)
				{
					ToneDrawing.WriteSign(svg, paint, sample.X + (sample.Width / 2), middle, SignRadius - 1);
				}

				break;
		}

		svg.EndElement();
	}

	// The line is a path, because the stylesheets of the sequence diagram and the user journey have a rule for every line element.
	private static void WriteStroke(SvgWriter svg, string color, string? dash, double width, double x, double length, double y)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, $"M{Round(x)},{Round(y)}L{Round(x + length)},{Round(y)}");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, color);
		svg.WriteAttribute("stroke-width", width);
		if (dash is not null)
		{
			svg.WriteAttribute("stroke-dasharray", dash);
		}

		svg.EndElement();
	}

	private static void WriteBar(SvgWriter svg, LegendEntry entry, PlacedSample sample)
	{
		WriteBox(svg, sample.X, sample.Y, SampleWidth, sample.Height, 2, entry.Fill!, entry.Done is null ? entry.Stroke : null, entry.Dash);
		if (entry.Done is { } done)
		{
			WriteBox(svg, sample.X, sample.Y, SampleWidth / 2, sample.Height, 2, done, null, null);
			if (entry.Stroke is { } stroke)
			{
				WriteBox(svg, sample.X, sample.Y, SampleWidth, sample.Height, 2, "none", stroke, entry.Dash);
			}
		}
	}

	// The outline stands inside the box.
	private static void WriteBox(SvgWriter svg, double x, double y, double width, double height, double radius, string fill, string? stroke, string? dash)
	{
		var inset = stroke is null ? 0 : 0.5;
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, Round(x + inset));
		svg.WriteAttribute(SvgName.Y, Round(y + inset));
		svg.WriteAttribute(SvgName.Width, Round(width - (2 * inset)));
		svg.WriteAttribute(SvgName.Height, Round(height - (2 * inset)));
		svg.WriteAttribute("rx", radius);
		svg.WriteAttribute("ry", radius);
		svg.WriteAttribute(SvgName.Fill, fill);
		if (stroke is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, stroke);
			svg.WriteAttribute("stroke-width", 1);
			if (dash is not null)
			{
				svg.WriteAttribute("stroke-dasharray", dash);
			}
		}

		svg.EndElement();
	}

	private enum TextKind
	{
		Title,
		Subtitle,
		Legend,
		MarkName,
		NoteHeading,
		Note,
		Source,
		LeftOut,
	}

	/// <summary>One line of text, centred on <see cref="Middle"/>.</summary>
	private readonly struct PlacedLine(double x, double middle, FigureTextLine text, TextKind kind)
	{
		public double X { get; } = x;

		public double Middle { get; } = middle;

		public FigureTextLine Text { get; } = text;

		public TextKind Kind { get; } = kind;
	}

	private readonly struct PlacedSample(LegendEntry entry, double x, double y, double width, double height)
	{
		public LegendEntry Entry { get; } = entry;

		public double X { get; } = x;

		public double Y { get; } = y;

		public double Width { get; } = width;

		public double Height { get; } = height;
	}

	/// <summary>A numbered mark by its middle.</summary>
	private readonly struct PlacedMark(int number, double x, double y)
	{
		public int Number { get; } = number;

		public double X { get; } = x;

		public double Y { get; } = y;
	}

	/// <summary>A note, or the text of the mark <see cref="Number"/>, wrapped to its column.</summary>
	private sealed class NoteItem(int number, double indent, List<FigureTextLine> heading, List<FigureTextLine> text, double height)
	{
		public int Number { get; } = number;

		public double Indent { get; } = indent;

		public List<FigureTextLine> Heading { get; } = heading;

		public List<FigureTextLine> Text { get; } = text;

		public double Height { get; } = height;
	}
}
