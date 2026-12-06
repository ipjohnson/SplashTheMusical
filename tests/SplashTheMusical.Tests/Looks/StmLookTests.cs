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

	[Test]
	public void EveryMermaidKnowsTheLooksByName()
	{
		Verify(() => StmLook.All.Select(l => l.Name).SequenceEqual(Names));
		Verify(() => Mermaid.CoreLooks[0] == MermaidJsLook.Default);
		Verify(() => Mermaid.CoreLooks.Skip(1).SequenceEqual(StmLook.All));
		foreach (var look in StmLook.All)
		{
			Verify(look.Dark == DarkNames.Contains(look.Name), $"{look.Name} is dark: {look.Dark}");
			Verify(look.Design.Name == look.Name, look.Name);
			var named = new Mermaid(new MermaidOptions { Look = look.Name }).RenderSvg(LookSpread.SemanticClasses);
			var perRender = Mermaid.Default.RenderSvg(LookSpread.SemanticClasses, new RenderOptions { Look = look.Name });
			Verify(() => named == perRender);
			Verify(named != Mermaid.Default.RenderSvg(LookSpread.SemanticClasses), $"{look.Name} draws as the mermaid.js look");
		}
	}

	[Test]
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

		Verify(() => fills.Distinct().Count() == fills.Length, $"{string.Join(' ', fills)}");
		Verify(() => strokes.Distinct().Count() == strokes.Length, $"{string.Join(' ', strokes)}");
		Verify(() => corners.Distinct().Count() == corners.Length, $"{string.Join(' ', corners)}");
		Verify(() => spacings.Distinct().Count() == spacings.Length, $"{string.Join(' ', spacings)}");
		Verify(() => heights.Distinct().Count() == heights.Length, $"{string.Join(' ', heights)}");
	}

	[Test]
	public void ADarkLookSharesItsFamilysShapesOnADarkBackground()
	{
		foreach (var light in Families)
		{
			var dark = StmLook.All.Single(l => l.Name == light.Name + "-dark");
			Verify(() => dark.Options == light.Options);
			Verify(() => Variable(dark, "strokeWidth") == Variable(light, "strokeWidth"));
		}

		foreach (var look in StmLook.All)
		{
			Verify(look.Dark ? Luminance(look.Background) < 0.05 : Luminance(look.Background) > 0.9, look.Name);
			Verify(Variable(look, "background") == look.Background, look.Name);
			Verify(Variable(look, "darkMode") == (look.Dark ? "true" : "false"), look.Name);
		}
	}

	[Test]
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

		Verify(problems.Count == 0, $"{string.Join('\n', problems)}");

		void Check(string look, string textName, string text, string fillName, string fill)
		{
			var contrast = Contrast(text, fill);
			if (contrast < BodyTextContrast)
			{
				problems.Add(string.Create(CultureInfo.InvariantCulture, $"{look}: {textName} {text} on {fillName} {fill} is {contrast:0.00} to 1"));
			}
		}
	}

	[Test]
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
			Verify(() => fills.Distinct().Count() == fills.Length, $"{look.Name}: {string.Join(' ', fills)}");
			Verify(classed.All(s => s.Fill != plain.Fill || s.Stroke != plain.Stroke), $"{look.Name}: a class draws as a plain node");
			Verify(() => cues.Distinct().Count() == cues.Length, $"{look.Name}: {string.Join(' ', cues)}");
			Verify(() => shapes["wait"].Dash != null && shapes["code"].Width > shapes["review"].Width, $"{look.Name}");
			foreach (var (node, lookClass) in LookSpread.SemanticNodes.Where(n => n.Class is not null))
			{
				var expected = look.Classes.Single(c => c.Name == lookClass);
				Verify(() => shapes[node].Fill == Declaration(expected, "fill") && shapes[node].Stroke == Declaration(expected, "stroke"), $"{look.Name} {node}");
			}
		}
	}

	[Test]
	public void AClassDefWinsOverTheLooksClass()
	{
		var svg = XDocument.Parse(SvgDocuments.Checked(Render(StmLook.Calm, LookSpread.SemanticClasses + "  classDef done fill:#ff0000\n")));

		Verify(() => Shape(svg, "plan").Fill == "#ff0000");
		Verify(() => Shape(svg, "code").Fill == Declaration(StmLook.Calm.Classes.Single(c => c.Name == "active"), "fill"));
	}

	[Test]
	public void EachLookTurnsOnTheLabelOptionsAndRoundsSquareOutlines()
	{
		foreach (var look in StmLook.All)
		{
			Verify(() => look.Options.OpaqueEdgeLabels && look.Options.SeparateEdgeLabels);
			var radius = look.Options.CornerRadius!.Value.ToString(CultureInfo.InvariantCulture);
			var flowchart = XDocument.Parse(Render(look, LookSpread.SemanticClasses));
			var sequence = XDocument.Parse(Render(look, Spread("sequence/mermaider-sequence-full")));
			var rects = flowchart.Descendants(Svg + "rect").ToArray();
			var actors = sequence.Descendants(Svg + "rect").Where(r => ((string?)r.Attribute("class"))?.Contains("actor-top", StringComparison.Ordinal) == true).ToArray();
			var notes = sequence.Descendants(Svg + "rect").Where(r => (string?)r.Attribute("class") == "note").ToArray();

			Verify(() => flowchart.Descendants(Svg + "path").Count(p => (string?)p.Attribute("class") == "labelBkg") == 3, look.Name);
			Verify(() => rects.Where(r => (string?)r.Attribute("class") == "basic label-container").All(r => (string?)r.Attribute("rx") == radius), look.Name);
			Verify(() => rects.Count(r => r.Parent?.Attribute("class")?.Value.Contains("cluster", StringComparison.Ordinal) == true && (string?)r.Attribute("rx") == radius) == 1, look.Name);
			Verify(() => actors.Length == 3 && actors.All(r => (string?)r.Attribute("rx") == radius), look.Name);
			Verify(() => notes.Length == 2 && notes.All(r => (string?)r.Attribute("rx") == radius), look.Name);
		}
	}

	[Test]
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

		Verify(problems.Count == 0, $"{string.Join('\n', problems)}");
	}

	[Test]
	public void ALooksSiteConfigAndFrontMatterStillOverrideIt()
	{
		var forest = Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = "calm", SiteConfig = TestLook.Mapping(("theme", MermaidValue.FromString("forest"))) });

		Verify(() => forest.Config.Theme == "forest");
		Verify(() => Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = "calm" }).Config.Theme == "calm");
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
		Verify(Khroma.TryRgba(color, out var r, out var g, out var b, out var a) && a >= 1, $"{color} is not an opaque colour");
		static double Channel(double value)
		{
			var c = value / 255;
			return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
		}

		return (0.2126 * Channel(r)) + (0.7152 * Channel(g)) + (0.0722 * Channel(b));
	}
}
