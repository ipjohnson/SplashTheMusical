using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Rendering;
using VerificationGlue.Fluent;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>
/// The markers of <see cref="SvgOutput.Attributes"/>: the ends <see cref="MarkerEnds"/> reads against Chromium's
/// <c>getPointAtLength</c> in Fixtures/Markers, and the <c>g</c> <see cref="SvgWriter"/> draws in place of each marker.
/// </summary>
public class MarkerTests
{
	private static readonly string MarkerFolder = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Markers");

	// getPointAtLength works in single precision, and the fixture takes the direction of a step of 0.05 along a curve.
	private const double PointTolerance = 0.001;
	private const double AngleTolerance = 0.25;

	// A control point on the end point gives the curve no speed there, so its direction along a chord converges with
	// the square root of the chord's length, and a chord of 0.05 is up to half a degree from the tangent.
	private static readonly Dictionary<string, double> CuspTolerance = new(StringComparer.Ordinal)
	{
		["cubic-control-on-end"] = 0.6,
		["cubic-control-on-start"] = 0.6,
	};

	[Test]
	public void TheEndsAreChromiums()
	{
		var problems = new List<string>();
		var compared = 0;
		foreach (var (name, markup) in Cases())
		{
			var ends = Ends(markup);
			foreach (var expected in Expected(name))
			{
				var (x, y, angle) = expected.AtStart ? (ends.StartX, ends.StartY, ends.StartAngle) : (ends.EndX, ends.EndY, ends.EndAngle);
				if (Math.Abs(x - expected.X) > PointTolerance || Math.Abs(y - expected.Y) > PointTolerance || AngleDifference(angle, expected.Angle) > CuspTolerance.GetValueOrDefault(name, AngleTolerance))
				{
					problems.Add($"{name} {(expected.AtStart ? "start" : "end")}: Chromium {expected.X},{expected.Y} at {expected.Angle}, STM {x},{y} at {angle}");
				}

				compared++;
			}
		}

		compared.Should().BeGreaterThanOrEqualTo(40);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	[Arguments("auto", "strokeWidth", "cubic")]
	[Arguments("auto", "userSpaceOnUse", "cubic")]
	[Arguments("auto-start-reverse", "strokeWidth", "cubic")]
	[Arguments("auto-start-reverse", "userSpaceOnUse", "quadratic")]
	[Arguments("172.5", "strokeWidth", "line-zero")]
	[Arguments("30deg", "userSpaceOnUse", "lines")]
	[Arguments("auto", "strokeWidth", "lines-zero-last")]
	[Arguments("auto", "userSpaceOnUse", "line-up-left")]
	[Arguments("auto", "userSpaceOnUse", "flowchart-edge")]
	[Arguments("auto", "strokeWidth", "polyline-zero-last")]
	[Arguments("auto", "userSpaceOnUse", "arc-rotated-large")]
	public void TheMarkerIsPlacedTurnedAndScaledAsSvgSays(string orient, string units, string caseName)
	{
		const double StrokeWidth = 2.5;
		var markup = Cases().Single(c => c.Name == caseName).Markup;
		var element = XElement.Parse(markup);
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.StartElement("defs");
			writer.StartElement("marker");
			writer.WriteAttribute("id", "m-head");
			writer.WriteAttribute("viewBox", "0 0 20 10");
			writer.WriteAttribute("refX", "18");
			writer.WriteAttribute("refY", "5");
			writer.WriteAttribute("markerWidth", "8");
			writer.WriteAttribute("markerHeight", "8");
			writer.WriteAttribute("markerUnits", units);
			writer.WriteAttribute("orient", orient);
			writer.StartElement("path");
			writer.WriteAttribute("d", "M0,0L20,5L0,10z");
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
			writer.StartElement(element.Name.LocalName);
			foreach (var attribute in element.Attributes())
			{
				writer.WriteAttribute(attribute.Name.LocalName, attribute.Value);
			}

			writer.WriteAttribute("stroke-width", StrokeWidth);
			writer.WriteAttribute("marker-start", "url(#m-head)");
			writer.WriteAttribute("marker-end", "url(#m-head)");
			writer.EndElement();
			writer.EndElement();
		});

		var document = XDocument.Parse(svg);
		document.Descendants().Any(e => e.Name.LocalName == "marker").Should().BeFalse();
		document.Descendants().Attributes().Any(a => a.Name.LocalName.StartsWith("marker", StringComparison.Ordinal)).Should().BeFalse();
		var groups = document.Root!.Elements().Where(e => e.Name.LocalName == "g").ToList();
		groups.Should().HaveCount(2);

		// The viewBox of 20 by 10 meets a viewport of 8 by 8 at 0.4.
		var k = 0.4 * (units == "userSpaceOnUse" ? 1 : StrokeWidth);
		foreach (var expected in Expected(caseName))
		{
			var angle = orient switch
			{
				"auto" => expected.Angle,
				"auto-start-reverse" => expected.Angle + (expected.AtStart ? 180 : 0),
				_ => double.Parse(orient.Replace("deg", "", StringComparison.Ordinal), CultureInfo.InvariantCulture),
			};
			var transform = Transform((string)groups[expected.AtStart ? 0 : 1].Attribute("transform")!);
			transform.Should().HaveCount(4);
			transform[0].Name.Should().Be("translate");
			Math.Abs(transform[0].Values[0] - expected.X).Should().BeLessThan(PointTolerance);
			Math.Abs(transform[0].Values[1] - expected.Y).Should().BeLessThan(PointTolerance);
			transform[1].Name.Should().Be("rotate");
			AngleDifference(transform[1].Values[0], angle).Should().BeLessThan(AngleTolerance);
			transform[2].Name.Should().Be("scale");
			Math.Abs(transform[2].Values[0] - k).Should().BeLessThan(1e-9);
			transform[3].Name.Should().Be("translate");
			transform[3].Values[0].Should().Be(-18);
			transform[3].Values[1].Should().Be(-5);
		}

		// The clip is the viewport in the marker's content: 8 by 8 at 0.4 is 20 by 20, centred on the viewBox.
		var rect = document.Root.Elements().First(e => e.Name.LocalName == "clipPath").Elements().Single();
		((string?)rect.Attribute("x")).Should().Be("0");
		((string?)rect.Attribute("y")).Should().Be("-5");
		((string?)rect.Attribute("width")).Should().Be("20");
		((string?)rect.Attribute("height")).Should().Be("20");
	}

	[Test]
	public void AMarkerWithoutAViewBoxHasScaleOneTimesTheStrokeWidth()
	{
		var svg = Marked("<marker id=\"m-end\" refX=\"3\" refY=\"4\" markerWidth=\"10\" markerHeight=\"9\" orient=\"auto\"><path d=\"M0,0L6,4L0,8z\"/></marker>", "<path d=\"M0,0L10,0\" stroke-width=\"2\" marker-end=\"url(#m-end)\"/>");

		svg.Should().Contain("<clipPath id=\"m-marker-clip-1\"><rect x=\"0\" y=\"0\" width=\"10\" height=\"9\"/></clipPath><g transform=\"translate(10, 0) rotate(0) scale(2) translate(-3, -4)\" clip-path=\"url(#m-marker-clip-1)\"><path d=\"M0,0L6,4L0,8z\"/></g>", $"{svg}");
	}

	[Test]
	public void TheMarkersColoursComeFromTheRulesAndFromTheMarker()
	{
		var rules = new List<CssRule>
		{
			new CssStyleRule([CssSelector.Parse(".marker")], [CssDeclaration.FromTheme("fill", "#112233")!, CssDeclaration.FromTheme("stroke", "#445566")!]),
			new CssStyleRule([CssSelector.Parse("[id$=\"-barbEnd\"]")], [CssDeclaration.FromTheme("fill", "#778899")!]),
			new CssStyleRule([CssSelector.Parse(".edge")], [CssDeclaration.FromTheme("stroke", "#ff0000")!, CssDeclaration.FromTheme("stroke-width", "3px")!]),
		};
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.WriteStyle(rules);
			foreach (var node in XElement.Parse(
				"<svg><marker id=\"m-point\" class=\"marker\" refX=\"0\" refY=\"0\" markerUnits=\"userSpaceOnUse\" orient=\"auto\"><path d=\"M0,0L1,1\"/></marker>"
				+ "<marker id=\"m-barbEnd\" refX=\"0\" refY=\"0\" markerUnits=\"userSpaceOnUse\" orient=\"auto\"><path d=\"M0,0L1,1\"/></marker>"
				+ "<g stroke-width=\"7\"><path class=\"edge\" d=\"M0,0L10,0\" marker-start=\"url(#m-point)\" marker-end=\"url(#m-barbEnd)\"/></g></svg>").Elements())
			{
				Replay(writer, node);
			}

			writer.EndElement();
		});

		// The shapes inherit from the marker, so the edge's stroke and the g's width are undone on each group.
		var groups = XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName == "g" && e.Attribute("clip-path") is not null).ToList();
		groups.Should().HaveCount(2);
		((string?)groups[0].Attribute("fill")).Should().Be("#112233");
		((string?)groups[0].Attribute("stroke")).Should().Be("#445566");
		((string?)groups[0].Attribute("stroke-width")).Should().Be("1");
		((string?)groups[1].Attribute("fill")).Should().Be("#778899");
		groups[1].Attribute("stroke").Should().BeNull();
		((string?)groups[1].Attribute("stroke-width")).Should().Be("1");
	}

	[Test]
	public void TheElementsTransformAndOpacityApplyToItsMarkers()
	{
		var svg = Marked(
			"<marker id=\"m-end\" refX=\"0\" refY=\"0\" markerUnits=\"userSpaceOnUse\" orient=\"172.5\"><path d=\"M0,0L1,1\"/></marker>",
			"<line transform=\"translate(5, 6)\" opacity=\"0.5\" marker-end=\"url(#m-end)\"/>");

		svg.Should().Contain("<g transform=\"translate(5, 6) translate(0, 0) rotate(172.5) scale(1) translate(0, 0)\" clip-path=\"url(#m-marker-clip-1)\" opacity=\"0.5\">", $"{svg}");
	}

	[Test]
	[Arguments("<path d=\"M0,0L10,0\" marker-end=\"url(#m-other)\"/>")]
	[Arguments("<path d=\"M0,0L10,0\" stroke-width=\"0\" marker-end=\"url(#m-end)\"/>")]
	[Arguments("<path d=\"M0,0L10,0\" display=\"none\" marker-end=\"url(#m-end)\"/>")]
	[Arguments("<path d=\"\" marker-end=\"url(#m-end)\"/>")]
	public void AMarkerThatDrawsNothingIsNotWritten(string element)
	{
		var svg = Marked("<marker id=\"m-end\" refX=\"0\" refY=\"0\" orient=\"auto\"><path d=\"M0,0L1,1\"/></marker>", element);

		svg.Should().NotContain("<g", $"{svg}");
		svg.Should().NotContain("clipPath", $"{svg}");
	}

	[Test]
	public void MarkerMidThrows()
	{
		var writer = new SvgWriter(new System.Buffers.ArrayBufferWriter<byte>(), SvgOutput.Attributes);
		writer.StartElement("svg");
		writer.StartElement("path");

		Throws<ArgumentException>(() => writer.WriteAttribute("marker-mid", "url(#m-end)"));
	}

	[Test]
	public void AMarkerAfterAnElementThatNamesItThrows() =>
		Throws<InvalidOperationException>(() => Marked("", "<path d=\"M0,0L1,0\" marker-end=\"url(#m-end)\"/><marker id=\"m-end\"><path d=\"M0,0L1,1\"/></marker>"));

	[Test]
	public void APathCommandTheReaderDoesNotKnowThrows() =>
		Throws<FormatException>(() => MarkerEnds.Path("M0,0S10,10,20,0"));

	[Test]
	public void TheStylesheetOutputKeepsTheMarker()
	{
		var svg = SvgDocuments.Write(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.StartElement("marker");
			writer.WriteAttribute("id", "m-end");
			writer.EndElement();
			writer.StartElement("path");
			writer.WriteAttribute("d", "M0,0L1,0");
			writer.WriteAttribute("marker-end", "url(#m-end)");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\"><marker id=\"m-end\"/><path d=\"M0,0L1,0\" marker-end=\"url(#m-end)\"/></svg>");
	}

	private static string Marked(string marker, string element) => SvgDocuments.WriteAttributes(writer =>
	{
		writer.StartElement("svg");
		writer.WriteAttribute("id", "m");
		foreach (var node in XElement.Parse("<svg>" + marker + element + "</svg>").Elements())
		{
			Replay(writer, node);
		}

		writer.EndElement();
	});

	private static void Replay(SvgWriter writer, XElement element)
	{
		writer.StartElement(element.Name.LocalName);
		foreach (var attribute in element.Attributes())
		{
			writer.WriteAttribute(attribute.Name.LocalName, attribute.Value);
		}

		foreach (var child in element.Elements())
		{
			Replay(writer, child);
		}

		writer.EndElement();
	}

	private static MarkerEnds Ends(string markup)
	{
		var element = XElement.Parse(markup);
		double Number(string name) => double.Parse((string?)element.Attribute(name) ?? "0", CultureInfo.InvariantCulture);
		return element.Name.LocalName switch
		{
			"line" => MarkerEnds.Line(Number("x1"), Number("y1"), Number("x2"), Number("y2")),
			"polyline" => MarkerEnds.Polyline((string)element.Attribute("points")!)!.Value,
			_ => MarkerEnds.Path((string)element.Attribute("d")!)!.Value,
		};
	}

	private static IEnumerable<(string Name, string Markup)> Cases() =>
		File.ReadLines(Path.Combine(MarkerFolder, "cases.txt"))
			.Where(l => l.StartsWith("case ", StringComparison.Ordinal))
			.Select(l => l[5..].Split('\t'))
			.Select(p => (p[0].Trim(), p[1]));

	private static IEnumerable<(bool AtStart, double X, double Y, double Angle)> Expected(string name) =>
		File.ReadLines(Path.Combine(MarkerFolder, "ends.txt"))
			.Where(l => !l.StartsWith('#'))
			.Select(l => l.Split('\t'))
			.Where(p => p[0] == name)
			.Select(p => (p[1] == "start", D(p[2]), D(p[3]), D(p[4])));

	private static double D(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	private static double AngleDifference(double a, double b)
	{
		var d = Math.Abs(a - b) % 360;
		return Math.Min(d, 360 - d);
	}

	private static List<(string Name, double[] Values)> Transform(string text) =>
		text.Split(')', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
			.Select(part => part.Split('('))
			.Select(p => (p[0].Trim(), p[1].Split(',', StringSplitOptions.TrimEntries).Select(D).ToArray()))
			.ToList();
}
