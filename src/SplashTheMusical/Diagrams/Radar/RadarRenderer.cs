// Upstream: packages/mermaid/src/diagrams/radar/renderer.ts
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Radar;

/// <summary>
/// Writes a <see cref="RadarLayout"/> as <c>draw</c> builds its DOM: a group translated to the centre, which holds the
/// graticule, a line and a label per axis, the curves, a group per legend entry and the title.
/// </summary>
/// <remarks>
/// <para>
/// mermaid.js sets the root's <c>overflow</c> to <c>visible</c>, which STM's root element does not write, so a label
/// past the viewBox is cut at its edge.
/// </para>
/// <para>
/// Without axes mermaid.js draws each polygon of the graticule with empty <c>points</c>, which draws nothing and which
/// flutter_svg refuses, so STM leaves those polygons out.
/// </para>
/// </remarks>
internal static class RadarRenderer
{
	public static void Render(RadarLayout layout, SvgWriter svg)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(svg);
		svg.StartElement("g");
		svg.WriteAttribute("transform", new SvgTranslate(layout.Center.X, layout.Center.Y));

		var polygon = layout.Graticule == RadarGraticule.Polygon;
		foreach (var ring in polygon && layout.RingDirections.Length == 0 ? [] : layout.Rings)
		{
			if (polygon)
			{
				svg.StartElement("polygon");
				svg.WriteAttribute("points", new RadarRingPoints(layout.RingDirections, ring));
			}
			else
			{
				svg.StartElement("circle");
				svg.WriteAttribute("r", ring);
			}

			svg.WriteAttribute("class", "radarGraticule");
			svg.EndElement();
		}

		foreach (var axis in layout.Axes)
		{
			svg.StartElement("line");
			svg.WriteAttribute("x1", 0);
			svg.WriteAttribute("y1", 0);
			svg.WriteAttribute("x2", axis.End.X);
			svg.WriteAttribute("y2", axis.End.Y);
			svg.WriteAttribute("class", "radarAxisLine");
			svg.EndElement();

			svg.StartElement("text");
			svg.WriteAttribute("x", axis.LabelAt.X);
			svg.WriteAttribute("y", axis.LabelAt.Y);
			svg.WriteAttribute("text-anchor", axis.Anchor);
			svg.WriteAttribute("dominant-baseline", axis.Baseline);
			svg.WriteAttribute("class", "radarAxisLabel");
			svg.WriteText(axis.Label);
			svg.EndElement();
		}

		foreach (var curve in layout.Curves)
		{
			if (polygon)
			{
				svg.StartElement("polygon");
				svg.WriteAttribute("points", new SvgPoints(curve.Points));
			}
			else
			{
				svg.StartElement("path");
				svg.WriteAttribute("d", new RadarCurvePath(curve.Points, layout.CurveTension));
			}

			svg.WriteAttribute("class", $"radarCurve-{curve.Index}");
			svg.EndElement();
		}

		foreach (var entry in layout.Legend)
		{
			svg.StartElement("g");
			svg.WriteAttribute("transform", new SvgTranslate(entry.At.X, entry.At.Y));
			svg.StartElement("rect");
			svg.WriteAttribute("width", 12);
			svg.WriteAttribute("height", 12);
			svg.WriteAttribute("class", $"radarLegendBox-{entry.Index}");
			svg.EndElement();
			svg.StartElement("text");
			svg.WriteAttribute("x", 16);
			svg.WriteAttribute("y", 0);
			svg.WriteAttribute("dominant-baseline", "hanging");
			svg.WriteAttribute("class", "radarLegendText");
			svg.WriteText(entry.Label);
			svg.EndElement();
			svg.EndElement();
		}

		svg.StartElement("text");
		svg.WriteAttribute("class", "radarTitle");
		svg.WriteAttribute("x", 0);
		svg.WriteAttribute("y", layout.TitleY);
		svg.WriteAttribute("dominant-baseline", "hanging");
		svg.WriteText(layout.Title);
		svg.EndElement();

		svg.EndElement();
	}
}
