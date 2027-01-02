using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>Draws a <see cref="SankeyLaneDrawing"/>: the flows, the bars over them, and the names at the front.</summary>
internal static class SankeyEnhancedRenderer
{
	public static void Render(SankeyLaneDrawing drawing, SvgWriter svg, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(drawing);
		ArgumentNullException.ThrowIfNull(svg);
		ArgumentNullException.ThrowIfNull(measurer);
		foreach (var flow in drawing.Flows)
		{
			checkpoint.Check();
			svg.StartElement(SvgName.Path);
			svg.WriteAttribute(SvgName.Class, "stm-sankey-flow");
			svg.WriteAttribute(SvgName.DataId, flow.Id);
			svg.WriteAttribute(SvgName.D, new Ribbon(flow));
			svg.WriteAttribute(SvgName.Fill, flow.Color);
			svg.WriteAttribute("fill-opacity", flow.Opacity);
			svg.EndElement();
		}

		foreach (var bar in drawing.Bars)
		{
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.Class, "stm-sankey-bar");
			svg.WriteAttribute(SvgName.DataId, bar.Id);
			svg.WriteAttribute(SvgName.X, Round(bar.Box.MinX));
			svg.WriteAttribute(SvgName.Y, Round(bar.Box.MinY));
			svg.WriteAttribute(SvgName.Width, Round(bar.Box.Width));
			svg.WriteAttribute(SvgName.Height, Round(bar.Box.Height));
			svg.WriteAttribute(SvgName.Fill, bar.Color);
			svg.EndElement();
		}

		foreach (var name in drawing.Names)
		{
			checkpoint.Check();
			Name(svg, name, drawing, fontFamily, measurer);
		}

		drawing.Frame.Write(svg);
	}

	/// <summary>Only the first part of a line has a place, because a font may draw it wider or narrower than STM measures it.</summary>
	private static void Name(SvgWriter svg, SankeyName name, SankeyLaneDrawing drawing, string fontFamily, ITextMeasurer measurer)
	{
		var font = SankeyEnhancedLayoutStep.NameFont(fontFamily, name.IsLarge);
		var metrics = measurer.Measure("x", font);
		var baseline = name.Top + ((SankeyEnhancedLayoutStep.LineHeight + metrics.Ascent - metrics.Descent) / 2);
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.Class, "stm-sankey-name");
		svg.WriteAttribute("font-family", font.Family);
		svg.WriteAttribute(SvgName.FontSize, font.Size);
		svg.WriteAttribute(SvgName.TextAnchor, name.Side switch { SankeyNameSide.Start => "start", SankeyNameSide.Middle => "middle", _ => "end" });
		svg.WriteAttribute(SvgName.Fill, drawing.Text);
		for (var i = 0; i < name.Lines.Count; i++)
		{
			var line = name.Lines[i];
			var y = baseline + (i * SankeyEnhancedLayoutStep.LineHeight);
			if (line.Words.Length > 0)
			{
				svg.StartElement(SvgName.Tspan);
				svg.WriteAttribute(SvgName.X, Round(name.X));
				svg.WriteAttribute(SvgName.Y, Round(y));
				if (name.IsLarge)
				{
					svg.WriteAttribute("font-weight", font.Weight);
				}

				svg.WriteText(line.Words);
				svg.EndElement();
			}

			if (line.Value.Length > 0)
			{
				svg.StartElement(SvgName.Tspan);
				if (line.Words.Length == 0)
				{
					svg.WriteAttribute(SvgName.X, Round(name.X));
					svg.WriteAttribute(SvgName.Y, Round(y));
				}

				svg.WriteAttribute(SvgName.Fill, drawing.Quiet);
				svg.WriteText(line.Words.Length == 0 ? line.Value : " " + line.Value);
				svg.EndElement();
			}
		}

		svg.EndElement();
	}

	private static double Round(double value) => FrameLayout.Round(value);

	/// <summary>The outline of a flow: its upper edge to the right, and its lower edge back.</summary>
	private readonly struct Ribbon(SankeyFlow flow) : ISvgValue
	{
		public bool TryFormat(Span<char> destination, out int written)
		{
			var text = new SvgText(destination);
			var parts = flow.Parts;
			for (var i = 0; i < parts.Count; i++)
			{
				Point(ref text, i == 0 ? "M" : "L", parts[i].X1, parts[i].Y1);
				Curve(ref text, parts[i].X1, parts[i].Y1, parts[i].X2, parts[i].Y2);
			}

			for (var i = parts.Count - 1; i >= 0; i--)
			{
				Point(ref text, "L", parts[i].X2, parts[i].Y2 + flow.Width);
				Curve(ref text, parts[i].X2, parts[i].Y2 + flow.Width, parts[i].X1, parts[i].Y1 + flow.Width);
			}

			text.Append("Z");
			written = text.Length;
			return !text.Overflowed;
		}

		private static void Curve(ref SvgText text, double x1, double y1, double x2, double y2)
		{
			var middle = (x1 + x2) / 2;
			Point(ref text, "C", middle, y1);
			Point(ref text, ",", middle, y2);
			Point(ref text, ",", x2, y2);
		}

		private static void Point(ref SvgText text, string command, double x, double y)
		{
			text.Append(command);
			text.Append(Round(x));
			text.Append(",");
			text.Append(Round(y));
		}
	}
}
