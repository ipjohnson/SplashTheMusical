using System.Globalization;
using System.Text.RegularExpressions;
using SplashTheMusical.Looks;
using SplashTheMusical.Mockups;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>A mockup in every look: the look's custom properties, the class <c>dark</c>, and the strokes of <c>handDrawn</c>, in both outputs.</summary>
public class MockupLookTests
{
	private const string Screen = """
		mockup
		canvas: { width: 420 }
		style: |
		  .board { padding: 16px; gap: 12px }
		  .brand { color: #8e24aa }
		  :root.dark .night { color: #ff6600 }
		body:
		  - .toolbar:
		      - h3: Plans
		      - .spacer:
		      - button.primary: New plan
		  - .board:
		      - .card:
		          - p: Draft the plan
		          - p.muted: Muted
		          - p.brand: Literal
		          - p.night: Night
		      - table:
		          - tr:
		              - th: Plan
		              - th: Steps
		          - tr:
		              - td: Ship
		              - td: 12
		      - img: { alt: Preview }
		      - hr:
		""";

	private const string HandDrawn = "---\nconfig:\n  look: handDrawn\n---\n";

	private static readonly ColorSchemeLook[] Schemes = [ColorSchemeLook.BuiltIn[0], ColorSchemeLook.BuiltIn[7], new("two-colours", new ColorScheme("#fdfcf8", "#2b2b2b"))];

	private static readonly Mermaid Stm = new(modules: [Mockup.Module], looks: [TestLook.Instance, .. Schemes]);

	private static readonly Mermaid StmAttributes = new(new MermaidOptions { Output = SvgOutput.Attributes }, [Mockup.Module], looks: [TestLook.Instance, .. Schemes]);

	public static IEnumerable<string> Looks() => [.. StmLook.All.Select(look => look.Name), .. Schemes.Select(look => look.Name)];

	[VerifyTest]
	[RowSource(nameof(Looks))]
	public void EachLookPaintsTheCanvasWithItsBackgroundTextAndAccent(string look)
	{
		var (background, text, accent) = Expected(look);
		foreach (var svg in Both(Screen, look))
		{
			Paint(svg, "fill", background).Should().BeTrue($"{look} lacks its background {background}");
			Paint(svg, "fill", accent).Should().BeTrue($"{look} lacks its accent {accent} on the primary button");
			TextFill(svg, "Draft the plan").Should().Be(text, look);
			svg.Should().NotBe(Both(Screen, "mermaid")[0], look);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Looks))]
	public void ALiteralColourIsDrawnAsWrittenInEveryLook(string look)
	{
		foreach (var svg in Both(Screen, look))
		{
			TextFill(svg, "Literal").Should().Be("#8e24aa", look);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Looks))]
	public void ADarkLookPutsTheClassDarkOnTheCanvas(string look)
	{
		var dark = look == ColorSchemeLook.BuiltIn[7].Name || StmLook.All.Any(l => l.Name == look && l.Dark);
		foreach (var svg in Both(Screen, look))
		{
			(TextFill(svg, "Night") == "#ff6600").Should().Be(dark, look);
		}
	}

	[VerifyTest]
	public void TheLooksCornerRadiusIsTheCanvasRadius()
	{
		foreach (var look in StmLook.All)
		{
			var svg = Stm.RenderSvg("mockup\nbody:\n  - .card: A card\n", new RenderOptions { Look = look.Name });
			var radius = look.Options.CornerRadius!.Value.ToString(CultureInfo.InvariantCulture);
			svg.Should().Contain($" rx=\"{radius}\" ry=\"{radius}\"", look.Name);
		}
	}

	[VerifyTest]
	public void AHostsLookFromATheme()
	{
		var outputs = Both(Screen, TestLook.LookName);
		foreach (var svg in outputs)
		{
			Paint(svg, "fill", TestLook.PrimaryColor).Should().BeTrue("the card's --surface is the theme's node fill");
			Paint(svg, "stroke", TestLook.PrimaryBorderColor).Should().BeTrue("--border is the theme's node outline");
		}

		// TestLook's font, Georgia, is not one STM measures, so the canvas keeps the preset's.
		outputs[0].Should().Contain("font-family=\"sans-serif\"");
	}

	[VerifyTest]
	public void AHostsLookFromADesign()
	{
		var design = StmLook.Calm.Design with { Name = "brand", Palette = StmLook.Calm.Design.Palette with { Background = "#fff7e6" } };
		var svg = Stm.RenderSvg(Screen, new RenderOptions { DiagramLook = design.ToLook() });

		Paint(svg, "fill", "#fff7e6").Should().BeTrue(svg);
	}

	[VerifyTest]
	public void ASourcesRootRuleWinsOverTheLook()
	{
		var svg = Stm.RenderSvg("mockup\nstyle: |\n  :root { --accent: #00aa55 }\nbody:\n  - button.primary: Go\n", new RenderOptions { Look = "calm" });

		Paint(svg, "fill", "#00aa55").Should().BeTrue(svg);
	}

	[VerifyTest]
	public void TheLooksFontIsTheFirstFamilyItNamesThatStmMeasures()
	{
		var site = TestLook.Mapping(("fontFamily", MermaidValue.FromString("\"Trebuchet MS\", Arimo, sans-serif")));
		var svg = Stm.RenderSvg("mockup\nbody:\n  - p: Text\n", new RenderOptions { Look = "calm", SiteConfig = site });

		svg.Should().Contain("font-family=\"Arimo\"");
		MockupLook.Measured("\"trebuchet ms\", verdana, arial, sans-serif;").Should().Be("arial");
		MockupLook.Measured("Georgia, serif").Should().BeNull();
		MockupLook.Measured("'Fira Code', monospace").Should().Be("monospace");
		MockupLook.Measured(null).Should().BeNull();
	}

	[VerifyTest]
	[Row("default")]
	[Row("forest")]
	[Row("dark")]
	public void MermaidsThemesKeepThePresetsColours(string theme)
	{
		var svg = Stm.RenderSvg($"---\nconfig:\n  theme: {theme}\n---\n{Screen}");
		var greys = MockupPresets.Variables(MockupPresets.Default, theme == "dark");

		Paint(svg, "fill", greys["--bg"]).Should().BeTrue(theme);
		Paint(svg, "fill", greys["--accent"]).Should().BeTrue(theme);
	}

	[VerifyTest]
	[RowSource(nameof(Looks))]
	public void TheHandDrawnLookSketchesEachBorderAndLine(string look)
	{
		foreach (var (plain, sketched) in Both(Screen, look).Zip(Both(HandDrawn + Screen, look)))
		{
			plain.Should().Contain("<line", look);
			sketched.Should().NotContain("<line", look);
			Count(sketched, "<path d=\"M").Should().BeGreaterThan(Count(plain, "<path d=\"M") + 8, look);
			Regex.Matches(sketched, "<path d=\"M[^\"]*[Cc]").Count.Should().BeGreaterThan(8, look);
			Texts(sketched).Should().Be(Texts(plain), $"{look} moves a text");
			SvgDocuments.Checked(Stm.RenderSvg(HandDrawn + Screen, new RenderOptions { Look = look }));
		}
	}

	[VerifyTest]
	public void TheHandDrawnSeedGivesTheSameStrokesAndAnotherSeedOthers()
	{
		var first = Stm.RenderSvg(HandDrawn + Screen);
		var again = Stm.RenderSvg(HandDrawn + Screen);
		var other = Stm.RenderSvg("---\nconfig:\n  look: handDrawn\n  handDrawnSeed: 7\n---\n" + Screen);

		again.Should().Be(first);
		other.Should().NotBe(first);
	}

	[VerifyTest]
	public void TheLightDetailTheDefaultWritesShorterStrokesThanTheHeavy()
	{
		var heavyLook = new Mermaid(new MermaidOptions { Look = "heavy" }, [Mockup.Module], looks: [new DetailLook()]);
		var light = Stm.RenderSvg(HandDrawn + Screen);
		var heavy = heavyLook.RenderSvg(HandDrawn + Screen);

		light.Length.Should().BeLessThan(heavy.Length * 2 / 3);
		Regex.IsMatch(light, @"<path d=""[^""]*\d\.\d{3}").Should().BeFalse(light);
		Regex.IsMatch(heavy, @"<path d=""[^""]*\d\.\d{3}").Should().BeTrue();
		Texts(light).Should().Be(Texts(heavy));
	}

	[VerifyTest]
	public void TheLookCaseDrawsInTheTestLookInBothOutputs()
	{
		foreach (var svg in Both(LookCases.Mockup, TestLook.LookName))
		{
			svg.Should().Contain(">New plan<");
			Paint(svg, "fill", TestLook.PrimaryColor).Should().BeTrue();
		}

		SvgDocuments.Checked(Stm.RenderSvg(LookCases.Mockup, new RenderOptions { Look = TestLook.LookName }));
	}

	/// <summary>The stylesheet output and the attribute output of a source in a look, the attribute output without a stylesheet.</summary>
	private static string[] Both(string source, string look)
	{
		var options = new RenderOptions { Look = look };
		var attributes = StmAttributes.RenderSvg(source, options);
		attributes.Should().NotContain("<style");
		return [Stm.RenderSvg(source, options), attributes];
	}

	/// <summary>The look's background and accent, and the text colour readable on its background and node fill.</summary>
	private static (string Background, string Text, string Accent) Expected(string look)
	{
		var resolved = Stm.ResolveStyles("mockup", new RenderOptions { Look = look }).Config.ThemeVariables!;
		var background = SchemeColor.FromKhroma(resolved["background"]!.String);
		var node = SchemeColor.FromKhroma(resolved["mainBkg"]!.String);
		var text = SchemeColor.Readable(SchemeColor.FromKhroma(resolved["textColor"]!.String), [background, node]);
		var given = (IDiagramLook?)StmLook.All.FirstOrDefault(l => l.Name == look) ?? Schemes.First(l => l.Name == look);
		var accent = SplashTheMusical.Animations.AnimationRoles.From(resolved, given)[SplashTheMusical.Animations.AnimationRole.Info].Color;
		return (background.Hex, text.Hex, accent);
	}

	/// <summary>Whether the SVG paints <paramref name="attribute"/> with <paramref name="hex"/>, as <c>#rrggbb</c> or as <c>rgb()</c>.</summary>
	private static bool Paint(string svg, string attribute, string hex)
	{
		var color = SchemeColor.FromKhroma(hex);
		return svg.Contains($"{attribute}=\"{color.Hex}\"", StringComparison.OrdinalIgnoreCase)
			|| svg.Contains($"{attribute}=\"rgb({color.R},{color.G},{color.B})\"", StringComparison.Ordinal);
	}

	/// <summary>The fill of the <c>text</c> of <paramref name="content"/> as <c>#rrggbb</c>.</summary>
	private static string TextFill(string svg, string content)
	{
		var match = Regex.Match(svg, "<text [^>]*fill=\"([^\"]+)\"[^>]*>" + Regex.Escape(content) + "<");
		match.Success.Should().BeTrue($"no text {content}");
		return SchemeColor.FromKhroma(match.Groups[1].Value).Hex;
	}

	/// <summary>The place of each text, which no look moves.</summary>
	private static string Texts(string svg) => string.Join('\n', Regex.Matches(svg, "<text x=\"[^\"]*\" y=\"[^\"]*\"[^>]*>[^<]*").Select(m => Regex.Replace(m.Value, " (fill|font-family)=\"[^\"]*\"", "")));

	private static int Count(string text, string part) => Regex.Count(text, Regex.Escape(part));

	private sealed class DetailLook : IDiagramLook
	{
		public string Name => "heavy";

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options { get; } = new() { HandDrawnDetail = HandDrawnDetail.Heavy };
	}
}
