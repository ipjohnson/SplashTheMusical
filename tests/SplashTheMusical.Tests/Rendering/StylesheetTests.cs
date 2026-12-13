using System.Buffers;
using System.Text;
using CsCheck;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Rendering;

public class StylesheetTests
{
	private static readonly string[] ThemeNames =
		["base", "dark", "default", "forest", "neutral", "neo", "neo-dark", "redux", "redux-dark", "redux-color", "redux-dark-color"];

	private const string Unsafe = "abcdefilnorstuw#:;{}()[]<>&!@/\\*\"' -.,%=`\n0123456789";

	private static MermaidConfig Config(params (string Key, string Value)[] overrides)
	{
		var entries = new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal);
		foreach (var (key, value) in overrides)
		{
			entries[key] = MermaidValue.FromString(value);
		}

		return new MermaidConfig { ThemeVariables = Theme.Variables("default", MermaidValue.FromEntries(entries)) };
	}

	private static string Css(MermaidConfig config, params StyleClass[] classes) =>
		SvgWriter.StyleText("svg-1", MermaidStylesheet.Build(config, [], classes));

	[VerifyTest]
	public void AClassDefValueThatClosesTheRuleOrLoadsAUrlIsLeftOut()
	{
		var css = Css(
			Config(),
			new StyleClass("evil", ["fill:red;} svg{background:url(https://x.test/a)", "stroke:url(#a)", "color:blue }", "stroke-width:2px"], ["color:red;}"]));

		css.Should().NotContain("url(");
		css.Should().NotContain("x.test");
		css.Should().NotContain("background");
		css.Should().NotContain("red");
		css.Should().EndWith("#svg-1 .evil>*{stroke-width:2px!important;}#svg-1 .evil span{stroke-width:2px!important;}");
	}

	[VerifyTest]
	public void AClassDefWhoseIdIsNotAnIdentifierIsLeftOut()
	{
		var css = Css(Config(), new StyleClass("a{}b", ["fill:#f9f"], []), new StyleClass("1st", ["fill:#f9f"], []));

		css.Should().NotContain("rgb(255, 153, 255)");
	}

	[VerifyTest]
	public void AThemeVariableThatClosesTheRuleOrLoadsAUrlIsLeftOut()
	{
		var css = Css(Config(("lineColor", "red;} svg{fill:url(https://x.test/a)"), ("textColor", "url(https://x.test/b)"), ("errorBkgColor", "#123")));

		css.Should().NotContain("url(");
		css.Should().NotContain("x.test");
		css.Should().NotContain(".marker");
		css.Should().Contain("#svg-1 .error-icon{fill:#123;}");
		css.Should().StartWith("#svg-1{font-family:\"trebuchet ms\",verdana,arial,sans-serif;font-size:16px;}");
	}

	[VerifyTest]
	public void TheOnlyUrlIsAReferenceToTheSvgsOwnFilter()
	{
		var css = SvgWriter.StyleText("svg-1", MermaidStylesheet.Build(new MermaidConfig { ThemeVariables = Theme.Variables("redux", null) }, [], []));

		css.Should().Contain("filter:url(#svg-1-drop-shadow);");
		css.Replace("url(#svg-1-drop-shadow)", string.Empty, StringComparison.Ordinal).Should().NotContain("url(");
	}

	[VerifyTest]
	[Row("fill:#f9f", "fill:rgb(255, 153, 255)")]
	[Row("stroke:#0f08", "stroke:rgba(0, 255, 0, 0.533)")]
	[Row("FILL:Red", "fill:red")]
	[Row("stroke-dasharray: 5 5", "stroke-dasharray:5,5")]
	[Row("opacity:50%", "opacity:0.5")]
	[Row("font-family:Times New Roman, Sans-Serif", "font-family:\"Times New Roman\",sans-serif")]
	[Row("font-weight:Bold", "font-weight:bold")]
	[Row("stroke-width:2.50px", "stroke-width:2.5px")]
	public void AClassDefValueIsWrittenAsChromiumSerializesIt(string source, string css) =>
		Text(CssDeclaration.FromSource(source, important: false)).Should().Be(css);

	[VerifyTest]
	[Row("fill:#12345")]
	[Row("stroke-width:-1px")]
	[Row("font-size:12")]
	[Row("radius:10")]
	[Row("filter:url(#a)")]
	[Row("fill:red !important")]
	[Row("fill:expression(alert(1))")]
	[Row("font-family:\"a\\\"b\"")]
	[Row("animation:spin 1s")]
	public void AClassDefValueThePropertyDoesNotTakeIsRefused(string source) =>
		CssDeclaration.FromSource(source, important: false).Should().BeNull();

	[VerifyTest]
	[Row("'{'")]
	[Row("\"a;b\"")]
	[Row("'}'")]
	public void AQuotedThemeValueHoldingASemicolonOrBraceIsRefused(string value) =>
		CssDeclaration.FromTheme("fill", value).Should().BeNull();

	[VerifyTest]
	public void AQuotedThemeFontFamilyIsKept() =>
		Text(CssDeclaration.FromTheme("font-family", "\"trebuchet ms\", verdana, arial")!).Should().Contain("\"trebuchet ms\"");

	[VerifyTest]
	public void NoSourceOrThemeValueCanEndTheDeclaration() =>
		Gen.String[Gen.Char[Unsafe], 0, 40].Sample(value =>
		{
			foreach (var declaration in new[] { CssDeclaration.FromSource("fill:" + value, true), CssDeclaration.FromSource("font-family:" + value, true), CssDeclaration.FromTheme("fill", value) })
			{
				if (declaration is not null)
				{
					var text = Text(declaration);
					text.IndexOfAny([';', '{', '}', '<', '&', '\\', '!', '@']).Should().Be(-1, $"{text}");
					text.Should().NotContain("url(");
					text.Should().NotContain("/*");
				}
			}
		});

	[VerifyTest]
	public void TheWriterEscapesTheStyleElementsText()
	{
		var svg = SvgDocuments.Write(writer =>
		{
			writer.StartElement("svg");
			writer.WriteAttribute("id", "s");
			writer.WriteStyle([new CssStyleRule(CssSelector.Parse(".a > *"), CssDeclaration.FromTheme("fill", "red"))]);
			writer.EndElement();
		});

		svg.Should().Be("<svg xmlns=\"http://www.w3.org/2000/svg\" id=\"s\"><style>#s .a&gt;*{fill:red;}</style></svg>");
	}

	[VerifyTest]
	public void EveryThemesStylesheetWithAnyClassDefPassesTheSanitizer() =>
		Gen.Select(Gen.OneOf(ThemeNames), Gen.String[Gen.Char[Unsafe], 0, 30], Gen.OneOf("fill", "stroke", "font-family", "stroke-dasharray", "opacity"))
			.Sample((theme, value, property) =>
			{
				var config = new MermaidConfig { ThemeVariables = Theme.Variables(theme, null) };
				var rules = MermaidStylesheet.Build(config, [], [new StyleClass("c", [property + ":" + value, "fill:#f9f"], [property + ":" + value])]);
				SvgDocuments.Write(writer =>
				{
					writer.StartElement("svg");
					writer.WriteAttribute("id", "mermaid-1");
					writer.WriteStyle(rules);
					writer.EndElement();
				});
			}, iter: 500);

	[VerifyTest]
	[Row("a{}")]
	[Row(".a, .b")]
	[Row("@import")]
	[Row("[x=y]")]
	[Row(".a</style>")]
	public void ASelectorOutsideTheGrammarIsRefused(string selector) =>
		Throws<ArgumentException>(() => CssSelector.Parse(selector));

	private static string Text(CssDeclaration? declaration) =>
		declaration is null ? "(refused)" : declaration.Property + ":" + declaration.Value;
}
