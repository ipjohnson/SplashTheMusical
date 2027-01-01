using System.Globalization;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Levels;

/// <summary>
/// Draws a <see cref="LevelOutline"/>: the breadcrumbs when its top is below the root, a head of one line with the top's
/// title and note, the rows, and the pager when the top's rows fill more than one page. The drawing is as tall as what it
/// shows, and never taller than the height of its <see cref="LevelFrame"/>.
/// </summary>
/// <remarks>
/// <para>
/// A row's cells read from left to right: its indent, its mark, its name, its badges and its preview, which is cut with
/// <c>…</c> at the end of the row. The previews of the rows of one level start at one x, apart from a row whose name
/// runs past it. A row whose level is open in place shows the level's <see cref="Level.Count"/> and not its preview,
/// whose content is under it. A <c>…</c> row shows the number of rows it stands for.
/// </para>
/// <para>
/// The ids, after the SVG's id, are what a viewer's hit index finds under a click: <c>{svgId}-row-{index}</c> for the row
/// at that index of <see cref="LevelOutline.Rows"/>, a <c>…</c> row included, and the crumbs' and the pager's ids as
/// <see cref="LevelRenderer"/> gives them.
/// </para>
/// </remarks>
internal static class LevelOutlineRenderer
{
	private const double IndentWidth = 20;

	/// <summary>The room of a mark, which a row with none keeps, so the names of a level start at one x.</summary>
	private const double MarkRoom = 20;

	private const double SignSize = 15;
	private const double ColumnGap = 14;
	private const double NoteGap = 12;

	/// <summary>The most of a row's room that its name takes when a preview follows it.</summary>
	private const double NameShare = 0.6;

	/// <summary>The most of a row's room that a row moves the start of its level's previews to.</summary>
	private const double ColumnShare = 0.4;

	/// <summary>The most of a row's room that one badge takes.</summary>
	private const double BadgeShare = 0.3;

	/// <summary>
	/// The part of its room that a text at the end of a row is measured into. A browser with Trebuchet MS draws the
	/// default family up to 8% wider than Liberation Sans, which STM measures it with.
	/// </summary>
	private const double Measured = 0.92;

	private const double LeastPreview = 24;

	/// <summary>The height of the drawing of <paramref name="outline"/>.</summary>
	public static double Height(LevelOutline outline, LevelFrame frame)
	{
		var rows = Math.Max(outline.Rows.Count, 1) * LevelRenderer.RowHeight(frame);
		var pager = outline.Page.Pages > 1 ? LevelRenderer.FooterHeight : 0;
		return Math.Min(Math.Round(RowsTop(outline) + rows + pager, 2), frame.Height);
	}

	/// <summary>Draws <paramref name="outline"/> into an open element of <paramref name="svg"/>, with the top left at 0, 0.</summary>
	/// <param name="height">
	/// The height of the drawing: <see cref="Height"/>, or the frame's for a drawing that lies over others of the same frame.
	/// </param>
	public static void Render(SvgWriter svg, LevelOutline outline, LevelFrame frame, double height, LevelStyle style, ITextMeasurer measurer, string svgId)
	{
		LevelRenderer.Check(frame);
		var pen = new LevelRenderer.Pen(svg, style, measurer);
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level");
		LevelRenderer.WriteGround(pen, frame.Width, height);
		if (outline.Top.Depth > 0)
		{
			LevelRenderer.WriteCrumbs(pen, outline.Top, frame.Width, svgId);
		}

		WriteHead(pen, outline, frame);
		WriteRows(pen, outline, frame, svgId);
		if (outline.Page.Pages > 1)
		{
			pen.Line("stm-level-divider", 0.5, height - LevelRenderer.FooterHeight, frame.Width - 0.5, height - LevelRenderer.FooterHeight, style.Divider);
			LevelRenderer.WritePager(pen, outline.Page, frame.Width, height, svgId);
		}

		LevelRenderer.WriteBorder(pen, frame.Width, height);
		svg.EndElement();
	}

	/// <summary>The box of the head of <paramref name="outline"/>, whose bottom is the top of the first row.</summary>
	public static DiagramBox HeadBox(LevelOutline outline, LevelFrame frame) =>
		new(0, HeadTop(outline), frame.Width, LevelRenderer.HeadHeight);

	/// <summary>The band that the row at <paramref name="index"/> of <see cref="LevelOutline.Rows"/> is drawn in.</summary>
	public static DiagramBox RowBox(LevelOutline outline, LevelFrame frame, int index) =>
		new(0, RowTop(outline, frame, index), frame.Width, LevelRenderer.RowHeight(frame));

	private static double RowTop(LevelOutline outline, LevelFrame frame, int index) =>
		RowsTop(outline) + (index * LevelRenderer.RowHeight(frame));

	private static double HeadTop(LevelOutline outline) => outline.Top.Depth > 0 ? LevelRenderer.CrumbHeight : 0;

	private static double RowsTop(LevelOutline outline) => HeadTop(outline) + LevelRenderer.HeadHeight;

	private static void WriteHead(LevelRenderer.Pen pen, LevelOutline outline, LevelFrame frame)
	{
		var svg = pen.Svg;
		var level = outline.Top.Level;
		var room = (frame.Width - (2 * LevelRenderer.Padding)) * Measured;
		var middle = HeadTop(outline) + (LevelRenderer.HeadHeight / 2);
		var note = level.Note is { Length: > 0 } given ? given : null;
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level-head");
		var title = pen.Fit(level.Title, LevelRenderer.TitleSize, 700, note is null ? room : room * NameShare);
		var x = pen.Text(LevelRenderer.Padding, middle, title, LevelRenderer.TitleSize, 700, pen.Style.Text, "stm-level-title") + NoteGap;
		if (note is not null)
		{
			var baseline = middle + pen.Baseline(LevelRenderer.TitleSize, 700) - pen.Baseline(LevelRenderer.NoteSize, 400);
			pen.Text(x, baseline, pen.Fit(note, LevelRenderer.NoteSize, 400, LevelRenderer.Padding + room - x), LevelRenderer.NoteSize, 400, pen.Style.Muted, "stm-level-note");
		}

		svg.EndElement();
		pen.Line("stm-level-divider", 0.5, RowsTop(outline), frame.Width - 0.5, RowsTop(outline), pen.Style.Divider);
	}

	private static void WriteRows(LevelRenderer.Pen pen, LevelOutline outline, LevelFrame frame, string svgId)
	{
		var svg = pen.Svg;
		var height = LevelRenderer.RowHeight(frame);
		svg.StartElement("g");
		svg.WriteAttribute("class", "stm-level-rows");
		if (outline.Rows.Count == 0)
		{
			pen.Text(LevelRenderer.Padding, RowTop(outline, frame, 0) + (height / 2), "No rows", LevelRenderer.RowSize, 400, pen.Style.Muted, "stm-level-empty");
		}

		var cells = Cells(pen, outline, frame);
		for (var i = 0; i < cells.Count; i++)
		{
			var mark = outline.Rows[i].Mark;
			var top = RowTop(outline, frame, i);
			svg.StartElement("g");
			svg.WriteAttribute("class", mark switch
			{
				LevelOutlineMark.None => "stm-level-row",
				LevelOutlineMark.Up => "stm-level-row stm-level-opens stm-level-up",
				_ => "stm-level-row stm-level-opens",
			});
			svg.WriteAttribute("id", $"{svgId}-row-{i}");

			// The last row's fill keeps inside the frame's round corners.
			var radius = i == cells.Count - 1 ? pen.Style.CornerRadius : 0;
			pen.Box(1, top + 0.5, frame.Width - 2, height - 1, radius, pen.Style.Background, null, null);
			WriteRow(pen, cells[i], mark, top + (height / 2));
			svg.EndElement();
		}

		svg.EndElement();
	}

	private static void WriteRow(LevelRenderer.Pen pen, RowCells cells, LevelOutlineMark mark, double middle)
	{
		var style = pen.Style;
		var markMiddle = cells.Left - (MarkRoom / 2) - 2;
		switch (mark)
		{
			case LevelOutlineMark.Open:
				pen.Text(markMiddle, middle, "+", SignSize, 700, style.Muted, "stm-level-mark", anchorMiddle: true);
				break;
			case LevelOutlineMark.Close:
				pen.Text(markMiddle, middle, "–", SignSize, 700, style.Muted, "stm-level-mark", anchorMiddle: true);
				break;
			case LevelOutlineMark.Drill:
				pen.Text(markMiddle, middle, LevelRenderer.Separator, LevelRenderer.ChevronSize, 700, style.Muted, "stm-level-mark", anchorMiddle: true);
				break;
			case LevelOutlineMark.Up:
				pen.Text(markMiddle, middle, LevelRenderer.UpMark, LevelRenderer.UpSize, 700, style.Muted, "stm-level-mark", anchorMiddle: true);
				break;
		}

		var x = pen.Text(cells.Left, middle, cells.Name, LevelRenderer.RowSize, 400, cells.IsRest ? style.Muted : style.Text, "stm-level-name");
		for (var i = 0; i < cells.Badges.Count; i++)
		{
			x = pen.Mark(x + LevelRenderer.Gap, middle, cells.Badges[i], LevelRenderer.MarkShape.Badge);
		}

		var start = Math.Max(cells.PreviewLeft, x + ColumnGap);
		var room = (cells.Right - start) * Measured;
		if (cells.Preview.Length > 0 && room > LeastPreview)
		{
			pen.Text(start, middle, pen.Fit(cells.Preview, LevelRenderer.PreviewSize, 400, room), LevelRenderer.PreviewSize, 400, style.Muted, "stm-level-preview");
		}
	}

	/// <summary>The cells of each row, with the start of the previews that the rows of one level share.</summary>
	private static List<RowCells> Cells(LevelRenderer.Pen pen, LevelOutline outline, LevelFrame frame)
	{
		var right = frame.Width - LevelRenderer.Padding;
		var cells = new List<RowCells>(outline.Rows.Count);

		// The level each row is of, in levelOf, and the x its previews start at, in starts. A level's rows stand apart
		// where one of them is open, so the level last seen at each indent is kept.
		var levelOf = new int[outline.Rows.Count];
		var starts = new List<double>();
		var trails = new LevelTrail?[LevelOutline.MaxIndent + 1];
		var indexes = new int[LevelOutline.MaxIndent + 1];
		for (var i = 0; i < outline.Rows.Count; i++)
		{
			var shown = outline.Rows[i];
			var left = LevelRenderer.Padding + MarkRoom + (shown.Indent * IndentWidth);
			var room = right - left;
			var name = shown.Row?.Name ?? LevelRenderer.Ellipsis;
			var preview = Preview(outline, shown);
			var badges = new List<LevelMark>();
			var badgesWidth = 0.0;
			for (var b = 0; shown.Row is not null && b < shown.Row.Badges.Count; b++)
			{
				var badge = shown.Row.Badges[b];
				var cut = new LevelMark(pen.Fit(badge.Text, LevelRenderer.MarkSize, 600, (room * BadgeShare) - (2 * LevelRenderer.MarkPadding)), badge.Tone);
				badges.Add(cut);
				badgesWidth += LevelRenderer.Gap + pen.MarkWidth(cut.Text);
			}

			name = pen.Fit(name, LevelRenderer.RowSize, 400, preview.Length > 0 || badges.Count > 0 ? room * NameShare : room * Measured);
			if (!ReferenceEquals(trails[shown.Indent], shown.Parent))
			{
				trails[shown.Indent] = shown.Parent;
				indexes[shown.Indent] = starts.Count;
				starts.Add(0);
			}

			var level = indexes[shown.Indent];
			levelOf[i] = level;
			if (preview.Length > 0)
			{
				var width = Math.Min(pen.Width(name, LevelRenderer.RowSize, 400) + badgesWidth, room * ColumnShare);
				starts[level] = Math.Max(starts[level], left + width + ColumnGap);
			}

			cells.Add(new RowCells(left, right, name, badges, preview, shown.Row is null));
		}

		for (var i = 0; i < cells.Count; i++)
		{
			cells[i].PreviewLeft = starts[levelOf[i]];
		}

		return cells;
	}

	private static string Preview(LevelOutline outline, LevelOutlineRow shown)
	{
		if (shown.Row is not { } row)
		{
			return Number(shown.Rest) + " more";
		}

		var opened = shown.Mark == LevelOutlineMark.Close ? outline.Top.Tree.Open(row) : null;
		return opened?.Count ?? row.Preview ?? "";
	}

	private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

	/// <summary>The texts of a row and where they start. <see cref="Right"/> is the end of the row's room.</summary>
	private sealed class RowCells(double left, double right, string name, List<LevelMark> badges, string preview, bool isRest)
	{
		public double Left { get; } = left;

		public double Right { get; } = right;

		public string Name { get; } = name;

		public List<LevelMark> Badges { get; } = badges;

		public string Preview { get; } = preview;

		public bool IsRest { get; } = isRest;

		/// <summary>The x the previews of the row's level start at.</summary>
		public double PreviewLeft { get; set; }
	}
}
