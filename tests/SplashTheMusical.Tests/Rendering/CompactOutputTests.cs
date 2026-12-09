using System.Buffers;
using System.Text;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Looks;

namespace SplashTheMusical.Tests.Rendering;

/// <summary>
/// <see cref="LookOptions.CompactOutput"/>: the numbers, class names, definitions and empty groups it writes or leaves
/// out, the bytes the style cache gives a render with and without it, and its saving on the large benchmark flowchart.
/// mise run same-picture-compact holds every corpus case to the same picture.
/// </summary>
public class CompactOutputTests
{
	private static readonly Mermaid Compact = new(new MermaidOptions { Look = CompactLook.LookName }, looks: [CompactLook.Instance]);

	private static readonly Mermaid CompactAttributes = new(
		new MermaidOptions { Look = CompactLook.LookName, Output = SvgOutput.Attributes },
		looks: [CompactLook.Instance]);

	private const string Flowchart = "flowchart LR\n  A[Start] --> B{Ready?}\n  B -->|yes| C([Done])\n  B -.-> D[(Store)]\n";

	[Test]
	[Arguments("x", "12.3456", "12.35")]
	[Arguments("x", "12", "12")]
	[Arguments("x", "1e-7", "0")]
	[Arguments("y", "17.7344", "17.734")]
	[Arguments("dy", "-0.33333", "-0.333")]
	[Arguments("width", "100%", "100%")]
	[Arguments("height", "33.3333%", "33.33%")]
	[Arguments("d", "M1.23456,2.3456L-0.001,5", "M1.23,2.35L0,5")]
	[Arguments("d", "M1.5-0.001", "M1.5 0")]
	[Arguments("d", "M1.004.5", "M1 0.5")]
	[Arguments("d", "M 0 0 L 10 5 L 0 10 z", "M 0 0 L 10 5 L 0 10 z")]
	[Arguments("d", "M-90.13106857927826 -25.34922284721895 C-38.920022547524425 -26.28087574541569, 12.0937 -26.1, 90.28 -24.65", "M-90.131 -25.349 C-38.92 -26.281, 12.094 -26.1, 90.28 -24.65")]
	[Arguments("points", "0,7 11.4999,14.00001 -0.333,0", "0,7 11.5,14 -0.33,0")]
	[Arguments("transform", "translate(1.23456, 2) rotate(10.123456) scale(0.0234375)", "translate(1.235, 2) rotate(10.123) scale(0.023438)")]
	[Arguments("transform", "translate(45.4375, 146.91653616917955)", "translate(45.438, 146.917)")]
	[Arguments("transform", "scale(0.9130434782608695, -1) translate(-11.5, -7)", "scale(0.913043, -1) translate(-11.5, -7)")]
	[Arguments("viewBox", "4.000000000000028 4 609.4537594580619 1317", "4 4 609.454 1317")]
	[Arguments("viewBox", "3.96875 4.171940743386919 212.5703125 286.2633871671003", "3.969 4.172 212.57 286.263")]
	[Arguments("opacity", "0.123456", "0.123456")]
	[Arguments("font-size", "14.123456", "14.123456")]
	[Arguments("class", " edge-thickness-normal edge-pattern-solid edge-thickness-normal  flowchart-link", "edge-thickness-normal edge-pattern-solid flowchart-link")]
	[Arguments("class", "node default", "node default")]
	public void RewritesTheValuesOfCoordinatesTransformsAndClasses(string name, string value, string written)
	{
		var svg = WriteCompact(writer =>
		{
			writer.StartElement("svg");
			writer.StartElement(name is "d" or "points" ? (name == "d" ? "path" : "polygon") : "rect");
			writer.WriteAttribute(name, value);
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Contain($" {name}=\"{written}\"", svg);
	}

	[Test]
	public void WritesOnlyTheDefinitionsTheDocumentNames()
	{
		var svg = WriteCompact(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "doc");
			writer.StartElement("defs");
			foreach (var id in new[] { "used", "unused" })
			{
				writer.StartElement("marker");
				writer.WriteAttribute("id", id);
				writer.StartElement("path");
				writer.WriteAttribute("d", "M 0 0 L 10 5 L 0 10 z");
				writer.EndElement();
				writer.EndElement();
			}

			writer.StartElement("linearGradient");
			writer.WriteAttribute("id", "fade");
			writer.EndElement();
			writer.StartElement("filter");
			writer.WriteAttribute("id", "shadow");
			writer.EndElement();
			writer.EndElement();
			writer.StartElement("defs");
			writer.StartElement("marker");
			writer.WriteAttribute("id", "other");
			writer.EndElement();
			writer.EndElement();
			writer.StartElement("path");
			writer.WriteAttribute("d", "M0,0L10,0");
			writer.WriteAttribute("fill", "url(#fade)");
			writer.WriteAttribute("marker-end", "url(#used)");
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Contain("<marker id=\"used\"", svg);
		svg.Should().Contain("<linearGradient id=\"fade\"/>", svg);
		svg.Should().NotContain("unused", svg);
		svg.Should().NotContain("shadow", svg);
		svg.Should().NotContain("other", svg);
		svg.Split("<defs>").Should().HaveCount(2, svg);
	}

	[Test]
	public void LeavesOutEmptyGroupsWhoseIdNothingNames()
	{
		var svg = WriteCompact(writer =>
		{
			writer.StartElement("svg");
			writer.StartElement("g");
			writer.EndElement();
			writer.StartElement("g");
			writer.WriteAttribute("class", "clusters");
			writer.StartElement("g");
			writer.WriteAttribute("id", "empty");
			writer.WriteAttribute("transform", "translate(1, 2)");
			writer.EndElement();
			writer.EndElement();
			writer.StartElement("g");
			writer.WriteAttribute("class", "nodes");
			writer.StartElement("text");
			writer.WriteText("A");
			writer.EndElement();
			writer.StartElement("g");
			writer.EndElement();
			writer.EndElement();
			writer.StartElement("g");
			writer.WriteAttribute("class", "labels");
			writer.StartElement("text");
			writer.EndElement();
			writer.EndElement();
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\"><g class=\"nodes\"><text>A</text></g><g class=\"labels\"><text/></g></svg>", svg);
	}

	[Test]
	public void WritesOneDocumentAfterAnother()
	{
		var buffer = new ArrayBufferWriter<byte>();
		var writer = new SvgWriter(buffer, SvgOutput.Stylesheet, compact: true);
		for (var i = 0; i < 2; i++)
		{
			writer.StartElement("svg");
			writer.StartElement("g");
			writer.EndElement();
			writer.StartElement("rect");
			writer.WriteAttribute("x", 1.234);
			writer.EndElement();
			writer.EndElement();
		}

		var svg = Encoding.UTF8.GetString(buffer.WrittenSpan);
		const string Document = "<svg xmlns=\"http://www.w3.org/2000/svg\"><rect x=\"1.23\"/></svg>";
		svg.Should().Be(Document + Document, svg);
	}

	[Test]
	public void TheAttributeOutputDrawsEveryEndOfAMarkerInOneClip()
	{
		var plain = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });
		var compact = CompactAttributes.RenderSvg(Flowchart);

		var ends = Count(plain, "clip-path=\"url(#mermaid-marker-clip-");
		var shared = Values(compact, "clip-path=\"url(#", ')').Distinct().Count();
		ends.Should().Be(3, plain);
		Count(plain, "<clipPath").Should().Be(ends, plain);
		Count(compact, "clip-path=\"url(#mermaid-marker-clip-").Should().Be(ends, compact);
		shared.Should().Be(1, compact);
		Count(compact, "<clipPath").Should().Be(shared, compact);
		SvgDocuments.Checked(compact);
	}

	[Test]
	public void EveryIdTheCompactOutputNamesIsThereAndEveryDefinitionIsNamed()
	{
		foreach (var (name, source) in LookCases.All.Append(("flowchart", Flowchart)).Append(("neo", "---\nconfig:\n  look: neo\n---\n" + Flowchart)))
		{
			var plainSvg = Mermaid.Default.RenderSvg(source);
			var plainIds = Values(plainSvg, " id=\"", '"').ToHashSet(StringComparer.Ordinal);
			foreach (var svg in new[] { Compact.RenderSvg(source), CompactAttributes.RenderSvg(source) })
			{
				SvgDocuments.Checked(svg);
				var ids = Values(svg, " id=\"", '"').ToHashSet(StringComparer.Ordinal);
				var named = Values(svg, "url(#", ')').ToHashSet(StringComparer.Ordinal);

				// The neo look's rules name the drop shadow of the graph diagrams, which a venn diagram, drawn in neo by
				// default, does not define, in mermaid.js's output as in the plain output.
				var missing = named.Where(id => !ids.Contains(id) && (plainIds.Contains(id) || !plainSvg.Contains("url(#" + id + ")", StringComparison.Ordinal)));
				var unnamed = Definitions(svg).Where(id => !named.Contains(id));
				missing.Should().BeEmpty($"{name} names ids it does not have: {string.Join(", ", missing)}");
				unnamed.Should().BeEmpty($"{name} has definitions nothing names: {string.Join(", ", unnamed)}");
				svg.Should().NotContain("<g/>", $"{name} has an empty group");
			}
		}
	}

	[Test]
	public void AFlowchartHasOnlyTheMarkersItsEdgesName()
	{
		var plain = Mermaid.Default.RenderSvg(Flowchart);
		var compact = Compact.RenderSvg(Flowchart);

		var named = Values(compact, "marker-end=\"url(#", ')').Distinct().Count();
		Count(plain, "<marker").Should().Be(12);
		named.Should().Be(1, compact);
		Count(compact, "<marker").Should().Be(named, compact);
		compact.Length.Should().BeLessThan(plain.Length);
	}

	/// <summary>
	/// The style cache keeps one entry for the mermaid.js look and <see cref="CompactLook"/>, which have the same config.
	/// A render with the option takes no bytes the entry keeps for the other's markers, in either order.
	/// </summary>
	[Test]
	public void TheStyleCacheGivesARenderWithTheOptionNoBytesOfOneWithout() =>
		HoldsTheCacheApart("mermaid", CompactLook.LookName, [CompactLook.Instance]);

	/// <summary>
	/// <see cref="StmLook.Calm"/> turns the option on, and a look that is <c>calm</c> with it off shares the cache with it.
	/// Each look's themes are an object of the <see cref="Mermaid"/>'s own, so the two get entries of their own in it.
	/// </summary>
	[Test]
	public void TheStyleCacheGivesAnStmLookNoBytesOfALookWithoutTheOption() =>
		HoldsTheCacheApart(PlainCalm.LookName, StmLook.Calm.Name, [new PlainCalm()]);

	// Renders a flowchart, a sequence diagram and a C4 diagram, whose renderers keep their markers in MermaidStyles, in
	// two looks and both outputs through one cache in both orders, and through RenderOptions.Styles of the other look,
	// and compares each with a render without a cache.
	private static void HoldsTheCacheApart(string plain, string compact, IDiagramLook[] looks)
	{
		string[] sources = [Flowchart, "sequenceDiagram\n  Alice->>Bob: Hi\n  Bob-->>Alice: Yes\n", "C4Context\n  Person(a, \"A\")\n  System(b, \"B\")\n  Rel(a, b, \"Uses\")\n"];
		var fresh = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var look in new[] { plain, compact })
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var alone = new Mermaid(new MermaidOptions { Look = look, Output = output }, looks: looks, styleCache: MermaidStyleCache.None);
				foreach (var source in sources)
				{
					fresh[look + output.PresentationAttributes + source] = alone.RenderSvg(source);
				}
			}
		}

		foreach (var order in new[] { new[] { plain, compact }, [compact, plain] })
		{
			var shared = new Mermaid(new MermaidOptions(), looks: looks);
			foreach (var source in sources)
			{
				foreach (var look in order.Concat(order))
				{
					foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
					{
						var svg = shared.RenderSvg(source, new RenderOptions { Look = look, Output = output });
						svg.Should().Be(fresh[look + output.PresentationAttributes + source], $"{look} {output.PresentationAttributes} after {string.Join(",", order)}:\n{source}");
					}
				}

				var styles = shared.ResolveStyles(shared.Parse(source), new RenderOptions { Look = order[0] });
				var withStyles = shared.RenderSvg(source, new RenderOptions { Look = order[1], Styles = styles });
				withStyles.Should().Be(fresh[order[1] + false + source], $"{order[1]} with the styles of {order[0]}:\n{source}");
			}
		}

		foreach (var source in sources)
		{
			fresh[compact + false + source].Should().NotBe(fresh[plain + false + source], source);
			fresh[compact + false + source].Length.Should().BeLessThan(fresh[plain + false + source].Length, source);
		}
	}

	/// <summary><see cref="StmLook.Calm"/> with <see cref="LookOptions.CompactOutput"/> off.</summary>
	private sealed class PlainCalm : IDiagramLook, ILookRules
	{
		public const string LookName = "calm-plain";

		public string Name => LookName;

		public MermaidValue? ConfigDefaults => StmLook.Calm.ConfigDefaults;

		public SplashTheMusical.Themes.IThemeProvider? Themes => StmLook.Calm.Themes;

		public IReadOnlyList<LookClass> Classes => StmLook.Calm.Classes;

		public LookOptions Options { get; } = StmLook.Calm.Options with { CompactOutput = false };

		public IReadOnlyList<CssRule> TypeRules(string diagramType, SplashTheMusical.Config.MermaidConfig config) => ((ILookRules)StmLook.Calm).TypeRules(diagramType, config);
	}

	/// <summary>
	/// The stylesheet output leaves an empty <c>g</c> out of the document the browser matches the rules against. Only
	/// <c>+</c> and <c>~</c> see an element that draws nothing, because <c>:nth-of-type()</c> counts its own name, so no
	/// rule of a core type may use them.
	/// </summary>
	[Test]
	public void NoRuleOfACoreTypeSeesAnEmptyGroup()
	{
		var problems = new List<string>();
		foreach (var theme in new[] { "base", "dark", "default", "forest", "neo", "neo-dark", "neutral", "redux", "redux-color", "redux-dark", "redux-dark-color" })
		{
			var mermaid = new Mermaid(new MermaidOptions { SiteConfig = TestLook.Mapping(("theme", MermaidValue.FromString(theme))) });
			foreach (var module in Mermaid.CoreModules)
			{
				var config = mermaid.ResolveStyles(module.DiagramType).Config;
				var rules = MermaidStylesheet.Build(config, (module as SplashTheMusical.Diagrams.IDiagramStyles)?.StyleRules(config) ?? [], []);
				foreach (var selector in rules.OfType<CssStyleRule>().SelectMany(r => r.Selectors))
				{
					var outside = string.Concat(selector.Text.Split('(').Select(part => part[(part.IndexOf(')', StringComparison.Ordinal) + 1)..]));
					if (outside.AsSpan().ContainsAny('+', '~'))
					{
						problems.Add($"{theme} {module.DiagramType}: {selector.Text}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[Test]
	public void TheLargeBenchmarkFlowchartIsAtLeast15PercentSmallerInBothOutputs()
	{
		var source = BenchmarkSet.Find("flowchart-large").Source;
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var plain = Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output }).Length;
			var compact = Compact.RenderSvg(source, new RenderOptions { Output = output }).Length;
			(compact <= plain * 0.85).Should().BeTrue($"{(output.PresentationAttributes ? "attributes" : "stylesheet")}: {compact} of {plain}");
		}
	}

	private static string WriteCompact(Action<SvgWriter> write)
	{
		var buffer = new ArrayBufferWriter<byte>();
		var writer = new SvgWriter(buffer, SvgOutput.Stylesheet, compact: true);
		write(writer);
		writer.IsComplete.Should().BeTrue();
		return SvgDocuments.Checked(Encoding.UTF8.GetString(buffer.WrittenSpan));
	}

	private static int Count(string text, string part) => text.Split(part).Length - 1;

	private static IEnumerable<string> Values(string svg, string start, char end)
	{
		for (var at = svg.IndexOf(start, StringComparison.Ordinal); at >= 0; at = svg.IndexOf(start, at + 1, StringComparison.Ordinal))
		{
			var from = at + start.Length;
			yield return svg[from..svg.IndexOf(end, from)];
		}
	}

	// The ids of the marker, filter, gradient, clipPath and mask elements.
	private static IEnumerable<string> Definitions(string svg)
	{
		foreach (var element in new[] { "<marker", "<filter", "<linearGradient", "<radialGradient", "<clipPath", "<mask" })
		{
			foreach (var tag in Values(svg, element + " ", '>'))
			{
				var at = tag.IndexOf("id=\"", StringComparison.Ordinal);
				if (at >= 0)
				{
					yield return tag[(at + 4)..tag.IndexOf('"', at + 4)];
				}
			}
		}
	}
}
