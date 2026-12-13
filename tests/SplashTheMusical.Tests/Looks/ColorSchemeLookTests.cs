using System.Globalization;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Looks;

public class ColorSchemeLookTests
{
	private static readonly ColorSchemeLook Light = new("brand", new ColorScheme("#fdfcf8", "#2b2b2b"));

	private static readonly ColorSchemeLook Dark = new("brand-dark", new ColorScheme("#101418", "#e8e6e3"));

	/// <summary>Every built-in scheme, and the two a host makes from a background and a foreground alone.</summary>
	private static IEnumerable<ColorSchemeLook> Schemes => ColorSchemeLook.BuiltIn.Append(Light).Append(Dark);

	/// <summary>
	/// The label text and the fill it is drawn on, by theme variable, of the stylesheets of the six diagram types of
	/// <see cref="SchemeCases"/> and of the requirement and gantt diagrams.
	/// </summary>
	private static readonly (string Text, string Fill)[] LabelsOnFills =
	[
		("primaryTextColor", "primaryColor"),
		("nodeTextColor", "mainBkg"),
		("nodeTextColor", "rowOdd"),
		("nodeTextColor", "rowEven"),
		("nodeTextColor", "attributeBackgroundColorOdd"),
		("nodeTextColor", "attributeBackgroundColorEven"),
		("nodeTextColor", "edgeLabelBackground"),
		("nodeBorder", "mainBkg"),
		("nodeBorder", "edgeLabelBackground"),
		("textColor", "background"),
		("textColor", "mainBkg"),
		("textColor", "edgeLabelBackground"),
		("textColor", "tertiaryColor"),
		("titleColor", "clusterBkg"),
		("secondaryTextColor", "secondaryColor"),
		("tertiaryTextColor", "tertiaryColor"),
		("classText", "mainBkg"),
		("noteTextColor", "noteBkgColor"),
		("actorTextColor", "actorBkg"),
		("labelTextColor", "labelBoxBkgColor"),
		("loopTextColor", "background"),
		("signalTextColor", "background"),
		("sequenceNumberColor", "signalColor"),
		("stateLabelColor", "stateBkg"),
		("stateLabelColor", "compositeTitleBackground"),
		("stateLabelColor", "compositeBackground"),
		("transitionLabelColor", "edgeLabelBackground"),
		("transitionLabelColor", "labelBackgroundColor"),
		("requirementTextColor", "requirementBackground"),
		("relationLabelColor", "relationLabelBackground"),
		("taskTextColor", "taskBkgColor"),
		("taskTextColor", "activeTaskBkgColor"),
		("taskTextColor", "doneTaskBkgColor"),
		("taskTextColor", "critBkgColor"),
	];

	private static readonly string[] StatusNames = ["idle", "active", "done", "blocked"];

	[VerifyTest]
	public void TwoColoursDrawEveryTypeInColoursOfTheirOwnInBothOutputs()
	{
		var stylesheet = new Mermaid(new MermaidOptions { Look = Light.Name }, looks: [Light]);
		var attributes = new Mermaid(new MermaidOptions { Look = Light.Name, Output = SvgOutput.Attributes }, looks: [Light]);
		var surface = Variable(Light, "mainBkg");
		var text = Variable(Light, "textColor");

		foreach (var (name, source) in SchemeCases.All)
		{
			var css = SvgDocuments.Checked(stylesheet.RenderSvg(source));
			var flat = SvgDocuments.Checked(attributes.RenderSvg(source));

			css.Should().Contain("fill:" + surface, name).And.Contain(text, name);
			css.Contains("fill:" + MermaidJsSurface(source), StringComparison.OrdinalIgnoreCase).Should().BeFalse(name);
			flat.Should().Contain("fill=\"" + surface + "\"", name).And.Contain("fill=\"" + text + "\"", name);
			flat.Contains("fill=\"" + MermaidJsSurface(source) + "\"", StringComparison.OrdinalIgnoreCase).Should().BeFalse(name);
			flat.Should().NotContain("<style", name);
		}
	}

	[VerifyTest]
	public void EveryMermaidKnowsTheBuiltInSchemesByName()
	{
		var names = ColorSchemeLook.BuiltIn.Select(l => l.Name).ToList();

		names.Should().HaveCount(ColorSchemeLook.BuiltInCount);
		names.Distinct().Should().HaveCount(ColorSchemeLook.BuiltInCount);
		names.Should().Contain("scheme-zinc-light").And.Contain("scheme-zinc-dark").And.Contain("scheme-tokyo-night").And.Contain("scheme-nord").And.Contain("scheme-dracula").And.Contain("scheme-one-dark");
		foreach (var name in names)
		{
			name.Should().StartWith(ColorSchemeLook.BuiltInPrefix);
			MermaidThemes.Default.HasTheme(name).Should().BeFalse();
			Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = name }).Config.Theme.Should().Be(name);
			new Mermaid(new MermaidOptions { Look = name }).ResolveStyles("flowchart-v2").Config.Theme.Should().Be(name);
		}
	}

	[VerifyTest]
	public void LabelTextHasAContrastOfFourAndAHalfOnItsFillInEveryScheme()
	{
		var problems = new List<string>();
		foreach (var look in Schemes)
		{
			var mermaid = new Mermaid(looks: [look]);
			foreach (var (type, source) in SchemeCases.All.Append(("requirement", LookCases.Requirement)).Append(("gantt", Gantt)))
			{
				var variables = mermaid.ResolveStyles(mermaid.Parse(source), new RenderOptions { Look = look.Name }).Config.ThemeVariables!;
				foreach (var (text, fill) in LabelsOnFills)
				{
					var ratio = Contrast(variables[text]!.String, variables[fill]!.String);
					if (ratio < 4.5)
					{
						problems.Add($"{look.Name} {type}: {text} {variables[text]!.String} on {fill} {variables[fill]!.String} is {ratio:0.00}");
					}
				}
			}

			foreach (var status in look.Classes)
			{
				var ratio = Contrast(Declared(status.TextStyles, "color"), Declared(status.Styles, "fill"));
				if (ratio < 4.5)
				{
					problems.Add($"{look.Name}: class {status.Name} text is {ratio:0.00}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheFourClassesAreToldApartInEveryScheme()
	{
		var problems = new List<string>();
		foreach (var look in Schemes)
		{
			look.Classes.Select(c => c.Name).Should().Equal(StatusNames);
			for (var i = 0; i < look.Classes.Count; i++)
			{
				for (var j = i + 1; j < look.Classes.Count; j++)
				{
					var (a, b) = (look.Classes[i], look.Classes[j]);
					var stroke = DeltaE(Declared(a.Styles, "stroke"), Declared(b.Styles, "stroke"));
					var fill = DeltaE(Declared(a.Styles, "fill"), Declared(b.Styles, "fill"));
					if (stroke < 20 || fill < 5)
					{
						problems.Add($"{look.Name}: {a.Name} and {b.Name} differ by {stroke:0.0} in stroke and {fill:0.0} in fill");
					}
				}
			}

			look.Classes[0].Styles.Should().Contain("stroke-dasharray:5 4");
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheClassesStyleNodesThatHaveNoClassDef()
	{
		var mermaid = new Mermaid(looks: [Light]);
		var done = Declared(Light.Classes[2].Styles, "fill");

		var svg = SvgDocuments.Checked(mermaid.RenderSvg(SchemeCases.Flowchart, new RenderOptions { Look = Light.Name }));
		var flat = SvgDocuments.Checked(mermaid.RenderSvg(SchemeCases.Flowchart, new RenderOptions { Look = Light.Name, Output = SvgOutput.Attributes }));

		svg.Should().Contain("#mermaid .done&gt;*{fill:" + Rgb(done) + "!important;");
		svg.Should().Contain("class=\"node default done\"").And.Contain("class=\"node default blocked\"");
		flat.Should().Contain("fill=\"" + done + "\"");
		SvgDocuments.Checked(mermaid.RenderSvg(SchemeCases.Flowchart + "  classDef done fill:#f00\n", new RenderOptions { Look = Light.Name }))
			.Should().NotContain(Rgb(done));
	}

	[VerifyTest]
	public void TwoSchemesAndTheMermaidJsLookFromOneInstanceKeepTheirOwnColours()
	{
		var mermaid = new Mermaid(looks: [Light]);
		var nord = ColorSchemeLook.BuiltIn.Single(l => l.Name == "scheme-nord");
		var surfaces = new Dictionary<string, string>
		{
			[Light.Name] = Variable(Light, "mainBkg"),
			[nord.Name] = Variable(nord, "mainBkg"),
		};
		string[] looks = [Light.Name, nord.Name, MermaidJsLook.Default.Name];

		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var first = new Dictionary<string, string>();
			foreach (var look in looks.Concat(looks))
			{
				var svg = mermaid.RenderSvg(SchemeCases.Flowchart, new RenderOptions { Look = look, Output = output });
				foreach (var (other, surface) in surfaces)
				{
					if (other == look)
					{
						svg.Should().Contain(surface, look);
					}
					else
					{
						svg.Should().NotContain(surface, look);
					}
				}

				if (look == MermaidJsLook.Default.Name)
				{
					svg.Should().Be(Mermaid.Default.RenderSvg(SchemeCases.Flowchart, new RenderOptions { Output = output }));
				}

				if (!first.TryAdd(look, svg))
				{
					svg.Should().Be(first[look], look);
				}
			}
		}
	}

	[VerifyTest]
	public void AHostsLookReplacesABuiltInSchemeOfItsName()
	{
		var own = new ColorSchemeLook("scheme-nord", new ColorScheme("#ffffff", "#000000"));
		var mermaid = new Mermaid(new MermaidOptions { Look = own.Name }, looks: [own]);

		mermaid.ResolveStyles("flowchart-v2").Config.ThemeVariables!["background"]!.String.Should().Be("#ffffff");
		Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = own.Name }).Config.ThemeVariables!["background"]!.String.Should().Be("#2e3440");
	}

	[VerifyTest]
	public void TheConfigsThemeVariablesWinOverTheSchemes()
	{
		var mermaid = new Mermaid(looks: [Light]);
		var site = TestLook.Mapping(("themeVariables", TestLook.Mapping(("primaryColor", MermaidValue.FromString("#123456")))));

		var variables = mermaid.ResolveStyles("flowchart-v2", new RenderOptions { Look = Light.Name, SiteConfig = site }).Config.ThemeVariables!;

		variables["primaryColor"]!.String.Should().Be("#123456");
		variables["mainBkg"]!.String.Should().Be(Variable(Light, "mainBkg"));
	}

	[VerifyTest]
	public void AColourAThemeVariableCouldNotHoldIsRefused()
	{
		foreach (var color in new[] { "", "notacolor", "#12", "red;stroke:blue", "url(#x)", "rgba(0, 0, 0, 0.5)", "transparent" })
		{
			Action background = () => new ColorSchemeLook("bad", new ColorScheme(color, "#000"));
			Action accent = () => new ColorSchemeLook("bad", new ColorScheme("#fff", "#000") { Accent = color });

			background.Should().Throw<ArgumentException>(color).WithMessage("*Background*");
			accent.Should().Throw<ArgumentException>(color).WithMessage("*Accent*");
		}

		new ColorSchemeLook("named", new ColorScheme("white", "rgb(20, 20, 20)") { Line = "hsl(210, 20%, 40%)", Muted = "slategray" })
			.Themes.GetThemeVariables("named", null)["background"]!.String.Should().Be("#ffffff");
	}

	[VerifyTest]
	public void TheBuiltInSchemesKeepMermaidersColours()
	{
		var nord = ColorSchemeLook.BuiltIn.Single(l => l.Name == "scheme-nord").Colors;
		var zinc = ColorSchemeLook.BuiltIn.Single(l => l.Name == "scheme-zinc-light").Colors;

		nord.Should().Be(new ColorScheme("#2e3440", "#d8dee9") { Accent = "#88c0d0", Muted = "#8896af", Line = "#9DA9BE" });
		zinc.Should().Be(new ColorScheme("#FFFFFF", "#27272A") { Accent = "#3b82f6", Line = "#546072" });
		Variable(ColorSchemeLook.BuiltIn.Single(l => l.Name == "scheme-nord"), "darkMode").Should().Be("true");
		Variable(ColorSchemeLook.BuiltIn.Single(l => l.Name == "scheme-zinc-light"), "darkMode").Should().Be("false");
	}

	private const string Gantt = "gantt\n  dateFormat YYYY-MM-DD\n  section A\n  Done task :done, a1, 2024-01-01, 3d\n  Active task :active, a2, after a1, 3d\n  Critical :crit, a3, after a2, 2d\n";

	private static string Variable(ColorSchemeLook look, string name)
	{
		var value = look.Themes.GetThemeVariables(look.Name, null)[name]!;
		return value.Kind == MermaidValueKind.Boolean ? (value.Boolean ? "true" : "false") : value.String;
	}

	/// <summary>The node fill the mermaid.js look gives the diagram of <paramref name="source"/>.</summary>
	private static string MermaidJsSurface(string source) =>
		Mermaid.Default.ResolveStyles(Mermaid.Default.Parse(source)).Config.ThemeVariables!["mainBkg"]!.String;

	private static string Declared(IReadOnlyList<string> styles, string property) =>
		styles.Single(s => s.StartsWith(property + ":", StringComparison.Ordinal))[(property.Length + 1)..];

	private static string Rgb(string hex)
	{
		var (r, g, b) = Channels(hex);
		return string.Create(CultureInfo.InvariantCulture, $"rgb({r}, {g}, {b})");
	}

	private static (int R, int G, int B) Channels(string hex)
	{
		(hex.Length == 7 && hex[0] == '#' && hex.Skip(1).All(char.IsAsciiHexDigit)).Should().BeTrue(hex);
		return (Convert.ToInt32(hex[1..3], 16), Convert.ToInt32(hex[3..5], 16), Convert.ToInt32(hex[5..7], 16));
	}

	/// <summary>The contrast ratio of WCAG 2.</summary>
	private static double Contrast(string a, string b)
	{
		var (la, lb) = (Luminance(a), Luminance(b));
		return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
	}

	private static double Luminance(string hex)
	{
		var (r, g, b) = Channels(hex);
		return (0.2126 * Linear(r)) + (0.7152 * Linear(g)) + (0.0722 * Linear(b));
	}

	private static double Linear(int channel)
	{
		var c = channel / 255.0;
		return c <= 0.04045 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
	}

	/// <summary>CIE76: the distance of the two colours in CIELAB, under D65.</summary>
	private static double DeltaE(string a, string b)
	{
		var (l1, a1, b1) = Lab(a);
		var (l2, a2, b2) = Lab(b);
		return Math.Sqrt(Math.Pow(l1 - l2, 2) + Math.Pow(a1 - a2, 2) + Math.Pow(b1 - b2, 2));
	}

	private static (double L, double A, double B) Lab(string hex)
	{
		var (r, g, b) = Channels(hex);
		var (lr, lg, lb) = (Linear(r), Linear(g), Linear(b));
		var x = ((0.4124 * lr) + (0.3576 * lg) + (0.1805 * lb)) / 0.95047;
		var y = (0.2126 * lr) + (0.7152 * lg) + (0.0722 * lb);
		var z = ((0.0193 * lr) + (0.1192 * lg) + (0.9505 * lb)) / 1.08883;
		static double F(double t) => t > 216.0 / 24389 ? Math.Cbrt(t) : ((24389.0 / 27 * t) + 16) / 116;
		var (fx, fy, fz) = (F(x), F(y), F(z));
		return ((116 * fy) - 16, 500 * (fx - fy), 200 * (fy - fz));
	}
}
