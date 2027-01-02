using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Draws the questions of a <see cref="FigureLayout"/>: the bands and the rules, the outcomes' columns with the lines into
/// them, the outcomes' boxes, and then every text. A line and its column have the colour of the outcome's tone.
/// </summary>
internal static class FigureQuestionsRenderer
{
	private const double AnswerLine = 1.5;
	private const double DecidedLine = 3.5;
	private const double TrailLine = 2.5;
	private const double TracedOutline = 2.5;
	private const double DecidedDot = 7;

	/// <summary>Writes the picture inside the figure's group, which the caller has started.</summary>
	public static void Write(FigureLayout layout, FigureQuestionsPlaces places, FigurePen pen, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		var colors = layout.Colors;
		foreach (var question in places.Questions)
		{
			pen.Box(question.Band, 4, colors.Band, null, 0, "stm-figure-question-band");
		}

		foreach (var rule in places.Rules)
		{
			pen.Box(new FigureBox(rule.X, rule.Y - 0.5, rule.Width, 1), 0, colors.Rule, null, 0, "stm-figure-rule");
		}

		foreach (var answer in places.Answers)
		{
			if (answer.State == FigureAnswerState.Decided)
			{
				pen.Box(answer.Box, 4, colors.Band, LineOf(colors, answer), 1.5, "stm-figure-decided");
			}
		}

		WriteLines(places, colors, pen, svg, checkpoint);
		pen.Start("stm-figure-blocks");
		foreach (var column in places.Columns)
		{
			checkpoint.Check();
			pen.Block(column.Block, column.IsTraced ? TracedOutline : 1);
			foreach (var mark in column.Marks)
			{
				pen.Mark(mark);
			}
		}

		svg.EndElement();
		WriteTexts(layout, places, pen, svg, fontFamily, measurer, checkpoint);
	}

	private static string LineOf(FigureColors colors, FigurePlacedAnswer answer) => colors.LineOf(answer.Column?.Block.Card.Tone ?? DiagramTone.Plain);

	private static void WriteLines(FigureQuestionsPlaces places, FigureColors colors, FigurePen pen, SvgWriter svg, Checkpoint checkpoint)
	{
		pen.Start("stm-figure-lines");
		foreach (var column in places.Columns)
		{
			var color = colors.LineOf(column.Block.Card.Tone);
			foreach (var part in column.Parts)
			{
				var line = new FigureStroke([new FigurePoint(column.X, part.Top), new FigurePoint(column.X, part.Bottom)], hasArrowAtStart: false, hasArrowAtEnd: false);
				pen.Line(line, color, part.Width, 0, null, "stm-figure-column");
			}
		}

		foreach (var answer in places.Answers)
		{
			checkpoint.Check();
			if (answer.Line is { } line)
			{
				var (color, isDecided) = (LineOf(colors, answer), answer.State == FigureAnswerState.Decided);
				pen.Line(line, color, isDecided ? DecidedLine : AnswerLine, 0, null, "stm-figure-answer-line");
				pen.Dot(line.Points[^1], isDecided ? Math.Max(DecidedDot, answer.DotRadius + 1) : answer.DotRadius, color);
			}
		}

		foreach (var line in places.Trail)
		{
			pen.Line(line, colors.Line, TrailLine, 0, null, "stm-figure-trail");
		}

		svg.EndElement();
	}

	private static void WriteTexts(FigureLayout layout, FigureQuestionsPlaces places, FigurePen pen, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		var colors = layout.Colors;
		pen.Start("stm-figure-texts");
		foreach (var label in places.Labels)
		{
			pen.Label(label, colors.Quiet);
		}

		foreach (var question in places.Questions)
		{
			pen.Label(question.Label, colors.Text);
		}

		foreach (var answer in places.Answers)
		{
			checkpoint.Check();
			var (x, y) = (answer.NumberBox.MiddleX, answer.NumberBox.MiddleY);
			var isAsked = answer.State != FigureAnswerState.NotAsked;
			if (isAsked)
			{
				NumberedMark.Write(svg, layout.Tones, answer.Number, x, y, fontFamily, measurer);
			}
			else
			{
				NumberedMark.WriteHollow(svg, colors[DiagramTone.Plain], colors.Quiet, answer.Number, x, y, fontFamily, measurer);
			}

			pen.Label(answer.Label, isAsked ? colors.Text : colors.Quiet);
			if (answer.Note is { } note)
			{
				pen.Label(note, answer.State == FigureAnswerState.Decided ? colors.Text : colors.Quiet);
			}
		}

		foreach (var column in places.Columns)
		{
			foreach (var cell in column.Cells)
			{
				pen.Label(cell, colors.Text);
			}
		}

		if (places.Case is { } traced)
		{
			pen.Box(traced.Panel, 6, colors.Band, null, 0, "stm-figure-case");
			NumberedMark.Write(svg, layout.Tones, traced.Number, traced.NumberBox.MiddleX, traced.NumberBox.MiddleY, fontFamily, measurer);
			pen.Label(traced.Heading, colors.Text);
			pen.Label(traced.Text, colors.Text);
		}

		svg.EndElement();
	}
}
