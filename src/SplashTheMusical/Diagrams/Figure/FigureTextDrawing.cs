using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>Draws lines of runs, for the texts of a figure and of the frame around it.</summary>
internal static class FigureTextDrawing
{
	/// <summary>Writes one <c>text</c> element with every line of a label.</summary>
	public static void Write(SvgWriter svg, FigureLabel label, string fontFamily, ITextMeasurer measurer, string fill, string @class)
	{
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(label);
		var font = FigureTexts.Font(label.Text.Kind, fontFamily);
		Write(svg, label.Text.Lines, label.X, label.Y + (label.Text.LineHeight / 2), label.Text.LineHeight, label.Anchor, font, measurer, fill, @class);
	}

	/// <summary>Writes one <c>text</c> element with the lines, each centred on its height.</summary>
	/// <param name="x">Where the start, the middle or the end of each line stands.</param>
	/// <param name="middle">The middle of the first line's height.</param>
	public static void Write(
		SvgWriter svg,
		List<FigureTextLine> lines,
		double x,
		double middle,
		double lineHeight,
		FigureAnchor anchor,
		FontSpec font,
		ITextMeasurer measurer,
		string fill,
		string @class)
	{
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(lines);
		ArgumentNullException.ThrowIfNull(measurer);
		if (lines.Count == 0)
		{
			return;
		}

		// The first line alone stands on the text element, and a line of several runs has an element for each.
		var isPlain = lines.Count == 1 && lines[0].Runs.Count == 1;
		var face = isPlain ? FigureTexts.Face(font, lines[0].Runs[0]) : font;
		var metrics = measurer.Measure("x", font);
		var baseline = middle + ((metrics.Ascent - metrics.Descent) / 2);
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, @class);
		if (isPlain)
		{
			svg.WriteAttribute(SvgName.X, FrameLayout.Round(x));
			svg.WriteAttribute(SvgName.Y, FrameLayout.Round(baseline));
		}

		if (anchor != FigureAnchor.Start)
		{
			svg.WriteAttribute(SvgName.TextAnchor, anchor == FigureAnchor.Middle ? "middle" : "end");
		}

		svg.WriteAttribute("font-family", face.Family);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (face.Weight != 400)
		{
			svg.WriteAttribute("font-weight", face.Weight);
		}

		svg.WriteAttribute(SvgName.Fill, fill);
		if (isPlain)
		{
			svg.WriteText(lines[0].Runs[0].Text);
		}
		else
		{
			for (var i = 0; i < lines.Count; i++)
			{
				WriteRuns(svg, lines[i], x, baseline + (i * lineHeight), font);
			}
		}

		svg.EndElement();
	}

	/// <summary>
	/// Writes the runs of a line. Only the first has a place, and each other one follows the one before it, because a font
	/// may draw a run wider or narrower than STM measures it. The spaces between two runs are in their texts.
	/// </summary>
	private static void WriteRuns(SvgWriter svg, FigureTextLine line, double x, double baseline, FontSpec font)
	{
		for (var i = 0; i < line.Runs.Count; i++)
		{
			var run = line.Runs[i];
			var face = FigureTexts.Face(font, run);
			svg.StartElement(SvgName.Tspan);
			if (i == 0)
			{
				svg.WriteAttribute(SvgName.X, FrameLayout.Round(x));
				svg.WriteAttribute(SvgName.Y, FrameLayout.Round(baseline));
			}

			if (face.Family != font.Family)
			{
				svg.WriteAttribute("font-family", face.Family);
			}

			if (face.Weight != font.Weight)
			{
				svg.WriteAttribute("font-weight", face.Weight);
			}

			svg.WriteText(run.Text);
			svg.EndElement();
		}
	}
}
