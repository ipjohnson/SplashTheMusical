using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// Draws a <see cref="FlowchartMatrixDrawing"/>: the bands and the lines between the cells, then the cells with their marks,
/// the names and the counts, and the frame last.
/// </summary>
internal static class FlowchartMatrixRenderer
{
	private const double Radius = 3;

	public static void Render(FlowchartMatrixDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		var colors = drawing.Colors;
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, "stm-matrix");
		foreach (var band in drawing.Bands)
		{
			Box(svg, "stm-matrix-bar", band.Bar, colors.Band, null, 0);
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
			Box(svg, "stm-matrix-block", band.Block, "none", colors.Block, 1.25);
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-matrix-guide");
			svg.WriteAttribute(SvgName.D, $"M{Round(band.GuideX)},{Round(band.Bar.MinY)}L{Round(band.GuideX)},{Round(band.Block.MaxY)}");
			svg.WriteAttribute(SvgName.Fill, "none");
			svg.WriteAttribute(SvgName.Stroke, colors.Block);
			svg.WriteAttribute(SvgName.StrokeWidth, 2);
			svg.EndElement();
		}

		foreach (var cell in drawing.Cells)
		{
			checkpoint.Check();
			WriteCell(svg, colors, cell.Box, cell.Points, cell.ClosesCycle, hasSign: cell.ClosesCycle && cell.Mark == 0, cell.Id);
			if (cell.Mark > 0)
			{
				NumberedMark.Write(svg, colors.Tones, cell.Mark, (cell.Box.MinX + cell.Box.MaxX) / 2, (cell.Box.MinY + cell.Box.MaxY) / 2, fontFamily, measurer);
			}
		}

		foreach (var band in drawing.Bands)
		{
			if (band.Title is { } title)
			{
				Text(svg, title, fontFamily, measurer, band.Id);
			}
		}

		foreach (var node in drawing.Nodes)
		{
			checkpoint.Check();
			Text(svg, node.Row, fontFamily, measurer, node.Id);
			Text(svg, node.Column, fontFamily, measurer, node.Id);
			Text(svg, node.RowCount, fontFamily, measurer, null);
			Text(svg, node.ColumnCount, fontFamily, measurer, null);
		}

		foreach (var mark in drawing.Marks)
		{
			NumberedMark.Write(svg, colors.Tones, mark.Number, mark.X, mark.Y, fontFamily, measurer);
		}

		foreach (var caption in drawing.Captions)
		{
			Text(svg, caption, fontFamily, measurer, null);
		}

		svg.EndElement();
		drawing.Frame.Write(svg);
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
		const double Line = 1.5;
		var color = closesCycle ? colors.Cycle.Outline : colors.Edge;
		var outline = closesCycle && points ? colors.CycleOutline : points ? null : color;

		// The outline of a cell stands inside its box, and that of a cycle around it.
		var inset = outline is null ? 0 : closesCycle ? -Line / 2 : Line / 2;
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
			svg.WriteAttribute(SvgName.StrokeWidth, Line);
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
