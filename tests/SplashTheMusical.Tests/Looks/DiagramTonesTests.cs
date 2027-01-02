using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Looks;

public class DiagramTonesTests
{
	private const string Chart =
		"xychart-beta\n  title \"Orders\"\n  x-axis [Jan, Feb, Mar]\n  y-axis \"Count\" 0 --> 90\n  bar [40, 60, 80]\n  line [30, 50, 70]\n";

	private static readonly DiagramTone[] Tones = Enum.GetValues<DiagramTone>();

	private static readonly string[] MermaidThemeNames =
		["base", "dark", "default", "forest", "neo", "neo-dark", "neutral", "redux", "redux-color", "redux-dark", "redux-dark-color"];

	/// <summary>A host's look with faint outlines, an amber accent and an orange <c>blocked</c>.</summary>
	private static readonly StmLook Faint = new LookDesign(
		"faint",
		StmLook.Calm.Design.Palette with
		{
			Line = "#e2e8f0",
			Active = new("#fff7e0", "#ffc83d"),
			Done = new("#f0fff4", "#c6f6d5"),
			Blocked = new("#fff1e6", "#ff9a3d"),
		},
		StmLook.Calm.Design.Shape).ToLook();

	private static readonly ColorSchemeLook Light = new("brand", new ColorScheme("#fdfcf8", "#2b2b2b"));

	private static readonly ColorSchemeLook Dark = new("brand-dark", new ColorScheme("#101418", "#e8e6e3"));

	internal static readonly Mermaid Host = new(looks: [Faint, Light, Dark]);

	/// <summary>Every look of the core, each theme of the mermaid.js look, and three looks of a host.</summary>
	internal static IEnumerable<(string Name, RenderOptions Options)> Looks =>
	[
		.. StmLook.All.Select(l => (l.Name, new RenderOptions { Look = l.Name })),
		.. ColorSchemeLook.BuiltIn.Append(Light).Append(Dark).Select(l => (l.Name, new RenderOptions { Look = l.Name })),
		.. MermaidThemeNames.Select(t => ("mermaid " + t, new RenderOptions { Look = "mermaid", SiteConfig = TestLook.Mapping(("theme", MermaidValue.FromString(t))) })),
		(Faint.Name, new RenderOptions { Look = Faint.Name }),
	];

	[VerifyTest]
	public void TextAndLinesKeepTheirContrastInEveryLook()
	{
		var problems = new List<string>();
		foreach (var (look, options) in Looks)
		{
			var (tones, background) = Of(options);
			foreach (var tone in Tones)
			{
				var paint = tones[tone];
				Check($"{look} {tone} text", paint.Text, 4.5, background, paint.Fill);
				Check($"{look} {tone} label", paint.Label, 4.5, background, paint.Fill);
				Check($"{look} {tone} outline", paint.Outline, 3, background, paint.Fill);
				Check($"{look} {tone} edge", tones.Edge(tone).Line, 3, background);
				Check($"{look} {tone} edge text", tones.Edge(tone).Text, 4.5, background, paint.Fill);
				Check($"{look} mark on {tone}", tones.MarkFill, 3, background, paint.Fill);
			}

			Check($"{look} mark text", tones.MarkText, 4.5, tones.MarkFill);
			foreach (var series in tones.Series)
			{
				Check($"{look} series", series, 3, background);
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		void Check(string what, string color, double least, params string[] fills)
		{
			foreach (var fill in fills)
			{
				var contrast = SchemeColor.Contrast(Color(color), Color(fill));
				if (contrast < least)
				{
					problems.Add(string.Create(CultureInfo.InvariantCulture, $"{what} {color} on {fill} is {contrast:0.00} to 1"));
				}
			}
		}
	}

	[VerifyTest]
	public void RolesAndEdgeKindsAreToldApartWithoutColour()
	{
		foreach (var (look, options) in Looks)
		{
			var (tones, _) = Of(options);
			var signs = Tones.Select(t => Colourless(tones[t])).ToArray();
			signs.Distinct().Should().HaveCount(signs.Length, look);
			signs[(int)DiagramTone.Plain].Should().NotContain("stm-tone-sign", look);

			EdgePaint[] kinds = [tones.Flow, tones.Fail, tones.Act];
			kinds.Select(k => k.Dash).Distinct().Should().HaveCount(3, look);
			kinds.Select(k => k.Sign).Should().Equal([ToneSign.None, ToneSign.Cross, ToneSign.Question], look);
			Tones.Select(t => tones.Edge(t).Sign).Should().Equal(Tones.Select(t => tones[t].Sign), look);
		}

		static string Colourless(TonePaint paint) =>
			Regex.Replace(SvgDocuments.Write(svg => Document(svg, () => ToneDrawing.WriteSign(svg, paint, 10, 10, 8))), "#[0-9a-f]{6}", "colour");
	}

	[VerifyTest]
	public void FailAndActAreNoShadesOfOneHue()
	{
		var problems = new List<string>();
		foreach (var (look, options) in Looks)
		{
			var (tones, _) = Of(options);
			var lines = DiagramTones.HueDistance(Color(tones.Fail.Line), Color(tones.Act.Line));
			var texts = DiagramTones.HueDistance(Color(tones.Fail.Text), Color(tones.Act.Text));
			if (Math.Min(lines, texts) < 25)
			{
				problems.Add($"{look}: {tones.Fail.Line} and {tones.Act.Line} are {lines:0} degrees apart, their texts {texts:0}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheFillsOfTheTonesAndTheSeriesDiffer()
	{
		foreach (var (look, options) in Looks)
		{
			var (tones, _) = Of(options);
			Tones.Select(t => tones[t].Fill).Distinct().Should().HaveCount(Tones.Length, look);
			tones.Series.Distinct().Should().HaveCount(tones.Series.Length, look);
			tones.Series.Length.Should().BeGreaterThanOrEqualTo(7, look);
		}
	}

	[VerifyTest]
	public void AGanttChartsTextIsReadableOnEveryBarInEveryLook()
	{
		var problems = new List<string>();
		foreach (var (look, options) in Looks.Where(l => !l.Name.StartsWith("mermaid", StringComparison.Ordinal)))
		{
			var variables = Host.ResolveStyles("gantt", options).Config.ThemeVariables!;
			foreach (var text in new[] { "taskTextColor", "taskTextDarkColor", "taskTextLightColor" })
			{
				foreach (var fill in new[] { "taskBkgColor", "activeTaskBkgColor", "doneTaskBkgColor", "critBkgColor", "background" })
				{
					var contrast = SchemeColor.Contrast(Color(variables[text]!.String), Color(variables[fill]!.String));
					if (contrast < 4.5)
					{
						problems.Add($"{look}: {text} on {fill} is {contrast:0.00}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AnXyChartDrawsItsSeriesInTheTonesOfEveryLook()
	{
		foreach (var (look, options) in Looks.Where(l => !l.Name.StartsWith("mermaid", StringComparison.Ordinal)))
		{
			var (tones, background) = Of(options);
			var svg = SvgDocuments.Checked(Host.RenderSvg(Chart, options));
			svg.Should().Contain($"fill=\"{tones.Series[0]}\"", look).And.Contain($"stroke=\"{tones.Series[1]}\"", look);

			var chart = Host.ResolveStyles("xychart", options).Config.ThemeVariables!["xyChart"]!;
			foreach (var series in tones.Series)
			{
				SchemeColor.Contrast(Color(chart["dataLabelColor"]!.String), Color(series)).Should().BeGreaterThanOrEqualTo(4.5, look);
			}

			SchemeColor.Contrast(Color(chart["dataLabelOutsideColor"]!.String), Color(background)).Should().BeGreaterThanOrEqualTo(4.5, look);
		}
	}

	[VerifyTest]
	public void AValueIsReadableOnItsBarAndAboveItOnADarkLook()
	{
		// The layout of mermaid.js draws the values in the colours of the theme.
		var host = new Mermaid(new MermaidOptions { Look = "midnight-plain" }, looks: [new PlainMidnight()]);
		string Render(string extra, string variables = "") => host.RenderSvg(
			"---\nconfig:\n  xyChart:\n    showDataLabel: true\n" + extra + variables + "---\n" + Chart);
		var theme = Mermaid.Default.ResolveStyles("xychart", new RenderOptions { Look = "midnight" }).Config.ThemeVariables!["xyChart"]!;
		var inside = $"fill=\"{theme["dataLabelColor"]!.String}\"";
		var outside = "    showDataLabelOutsideBar: true\n";

		inside.Should().NotContain(StmLook.Midnight.Design.Palette.Text);
		Render("").Should().Contain(inside);
		Render(outside).Should().NotContain(inside).And.Contain($"fill=\"{StmLook.Midnight.Design.Palette.Text}\"");

		const string Own = "  themeVariables:\n    xyChart:\n      dataLabelColor: \"#abcdef\"\n";
		var own = Render(outside, Own);
		own.Should().Contain("fill=\"#abcdef\"").And.Contain(Of(new RenderOptions { Look = "midnight" }).Tones.Series[0]);
	}

	[VerifyTest]
	public void TheMermaidJsLookHasNoColourOfTheLooksInItsTheme()
	{
		foreach (var theme in MermaidThemeNames)
		{
			var options = new RenderOptions { Look = "mermaid", SiteConfig = TestLook.Mapping(("theme", MermaidValue.FromString(theme))) };
			Host.ResolveStyles("xychart", options).Config.ThemeVariables!["xyChart"]!.Entries.ContainsKey("dataLabelOutsideColor").Should().BeFalse(theme);
		}
	}

	[VerifyTest]
	public void AHatchStaysInsideItsRoundBoxInBothOutputs()
	{
		var (tones, _) = Of(new RenderOptions { Look = "calm" });
		foreach (var (width, height, radius) in new[] { (120.0, 40.0, 12.0), (40.0, 90.0, 0.0), (30.0, 30.0, 40.0), (200.0, 14.0, 7.0) })
		{
			void Draw(SvgWriter svg) => Document(svg, () => ToneDrawing.WriteHatch(svg, tones[DiagramTone.Active], 5, 8, width, height, radius));
			var stylesheet = Data(SvgDocuments.Write(Draw));
			Data(SvgDocuments.WriteAttributes(Draw)).Should().Be(stylesheet);
			var numbers = Regex.Matches(stylesheet, @"-?\d+(\.\d+)?").Select(m => double.Parse(m.Value, CultureInfo.InvariantCulture)).ToArray();
			var r = Math.Min(radius, Math.Min(width, height) / 2);
			numbers.Length.Should().BeGreaterThan(0);
			for (var i = 0; i < numbers.Length; i += 2)
			{
				var (x, y) = (numbers[i] - 5, numbers[i + 1] - 8);
				var dx = Math.Max(0, Math.Max(r - x, x - (width - r)));
				var dy = Math.Max(0, Math.Max(r - y, y - (height - r)));
				(x >= -0.01 && x <= width + 0.01 && y >= -0.01 && y <= height + 0.01 && ((dx * dx) + (dy * dy) <= (r + 0.02) * (r + 0.02) || r == 0))
					.Should().BeTrue($"{x}, {y} is outside {width} by {height}, radius {r}");
			}
		}

		static string Data(string svg) => (string)XDocument.Parse(svg).Descendants().Single(e => e.Name.LocalName == "path").Attribute("d")!;
	}

	[VerifyTest]
	public void ABoxTooSmallForALineHasNoHatch()
	{
		var (tones, _) = Of(new RenderOptions { Look = "calm" });
		foreach (var (width, height) in new[] { (0.0, 20.0), (20.0, 0.0), (3.0, 3.0) })
		{
			SvgDocuments.Write(svg => Document(svg, () => ToneDrawing.WriteHatch(svg, tones[DiagramTone.Plain], 0, 0, width, height, 2))).Should().NotContain("path");
		}
	}

	private static (DiagramTones Tones, string Background) Of(RenderOptions options)
	{
		var styles = Host.ResolveStyles("flowchart-v2", options);
		var background = styles.Config.ThemeVariables!["background"]!.String;
		return (DiagramTones.From(styles.Config.ThemeVariables, styles.Key.Site.LookRoles), Color(background).Hex);
	}

	private static SchemeColor Color(string color) => SchemeColor.FromKhroma(color);

	private static void Document(SvgWriter svg, Action draw)
	{
		svg.StartElement("svg");
		svg.WriteAttribute("viewBox", "0 0 300 120");
		draw();
		svg.EndElement();
	}

	/// <summary>A host's look in the colours of midnight that turns no enhanced layout on.</summary>
	private sealed class PlainMidnight : IDiagramLook
	{
		public string Name => "midnight-plain";

		public MermaidValue? ConfigDefaults => StmLook.Midnight.ConfigDefaults;

		public Themes.IThemeProvider? Themes => StmLook.Midnight.Themes;

		public IReadOnlyList<LookClass> Classes => StmLook.Midnight.Classes;

		public LookOptions Options { get; } = StmLook.Midnight.Options with { EnhancedTypes = [] };
	}
}
