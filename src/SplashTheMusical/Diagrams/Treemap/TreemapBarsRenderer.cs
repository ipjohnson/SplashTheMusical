using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>Draws a <see cref="TreemapBarsDrawing"/>: a group for each bar with its name and its numbers, and then the frame.</summary>
internal static class TreemapBarsRenderer
{
	/// <param name="players">What an animation of the treemap draws, each part of it empty for one that plays none.</param>
	public static void Render(TreemapBarsDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint, AnimationPlayers players = default)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		foreach (var bar in drawing.Bars)
		{
			checkpoint.Check();
			var played = players.Start(svg, bar.Id);
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, "stm-treemap-row");
			if (bar.RectClass is null)
			{
				SeriesDrawing.WriteBar(svg, bar.Paint, bar.Box.MinX, bar.Box.MinY, bar.Box.Width, bar.Box.Height, drawing.CornerRadius, bar.Id, grouped: played);
			}
			else
			{
				ClassedBar(svg, bar, drawing.CornerRadius, played);
			}

			Text(svg, bar.Name, fontFamily, measurer);
			if (bar.Value is { } value)
			{
				Text(svg, value, fontFamily, measurer);
			}

			if (bar.Share is { } share)
			{
				Text(svg, share, fontFamily, measurer);
			}

			svg.EndElement();
			if (bar.Id is { } id && players.Scales(id))
			{
				AnimationStylesheet.WriteExtent(svg, bar.Row);
			}

			AnimationPlayers.End(svg, played);
		}

		drawing.Frame.Write(svg);
		if (players.States is { } states)
		{
			States(svg, drawing, states);
		}
	}

	/// <summary>The marks, badges, counts and meters of the bars, in front of everything else.</summary>
	private static void States(SvgWriter svg, TreemapBarsDrawing drawing, StateDrawing states)
	{
		List<Rendering.Shapes.ShapeBounds>? texts = null;
		foreach (var bar in drawing.Bars)
		{
			if (bar.Id is not { } id || !states.Draws(id))
			{
				continue;
			}

			if (texts is null)
			{
				texts = drawing.TextBoxes();
				svg.StartElement(SvgName.G);
				svg.WriteAttribute(SvgName.Class, "stm-states");
			}

			var box = bar.Marked;
			states.WriteOn(svg, id, Round((box.MinX + box.MaxX) / 2), Round((box.MinY + box.MaxY) / 2), Round(box.Width), Round(box.Height), texts, StateStack.Beside);
		}

		if (texts is not null)
		{
			svg.EndElement();
		}
	}

	/// <summary>A bar that a <c>classDef</c> paints. Its outline stands inside the box where the class does not widen it.</summary>
	/// <param name="played">Whether the bar is in the group of an animation, which paints only the shapes of a group in it.</param>
	private static void ClassedBar(SvgWriter svg, TreemapBar bar, double radius, bool played)
	{
		var (box, solid) = (bar.Box, bar.Paint.Texture == BarTexture.Solid);
		var line = SeriesDrawing.OutlineWidth(box.Width, box.Height);
		if (played)
		{
			svg.StartElement(SvgName.G);
		}

		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.Class, $"stm-series-bar {bar.RectClass}");
		if (bar.Id is { } id)
		{
			svg.WriteAttribute(SvgName.DataId, id);
		}

		svg.WriteAttribute(SvgName.X, Round(box.MinX + (line / 2)));
		svg.WriteAttribute(SvgName.Y, Round(box.MinY + (line / 2)));
		svg.WriteAttribute(SvgName.Width, Round(box.Width - line));
		svg.WriteAttribute(SvgName.Height, Round(box.Height - line));
		radius = Round(Math.Min(radius, Math.Min(box.Width, box.Height) / 4));
		if (radius > 0)
		{
			svg.WriteAttribute("rx", radius);
			svg.WriteAttribute("ry", radius);
		}

		svg.WriteAttribute(SvgName.Fill, solid ? bar.Paint.Color : bar.Paint.Pale);
		if (bar.RectOutline is { } outline)
		{
			svg.WriteAttribute(SvgName.Stroke, outline);
		}

		svg.WriteAttribute(SvgName.StrokeWidth, Round(line));
		svg.EndElement();
		if (played)
		{
			svg.EndElement();
		}
	}

	private static double Round(double value) => FrameLayout.Round(value);

	private static string ClassOf(TreemapBarTextKind kind) => kind switch
	{
		TreemapBarTextKind.Group => "stm-treemap-group",
		TreemapBarTextKind.Name => "stm-treemap-name",
		TreemapBarTextKind.Sum => "stm-treemap-sum",
		TreemapBarTextKind.Value => "stm-treemap-value",
		_ => "stm-treemap-share",
	};

	private static void Text(SvgWriter svg, TreemapBarText text, string fontFamily, ITextMeasurer measurer)
	{
		if (text.Lines.Count == 0)
		{
			return;
		}

		var font = TreemapBarsLayoutStep.Font(text.Kind, fontFamily);
		var height = TreemapBarsLayoutStep.LineHeight(text.Kind);
		var metrics = measurer.Measure("x", font);
		var baseline = text.Box.MinY + (height / 2) + ((metrics.Ascent - metrics.Descent) / 2);
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, ClassOf(text.Kind));
		svg.WriteAttribute("font-family", fontFamily);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		if (font.Weight != 400)
		{
			svg.WriteAttribute("font-weight", font.Weight);
		}

		svg.WriteAttribute(SvgName.Fill, text.Color);
		if (text.Lines.Count == 1)
		{
			svg.WriteAttribute(SvgName.X, Round(text.Box.MinX));
			svg.WriteAttribute(SvgName.Y, Round(baseline));
			svg.WriteText(text.Lines[0]);
			svg.EndElement();
			return;
		}

		for (var i = 0; i < text.Lines.Count; i++)
		{
			svg.StartElement(SvgName.Tspan);
			svg.WriteAttribute(SvgName.X, Round(text.Box.MinX));
			svg.WriteAttribute(SvgName.Y, Round(baseline + (i * height)));
			svg.WriteText(text.Lines[i]);
			svg.EndElement();
		}

		svg.EndElement();
	}
}
