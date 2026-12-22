using System.Buffers;
using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>
/// The text of <see cref="SvgOutput.Attributes"/>: each line on its alphabetic baseline at the <c>y</c> where Chromium
/// draws the stylesheet form, from Chromium's <c>getExtentOfChar</c> in Fixtures/Text, and the one font family.
/// </summary>
public class TextBaselineTests
{
	private static readonly string TextFolder = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Text");

	// Chromium places a middle and a hanging baseline to 1/64 of a pixel.
	private const double Tolerance = 0.01;

	[VerifyTest]
	public void EachLineIsWhereChromiumDrawsIt()
	{
		var problems = new List<string>();
		var compared = 0;
		var cases = Cases();
		foreach (var (name, id, baseline, unshifted) in Expected())
		{
			var markup = cases[name];
			var svg = Render(markup);
			var actual = FlutterBaseline(svg, markup, id);

			// Chromium paints a tspan's characters on its unshifted baseline rounded to a whole pixel, then shifted, as
			// painted.txt shows.
			var shift = baseline - unshifted;
			var expected = InTspan(markup, id) && Math.Abs(shift) > Tolerance ? Math.Floor(unshifted + 0.5) + shift : baseline;
			if (Math.Abs(actual - expected) > Tolerance)
			{
				problems.Add($"{name} {id}: Chromium {expected}, STM {actual}\n  {svg}");
			}

			compared++;
		}

		compared.Should().BeGreaterThanOrEqualTo(60);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EachLineIsPaintedOnChromiumsPixel()
	{
		var problems = new List<string>();
		var compared = 0;
		foreach (var line in File.ReadLines(Path.Combine(TextFolder, "painted.txt")).Where(l => !l.StartsWith('#')))
		{
			var p = line.Split('\t');
			var font = $"""x="20" font-size="{p[1]}" font-weight="{p[2]}" """;
			var y = double.Parse(p[3], CultureInfo.InvariantCulture);
			var markup = p[4] switch
			{
				"text" => $"""<text id="l" {font} y="{p[3]}" dominant-baseline="{p[0]}">Database Server</text>""",
				"tspan" => $"""<text {font} y="{JsNumber.ToString(y - 3)}" dominant-baseline="{p[0]}"><tspan id="l" x="20" dy="3">Database Server</tspan></text>""",
				_ => $"""<text {font} y="{JsNumber.ToString(y - 3)}"><tspan id="l" x="20" dy="3" alignment-baseline="{p[0]}">Database Server</tspan></text>""",
			};
			var actual = Math.Floor(FlutterBaseline(Render(markup), markup, "l") + 0.5);
			if (p[5] != JsNumber.ToString(actual))
			{
				problems.Add($"{line}: STM {actual}");
			}

			compared++;
		}

		compared.Should().BeGreaterThanOrEqualTo(50);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryCaseHasBaselines()
	{
		var named = Expected().Select(e => e.Name).ToHashSet();
		var missing = Cases().Keys.Where(name => !named.Contains(name)).ToList();
		missing.Should().BeEmpty($"{string.Join(", ", missing)}");
	}

	[VerifyTest]
	public void NoBaselineAttributeOrDyIsWritten()
	{
		foreach (var markup in Cases().Values)
		{
			var svg = Render(markup);
			svg.Should().NotContain("baseline", $"{svg}");
			svg.Should().NotContain(" dy=", $"{svg}");
		}
	}

	[VerifyTest]
	public void AMeasurerWithoutAnXHeightTakesHalfTheFontSize()
	{
		var svg = Render("""<text x="0" y="50" font-size="20" dominant-baseline="middle">A</text>""", new NoXHeight());

		Y(XElement.Parse(svg).Elements().Single()).Should().Be(55);
	}

	[VerifyTest]
	public void EveryTextNamesTheOneFamilyAndNoOtherElementNamesOne()
	{
		var output = SvgOutput.Attributes with { FontFamily = "Libre Franklin" };
		var svg = Render(
			"""<g font-family="&quot;trebuchet ms&quot;, verdana, arial, sans-serif"><text x="0" y="10" font-family="Arial, sans-serif">A<tspan x="0" dy="1em" font-family="serif">B</tspan></text><text x="0" y="40">C</text></g>""",
			output: output);
		var root = XElement.Parse(svg);

		root.Descendants().Count(e => e.Attribute("font-family") is not null).Should().Be(2);
		root.Descendants().Where(e => e.Name.LocalName == "text").All(e => (string?)e.Attribute("font-family") == "Libre Franklin").Should().BeTrue();
	}

	[VerifyTest]
	public void AMermaidSequenceDiagramNamesTheHostsFamilyOnEveryText()
	{
		const string Source = "sequenceDiagram\n  Alice->>John: Hello John, how are you?\n  Note right of John: A note\n  John-->>Alice: Great!\n";
		var options = new RenderOptions { Output = SvgOutput.Attributes with { FontFamily = "Roboto" } };
		var root = XElement.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source, options)));
		var texts = root.Descendants().Where(e => e.Name.LocalName == "text" && e.Nodes().Any()).ToList();

		texts.Count.Should().BeGreaterThanOrEqualTo(6);
		texts.All(e => (string?)e.Attribute("font-family") == "Roboto").Should().BeTrue();
		root.Descendants().Count(e => e.Attribute("font-family") is not null).Should().Be(texts.Count);
	}

	[VerifyTest]
	[Row("")]
	[Row(" Roboto")]
	[Row("Roboto, sans-serif")]
	[Row("\"Roboto\"")]
	[Row("Roboto;x")]
	public void AFamilyThatIsNotOneNameIsRefused(string family) =>
		Throws<ArgumentException>(() => _ = SvgOutput.Attributes with { FontFamily = family });

	[VerifyTest]
	public void TheDefaultFamilyIsTheOneStmMeasuresWith() =>
		(SvgOutput.Attributes.FontFamily == "Liberation Sans" && SvgOutput.Stylesheet.FontFamily == "Liberation Sans").Should().BeTrue();

	[VerifyTest]
	public void AnInnerTspanIsWrittenAsItsText()
	{
		var svg = Render("""<text><tspan class="outer" x="0" y="5" dy="10"><tspan class="inner">Two</tspan><tspan class="inner"> words</tspan></tspan></text>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><text y="0" font-family="Liberation Sans"><tspan class="outer" x="0" y="15">Two words</tspan></text></svg>""");
	}

	[VerifyTest]
	public void ATspanThatContinuesALineUnderATranslationUndoesItForFlutterSvg()
	{
		var svg = Render("""<g transform="translate(150, 10)"><text text-anchor="middle"><tspan x="0" y="14">This</tspan><tspan font-weight="bold"> is</tspan><tspan> Markdown</tspan></text></g>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><g transform="translate(150, 10)"><text text-anchor="middle" y="0" font-family="Liberation Sans"><tspan x="0" y="14">This</tspan><tspan font-weight="bold" transform="translate(-150,-10)"> is</tspan><tspan transform="translate(-150,-10)"> Markdown</tspan></text></g></svg>""");
	}

	[VerifyTest]
	public void ATspanThatContinuesALineWithNoTransformAboveGetsNone()
	{
		var svg = Render("""<text><tspan x="0" y="14">This</tspan><tspan> is</tspan></text>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><text y="0" font-family="Liberation Sans"><tspan x="0" y="14">This</tspan><tspan> is</tspan></text></svg>""");
	}

	[VerifyTest]
	public void ARunWithXAndYUnderAScaleIsPlacedByDy()
	{
		var svg = Render("""<g transform="scale(0.5, 0.5)"><text transform="translate(21 64)" y="0"><tspan x="0" y="3">?</tspan><tspan x="0" y="10">!</tspan></text></g>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><g transform="scale(0.5, 0.5)"><text transform="translate(21 64)" y="0" font-family="Liberation Sans"><tspan x="0" dy="3">?</tspan><tspan x="0" dy="7">!</tspan></text></g></svg>""");
	}

	[VerifyTest]
	public void TextIsDrawnBeforeAClipStartsAndBeforeItEnds()
	{
		var svg = Render("""<text x="10" y="20">before</text><clipPath id="c"><rect width="100" height="20"/></clipPath><g clip-path="url(#c)"><text x="10" y="45">clipped</text></g><g clip-path="url(#c)"><rect width="5" height="5"/></g><text x="1" y="2" clip-path="url(#c)">own</text>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><text x="10" y="20" font-family="Liberation Sans">before</text><clipPath id="c"><rect width="100" height="20"/></clipPath><text></text><g clip-path="url(#c)"><text x="10" y="45" font-family="Liberation Sans">clipped</text><text></text></g><g clip-path="url(#c)"><rect width="5" height="5"/></g><text x="1" clip-path="url(#c)" y="2" font-family="Liberation Sans">own<tspan x="0"></tspan></text></svg>""");
	}

	[VerifyTest]
	public void TextIsDrawnBeforeTheNextShape()
	{
		var svg = Render("""<text x="10" y="40">covered</text><rect width="300" height="100"/><path d="M0 0L1 1"/><text x="1" y="2">next</text><g><circle r="5"/></g>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><text x="10" y="40" font-family="Liberation Sans">covered</text><text></text><rect width="300" height="100"/><path d="M0 0L1 1"/><text x="1" y="2" font-family="Liberation Sans">next</text><g><text></text><circle r="5"/></g></svg>""");
	}

	[VerifyTest]
	public void TextIsDrawnBeforeALayerStartsAndBeforeItEnds()
	{
		var svg = Render("""<text x="10" y="10">before</text><g opacity="0.2"><text x="10" y="30">in layer</text></g><text x="10" y="70">after</text>""");

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="t-root"><text x="10" y="10" font-family="Liberation Sans">before</text><text></text><g opacity="0.2"><text x="10" y="30" font-family="Liberation Sans">in layer</text><text></text></g><text x="10" y="70" font-family="Liberation Sans">after</text></svg>""");
	}

	[VerifyTest]
	[Row("""fill-opacity="0.5" """, true)]
	[Row("""opacity="0.5" fill-opacity="0.5" """, true)]
	[Row("""opacity="0.999" """, true)]
	[Row("""opacity="0" """, false)]
	[Row("""opacity="1" """, false)]
	[Row("""opacity="0.5" fill-opacity="0" """, false)]
	[Row("""opacity="0" fill-opacity="0.5" """, false)]
	[Row("""fill-opacity="1" """, false)]
	[Row("", false)]
	public void AGroupIsALayerWhenItsFillOpacityTimesItsOpacityIsBetweenZeroAndOne(string attributes, bool layer)
	{
		var svg = Render($"""<g {attributes}><text x="1" y="2">in</text></g><text x="1" y="4">after</text>""");

		svg.Contains("</text><text></text></g>", StringComparison.Ordinal).Should().Be(layer);
		svg.Should().NotContain("<text></text><g");
	}

	[VerifyTest]
	public void AGroupMadeALayerByTheCascadeDrawsItsTextBeforeItEnds()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.WriteStyle([new CssStyleRule(CssSelector.Parse(".faded"), CssDeclaration.FromTheme("opacity", "0.4"))]);
			writer.StartElement("g");
			writer.WriteAttribute("class", "faded");
			writer.StartElement("text");
			writer.WriteText("in");
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg" id="m"><g class="faded" opacity="0.4"><text y="0" font-family="Liberation Sans">in</text><text></text></g></svg>""");
	}

	[VerifyTest]
	[Row("""<text x="1" y="2">a</text><text x="1" y="4">b</text>""")]
	[Row("""<text x="1" y="2">a</text><rect width="5" height="5" fill="none"/><g fill="none"><path d="M0 0L1 1"/></g>""")]
	[Row("""<rect width="5" height="5"/><text x="1" y="2">last</text>""")]
	[Row("""<text x="1" y="2">a</text><defs><linearGradient id="g"><stop offset="0"/></linearGradient><rect id="r" width="5" height="5"/></defs><text x="1" y="4">b</text>""")]
	[Row("""<text x="1" y="2">a</text><clipPath id="c"><rect width="5" height="5"/></clipPath><mask id="m"><path d="M0 0L1 1"/></mask><text x="1" y="4">b</text>""")]
	[Row("""<text x="1" y="2">a</text><g opacity="0.5"/><g opacity="0"><text x="1" y="4">b</text></g><g/>""")]
	public void TextNeedsNoEmptyTextWhenNoShapeOrLayerFollowsIt(string markup)
	{
		var svg = Render(markup);

		svg.Should().NotContain("<text></text>");
	}

	[VerifyTest]
	public void TheStylesheetOutputWritesNoEmptyText()
	{
		var svg = Render("""<text x="10" y="10">before</text><g opacity="0.2"><text x="10" y="30">in layer</text><rect width="5" height="5"/></g><g clip-path="url(#c)"><text>clipped</text></g>""", output: SvgOutput.Stylesheet);

		svg.Should().NotContain("<text></text>");
	}

	[VerifyTest]
	public void AnInnerTspanThatDrawsSomethingOfItsOwnThrows()
	{
		var writer = new SvgWriter(new PooledBufferWriter(), SvgOutput.Attributes);
		writer.StartElement("svg");
		writer.StartElement("text");
		writer.StartElement("tspan");
		writer.WriteAttribute("x", "0");
		writer.StartElement("tspan");
		writer.WriteAttribute("fill", "#ff0000");

		Throws<InvalidOperationException>(() => writer.WriteText("A"));
	}

	[VerifyTest]
	[Row("10 20")]
	[Row("10,20")]
	[Row("50%")]
	public void AYThatIsNotOneLengthThrows(string y)
	{
		var writer = new SvgWriter(new PooledBufferWriter(), SvgOutput.Attributes);
		writer.StartElement("svg");
		writer.StartElement("text");
		writer.WriteAttribute("y", y);

		Throws<InvalidOperationException>(() => writer.WriteText("A"));
	}

	[VerifyTest]
	public void TheStylesheetOutputKeepsBaselinesAndDy()
	{
		var svg = SvgDocuments.Write(writer =>
		{
			writer.StartElement("svg");
			writer.StartElement("text");
			writer.WriteAttribute("dominant-baseline", "central");
			writer.WriteAttribute("dy", "1em");
			writer.WriteText("A");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("""<svg xmlns="http://www.w3.org/2000/svg"><text dominant-baseline="central" dy="1em">A</text></svg>""");
	}

	// The y flutter_svg draws the element's first character at: its own y, or the y of the text or tspan before it,
	// which flutter_svg carries over. An inner tspan written as its text is where its parent is.
	private static double FlutterBaseline(string svg, string markup, string id)
	{
		var root = XElement.Parse(svg);
		var element = root.Descendants().FirstOrDefault(e => (string?)e.Attribute("id") == id);
		if (element is null)
		{
			var parent = XElement.Parse("<svg>" + markup + "</svg>").Descendants().First(e => (string?)e.Attribute("id") == id).Parent!;
			return FlutterBaseline(svg, markup, (string)parent.Attribute("id")!);
		}

		var text = element.Name.LocalName == "text" ? element : element.Ancestors().First(e => e.Name.LocalName == "text");

		// The first character of an element that starts with a child is in that child.
		while (element.FirstNode is XElement first)
		{
			element = first;
		}

		var y = 0.0;
		foreach (var e in text.DescendantsAndSelf())
		{
			if (e.Attribute("y") is not null)
			{
				y = Y(e);
			}

			if (e == element)
			{
				return y;
			}
		}

		throw new InvalidOperationException(id);
	}

	// Whether the first character of the element with the id is in a tspan.
	private static bool InTspan(string markup, string id)
	{
		var element = XElement.Parse("<svg>" + markup + "</svg>").Descendants().First(e => (string?)e.Attribute("id") == id);
		while (element.FirstNode is XElement first)
		{
			element = first;
		}

		return element.Name.LocalName == "tspan";
	}

	private static double Y(XElement element) => double.Parse((string)element.Attribute("y")!, CultureInfo.InvariantCulture);

	private static string Render(string markup, ITextMeasurer? measurer = null, SvgOutput? output = null)
	{
		var buffer = new PooledBufferWriter();
		var writer = new SvgWriter(buffer, output ?? SvgOutput.Attributes, measurer);
		writer.StartElement("svg");
		writer.WriteAttribute("id", "t-root");
		foreach (var node in XElement.Parse("<svg>" + markup + "</svg>").Nodes())
		{
			Replay(writer, node);
		}

		writer.EndElement();
		return SvgDocuments.Checked(System.Text.Encoding.UTF8.GetString(buffer.WrittenSpan));
	}

	private static void Replay(SvgWriter writer, XNode node)
	{
		if (node is XText text)
		{
			writer.WriteText(text.Value);
			return;
		}

		var element = (XElement)node;
		writer.StartElement(element.Name.LocalName);
		foreach (var attribute in element.Attributes())
		{
			writer.WriteAttribute(attribute.Name.LocalName, attribute.Value);
		}

		foreach (var child in element.Nodes())
		{
			Replay(writer, child);
		}

		writer.EndElement();
	}

	private static Dictionary<string, string> Cases() =>
		File.ReadLines(Path.Combine(TextFolder, "cases.txt"))
			.Where(l => l.StartsWith("case ", StringComparison.Ordinal))
			.Select(l => l[5..].Split('\t'))
			.ToDictionary(p => p[0].Trim(), p => p[1], StringComparer.Ordinal);

	private static IEnumerable<(string Name, string Id, double Baseline, double Unshifted)> Expected() =>
		File.ReadLines(Path.Combine(TextFolder, "baselines.txt"))
			.Where(l => !l.StartsWith('#'))
			.Select(l => l.Split('\t'))
			.Select(p => (p[0], p[1], double.Parse(p[2], CultureInfo.InvariantCulture), double.Parse(p[3], CultureInfo.InvariantCulture)));

	private sealed class NoXHeight : ITextMeasurer
	{
		public TextMetrics Measure(ReadOnlySpan<char> text, in FontSpec font) => TextMeasurer.Default.Measure(text, font) with { XHeight = 0 };
	}
}
