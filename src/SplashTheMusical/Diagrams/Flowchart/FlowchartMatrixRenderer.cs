using System.Globalization;
using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Draws a <see cref="FlowchartMatrixDrawing"/>: the bands and the lines between the cells, then the cells with their marks,
/// the names and the counts, and the frame last. Where it plays an animation, each part is in the layer and the group of what
/// <see cref="FlowchartMatrixAnimation"/> says it plays, and a cell is drawn once for each of its edges.
/// </summary>
internal static class FlowchartMatrixRenderer
{
	private const double Radius = 3;
	private const double CellLine = 1.5;

	/// <param name="players">What an animation of the flowchart draws, each part of it empty for one that plays none.</param>
	public static void Render(FlowchartMatrixDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, AnimationPlayers players = default)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var colors = drawing.Colors;
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-matrix");
		var painted = new HashSet<string>(StringComparer.Ordinal);
		foreach (var band in drawing.Bands)
		{
			var played = players.Start(svg, FlowchartMatrixAnimation.BandId(band.Id));
			if (players.Plays && painted.Add(band.Id))
			{
				// The stylesheet paints the rects of a group in the subgraph's group, and the layers its first shape, so a
				// subgraph whose rows stand apart is painted at its first bar in both.
				svg.StartElement(SvgName.G);
				Box(svg, "stm-matrix-bar", band.Bar, colors.Band, null, 0);
				svg.EndElement();
			}
			else
			{
				Box(svg, "stm-matrix-bar", band.Bar, colors.Band, null, 0);
			}

			AnimationPlayers.End(svg, played);
		}

		foreach (var node in drawing.Nodes)
		{
			Box(svg, "stm-matrix-self", node.Diagonal, colors.Diagonal, null, 0);
		}

		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-matrix-grid");
		svg.WriteAttribute(SvgName.D, new GridPath(drawing.Grid));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, colors.Line);
		svg.WriteAttribute(SvgName.StrokeWidth, 1);
		svg.EndElement();
		foreach (var band in drawing.Bands)
		{
			var played = players.Start(svg, FlowchartMatrixAnimation.BandId(band.Id));
			Box(svg, "stm-matrix-block", band.Block, "none", colors.Block, AnimationFollowers.RestingOutline);
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-matrix-guide");
			svg.WriteAttribute(SvgName.D, $"M{Round(band.GuideX)},{Round(band.Bar.MinY)}L{Round(band.GuideX)},{Round(band.Block.MaxY)}");
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, colors.Block);
			svg.WriteAttribute(SvgName.StrokeWidth, 2);
			svg.EndElement();
			AnimationPlayers.End(svg, played);
		}

		foreach (var band in drawing.Bands)
		{
			if (players.Scales(band.Id) && painted.Remove(band.Id))
			{
				WriteOutline(svg, drawing, players, band.Id);
			}
		}

		foreach (var cell in drawing.Cells)
		{
			checkpoint.Check();
			for (var i = 0; i < (players.Plays ? cell.Edges.Count : 1); i++)
			{
				var id = cell.Edges[i];
				var played = players.Start(svg, id);
				WriteCell(svg, colors, cell.Box, cell.Points, cell.ClosesCycle, hasSign: cell.ClosesCycle && cell.Mark == 0, id);
				if (players.Plays)
				{
					WriteLine(svg, colors, cell);
				}

				if (cell.Mark > 0)
				{
					NumberedMark.Write(svg, colors.Tones, cell.Mark, (cell.Box.MinX + cell.Box.MaxX) / 2, (cell.Box.MinY + cell.Box.MaxY) / 2, fontFamily, measurer);
				}

				EndOf(svg, players, id, cell.Box, played);
			}
		}

		WriteOverlays(svg, drawing, players);
		foreach (var band in drawing.Bands)
		{
			if (band.Title is { } title)
			{
				var played = players.Start(svg, FlowchartMatrixAnimation.BandId(band.Id));
				Text(svg, title, fontFamily, measurer, band.Id);
				AnimationPlayers.End(svg, played);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			checkpoint.Check();
			if (FlowchartMatrixAnimation.BandOf(drawing, node.Id).IsEmpty)
			{
				Name(node.Row, node.Id, node.Id);
			}
			else
			{
				// The subgraph's own row, whose name is its title.
				var still = players.Start(svg, FlowchartMatrixAnimation.BandId(node.Id));
				Text(svg, node.Row, fontFamily, measurer, node.Id);
				AnimationPlayers.End(svg, still);
			}

			Name(node.Column, node.Id, players.Plays ? FlowchartMatrixAnimation.ColumnId(node.Id) : null);
			var played = players.Start(svg, players.Plays ? AnimationFollowers.TextsId(node.Id) : null);
			Text(svg, node.RowCount, fontFamily, measurer, null);
			Text(svg, node.ColumnCount, fontFamily, measurer, null);
			AnimationPlayers.End(svg, played);
		}

		foreach (var mark in drawing.Marks)
		{
			var played = players.Start(svg, players.Plays ? mark.Element : null);
			NumberedMark.Write(svg, colors.Tones, mark.Number, (mark.Box.MinX + mark.Box.MaxX) / 2, (mark.Box.MinY + mark.Box.MaxY) / 2, fontFamily, measurer);
			AnimationPlayers.End(svg, played);
		}

		foreach (var caption in drawing.Captions)
		{
			Text(svg, caption, fontFamily, measurer, null);
		}

		svg.EndElement();
		drawing.Frame.Write(svg);
		if (players.States is { } states)
		{
			WriteStates(svg, drawing, states);
		}

		// A name has no shape for a track of its node's fill or stroke, so its box is there without a paint.
		void Name(FlowchartMatrixText text, string id, string? element)
		{
			var played = players.Start(svg, element);
			if (players.Plays)
			{
				svg.StartElement(SvgName.G);
				Box(svg, "stm-matrix-head", new ShapeBounds(text.Box.MinX - 3, text.Box.MinY, text.Box.MaxX + 3, text.Box.MaxY), "none", null, 0);
				svg.EndElement();
			}

			Text(svg, text, fontFamily, measurer, id);
			EndOf(svg, players, element ?? id, text.Box, played);
		}
	}

	/// <summary>Ends a part of an element, which is scaled about the middle of <paramref name="box"/>.</summary>
	private static void EndOf(SvgWriter svg, AnimationPlayers players, string element, ShapeBounds box, bool played)
	{
		if (players.Scales(element))
		{
			AnimationStylesheet.WriteExtent(svg, box);
		}

		AnimationPlayers.End(svg, played);
	}

	/// <summary>
	/// The outlines of a subgraph's cells once more, which grow in width while it is highlighted. They are one path, because
	/// the layers paint one shape of an element and the rows of a subgraph may stand apart.
	/// </summary>
	private static void WriteOutline(SvgWriter svg, FlowchartMatrixDrawing drawing, AnimationPlayers players, string id)
	{
		var path = new StringBuilder();
		foreach (var band in drawing.Bands)
		{
			if (band.Id == id)
			{
				var (left, top, right, bottom) = (Round(band.Block.MinX), Round(band.Block.MinY), Round(band.Block.MaxX), Round(band.Block.MaxY));
				path.Append(string.Create(CultureInfo.InvariantCulture, $"M{left},{top}L{right},{top}L{right},{bottom}L{left},{bottom}Z"));
			}
		}

		var played = players.Start(svg, FlowchartMatrixAnimation.OutlineId(id));
		svg.StartElement(SvgName.G);
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.Class, "stm-matrix-outline");
		svg.WriteAttribute(SvgName.D, path.ToString());
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, drawing.Colors.Block);
		svg.WriteAttribute(SvgName.StrokeWidth, AnimationFollowers.RestingOutline);
		svg.EndElement();
		svg.EndElement();
		AnimationPlayers.End(svg, played);
	}

	/// <summary>The roles, the cuts and the ghosts of the cells, and the highlights and the drawings of them, over every cell.</summary>
	private static void WriteOverlays(SvgWriter svg, FlowchartMatrixDrawing drawing, AnimationPlayers players)
	{
		if (players.States is null && players.Messages is null)
		{
			return;
		}

		foreach (var (id, cells) in drawing.CellsOf)
		{
			if (players.States is { } states)
			{
				foreach (var cell in cells)
				{
					states.WriteLink(
						svg,
						id,
						FlowchartMatrixAnimation.Outline(cell.Box, FlowchartMatrixAnimation.OutlineWidth / 2),
						FlowchartMatrixAnimation.OutlineWidth,
						null,
						FlowchartMatrixAnimation.Outline(cell.Box, 0));
				}
			}

			players.Messages?.WriteLink(svg, id);
		}
	}

	/// <summary>The marks of the nodes around both of their names, and their badges, counts and meters at the ends of their rows.</summary>
	private static void WriteStates(SvgWriter svg, FlowchartMatrixDrawing drawing, StateDrawing states)
	{
		var started = false;
		foreach (var node in drawing.Nodes)
		{
			if (!states.Draws(node.Id))
			{
				continue;
			}

			if (!started)
			{
				started = true;
				svg.StartElement(SvgName.G);
				svg.WriteAttribute(SvgName.Class, "stm-states");
			}

			states.WriteHead(svg, node.Id, node.RowHead, glyph: true);
			states.WriteHead(svg, node.Id, node.ColumnHead, glyph: false);
			states.WriteRow(svg, node.Id, drawing.Right, FlowchartMatrixAnimation.Middle(node));
		}

		if (started)
		{
			svg.EndElement();
		}
	}

	/// <summary>The colour of a cell's outline, or of the cell when it has none.</summary>
	public static string LineOf(FlowchartMatrixColors colors, FlowchartMatrixCell cell)
	{
		ArgumentNullException.ThrowIfNull(colors);
		ArgumentNullException.ThrowIfNull(cell);
		return OutlineOf(colors, cell.Points, cell.ClosesCycle) ?? colors.Edge;
	}

	private static string? OutlineOf(FlowchartMatrixColors colors, bool points, bool closesCycle) =>
		!points ? (closesCycle ? colors.Cycle.Outline : colors.Edge) : closesCycle ? colors.CycleOutline : null;

	/// <summary>How far the outline of a cell stands inside its box. That of a cycle stands around it.</summary>
	private static double InsetOf(bool closesCycle) => closesCycle ? -CellLine / 2 : CellLine / 2;

	/// <summary>A cell's outline as a path, in the colour the cell has there, which the tracks of an edge's line paint.</summary>
	private static void WriteLine(SvgWriter svg, FlowchartMatrixColors colors, FlowchartMatrixCell cell)
	{
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute("data-edge", "true");
		svg.WriteAttribute(SvgName.D, FlowchartMatrixAnimation.Outline(cell.Box, -InsetOf(cell.ClosesCycle)));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, LineOf(colors, cell));
		svg.WriteAttribute(SvgName.StrokeWidth, CellLine);
		svg.EndElement();
	}

	/// <summary>Writes a cell with an edge, in the matrix and in its legend.</summary>
	/// <param name="points">Whether the edge has an arrowhead. A cell with none is an outline.</param>
	/// <param name="closesCycle">Whether the edge closes a cycle. Its cell is larger and has an outline of its own.</param>
	/// <param name="hasSign">Whether the sign of a cycle stands in the cell, which a numbered mark takes the place of.</param>
	/// <param name="id">The edge's <c>data-id</c>, or <c>null</c> in a legend.</param>
	public static void WriteCell(SvgWriter svg, FlowchartMatrixColors colors, ShapeBounds box, bool points, bool closesCycle, bool hasSign, string? id)
	{
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(colors);
		var color = closesCycle ? colors.Cycle.Outline : colors.Edge;
		var outline = OutlineOf(colors, points, closesCycle);
		var inset = outline is null ? 0 : InsetOf(closesCycle);
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, points
			? closesCycle ? "stm-matrix-cell stm-matrix-cycle" : "stm-matrix-cell"
			: closesCycle ? "stm-matrix-cell stm-matrix-open stm-matrix-cycle" : "stm-matrix-cell stm-matrix-open");
		if (id is not null)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		svg.WriteAttribute(SvgName.X, Round(box.MinX + inset));
		svg.WriteAttribute(SvgName.Y, Round(box.MinY + inset));
		svg.WriteAttribute(SvgName.Width, Round(box.Width - (2 * inset)));
		svg.WriteAttribute(SvgName.Height, Round(box.Height - (2 * inset)));
		svg.WriteAttribute("rx", Radius);
		svg.WriteAttribute("ry", Radius);
		svg.WriteAttribute(SvgName.Fill, points ? color : colors.Background);
		if (outline is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
			svg.WriteAttribute(SvgName.StrokeWidth, CellLine);
		}

		svg.EndElement();
		if (hasSign)
		{
			ToneDrawing.WriteSign(svg, colors.Cycle, Round((box.MinX + box.MaxX) / 2), Round((box.MinY + box.MaxY) / 2), Round(Math.Min(8, (box.Width / 2) - 1)));
		}
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static void Box(SvgWriter svg, string name, ShapeBounds box, string fill, string? stroke, double width)
	{
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, name);
		svg.WriteAttribute(SvgName.X, Round(box.MinX));
		svg.WriteAttribute(SvgName.Y, Round(box.MinY));
		svg.WriteAttribute(SvgName.Width, Round(box.Width));
		svg.WriteAttribute(SvgName.Height, Round(box.Height));
		svg.WriteAttribute(SvgName.Fill, fill);
		if (stroke is not null)
		{
			svg.WriteAttribute(SvgName.Stroke, stroke);
			svg.WriteAttribute(SvgName.StrokeWidth, width);
		}

		svg.EndElement();
	}

	private static string ClassOf(FlowchartMatrixText text) => text.Kind switch
	{
		FlowchartMatrixTextKind.Name => text.RunsUp ? "stm-matrix-column" : "stm-matrix-name",
		FlowchartMatrixTextKind.Title => text.RunsUp ? "stm-matrix-column" : "stm-matrix-title",
		FlowchartMatrixTextKind.Count => "stm-matrix-count",
		_ => "stm-matrix-caption",
	};

	private static void Text(SvgWriter svg, FlowchartMatrixText text, string fontFamily, ITextMeasurer measurer, string? id)
	{
		var font = FlowchartMatrixLayoutStep.Font(text.Kind, fontFamily, text.IsBold);
		var height = FlowchartMatrixLayoutStep.LineHeight(text.Kind);
		var metrics = measurer.Measure("x", font);
		var baseline = (height / 2) + ((metrics.Ascent - metrics.Descent) / 2);

		// A text that runs up is written at the corner it starts from and turned.
		var (x, y) = text.RunsUp ? (0, baseline) : (text.Box.MinX, text.Box.MinY + baseline);
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, ClassOf(text));
		if (id is not null)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		if (text.RunsUp)
		{
			svg.WriteAttribute(SvgName.Transform, $"translate({Round(text.Box.MinX)}, {Round(text.Box.MaxY)}) rotate(-90)");
		}

		svg.WriteAttribute("font-family", fontFamily);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (font.Weight != 400)
		{
			svg.WriteAttribute("font-weight", font.Weight);
		}

		svg.WriteAttribute(SvgName.Fill, text.Color);
		if (text.Lines.Count == 1)
		{
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(y));
			svg.WriteText(text.Lines[0]);
			svg.EndElement();
			return;
		}

		for (var i = 0; i < text.Lines.Count; i++)
		{
			svg.StartElement(SvgName.Tspan);
			svg.WriteAttribute(SvgName.X, Round(x));
			svg.WriteAttribute(SvgName.Y, Round(y + (i * height)));
			svg.WriteText(text.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}

	/// <summary>The lines between the cells as a path's <c>d</c>.</summary>
	private readonly struct GridPath(FlowchartMatrixGrid grid) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			foreach (var x in grid.Columns)
			{
				Line(ref text, x, grid.Box.MinY, x, grid.Box.MaxY);
			}

			foreach (var y in grid.Rows)
			{
				Line(ref text, grid.Box.MinX, y, grid.Box.MaxX, y);
			}

			written = text.Length;
			return !text.Overflowed;
		}

		private static void Line(ref SvgText text, double x1, double y1, double x2, double y2)
		{
			text.Append("M");
			text.Append(Round(x1));
			text.Append(",");
			text.Append(Round(y1));
			text.Append("L");
			text.Append(Round(x2));
			text.Append(",");
			text.Append(Round(y2));
		}
	}
}
