using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Looks;

public class StmLookTests
{
	/// <summary>The contrast WCAG 2.2 AA asks of body text.</summary>
	private const double BodyTextContrast = 4.5;

	private static readonly string[] Names = ["calm", "calm-dark", "paper", "paper-dark", "soft", "soft-dark", "lift", "studio", "midnight", "neon"];

	private static readonly string[] DarkNames = ["calm-dark", "paper-dark", "soft-dark", "midnight", "neon"];

	/// <summary>The light looks of the families that have a light and a dark look.</summary>
	private static readonly StmLook[] Families = [StmLook.Calm, StmLook.Paper, StmLook.Soft];

	/// <summary>The text colour and the fill it is drawn on, by their theme variables.</summary>
	private static readonly (string Text, string Fill)[] TextOnFill =
	[
		("nodeTextColor", "mainBkg"),
		("textColor", "background"),
		("textColor", "edgeLabelBackground"),
		("titleColor", "clusterBkg"),
		("noteTextColor", "noteBkgColor"),
		("actorTextColor", "actorBkg"),
		("signalTextColor", "background"),
		("labelTextColor", "labelBoxBkgColor"),
		("loopTextColor", "background"),
		("stateLabelColor", "stateBkg"),
		("transitionLabelColor", "background"),
		("classText", "mainBkg"),
		("nodeTextColor", "attributeBackgroundColorOdd"),
		("nodeTextColor", "attributeBackgroundColorEven"),
		("requirementTextColor", "requirementBackground"),
		("relationLabelColor", "relationLabelBackground"),
	];

	private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

	private static readonly Mermaid Attributes = new(new MermaidOptions { Output = SvgOutput.Attributes });

	[VerifyTest]
	public void EveryMermaidKnowsTheLooksByName()
	{
		StmLook.All.Select(l => l.Name).Should().Equal(Names);
		Mermaid.CoreLooks.Take(2).Should().Equal([StmDefaultLook.Instance, MermaidJsLook.Default]);
		Mermaid.CoreLooks.Skip(2).Should().Equal(StmLook.All);
		foreach (var look in StmLook.All)
		{
			look.Dark.Should().Be(DarkNames.Contains(look.Name), $"{look.Name} is dark: {look.Dark}");
			look.Design.Name.Should().Be(look.Name, look.Name);
			var named = new Mermaid(new MermaidOptions { Look = look.Name }).RenderSvg(LookSpread.SemanticClasses);
			var perRender = Mermaid.Default.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = look.Name });
			named.Should().Be(perRender);
			named.Should().NotBe(Mermaid.Default.RenderSvg(LookSpread.SemanticClasses), $"{look.Name} draws as the mermaid.js look");
		}
	}

	[VerifyTest]
	public void EachFamilyDiffersInPaletteStrokeCornersAndSpacing()
	{
		var families = Families;
		static string Palette(IDiagramLook look) =>
			string.Join(',', new[] { "mainBkg", "nodeBorder", "lineColor", "background" }.Select(v => Variable(look, v)));
		var fills = StmLook.All.Select(Palette).Append(Palette(MermaidJsLook.Default)).ToArray();
		var strokes = families.Select(l => Variable(l, "strokeWidth")).Append(Variable(MermaidJsLook.Default, "strokeWidth")).ToArray();
		var corners = families.Select(l => l.Options.CornerRadius).Append(null).ToArray();
		var spacings = families.Select(l => l.Options.LayeredSpacing).Append(1).ToArray();
		var heights = families.Select(l => ViewBox(Render(l, Spread("flowchart/mermaider-rfc-build-flow"))).Height).ToArray();

		fills.Distinct().Count().Should().Be(fills.Length, $"{string.Join(' ', fills)}");
		strokes.Distinct().Count().Should().Be(strokes.Length, $"{string.Join(' ', strokes)}");
		corners.Distinct().Count().Should().Be(corners.Length, $"{string.Join(' ', corners)}");
		spacings.Distinct().Count().Should().Be(spacings.Length, $"{string.Join(' ', spacings)}");
		heights.Distinct().Count().Should().Be(heights.Length, $"{string.Join(' ', heights)}");
	}

	[VerifyTest]
	public void ADarkLookSharesItsFamilysShapesOnADarkBackground()
	{
		foreach (var light in Families)
		{
			var dark = StmLook.All.Single(l => l.Name == light.Name + "-dark");
			dark.Options.Should().Be(light.Options);
			Variable(dark, "strokeWidth").Should().Be(Variable(light, "strokeWidth"));
		}

		foreach (var look in StmLook.All)
		{
			(look.Dark ? Luminance(look.Background) < 0.05 : Luminance(look.Background) > 0.9).Should().BeTrue(look.Name);
			Variable(look, "background").Should().Be(look.Background, look.Name);
			Variable(look, "darkMode").Should().Be(look.Dark ? "true" : "false", look.Name);
		}
	}

	[VerifyTest]
	public void TextIsReadableAtWcagAa()
	{
		var problems = new List<string>();
		foreach (var look in StmLook.All)
		{
			foreach (var (text, fill) in TextOnFill)
			{
				Check(look.Name, text, Variable(look, text), fill, Variable(look, fill));
			}

			var nodeText = Variable(look, "nodeTextColor");
			foreach (var lookClass in look.Classes)
			{
				Check(look.Name, "nodeTextColor", nodeText, lookClass.Name, Declaration(lookClass, "fill"));
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		void Check(string look, string textName, string text, string fillName, string fill)
		{
			var contrast = Contrast(text, fill);
			if (contrast < BodyTextContrast)
			{
				problems.Add(string.Create(CultureInfo.InvariantCulture, $"{look}: {textName} {text} on {fillName} {fill} is {contrast:0.00} to 1"));
			}
		}
	}

	[VerifyTest]
	public void TheSemanticClassesAreToldApartByMoreThanHueInEveryLook()
	{
		foreach (var look in StmLook.All)
		{
			var svg = XDocument.Parse(SvgDocuments.Checked(Render(look, LookSpread.SemanticClasses)));
			var shapes = LookSpread.SemanticNodes.ToDictionary(n => n.Node, n => Shape(svg, n.Node));
			var classed = LookSpread.SemanticNodes.Where(n => n.Class is not null).Select(n => shapes[n.Node]).ToArray();
			var fills = classed.Select(s => s.Fill).ToArray();
			var cues = classed.Select(s => (s.Width, s.Dash)).ToArray();
			var plain = shapes["merged"];

			// lift's active node has the plain node's white fill, and its outline and glow tell it apart.
			fills.Distinct().Count().Should().Be(fills.Length, $"{look.Name}: {string.Join(' ', fills)}");
			classed.All(s => s.Fill != plain.Fill || s.Stroke != plain.Stroke).Should().BeTrue($"{look.Name}: a class draws as a plain node");
			cues.Distinct().Count().Should().Be(cues.Length, $"{look.Name}: {string.Join(' ', cues)}");
			NotNull(shapes["wait"].Dash);
			shapes["code"].Width.Should().BeGreaterThan(shapes["review"].Width, $"{look.Name}");
			foreach (var (node, lookClass) in LookSpread.SemanticNodes.Where(n => n.Class is not null))
			{
				var expected = look.Classes.Single(c => c.Name == lookClass);
				shapes[node].Fill.Should().Be(Declaration(expected, "fill"), $"{look.Name} {node}");
				shapes[node].Stroke.Should().Be(Declaration(expected, "stroke"), $"{look.Name} {node}");
			}
		}
	}

	[VerifyTest]
	public void AClassDefWinsOverTheLooksClass()
	{
		var svg = XDocument.Parse(SvgDocuments.Checked(Render(StmLook.Calm, LookSpread.SemanticClasses + "  classDef done fill:#ff0000\n")));

		Shape(svg, "plan").Fill.Should().Be("#ff0000");
		Shape(svg, "code").Fill.Should().Be(Declaration(StmLook.Calm.Classes.Single(c => c.Name == "active"), "fill"));
	}

	[VerifyTest]
	public void EachLookTurnsOnTheLabelOptionsAndRoundsSquareOutlines()
	{
		foreach (var look in StmLook.All)
		{
			look.Options.OpaqueEdgeLabels.Should().BeTrue();
			look.Options.SeparateEdgeLabels.Should().BeTrue();
			var radius = look.Options.CornerRadius!.Value.ToString(CultureInfo.InvariantCulture);
			var flowchart = XDocument.Parse(Render(look, LookSpread.SemanticClasses));
			var sequence = XDocument.Parse(Render(look, Spread("sequence/mermaider-sequence-full")));
			var rects = flowchart.Descendants(Svg + "rect").ToArray();
			var actors = sequence.Descendants(Svg + "rect").Where(r => ((string?)r.Attribute("class"))?.Contains("actor-top", StringComparison.Ordinal) == true).ToArray();
			var notes = sequence.Descendants(Svg + "rect").Where(r => (string?)r.Attribute("class") == "note").ToArray();

			flowchart.Descendants(Svg + "path").Count(p => (string?)p.Attribute("class") == "labelTag").Should().Be(3, look.Name);
			rects.Where(r => (string?)r.Attribute("class") == "basic label-container").All(r => (string?)r.Attribute("rx") == radius).Should().BeTrue(look.Name);
			rects.Count(r => r.Parent?.Attribute("class")?.Value.Contains("cluster", StringComparison.Ordinal) == true && (string?)r.Attribute("rx") == radius).Should().Be(1, look.Name);
			actors.Should().HaveCount(3, look.Name);
			actors.All(r => (string?)r.Attribute("rx") == radius).Should().BeTrue(look.Name);
			notes.Should().HaveCount(2, look.Name);
			notes.All(r => (string?)r.Attribute("rx") == radius).Should().BeTrue(look.Name);
		}
	}

	[VerifyTest]
	public void NoLookDrawsAFilterOrAGradientButItsSheen()
	{
		var problems = new List<string>();
		foreach (var look in StmLook.All)
		{
			foreach (var (name, source) in LookSpread.Cases(Repository.Resolve("corpus")))
			{
				var svg = Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look.Name });
				var document = XDocument.Parse(svg);
				var gradients = document.Descendants().Where(e => e.Name.LocalName.EndsWith("Gradient", StringComparison.Ordinal)).Select(e => (string?)e.Attribute("id")).ToArray();
				string[] sheen = look.Options.Sheen is null ? [] : ["mermaid-stm-sheen"];
				if (document.Descendants().Any(e => e.Attribute("filter") is not null || e.Name.LocalName == "filter")
					|| !gradients.SequenceEqual(sheen)
					|| svg.Contains("url(#mermaid-gradient", StringComparison.Ordinal))
				{
					problems.Add($"{look.Name} {name}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ALooksSiteConfigAndFrontMatterStillOverrideIt()
	{
		var forest = Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = "calm", SiteConfig = TestLook.Mapping(("theme", MermaidValue.FromString("forest"))) });

		forest.Config.Theme.Should().Be("forest");
		Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = "calm" }).Config.Theme.Should().Be("calm");
	}

	private static string Render(IDiagramLook look, string source) =>
		Attributes.RenderSvg(source, new RenderOptions { Look = look.Name });

	private static string Spread(string name) => LookSpread.Cases(Repository.Resolve("corpus")).Single(c => c.Name == name).Source;

	private static string Variable(IDiagramLook look, string name)
	{
		var value = Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = look.Name }).Config.ThemeVariables![name]!;
		return value.Kind switch
		{
			MermaidValueKind.Number => value.Number.ToString(CultureInfo.InvariantCulture),
			MermaidValueKind.Boolean => value.Boolean ? "true" : "false",
			_ => value.String,
		};
	}

	private static string Declaration(LookClass lookClass, string property) =>
		lookClass.Styles.Single(s => s.StartsWith(property + ":", StringComparison.Ordinal))[(property.Length + 1)..];

	private static (double Width, double Height) ViewBox(string svg)
	{
		var parts = ((string)XDocument.Parse(svg).Root!.Attribute("viewBox")!).Split(' ');
		return (double.Parse(parts[2], CultureInfo.InvariantCulture), double.Parse(parts[3], CultureInfo.InvariantCulture));
	}

	/// <summary>The outline of the node <paramref name="id"/> in the attribute output, as the writer resolved its styles.</summary>
	private static (string Fill, string Stroke, double Width, string? Dash) Shape(XDocument svg, string id)
	{
		var node = svg.Descendants(Svg + "g").Single(g => (string?)g.Attribute("data-id") == id && ((string?)g.Attribute("class"))?.StartsWith("node", StringComparison.Ordinal) == true);
		var shape = node.Elements().First(e => e.Name.LocalName is "rect" or "circle" or "path" or "polygon");
		return (
			(string)shape.Attribute("fill")!,
			(string)shape.Attribute("stroke")!,
			double.Parse((string)shape.Attribute("stroke-width")!, CultureInfo.InvariantCulture),
			(string?)shape.Attribute("stroke-dasharray") is { } dash and not "0" ? dash : null);
	}

	private static double Contrast(string a, string b)
	{
		var (la, lb) = (Luminance(a), Luminance(b));
		return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
	}

	/// <summary>The relative luminance WCAG 2.2 defines, of an opaque colour.</summary>
	private static double Luminance(string color)
	{
		(Khroma.TryRgba(color, out var r, out var g, out var b, out var a) && a >= 1).Should().BeTrue($"{color} is not an opaque colour");
		static double Channel(double value)
		{
			var c = value / 255;
			return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
		}

		return (0.2126 * Channel(r)) + (0.7152 * Channel(g)) + (0.0722 * Channel(b));
	}
}
