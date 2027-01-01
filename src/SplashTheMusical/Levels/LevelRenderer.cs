using System.Globalization;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Levels;

/// <summary>
/// Draws the level a <see cref="LevelTrail"/> shows, as a list in a <see cref="LevelFrame"/>: the breadcrumbs across the
/// top, the title with its note and the switch of filters, one page of rows, and the pager when the rows fill more than
/// one page. The frame's size is the caller's, whatever the level holds, so a long list pages, a long text is cut with
/// <c>…</c> and a trail too long for the bar drops the crumbs after the first.
/// </summary>
/// <remarks>
/// <para>
/// A row's cells read from left to right: its <see cref="LevelRow.Number"/>, which ends where the numbers of the level's
/// other rows do, a line for each <see cref="LevelRow.Nesting"/>, its lead mark, its name with each <see cref="LevelRow.Pills"/> text drawn as a
/// dark pill where the name holds it and after the name where it does not, a <c>*</c> when it is required, its chips,
/// and its preview. Its badges, its type, with a bar and <c>null</c> when it is nullable, as <c>User┃null</c>, and its <c>R</c> and <c>W</c> flags
/// sit at the right, before a <c>›</c> when the row opens a level below, or a <c>↑</c> when it refers to a level above on the
/// trail, which <see cref="LevelTrail.DepthOf"/> gives. A row that refers to the level shown has neither. The lead mark is the first chip, or else the first
/// badge, whose text is the row's name, as an operation row is named by its method, and it stands in for the name.
/// At most <see cref="MaxChips"/> chips are drawn, then <c>+n</c> for the rest, and fewer when the row is narrower. A
/// deprecated row's name is struck through.
/// </para>
/// <para>
/// The ids, after the SVG's id, are what a viewer's hit index finds under a click:
/// <c>{svgId}-crumb-{depth}</c> for the crumb of the level at that depth of the trail, which <see cref="LevelTrail.Up"/>
/// goes back to; <c>{svgId}-filter-{index}</c> for the switch's segment of <see cref="Level.Filters"/> at that index;
/// <c>{svgId}-row-{index}</c> for the row at that index of <see cref="Level.Rows"/>, the same on every page and under
/// every filter, which <see cref="LevelTrail.Drill"/> opens; and <c>{svgId}-page-previous</c> and
/// <c>{svgId}-page-next</c> for the pager's arrows. An arrow that cannot move has the class <c>stm-level-pager-off</c>.
/// A crumb, segment, row or arrow that is not drawn has no id.
/// </para>
/// <para>
/// Every colour is a presentation attribute from <see cref="LevelStyle"/> and every class starts with <c>stm-level</c>,
/// which no rule of mermaid's stylesheet matches, so both outputs draw the same. Text is placed on its baseline from the
/// font's ascent and descent, with no baseline attribute, as flutter_svg needs.
/// </para>
/// </remarks>
internal static class LevelRenderer
{
	/// <summary>The most chips a row draws before <c>+n</c>.</summary>
	public const int MaxChips = 10;

	public const double Padding = 12;

	public const double CrumbHeight = 28;

	public const double HeadHeight = 44;

	public const double FooterHeight = 28;

	/// <summary>The least height of a row, under which a frame is refused.</summary>
	public const double MinRowHeight = 20;

	/// <summary>The least width of a frame.</summary>
	public const double MinWidth = 240;

	internal const double CrumbSize = 12;
	internal const double TitleSize = 15;
	internal const double NoteSize = 12;
	internal const double RowSize = 13;
	internal const double PreviewSize = 12;
	internal const double MarkSize = 11;
	private const double MarkHeight = 18;
	internal const double MarkPadding = 6;
	internal const double Gap = 6;
	internal const double MarkGap = 4;
	private const double FlagSize = 14;
	private const double SwitchHeight = 20;
	private const double ArrowSize = 20;
	private const double ChevronWidth = 16;

	/// <summary>The size of the text of a <c>›</c>.</summary>
	internal const double ChevronSize = 16;

	/// <summary>The size of the text of a <c>↑</c>.</summary>
	internal const double UpSize = 14;

	internal const string Separator = "›";
	internal const string UpMark = "↑";
	internal const string Ellipsis = "…";
	private const string NullText = "null";
	private const double NullBar = 9;
	private const double SeparatorRoom = 6;
	private const double NumberGap = 10;
	private const double NestingIndent = 14;

	/// <summary>The room a preview needs to be drawn at all.</summary>
	private const double LeastPreview = 24;

	/// <summary>The height of each row of <paramref name="frame"/>.</summary>
	public static double RowHeight(LevelFrame frame) => (frame.Height - CrumbHeight - HeadHeight - FooterHeight) / frame.Rows;

	/// <summary>The top of the first row.</summary>
	public static double RowsTop => CrumbHeight + HeadHeight;

	/// <summary>Draws the level <paramref name="trail"/> shows into an open element of <paramref name="svg"/>, with the frame's top left at 0, 0.</summary>
	/// <param name="page">The page to draw, from 0. A page past either end draws the first or the last.</param>
	/// <param name="filter">The index in <see cref="Level.Filters"/> of the filter to draw, or <c>null</c> for <see cref="Level.DefaultFilter"/>.</param>
	/// <exception cref="ArgumentOutOfRangeException">
	/// The frame is narrower than <see cref="MinWidth"/>, its rows are lower than <see cref="MinRowHeight"/>, or a level with
	/// filters is given an index outside them.
	/// </exception>
	public static void Render(SvgWriter svg, LevelTrail trail, LevelFrame frame, LevelStyle style, ITextMeasurer measurer, string svgId, int page = 0, int? filter = null)
	{
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(trail);
		ArgumentNullException.ThrowIfNull(style);
		ArgumentNullException.ThrowIfNull(measurer);
		ArgumentNullException.ThrowIfNull(svgId);
		Check(frame);
		var level = trail.Level;
		var shownFilter = filter ?? level.DefaultFilter;
		var rows = level.RowsOf(shownFilter);
		var shown = LevelPage.Of(rows.Count, frame.Rows, page);
		var pen = new Pen(svg, style, measurer);
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level");
		WriteGround(pen, frame.Width, frame.Height);
		WriteCrumbs(pen, trail, frame.Width, svgId);
		WriteHead(pen, level, shownFilter, frame, svgId);
		WriteRows(pen, trail, rows, shown, frame, svgId);
		if (shown.Pages > 1)
		{
			WritePager(pen, shown, frame.Width, frame.Height, svgId);
		}

		WriteBorder(pen, frame.Width, frame.Height);

		svg.EndElement();
	}

	/// <exception cref="ArgumentOutOfRangeException">The frame is narrower than <see cref="MinWidth"/> or its rows are lower than <see cref="MinRowHeight"/>.</exception>
	public static void Check(LevelFrame frame)
	{
		if (Problem(frame) is { } problem)
		{
			throw new ArgumentOutOfRangeException(nameof(frame), problem);
		}
	}

	/// <summary>Why <paramref name="frame"/> cannot be drawn, or <c>null</c> when it can.</summary>
	public static string? Problem(LevelFrame frame)
	{
		if (frame.Rows < 1 || !(frame.Width >= MinWidth) || !(RowHeight(frame) >= MinRowHeight) || double.IsInfinity(frame.Width) || double.IsInfinity(frame.Height))
		{
			return $"A frame of {Number(frame.Width)} by {Number(frame.Height)} with {frame.Rows} rows is too small: it needs a width of {Number(MinWidth)} and rows of {Number(MinRowHeight)} under {Number(CrumbHeight + HeadHeight + FooterHeight)} of breadcrumbs, title and pager.";
		}

		return null;
	}

	/// <summary>
	/// Whether <paramref name="row"/>, which opens nothing, shows <paramref name="start"/>, the start of its
	/// <see cref="LevelRow.Preview"/>, whole in <paramref name="frame"/>. It is measured in
	/// <see cref="LevelStyle.DefaultFontFamily"/>, so the levels of a tree are the same in every look.
	/// </summary>
	public static bool ShowsWhole(LevelRow row, string start, LevelFrame frame)
	{
		var content = frame.Width - (2 * Padding);
		var flags = ((row.Flags & LevelRowFlags.ReadOnly) != 0 ? FlagSize + MarkGap : 0) + ((row.Flags & LevelRowFlags.WriteOnly) != 0 ? FlagSize + MarkGap : 0);
		var nulled = (row.Flags & LevelRowFlags.Nullable) != 0 ? NullBar + Width(NullText, RowSize, 400) : 0;
		var right = flags;
		if (row.Type is { Length: > 0 } type)
		{
			right = Math.Min(Width(type, RowSize, 400) + nulled + flags, content * 0.45) + (flags > 0 ? Gap : 0);
		}

		foreach (var badge in row.Badges)
		{
			right += Width(badge.Text, MarkSize, 600) + (2 * MarkPadding) + MarkGap;
		}

		var left = Width(row.Name, RowSize, 400) + Gap;
		if ((row.Flags & LevelRowFlags.Required) != 0)
		{
			left += Width("*", RowSize, 700) + 1;
		}

		for (var i = 0; i < row.Chips.Count && i < MaxChips; i++)
		{
			left += Width(row.Chips[i].Text, MarkSize, 600) + (2 * MarkPadding) + MarkGap;
		}

		if (row.Chips.Count > MaxChips)
		{
			left += Width("+" + Number(row.Chips.Count - MaxChips), MarkSize, 600) + (2 * MarkPadding) + MarkGap;
		}

		var text = Width(start, PreviewSize, 400);
		if (row.Preview is { } preview && preview.Length > start.Length)
		{
			text += Width(Ellipsis, PreviewSize, 400);
		}

		return Math.Max(text, LeastPreview) < content - right - left - Gap;
	}

	/// <summary>
	/// <paramref name="text"/> in parts that a row named <paramref name="name"/> each shows whole as its
	/// <see cref="LevelRow.Preview"/> in <paramref name="frame"/>. No part starts or ends with a space, which SVG drops,
	/// unless the text has no other place to part.
	/// </summary>
	public static List<string> Lines(string name, string text, LevelFrame frame)
	{
		var room = frame.Width - (2 * Padding) - Width(name, RowSize, 400) - (2 * Gap);
		var lines = new List<string>();
		var at = 0;
		while (at < text.Length)
		{
			// The longest part that fits, found by halving. No character is narrower than a pixel.
			var low = 1;
			var high = Math.Min(text.Length - at, Math.Max((int)room, 1));
			while (low < high)
			{
				var mid = (low + high + 1) / 2;
				if (Width(text.Substring(at, mid), PreviewSize, 400) < room)
				{
					low = mid;
				}
				else
				{
					high = mid - 1;
				}
			}

			var end = at + low;
			if (end < text.Length)
			{
				while (end > at + 1 && (text[end] == ' ' || text[end - 1] == ' '))
				{
					end--;
				}

				if (end == at + 1)
				{
					end = at + low;
				}

				if (char.IsLowSurrogate(text[end]) && char.IsHighSurrogate(text[end - 1]))
				{
					end += end > at + 1 ? -1 : 1;
				}
			}

			lines.Add(text.Substring(at, end - at));
			at = end;
		}

		return lines;
	}

	private static double Width(string text, double size, int weight) =>
		TextMeasurer.Default.Measure(text, new FontSpec(LevelStyle.DefaultFontFamily, size, weight)).Width;

	/// <summary>Writes the ground of a drawing of <paramref name="width"/> by <paramref name="height"/>.</summary>
	internal static void WriteGround(Pen pen, double width, double height)
	{
		var svg = pen.Svg;
		var radius = Radius(pen);
		svg.StartElement("rect");
		svg.WriteAttribute("class", "stm-level-ground");
		svg.WriteAttribute("x", 0.5);
		svg.WriteAttribute("y", 0.5);
		svg.WriteAttribute("width", width - 1);
		svg.WriteAttribute("height", height - 1);
		svg.WriteAttribute("rx", radius);
		svg.WriteAttribute("ry", radius);
		svg.WriteAttribute("fill", pen.Style.Background);
		svg.EndElement();
	}

	// The bar's top corners follow the frame's.
	private static void WriteBar(Pen pen, double width)
	{
		var svg = pen.Svg;
		var left = 1.0;
		var right = width - 1;
		var top = 1.0;
		var inner = Math.Max(Radius(pen) - 0.5, 0);
		svg.StartElement("path");
		svg.WriteAttribute("class", "stm-level-bar");
		svg.WriteAttribute("d", $"M{left},{CrumbHeight} V{top + inner} A{inner},{inner} 0 0 1 {left + inner},{top} H{right - inner} A{inner},{inner} 0 0 1 {right},{top + inner} V{CrumbHeight} Z");
		svg.WriteAttribute("fill", pen.Style.Surface);
		svg.EndElement();
		pen.Line("stm-level-divider", 0.5, CrumbHeight, width - 0.5, CrumbHeight, pen.Style.Divider);
	}

	/// <summary>Writes the frame's outline, which goes over the rows, whose fills would cover its sides.</summary>
	internal static void WriteBorder(Pen pen, double width, double height) =>
		pen.Box(0.5, 0.5, width - 1, height - 1, Radius(pen), "none", pen.Style.Border, "stm-level-frame");

	private static double Radius(Pen pen) => Math.Min(pen.Style.CornerRadius, CrumbHeight / 2);

	// A separator centred in its room, because SVG drops the spaces around a text.
	private static double WriteSeparator(Pen pen, double x, double middle, double room)
	{
		pen.Text(x + (room / 2), middle, Separator, CrumbSize, 400, pen.Style.Muted, "stm-level-separator", anchorMiddle: true);
		return x + room;
	}

	/// <summary>Writes the bar across the top with the breadcrumbs of <paramref name="trail"/>.</summary>
	internal static void WriteCrumbs(Pen pen, LevelTrail trail, double width, string svgId)
	{
		WriteBar(pen, width);
		var crumbs = trail.Crumbs();
		var available = width - (2 * Padding);
		var separator = pen.Width(Separator, CrumbSize, 400) + (2 * SeparatorRoom);
		var texts = new string[crumbs.Count];
		var widths = new double[crumbs.Count];
		for (var i = 0; i < crumbs.Count; i++)
		{
			var weight = WeightOfCrumb(i, crumbs.Count);
			texts[i] = pen.Fit(crumbs[i], CrumbSize, weight, available * 0.4);
			widths[i] = pen.Width(texts[i], CrumbSize, weight);
		}

		// The first crumb and the last always show. The crumbs between them show from the last back, as many as fit, and
		// an ellipsis stands for the rest.
		var last = crumbs.Count - 1;
		var total = widths[0] + (last > 0 ? separator + widths[last] : 0);
		var firstShown = last;
		var ellipsis = separator + pen.Width(Ellipsis, CrumbSize, 400);
		while (firstShown > 1)
		{
			var more = widths[firstShown - 1] + separator;
			var dropped = firstShown - 1 > 1 ? ellipsis : 0;
			if (total + more + dropped > available)
			{
				break;
			}

			total += more;
			firstShown--;
		}

		if (last > 0 && total + (firstShown > 1 ? ellipsis : 0) > available)
		{
			var room = available - widths[0] - separator - (firstShown > 1 ? ellipsis : 0);
			texts[last] = pen.Fit(crumbs[last], CrumbSize, 700, Math.Max(room, 0));
		}

		var svg = pen.Svg;
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level-crumbs");
		var x = Padding;
		var middle = CrumbHeight / 2;
		for (var i = 0; i <= last; i++)
		{
			if (i > 0 && i < firstShown)
			{
				if (i == 1)
				{
					x = WriteSeparator(pen, x, middle, separator);
					x = pen.Text(x, middle, Ellipsis, CrumbSize, 400, pen.Style.Muted, "stm-level-separator");
				}

				continue;
			}

			if (i > 0)
			{
				x = WriteSeparator(pen, x, middle, separator);
			}

			svg.StartElement("g");
			svg.WriteAttribute("class", i == last ? "stm-level-crumb stm-level-crumb-here" : "stm-level-crumb");
			svg.WriteAttribute("id", $"{svgId}-crumb-{i}");
			x = pen.Text(x, middle, texts[i], CrumbSize, WeightOfCrumb(i, crumbs.Count), i == last ? pen.Style.Text : pen.Style.Muted, null);
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static int WeightOfCrumb(int index, int count) => index == count - 1 ? 700 : 400;

	private static void WriteHead(Pen pen, Level level, int shownFilter, LevelFrame frame, string svgId)
	{
		var svg = pen.Svg;
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level-head");
		var right = frame.Width - Padding;
		var switchTop = CrumbHeight + 8;
		var switchWidth = 0.0;
		var segments = new double[level.Filters.Count];
		for (var i = 0; i < segments.Length; i++)
		{
			segments[i] = pen.Width(level.Filters[i].Name, MarkSize, 400) + (2 * MarkPadding);
			switchWidth += segments[i];
		}

		var titleRoom = frame.Width - (2 * Padding) - (switchWidth > 0 ? switchWidth + Gap : 0);
		var titleMiddle = switchTop + (SwitchHeight / 2);
		pen.Text(Padding, titleMiddle, pen.Fit(level.Title, TitleSize, 700, titleRoom), TitleSize, 700, pen.Style.Text, "stm-level-title");
		if (level.Note is { Length: > 0 } note)
		{
			pen.Text(Padding, CrumbHeight + HeadHeight - 9, pen.Fit(note, NoteSize, 400, frame.Width - (2 * Padding)), NoteSize, 400, pen.Style.Muted, "stm-level-note");
		}

		if (segments.Length > 0)
		{
			var x = right - switchWidth;
			svg.StartElement("g");
			svg.WriteAttribute("class", "stm-level-switch");
			pen.Box(x, switchTop, switchWidth, SwitchHeight, SwitchHeight / 2, pen.Style.Surface, pen.Style.Divider, null);
			for (var i = 0; i < segments.Length; i++)
			{
				var on = i == shownFilter;
				var ink = pen.Style.Tone(LevelTone.Blue);
				svg.StartElement("g");
				svg.WriteAttribute("class", on ? "stm-level-filter stm-level-filter-on" : "stm-level-filter");
				svg.WriteAttribute("id", $"{svgId}-filter-{i}");
				pen.Box(x + 1, switchTop + 1, segments[i] - 2, SwitchHeight - 2, (SwitchHeight / 2) - 1, on ? ink.Fill : pen.Style.Surface, on ? ink.Stroke : null, null);
				pen.Text(x + MarkPadding, titleMiddle, level.Filters[i].Name, MarkSize, on ? 700 : 400, on ? ink.Text : pen.Style.Muted, null);
				svg.EndElement();
				x += segments[i];
			}

			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void WriteRows(Pen pen, LevelTrail trail, IReadOnlyList<LevelRow> rows, LevelPage shown, LevelFrame frame, string svgId)
	{
		var svg = pen.Svg;
		var level = trail.Level;
		var height = RowHeight(frame);
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level-rows");
		if (shown.Total == 0)
		{
			pen.Text(Padding, RowsTop + (height / 2), "No rows", RowSize, 400, pen.Style.Muted, "stm-level-empty");
		}

		// Every row of the level counts, so the names keep their place from page to page.
		var numbers = 0.0;
		foreach (var row in level.Rows)
		{
			if (row.Number is { } number)
			{
				numbers = Math.Max(numbers, pen.Width(number, RowSize, 400) + NumberGap);
			}
		}

		for (var i = 0; i < shown.Count; i++)
		{
			var row = rows[shown.First + i];
			var top = RowsTop + (i * height);
			svg.StartElement("g");
			var back = trail.DepthOf(row);
			var opens = back == trail.Depth ? RowOpens.None : back >= 0 ? RowOpens.Up : row.Kind == LevelRowKind.Leaf ? RowOpens.None : RowOpens.Down;
			svg.WriteAttribute("class", opens switch
			{
				RowOpens.Down => "stm-level-row stm-level-opens",
				RowOpens.Up => "stm-level-row stm-level-opens stm-level-up",
				_ => "stm-level-row",
			});
			svg.WriteAttribute("id", $"{svgId}-row-{IndexOf(level, row)}");
			pen.Box(0.5, top, frame.Width - 1, height, 0, pen.Style.Background, null, null);
			var x = Padding + numbers;
			if (row.Number is { } number)
			{
				pen.Text(x - NumberGap, top + (height / 2), number, RowSize, 400, pen.Style.Muted, "stm-level-number", anchorEnd: true);
			}

			for (var n = 0; n < row.Nesting; n++)
			{
				pen.Line("stm-level-nesting", x + 3, top, x + 3, top + height, pen.Style.Muted, 2);
				x += NestingIndent;
			}

			WriteRow(pen, row, opens, x, top + (height / 2), frame.Width);
			pen.Line("stm-level-divider", 0.5, top + height, frame.Width - 0.5, top + height, pen.Style.Divider);
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static int IndexOf(Level level, LevelRow row)
	{
		for (var i = 0; i < level.Rows.Count; i++)
		{
			if (ReferenceEquals(level.Rows[i], row))
			{
				return i;
			}
		}

		return -1;
	}

	private static void WriteRow(Pen pen, LevelRow row, RowOpens opens, double x, double middle, double frameWidth)
	{
		var style = pen.Style;
		var content = frameWidth - (2 * Padding);
		var lead = Lead(row, out var leadIsChip);

		// The right side is measured first so the left side knows its room, and the cells are written from left to right.
		var right = frameWidth - Padding;
		if (opens != RowOpens.None)
		{
			right -= ChevronWidth + Gap;
		}

		var flags = new List<string>(2);
		if ((row.Flags & LevelRowFlags.ReadOnly) != 0)
		{
			flags.Add("R");
		}

		if ((row.Flags & LevelRowFlags.WriteOnly) != 0)
		{
			flags.Add("W");
		}

		var flagsWidth = flags.Count == 0 ? 0 : (flags.Count * FlagSize) + ((flags.Count - 1) * MarkGap);
		var nullable = (row.Flags & LevelRowFlags.Nullable) != 0;
		var nullWidth = nullable && row.Type is not null ? NullBar + pen.Width(NullText, RowSize, 400) : 0;
		var typeRoom = (content * 0.45) - flagsWidth - nullWidth;
		var type = row.Type is { Length: > 0 } given ? pen.Fit(given, RowSize, 400, Math.Max(typeRoom, 0)) : null;
		var typeWidth = type is null ? 0 : pen.Width(type, RowSize, 400) + nullWidth;
		var badges = new List<LevelMark>(row.Badges.Count);
		var badgesWidth = 0.0;
		for (var i = 0; i < row.Badges.Count; i++)
		{
			if (!leadIsChip && lead is not null && i == 0)
			{
				continue;
			}

			var width = pen.MarkWidth(row.Badges[i].Text);
			if (badgesWidth + width + MarkGap > content * 0.3)
			{
				break;
			}

			badges.Add(row.Badges[i]);
			badgesWidth += width + MarkGap;
		}

		var rightWidth = badgesWidth + typeWidth + (typeWidth > 0 && flagsWidth > 0 ? Gap : 0) + flagsWidth;
		var rightStart = right - rightWidth;
		var leftLimit = rightStart - Gap;
		if (lead is { } leadMark)
		{
			x = pen.Mark(x, middle, leadMark, leadIsChip ? MarkShape.Chip : MarkShape.Badge) + Gap;
		}
		else
		{
			var kept = 0.0;
			for (var i = 0; row.KeepsChips && i < Math.Min(row.Chips.Count, MaxChips); i++)
			{
				kept += pen.MarkWidth(row.Chips[i].Text) + (i == 0 ? Gap : MarkGap);
			}

			x = WriteName(pen, row, x, middle, leftLimit - kept);
		}

		if ((row.Flags & LevelRowFlags.Required) != 0 && x < leftLimit)
		{
			x = pen.Text(x + 1, middle, "*", RowSize, 700, style.Required, "stm-level-required");
		}

		if (lead is null)
		{
			x += Gap;
		}

		var chips = row.Chips;
		var first = lead is not null && leadIsChip ? 1 : 0;
		var drawn = 0;
		for (var i = first; i < chips.Count && drawn < MaxChips; i++)
		{
			var rest = chips.Count - i - 1;
			var width = pen.MarkWidth(chips[i].Text);
			var reserve = rest > 0 ? MarkGap + pen.MarkWidth("+" + Number(rest)) : 0;
			if (x + width + reserve > leftLimit)
			{
				break;
			}

			x = pen.Mark(x, middle, chips[i], MarkShape.Chip) + MarkGap;
			drawn++;
		}

		var hidden = chips.Count - first - drawn;
		if (hidden > 0)
		{
			var more = new LevelMark("+" + Number(hidden));
			if (x + pen.MarkWidth(more.Text) <= leftLimit)
			{
				x = pen.Mark(x, middle, more, MarkShape.Chip) + MarkGap;
			}
		}

		if (row.Preview is { Length: > 0 } preview && leftLimit - x > LeastPreview)
		{
			pen.Text(x + (drawn > 0 || hidden > 0 ? Gap - MarkGap : 0), middle, pen.Fit(preview, PreviewSize, 400, leftLimit - x), PreviewSize, 400, style.Muted, "stm-level-preview");
		}

		x = rightStart;
		foreach (var badge in badges)
		{
			x = pen.Mark(x, middle, badge, MarkShape.Badge) + MarkGap;
		}

		if (type is not null)
		{
			x = pen.Text(x, middle, type, RowSize, 400, style.Text, "stm-level-type");
			if (nullable)
			{
				// The bar is a line, because Liberation Sans has no box-drawing glyph and a viewer's fallback draws it wider than STM measures.
				pen.Line("stm-level-null-bar", x + (NullBar / 2), middle - 7, x + (NullBar / 2), middle + 7, style.Muted, 1.5);
				x = pen.Text(x + NullBar, middle, NullText, RowSize, 400, style.Muted, "stm-level-null");
			}

			if (flagsWidth > 0)
			{
				x += Gap;
			}
		}

		foreach (var flag in flags)
		{
			pen.Flag(x, middle, flag);
			x += FlagSize + MarkGap;
		}

		if (opens == RowOpens.Down)
		{
			pen.Text(frameWidth - Padding, middle, Separator, ChevronSize, 400, style.Muted, "stm-level-chevron", anchorEnd: true);
		}
		else if (opens == RowOpens.Up)
		{
			pen.Text(frameWidth - Padding, middle, UpMark, UpSize, 400, style.Muted, "stm-level-up-mark", anchorEnd: true);
		}
	}

	// The first chip, or else the first badge, whose text is the row's name.
	private static LevelMark? Lead(LevelRow row, out bool isChip)
	{
		isChip = row.Chips.Count > 0 && row.Chips[0].Text == row.Name;
		if (isChip)
		{
			return row.Chips[0];
		}

		return row.Badges.Count > 0 && row.Badges[0].Text == row.Name ? row.Badges[0] : null;
	}

	/// <summary>The name with its pills, cut at <paramref name="limit"/>. Returns the x after it.</summary>
	private static double WriteName(Pen pen, LevelRow row, double x, double middle, double limit)
	{
		var deprecated = (row.Flags & LevelRowFlags.Deprecated) != 0;
		var name = row.Name;
		var at = 0;
		var placed = new bool[row.Pills.Count];
		while (at < name.Length && x < limit)
		{
			var (pill, start) = NextPill(name, at, row.Pills);
			var end = pill < 0 ? name.Length : start;
			if (end > at)
			{
				var text = name.Substring(at, end - at);
				var fitted = pen.Fit(text, RowSize, 400, limit - x);
				x = pen.Text(x, middle, fitted, RowSize, 400, deprecated ? pen.Style.Muted : pen.Style.Text, "stm-level-name", decoration: deprecated ? "line-through" : null);
				if (fitted.Length != text.Length)
				{
					return x;
				}
			}

			if (pill < 0)
			{
				break;
			}

			placed[pill] = true;
			x = WritePill(pen, row.Pills[pill], x, middle, limit);
			at = start + row.Pills[pill].Length;
		}

		for (var i = 0; i < placed.Length; i++)
		{
			if (!placed[i] && row.Pills[i].Length > 0)
			{
				x = WritePill(pen, row.Pills[i], x + MarkGap, middle, limit);
			}
		}

		return x;
	}

	private static double WritePill(Pen pen, string text, double x, double middle, double limit)
	{
		var width = pen.MarkWidth(text);
		if (x + width > limit)
		{
			return x;
		}

		return pen.Mark(x + 1, middle, new LevelMark(text), MarkShape.Pill) + 1;
	}

	// The pill that occurs first in the name from at, the longest where two start together.
	private static (int Pill, int Start) NextPill(string name, int at, IReadOnlyList<string> pills)
	{
		var best = -1;
		var bestStart = int.MaxValue;
		for (var i = 0; i < pills.Count; i++)
		{
			if (pills[i].Length == 0)
			{
				continue;
			}

			var start = name.IndexOf(pills[i], at, StringComparison.Ordinal);
			if (start >= 0 && (start < bestStart || (start == bestStart && pills[i].Length > pills[best].Length)))
			{
				best = i;
				bestStart = start;
			}
		}

		return (best, bestStart);
	}

	/// <summary>Writes the pager at the foot of a drawing of <paramref name="width"/> by <paramref name="height"/>.</summary>
	internal static void WritePager(Pen pen, LevelPage shown, double width, double height, string svgId)
	{
		var svg = pen.Svg;
		var middle = height - (FooterHeight / 2);
		var nextX = width - Padding - ArrowSize;
		var label = shown.Label;
		var labelWidth = pen.Width(label, CrumbSize, 400);
		var labelX = nextX - MarkGap - labelWidth;
		var previousX = labelX - MarkGap - ArrowSize;
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level-pager");
		WriteArrow(pen, previousX, middle, "‹", shown.HasPrevious, $"{svgId}-page-previous");
		pen.Text(labelX, middle, label, CrumbSize, 400, pen.Style.Text, "stm-level-page");
		WriteArrow(pen, nextX, middle, Separator, shown.HasNext, $"{svgId}-page-next");
		svg.EndElement();
	}

	private static void WriteArrow(Pen pen, double x, double middle, string arrow, bool moves, string id)
	{
		var svg = pen.Svg;
		svg.StartElement("g");
		svg.WriteAttribute("class", moves ? "stm-level-arrow" : "stm-level-arrow stm-level-pager-off");
		svg.WriteAttribute("id", id);
		pen.Box(x, middle - (ArrowSize / 2), ArrowSize, ArrowSize, 4, moves ? pen.Style.Surface : pen.Style.Background, moves ? pen.Style.Divider : null, null);
		pen.Text(x + (ArrowSize / 2), middle, arrow, 16, 700, moves ? pen.Style.Text : pen.Style.Muted, null, anchorMiddle: true);
		svg.EndElement();
	}

	private static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);

	// A row that refers to a level above on the trail goes up to it, and one that refers to the level shown opens none.
	private enum RowOpens
	{
		None,
		Down,
		Up,
	}

	internal enum MarkShape
	{
		Chip,
		Badge,
		Pill,
	}

	/// <summary>The writer, the style and the measurer of one drawing, with the shapes and texts a level is made of.</summary>
	internal sealed class Pen(SvgWriter svg, LevelStyle style, ITextMeasurer measurer)
	{
		public SvgWriter Svg { get; } = svg;

		public LevelStyle Style { get; } = style;

		public double Width(string text, double size, int weight) => measurer.Measure(text, Font(size, weight)).Width;

		/// <summary><paramref name="text"/>, or as much of it as fits in <paramref name="room"/> followed by <c>…</c>.</summary>
		public string Fit(string text, double size, int weight, double room)
		{
			if (Width(text, size, weight) <= room)
			{
				return text;
			}

			// The longest cut that fits, found by halving.
			var low = 0;
			var high = text.Length - 1;
			while (low < high)
			{
				var mid = (low + high + 1) / 2;
				if (Width(string.Concat(text.AsSpan(0, mid), Ellipsis), size, weight) <= room)
				{
					low = mid;
				}
				else
				{
					high = mid - 1;
				}
			}

			if (low > 0 && char.IsHighSurrogate(text[low - 1]))
			{
				low--;
			}

			return low == 0 ? Ellipsis : string.Concat(text.AsSpan(0, low).TrimEnd(), Ellipsis);
		}

		/// <summary>How far under the middle of its line a text has its baseline.</summary>
		public double Baseline(double size, int weight)
		{
			var metrics = measurer.Measure("x", Font(size, weight));
			return (metrics.Ascent - metrics.Descent) / 2;
		}

		/// <summary>Writes one line of text centred on <paramref name="middle"/>. Returns the x after it.</summary>
		public double Text(double x, double middle, string text, double size, int weight, string fill, string? className, bool anchorEnd = false, bool anchorMiddle = false, string? decoration = null)
		{
			var metrics = measurer.Measure(text, Font(size, weight));
			Svg.StartElement("text");
			if (className is not null)
			{
				Svg.WriteAttribute("class", className);
			}

			Svg.WriteAttribute("x", Round(x));
			Svg.WriteAttribute("y", Round(middle + ((metrics.Ascent - metrics.Descent) / 2)));
			if (anchorEnd || anchorMiddle)
			{
				Svg.WriteAttribute("text-anchor", anchorEnd ? "end" : "middle");
			}

			Svg.WriteAttribute("font-family", Style.FontFamily);
			Svg.WriteAttribute("font-size", size);
			if (weight != 400)
			{
				Svg.WriteAttribute("font-weight", weight);
			}

			if (decoration is not null)
			{
				Svg.WriteAttribute("text-decoration", decoration);
			}

			Svg.WriteAttribute("fill", fill);
			Svg.WriteText(text);
			Svg.EndElement();
			return anchorEnd || anchorMiddle ? x : x + metrics.Width;
		}

		public void Box(double x, double y, double width, double height, double radius, string fill, string? stroke, string? className)
		{
			Svg.StartElement("rect");
			if (className is not null)
			{
				Svg.WriteAttribute("class", className);
			}

			Svg.WriteAttribute("x", Round(x));
			Svg.WriteAttribute("y", Round(y));
			Svg.WriteAttribute("width", Round(width));
			Svg.WriteAttribute("height", Round(height));
			if (radius > 0)
			{
				Svg.WriteAttribute("rx", Round(radius));
				Svg.WriteAttribute("ry", Round(radius));
			}

			Svg.WriteAttribute("fill", fill);
			if (stroke is not null)
			{
				Svg.WriteAttribute("stroke", stroke);
				Svg.WriteAttribute("stroke-width", 1);
			}

			Svg.EndElement();
		}

		public void Line(string className, double x1, double y1, double x2, double y2, string stroke, double width = 1)
		{
			Svg.StartElement("line");
			Svg.WriteAttribute("class", className);
			Svg.WriteAttribute("x1", Round(x1));
			Svg.WriteAttribute("y1", Round(y1));
			Svg.WriteAttribute("x2", Round(x2));
			Svg.WriteAttribute("y2", Round(y2));
			Svg.WriteAttribute("stroke", stroke);
			Svg.WriteAttribute("stroke-width", width);
			Svg.EndElement();
		}

		public double MarkWidth(string text) => Width(text, MarkSize, 600) + (2 * MarkPadding);

		/// <summary>Writes a chip, a badge or a pill with its left edge at <paramref name="x"/>. Returns the x after it.</summary>
		public double Mark(double x, double middle, LevelMark mark, MarkShape shape)
		{
			var ink = shape == MarkShape.Pill ? Style.Pill : Style.Tone(mark.Tone);
			var width = MarkWidth(mark.Text);
			Svg.StartElement("g");
			Svg.WriteAttribute("class", shape switch
			{
				MarkShape.Chip => "stm-level-chip",
				MarkShape.Badge => "stm-level-badge",
				_ => "stm-level-pill",
			});
			Box(x, middle - (MarkHeight / 2), width, MarkHeight, shape == MarkShape.Badge ? 3 : MarkHeight / 2, ink.Fill, ink.Stroke, null);
			Text(x + MarkPadding, middle, mark.Text, MarkSize, 600, ink.Text, null);
			Svg.EndElement();
			return x + width;
		}

		/// <summary>Writes an <c>R</c> or <c>W</c> flag in an outlined square at <paramref name="x"/>.</summary>
		public void Flag(double x, double middle, string flag)
		{
			Svg.StartElement("g");
			Svg.WriteAttribute("class", "stm-level-flag");
			Box(x, middle - (FlagSize / 2), FlagSize, FlagSize, 2, Style.Background, Style.Muted, null);
			Text(x + (FlagSize / 2), middle, flag, 10, 700, Style.Muted, null, anchorMiddle: true);
			Svg.EndElement();
		}

		private FontSpec Font(double size, int weight) => new(Style.FontFamily, size, weight);

		private static double Round(double value) => Math.Round(value, 2);
	}
}
