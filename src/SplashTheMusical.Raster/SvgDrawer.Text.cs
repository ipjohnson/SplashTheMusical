using System.Text;
using SkiaSharp;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Raster;

internal sealed partial class SvgDrawer
{
	/// <summary>
	/// Characters of one style and one typeface at a position, in the text chunk <see cref="Chunk"/>, with the position of
	/// each glyph from the run's start.
	/// </summary>
	private sealed record TextRun(string Text, SKFont Font, DrawStyle Style, float X, float Y, float Width, int Chunk, SKPoint[] Glyphs);

	/// <summary>A text chunk: the characters from an absolute position to the next, which <see cref="Anchor"/> places as one.</summary>
	private sealed record TextChunk(TextAnchor Anchor, float Start)
	{
		public float End { get; set; } = Start;

		public float Shift => Anchor switch
		{
			TextAnchor.Middle => -(End - Start) / 2,
			TextAnchor.End => -(End - Start),
			_ => 0,
		};
	}

	/// <summary>The layout of one <c>text</c> element so far.</summary>
	private sealed class TextLayout : IDisposable
	{
		public List<TextRun> Runs { get; } = [];

		public List<TextChunk> Chunks { get; } = [];

		public List<SKFont> Fonts { get; } = [];

		public double X { get; set; }

		public double Y { get; set; }

		public double? PendingX { get; set; }

		public double? PendingY { get; set; }

		public double PendingDx { get; set; }

		public double PendingDy { get; set; }

		/// <summary>Whether the last character kept was a space, or no character was kept yet, so a space here collapses.</summary>
		public bool AfterSpace { get; set; } = true;

		public void Dispose()
		{
			foreach (var font in Fonts)
			{
				font.Dispose();
			}
		}
	}

	private void DrawText(SKCanvas canvas, MarkupNode text, DrawStyle style)
	{
		using var layout = new TextLayout();
		Layout(text, style, layout);
		TrimTrailingSpace(layout);
		if (layout.Runs.Count == 0)
		{
			return;
		}

		var bounds = SKRect.Empty;
		foreach (var run in layout.Runs)
		{
			var x = run.X + layout.Chunks[run.Chunk].Shift;
			var metrics = run.Font.Metrics;
			var box = new SKRect(x, run.Y + metrics.Ascent, x + run.Width, run.Y + metrics.Descent);
			bounds = bounds.IsEmpty ? box : SKRect.Union(bounds, box);
		}

		foreach (var run in layout.Runs)
		{
			if (!run.Style.Visible)
			{
				continue;
			}

			var x = run.X + layout.Chunks[run.Chunk].Shift;
			if (Paint(run.Style.Fill, run.Style.FillOpacity, bounds) is { } fill)
			{
				using var blob = SKTextBlob.CreatePositioned(run.Text, run.Font, run.Glyphs);
				canvas.DrawText(blob, x, run.Y, fill);
				Decorate(canvas, run, x, fill);
				fill.Dispose();
			}

			if (run.Style.StrokeWidth > 0 && Paint(run.Style.Stroke, run.Style.StrokeOpacity, bounds) is { } stroke)
			{
				Stroke(stroke, run.Style);
				using var blob = SKTextBlob.CreatePositioned(run.Text, run.Font, run.Glyphs);
				canvas.DrawText(blob, x, run.Y, stroke);
				stroke.PathEffect?.Dispose();
				stroke.Dispose();
			}
		}
	}

	/// <summary>Lays out the characters of a <c>text</c> or <c>tspan</c> and its descendants, in document order.</summary>
	private void Layout(MarkupNode element, DrawStyle style, TextLayout layout)
	{
		if (Attribute(element, "x") is { } x && SvgParse.FirstLength(x, _viewBox.Width, style.FontSize) is { } absoluteX)
		{
			layout.PendingX = absoluteX;
		}

		if (Attribute(element, "y") is { } y && SvgParse.FirstLength(y, _viewBox.Height, style.FontSize) is { } absoluteY)
		{
			layout.PendingY = absoluteY;
		}

		layout.PendingDx += Attribute(element, "dx") is { } dx ? SvgParse.FirstLength(dx, _viewBox.Width, style.FontSize) ?? 0 : 0;
		layout.PendingDy += Attribute(element, "dy") is { } dy ? SvgParse.FirstLength(dy, _viewBox.Height, style.FontSize) ?? 0 : 0;
		foreach (var child in element.Children)
		{
			if (child.IsText)
			{
				Place(child.Value, style, layout);
			}
			else if (IsSvg(child) && child.LocalName == "tspan" && Attribute(child, "display") is not "none")
			{
				Layout(child, Inherit(style, child), layout);
			}
		}
	}

	/// <summary>
	/// Places characters at the current position, after CSS's white-space collapsing: line ends and tabs are spaces, and a
	/// space after a space or at the start of the text is dropped.
	/// </summary>
	private void Place(string raw, DrawStyle style, TextLayout layout)
	{
		var kept = new StringBuilder(raw.Length);
		foreach (var c in raw)
		{
			var space = c is ' ' or '\n' or '\r' or '\t';
			if (space && layout.AfterSpace)
			{
				continue;
			}

			kept.Append(space ? ' ' : c);
			layout.AfterSpace = space;
		}

		if (kept.Length == 0)
		{
			return;
		}

		if (layout.PendingX is not null || layout.PendingY is not null || layout.Chunks.Count == 0)
		{
			layout.X = layout.PendingX ?? layout.X;
			layout.Y = layout.PendingY ?? layout.Y;
			layout.X += layout.PendingDx;
			layout.Chunks.Add(new TextChunk(style.Anchor, (float)layout.X));
		}
		else
		{
			layout.X += layout.PendingDx;
		}

		layout.Y += layout.PendingDy;
		layout.PendingX = layout.PendingY = null;
		layout.PendingDx = layout.PendingDy = 0;

		var (face, embolden) = _fonts.Pick(style.FontFamily, style.FontWeight);
		using var probe = new SKFont(face);
		var text = kept.ToString();
		var start = 0;
		SKTypeface? current = null;
		var at = 0;
		foreach (var rune in text.EnumerateRunes())
		{
			var runeFace = probe.ContainsGlyph(rune.Value) ? face : _fonts.Fallback(face, rune.Value) ?? face;
			if (current is not null && runeFace != current)
			{
				Segment(text[start..at], current, embolden, style, layout, _fonts.Kerning(current));
				start = at;
			}

			current = runeFace;
			at += rune.Utf16SequenceLength;
		}

		Segment(text[start..], current ?? face, embolden, style, layout, _fonts.Kerning(current ?? face));
	}

	private static void Segment(string text, SKTypeface face, bool embolden, DrawStyle style, TextLayout layout, (OpenTypeKerning Kerning, int UnitsPerEm)? kerning)
	{
		var font = new SKFont(face, (float)style.FontSize)
		{
			Embolden = embolden,
			Subpixel = true,
			LinearMetrics = true,
			Hinting = SKFontHinting.None,
			Edging = SKFontEdging.Antialias,
		};
		layout.Fonts.Add(font);
		var (glyphs, width) = Positions(text, font, kerning);
		layout.Runs.Add(new TextRun(text, font, style, (float)layout.X, (float)layout.Y, width, layout.Chunks.Count - 1, glyphs));
		layout.X += width;
		layout.Chunks[^1].End = (float)layout.X;
	}

	/// <summary>The position of each glyph of <paramref name="text"/> from its start, moved by the kerning of each pair, and the width of all.</summary>
	private static (SKPoint[] Glyphs, float Width) Positions(string text, SKFont font, (OpenTypeKerning Kerning, int UnitsPerEm)? kerning)
	{
		var positions = font.GetGlyphPositions(text);
		var width = font.MeasureText(text);
		if (kerning is not { } pairs || positions.Length < 2)
		{
			return (positions, width);
		}

		var glyphs = font.GetGlyphs(text);
		var scale = font.Size / pairs.UnitsPerEm;
		var shift = 0f;
		for (var i = 1; i < glyphs.Length && i < positions.Length; i++)
		{
			shift += pairs.Kerning.Kerning(glyphs[i - 1], glyphs[i]) * scale;
			positions[i].X += shift;
		}

		return (positions, width + shift);
	}

	/// <summary>Drops the space a text ends with, as CSS's white-space collapsing does at the end of a line.</summary>
	private static void TrimTrailingSpace(TextLayout layout)
	{
		if (layout.Runs.Count == 0 || !layout.Runs[^1].Text.EndsWith(' '))
		{
			return;
		}

		var last = layout.Runs[^1];
		var text = last.Text[..^1];
		var width = last.Glyphs[^1].X;
		layout.Chunks[last.Chunk].End -= last.Width - width;
		if (text.Length == 0)
		{
			layout.Runs.RemoveAt(layout.Runs.Count - 1);
		}
		else
		{
			layout.Runs[^1] = last with { Text = text, Width = width, Glyphs = last.Glyphs[..^1] };
		}
	}

	private static void Decorate(SKCanvas canvas, TextRun run, float x, SKPaint paint)
	{
		var decoration = run.Style.Decoration;
		if (decoration == TextDecoration.None)
		{
			return;
		}

		var metrics = run.Font.Metrics;
		var size = run.Font.Size;
		var thickness = metrics.UnderlineThickness is > 0 and var t ? t : size / 15;
		void Line(float offset) => canvas.DrawRect(x, run.Y + offset - thickness / 2, run.Width, thickness, paint);
		if (decoration.HasFlag(TextDecoration.Underline))
		{
			Line(metrics.UnderlinePosition is { } position ? position + thickness / 2 : size / 10);
		}

		if (decoration.HasFlag(TextDecoration.Overline))
		{
			Line(metrics.Ascent + thickness / 2);
		}

		if (decoration.HasFlag(TextDecoration.LineThrough))
		{
			Line(metrics.StrikeoutPosition is { } position ? position : -size * 0.3f);
		}
	}
}
