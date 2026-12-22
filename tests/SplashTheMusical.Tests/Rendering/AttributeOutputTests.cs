using System.Buffers;
using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>
/// <see cref="SvgOutput.Attributes"/>: the selector matching and cascade of <see cref="AttributeStyles"/> against
/// Chromium's computed styles in Fixtures/Cascade, and what <see cref="SvgWriter"/> writes and refuses in that mode.
/// </summary>
public class AttributeOutputTests
{
	private static readonly string CascadeFolder = Path.Combine(AppContext.BaseDirectory, "Fixtures", "Cascade");

	private static readonly Dictionary<string, string> Initial = new(StringComparer.Ordinal)
	{
		["fill"] = "#000000",
		["fill-opacity"] = "1",
		["stroke"] = "none",
		["stroke-opacity"] = "1",
		["stroke-width"] = "1",
		["stroke-dasharray"] = "none",
		["font-size"] = "16",
		["font-weight"] = "400",
		["opacity"] = "1",
		["display"] = "inline",
		["text-anchor"] = "start",
	};

	private sealed record CascadeCase(string Name, List<CssRule> Rules, string Markup);

	[VerifyTest]
	public void TheCascadeGivesChromiumsComputedStyles()
	{
		var cases = ReadCases().ToDictionary(c => c.Name, StringComparer.Ordinal);
		var documents = new Dictionary<string, XDocument>(StringComparer.Ordinal);
		var problems = new List<string>();
		var checkedValues = 0;
		foreach (var line in File.ReadLines(Path.Combine(CascadeFolder, "computed.txt")).Where(l => !l.StartsWith('#')))
		{
			var parts = line.Split('\t');
			var (name, id, property, expected) = (parts[0], parts[1], parts[2], parts[3]);
			if (!documents.TryGetValue(name, out var document))
			{
				documents[name] = document = XDocument.Parse(Render(cases[name]));
			}

			var element = document.Descendants().Single(e => (string?)e.Attribute("id") == id);
			var actual = Effective(element, property);
			if (!Same(property, expected, actual))
			{
				problems.Add($"{name} #{id} {property}: Chromium {expected}, attribute output {actual}");
			}

			checkedValues++;
		}

		checkedValues.Should().BeGreaterThan(600);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryCascadeCaseHasComputedStyles()
	{
		var computed = File.ReadLines(Path.Combine(CascadeFolder, "computed.txt")).Where(l => !l.StartsWith('#')).Select(l => l.Split('\t')[0]).ToHashSet();
		var missing = ReadCases().Select(c => c.Name).Where(n => !computed.Contains(n)).ToList();
		missing.Should().BeEmpty($"Run mise run cascade-fixture: {string.Join(", ", missing)}");
	}

	[VerifyTest]
	[Row("rect", 0x000001)]
	[Row(".a", 0x000100)]
	[Row("#x", 0x010000)]
	[Row("g.a>rect", 0x000102)]
	[Row("[data-look=\"neo\"].node rect", 0x000201)]
	[Row("rect:not(#x)", 0x010001)]
	[Row("path:first-of-type", 0x000101)]
	[Row("rect:nth-of-type(2n+1)", 0x000101)]
	[Row(".a+.b~*", 0x000200)]
	public void SpecificityCountsIdsClassesAndTypes(string selector, int specificity) =>
		CompiledSelector.Compile(CssSelector.Parse(selector)).Specificity.Should().Be(specificity + 0x010000);

	[VerifyTest]
	public void TheRootSelectorMatchesOnlyTheSvg()
	{
		var root = new CssElement("svg", null);
		var child = new CssElement("svg", root);
		var selector = CompiledSelector.Compile(CssSelector.Root);
		selector.Matches(root).Should().BeTrue();
		selector.Matches(child).Should().BeFalse();
		CompiledSelector.Compile(CssSelector.Parse("svg")).Matches(child).Should().BeTrue();
		CompiledSelector.Compile(CssSelector.Parse("svg")).Matches(root).Should().BeFalse();
	}

	[VerifyTest]
	[Row(".a:hover")]
	[Row("rect:first-child")]
	[Row("rect:nth-of-type(odd)")]
	[Row("rect:last-of-type")]
	public void ASelectorOutsideTheGrammarThrows(string selector) =>
		Throws<ArgumentException>(() => CompiledSelector.Compile(CssSelector.Parse(selector)));

	[VerifyTest]
	[Row("9,5", 0, "9,5")]
	[Row("9,5", 900, "5,5,3.999,0.001")]
	[Row("5,5", 5, "0.001,4.999,4.999,0.001")]
	[Row("5,5", -3, "0.001,2.999,5,2")]
	[Row("3,3", 7, "2,3,0.999,0.001")]
	[Row("0,5,5,0", 0, "0.001,4.999,4.999,0.001")]
	[Row("0,0,5,5", 0, "5,5")]
	[Row("1,0", 0, "none")]
	[Row("0,0", 0, "none")]
	public void ADashOffsetFoldsIntoTheDashArrayWithoutAnEmptyLength(string dashes, double offset, string expected) =>
		AttributeStyles.FoldDashes(dashes.Split(',').Select(d => double.Parse(d, CultureInfo.InvariantCulture)).ToArray(), offset).Should().Be(expected);

	[VerifyTest]
	public void TheAttributeOutputHasNoStyleElementAndPutsTheRootRuleOnTheSvg()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.StartElement("title");
			writer.WriteText("Title");
			writer.EndElement();
			writer.StartElement("desc");
			writer.WriteText("Description");
			writer.EndElement();
			writer.WriteStyle([new CssStyleRule(CssSelector.Root, CssDeclaration.FromTheme("fill", "#333"), CssDeclaration.FromTheme("font-size", "16px"))]);
			writer.StartElement("g");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\" fill=\"#333333\" font-size=\"16\"><title>Title</title><desc>Description</desc><g/></svg>");
	}

	[VerifyTest]
	public void AStrokeOpacityWithNoOtherStrokeAttributeGetsTheInheritedStroke()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.StartElement("g");
			writer.WriteAttribute("stroke-opacity", "0.5");
			writer.StartElement("path");
			writer.WriteAttribute("d", "M0 0L1 1");
			writer.WriteAttribute("stroke", "#ff0000");
			writer.EndElement();
			writer.EndElement();
			writer.StartElement("g");
			writer.WriteAttribute("stroke-opacity", "0.5");
			writer.WriteAttribute("stroke-width", "2");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><g stroke-opacity=\"0.5\" stroke=\"none\"><path d=\"M0 0L1 1\" stroke=\"#ff0000\"/></g><g stroke-opacity=\"0.5\" stroke-width=\"2\"/></svg>");
	}

	[VerifyTest]
	[Row("0", " opacity=\"0\" display=\"none\"")]
	[Row("0.5", " opacity=\"0.5\"")]
	[Row("1", " opacity=\"1\"")]
	public void AGroupOfOpacity0IsNotDisplayed(string opacity, string written)
	{
		// The SVG of finding 6 of #939, with its opacity from the group's attribute and from a rule.
		foreach (var fromRule in new[] { false, true })
		{
			var svg = SvgDocuments.WriteAttributes(writer =>
			{
				writer.StartElement("svg");
				writer.WriteAttribute("id", "m");
				if (fromRule)
				{
					writer.WriteStyle([new CssStyleRule(CssSelector.Parse(".layer"), CssDeclaration.FromTheme("opacity", opacity))]);
				}

				writer.StartElement("g");
				if (fromRule)
				{
					writer.WriteAttribute("class", "layer");
				}
				else
				{
					writer.WriteAttribute("opacity", opacity);
				}

				writer.StartElement("rect");
				writer.WriteAttribute("x", "10");
				writer.WriteAttribute("width", "40");
				writer.WriteAttribute("fill", "blue");
				writer.EndElement();
				writer.StartElement("path");
				writer.WriteAttribute("d", "M60,25L120,25");
				writer.WriteAttribute("stroke", "green");
				writer.WriteAttribute("stroke-width", "6");
				writer.EndElement();
				writer.EndElement();
				writer.EndElement();
			});

			var group = fromRule ? "<g class=\"layer\"" + written + ">" : "<g" + written + ">";
			svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\">" + group
				+ "<rect x=\"10\" width=\"40\" fill=\"#0000ff\"/><path d=\"M60,25L120,25\" stroke=\"#008000\" stroke-width=\"6\"/></g></svg>");
		}
	}

	[VerifyTest]
	public void AShapeOfOpacity0KeepsItsDisplay()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.StartElement("rect");
			writer.WriteAttribute("width", "40");
			writer.WriteAttribute("opacity", "0");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><rect width=\"40\" opacity=\"0\"/></svg>");
	}

	[VerifyTest]
	public void TheAttributeOutputWritesNoFilterAndNoAnimation()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.WriteStyle([
				new CssStyleRule(
					CssSelector.Parse(".edge"),
					CssDeclaration.FromTheme("animation", "dash 20s linear infinite"),
					CssDeclaration.FromTheme("filter", "drop-shadow(1px 1px 1px #000)"),
					CssDeclaration.FromTheme("stroke", "#ff0000")),
				new CssKeyframesRule("dash", ("to", [CssDeclaration.FromTheme("stroke-dashoffset", "0")])),
				new CssReducedMotionRule(new CssStyleRule(CssSelector.Parse(".edge"), CssDeclaration.FromTheme("display", "none"))),
			]);
			writer.StartElement("defs");
			writer.StartElement("filter");
			writer.WriteAttribute("id", "m-drop-shadow");
			writer.StartElement("feDropShadow");
			writer.WriteAttribute("dx", "4");
			writer.WriteAttribute("flood-color", "#000000");
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
			writer.StartElement("path");
			writer.WriteAttribute("class", "edge");
			writer.WriteAttribute("filter", "url(#m-drop-shadow)");
			writer.WriteAttribute("font-style", "italic");
			writer.WriteAttribute("d", "M0 0L1 1");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\"><defs></defs><path class=\"edge\" d=\"M0 0L1 1\" stroke=\"#ff0000\"/></svg>");
	}

	[VerifyTest]
	public void ANestedSvgIsAGroupClippedToItsViewport()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.StartElement("g");
			writer.WriteAttribute("color", "#123456");
			writer.StartElement("svg");
			writer.WriteAttribute("width", "48");
			writer.WriteAttribute("height", "24");
			writer.WriteAttribute("viewBox", "0 0 80 80");
			writer.StartElement("path");
			writer.WriteAttribute("fill", "currentColor");
			writer.WriteAttribute("d", "M0 0L80 80");
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\"><g><clipPath id=\"m-viewport-1\"><rect x=\"-40\" y=\"0\" width=\"160\" height=\"80\"/></clipPath>"
			+ "<g transform=\"translate(12, 0) scale(0.3, 0.3)\" clip-path=\"url(#m-viewport-1)\"><path fill=\"#123456\" d=\"M0 0L80 80\"/></g></g></svg>");
	}

	[VerifyTest]
	[Row("letter-spacing")]
	[Row("paint-order")]
	[Row("baseline-shift")]
	[Row("word-spacing")]
	[Row("clip-rule")]
	[Row("gradientTransform")]
	public void AnAttributeOutsideTheAttributeOutputThrows(string name)
	{
		var writer = new SvgWriter(new PooledBufferWriter(), SvgOutput.Attributes);
		writer.StartElement("svg");

		Throws<ArgumentException>(() => writer.WriteAttribute(name, "1"));
	}

	[VerifyTest]
	[Row("feDropShadow")]
	[Row("feGaussianBlur")]
	public void AFilterPrimitiveOutsideAFilterThrows(string name)
	{
		var writer = new SvgWriter(new PooledBufferWriter(), SvgOutput.Attributes);
		writer.StartElement("svg");

		Throws<ArgumentException>(() => writer.StartElement(name));
	}

	[VerifyTest]
	public void BaselinesAndDyAreFoldedIntoYAndAMarkerIsNotWritten()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.StartElement("marker");
			writer.WriteAttribute("id", "m-end");
			writer.WriteAttribute("refX", "5");
			writer.EndElement();
			writer.StartElement("text");
			writer.WriteAttribute("dominant-baseline", "central");
			writer.WriteAttribute("dy", "1em");
			writer.EndElement();
			writer.EndElement();
		});

		// 1em of the initial 16px, and central's (14 - 3) / 2 of Liberation Sans's rounded ascent and descent.
		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\"><text y=\"21.5\" font-family=\"Liberation Sans\"/></svg>");
	}

	[VerifyTest]
	public void AColourABrowserCannotReadIsDroppedAndTheInheritedOneApplies()
	{
		var svg = SvgDocuments.WriteAttributes(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "m");
			writer.StartElement("g");
			writer.WriteAttribute("fill", "#123456");
			writer.StartElement("circle");
			writer.WriteAttribute("r", "5");
			writer.WriteAttribute("fill", "hsl(240, 100%, NaN%)");
			writer.WriteAttribute("stroke", "hsl(240, 100%, NaN%)");
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"m\"><g fill=\"#123456\"><circle r=\"5\"/></g></svg>");
	}

	[VerifyTest]
	public void ARootWithAWidthAndNoHeightOrViewBoxGetsChromiumsHeight()
	{
		var svg = Mermaid.Default.RenderSvg("info", new RenderOptions { Output = SvgOutput.Attributes });
		var root = XDocument.Parse(svg).Root!;

		((string?)root.Attribute("width")).Should().Be("400");
		((string?)root.Attribute("height")).Should().Be("150");
		Mermaid.Default.RenderSvg("info").Should().NotContain("height=");
	}

	[VerifyTest]
	public void AFlowchartWithClassDefAndLinkStyleHasItsColoursAsAttributes()
	{
		const string Source = "flowchart LR\n  A[Start] --> B[Stop]\n  classDef hot fill:#f96,stroke:#333,stroke-width:4px\n  class A hot\n  linkStyle 0 stroke:#ff3,stroke-width:4px\n";
		var stylesheet = Mermaid.Default.RenderSvg(Source);
		var attributes = Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes });
		var instance = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes }).RenderSvg(Source);

		stylesheet.Should().Contain("<style>");
		attributes.Should().NotContain("<style");
		instance.Should().Be(attributes);
		SvgDocuments.Checked(attributes).Should().Be(attributes);
		var document = XDocument.Parse(attributes);
		var node = document.Descendants().First(e => ((string?)e.Attribute("class"))?.Split(' ').Contains("hot") == true);
		var shape = node.Elements().First(e => e.Name.LocalName is "rect" or "path" or "polygon");
		Effective(shape, "fill").Should().Be("#ff9966");
		Effective(shape, "stroke").Should().Be("#333333");
		Effective(shape, "stroke-width").Should().Be("4");
		var edge = document.Descendants().Single(e => e.Name.LocalName == "path" && ((string?)e.Attribute("data-edge")) == "true");
		Effective(edge, "stroke").Should().Be("#ffff33");
		Effective(edge, "stroke-width").Should().Be("4");
	}

	[VerifyTest]
	public void TheStylesheetOutputIsTheDefault()
	{
		MermaidOptions.Default.Output.Should().Be(SvgOutput.Stylesheet);
		new RenderOptions().Output.Should().BeNull();
		SvgOutput.Attributes.ToString().Should().Be("Attributes");
		const string Source = "flowchart LR\n  A --> B\n";
		Mermaid.Default.RenderSvg(Source).Should().Be(Mermaid.Default.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Stylesheet }));
	}

	private static IEnumerable<CascadeCase> ReadCases()
	{
		CascadeCase? current = null;
		foreach (var line in File.ReadLines(Path.Combine(CascadeFolder, "cases.txt")))
		{
			if (line.StartsWith("case ", StringComparison.Ordinal))
			{
				if (current is not null)
				{
					yield return current;
				}

				current = new CascadeCase(line[5..].Trim(), [], "");
			}
			else if (line.StartsWith("rule ", StringComparison.Ordinal))
			{
				var colon = line.IndexOf(": ", StringComparison.Ordinal);
				var selectors = line[5..colon].Split(',').Select(s => s.Trim() == "&" ? CssSelector.Root : CssSelector.Parse(s.Trim())).ToList();
				var declarations = line[(colon + 2)..].Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(Declaration).ToArray();
				current!.Rules.Add(new CssStyleRule(selectors, declarations));
			}
			else if (line.StartsWith("svg ", StringComparison.Ordinal))
			{
				current = current! with { Markup = line[4..] };
			}
		}

		if (current is not null)
		{
			yield return current;
		}
	}

	private static CssDeclaration? Declaration(string text)
	{
		var colon = text.IndexOf(':', StringComparison.Ordinal);
		var property = text[..colon].Trim();
		var value = text[(colon + 1)..].Trim();
		var important = value.EndsWith("!important", StringComparison.Ordinal);
		value = important ? value[..^"!important".Length].Trim() : value;
		var declaration = value.StartsWith("url(#c", StringComparison.Ordinal)
			? CssDeclaration.WithReference(property, "", value[6..^1], "")
			: CssDeclaration.FromTheme(property, value, important);
		return declaration ?? throw new InvalidOperationException($"'{text}' is not a declaration CssDeclaration takes.");
	}

	private static string Render(CascadeCase c) => SvgDocuments.WriteAttributes(writer =>
	{
		writer.StartElement("svg");
		writer.WriteAttribute("id", "c");
		writer.WriteAttribute("viewBox", "0 0 100 100");
		writer.WriteStyle(c.Rules);
		foreach (var node in XElement.Parse("<svg>" + c.Markup + "</svg>").Nodes())
		{
			Replay(writer, node);
		}

		writer.EndElement();
	});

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

	// The value a viewer without CSS takes for the property: the element's attribute, an ancestor's for an inherited
	// property, or the initial value.
	private static string Effective(XElement element, string property)
	{
		var inherited = property is not ("opacity" or "display");
		for (var e = element; e is not null; e = inherited ? e.Parent : null)
		{
			if (e.Attribute(property) is { } attribute)
			{
				return attribute.Value;
			}
		}

		return Initial[property];
	}

	private static bool Same(string property, string expected, string actual)
	{
		switch (property)
		{
			case "fill-opacity" or "stroke-opacity" or "stroke-width" or "font-size" or "opacity":
				return Math.Abs(double.Parse(expected, CultureInfo.InvariantCulture) - double.Parse(actual, CultureInfo.InvariantCulture)) < 0.001;
			case "font-weight":
				return expected == (actual switch { "normal" => "400", "bold" => "700", _ => actual });
			case "stroke-dasharray":
				var bar = expected.IndexOf('|', StringComparison.Ordinal);
				var dashes = expected[..bar] == "none" ? null : expected[..bar].Split(',').Select(d => double.Parse(d, CultureInfo.InvariantCulture)).ToArray();
				if (dashes is { Length: > 0 } && dashes.Length % 2 == 1)
				{
					dashes = [.. dashes, .. dashes];
				}

				return AttributeStyles.FoldDashes(dashes, double.Parse(expected[(bar + 1)..], CultureInfo.InvariantCulture)) == actual;
			case "display":
				return expected == (actual == "none" ? "none" : "inline");
			default:
				return expected == actual;
		}
	}
}
