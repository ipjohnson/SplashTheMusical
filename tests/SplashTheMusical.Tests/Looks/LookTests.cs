using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Tests.Looks;

public class LookTests
{
	private const string Flowchart = "flowchart TD\n  A[Start] --> B[Done]\n  class A done\n";

	private static readonly Mermaid WithTestLook = new(new MermaidOptions { Look = TestLook.LookName }, looks: [TestLook.Instance]);

	[VerifyTest]
	public void NoLookNamedDrawsTheLookStm()
	{
		var module = new ContextModule();
		var mermaid = new Mermaid(modules: [module], looks: [TestLook.Instance]);

		mermaid.RenderSvg("box");
		var unnamed = module.Context!.Look;
		mermaid.RenderSvg("box", new RenderOptions { Look = "stm" });
		var named = module.Context!.Look;
		mermaid.RenderSvg("box", new RenderOptions { Look = "mermaid" });

		unnamed.Should().BeSameAs(StmDefaultLook.Instance.Options);
		named.Should().BeSameAs(StmDefaultLook.Instance.Options);
		module.Context!.Look.Should().BeSameAs(LookOptions.Default);
	}

	[VerifyTest]
	public void TheLookStmHasTheConfigTheThemeAndTheStylesheetOfTheLookMermaid()
	{
		var mermaid = Mermaid.Default.ResolveStyles("flowchart-v2", new RenderOptions { Look = "mermaid" });

		Mermaid.Default.ResolveStyles("flowchart-v2").Key.Should().Be(mermaid.Key);
		(StmDefaultLook.Instance.Options with { EnhancedTypes = [] }).Should().Be(LookOptions.Default with { EnhancedTypes = [] });
	}

	[VerifyTest]
	public void TheLooksThemeColoursTheFlowchart()
	{
		var svg = SvgDocuments.Checked(WithTestLook.RenderSvg(Flowchart));

		svg.Should().Contain("#mermaid .node rect,#mermaid .node circle,#mermaid .node ellipse,#mermaid .node polygon,#mermaid .node path{fill:" + TestLook.PrimaryColor + ";stroke:" + TestLook.PrimaryBorderColor + ";");
		svg.Should().Contain("stroke:" + TestLook.LineColor);
		Mermaid.Default.RenderSvg(Flowchart).Should().NotContain(TestLook.PrimaryColor);
	}

	[VerifyTest]
	public void TheLooksFontFamilyIsTheDiagramsFont()
	{
		var svg = SvgDocuments.Checked(WithTestLook.RenderSvg(Flowchart));

		svg.Should().Contain("#mermaid{font-family:" + TestLook.FontFamily + ";");
		svg.Should().Contain(":root{--mermaid-font-family:" + TestLook.FontFamily + ";}");
	}

	[VerifyTest]
	public void TheLooksRankSpacingSeparatesTheRanks()
	{
		var defaultSpacing = Mermaid.Default.ResolveStyles("flowchart-v2").Config.Flowchart.RankSpacing!.Value;
		// The dagre port reads rankSpacing. mermaid.js's ELK glue gives ELK its own spacing.
		const string Dagre = "---\nconfig:\n  layout: dagre\n---\n" + Flowchart;
		var look = SvgDocuments.Checked(WithTestLook.RenderSvg(Dagre));
		var defaultRanks = WithTestLook.RenderSvg(Dagre, new RenderOptions { SiteConfig = RankSpacing(defaultSpacing) });

		var gap = NodeY(look, "B") - NodeY(look, "A");
		var defaultGap = NodeY(defaultRanks, "B") - NodeY(defaultRanks, "A");

		gap.Should().BeApproximately(defaultGap + TestLook.RankSpacing - defaultSpacing, 0.001);
	}

	[VerifyTest]
	public void TheLooksClassStylesANodeWithoutAClassDef()
	{
		var svg = SvgDocuments.Checked(WithTestLook.RenderSvg(Flowchart));

		svg.Should().Contain("#mermaid .done&gt;*{fill:" + TestLook.DoneFillRgb + "!important;stroke:rgb(27, 94, 32)!important;}");
		Mermaid.Default.RenderSvg(Flowchart).Should().NotContain(".done");
		svg.Should().Contain("class=\"node default done\"");
	}

	[VerifyTest]
	public void AClassDefOfTheSameNameWinsOverTheLooks()
	{
		var svg = SvgDocuments.Checked(WithTestLook.RenderSvg(Flowchart + "  classDef done fill:#f00\n"));

		svg.Should().Contain("#mermaid .done&gt;*{fill:rgb(255, 0, 0)!important;}");
		svg.Should().NotContain(TestLook.DoneFillRgb);
	}

	[VerifyTest]
	public void TheFrontMattersThemeOverridesTheLooks()
	{
		const string Forest = "---\nconfig:\n  theme: forest\n---\n" + Flowchart;
		var locked = new Mermaid(new MermaidOptions { Look = TestLook.LookName, LockedKeys = ["theme"] }, looks: [TestLook.Instance]);

		var svg = WithTestLook.RenderSvg(Forest);
		var lockedSvg = locked.RenderSvg(Forest);

		svg.Should().NotContain("fill:" + TestLook.PrimaryColor).And.Contain("fill:#cde498");
		lockedSvg.Should().Contain("fill:" + TestLook.PrimaryColor).And.NotContain("fill:#cde498");
	}

	[VerifyTest]
	public void TheSiteConfigOverridesTheLooksConfigDefaults()
	{
		var options = new RenderOptions { SiteConfig = RankSpacing(60) };

		var config = WithTestLook.ResolveStyles("flowchart-v2", options).Config;

		config.Flowchart.RankSpacing.Should().Be(60);
		config.Theme.Should().Be(TestLook.ThemeName);
		WithTestLook.RenderSvg(Flowchart, options).Should().Contain("fill:" + TestLook.PrimaryColor);
	}

	private static MermaidValue RankSpacing(double spacing) =>
		TestLook.Mapping(("flowchart", TestLook.Mapping(("rankSpacing", MermaidValue.FromNumber(spacing)))));

	[VerifyTest]
	public void ARenderNamesItsOwnLook()
	{
		var mermaid = new Mermaid(looks: [TestLook.Instance]);

		var svg = mermaid.RenderSvg(Flowchart, new RenderOptions { Look = TestLook.LookName });

		svg.Should().Be(WithTestLook.RenderSvg(Flowchart));
		mermaid.ResolveStyles("flowchart-v2", new RenderOptions { Look = TestLook.LookName }).Config.Theme.Should().Be(TestLook.ThemeName);
		mermaid.ResolveStyles("flowchart-v2").Config.Theme.Should().Be(Mermaid.Default.ResolveStyles("flowchart-v2").Config.Theme);
	}

	[VerifyTest]
	public void ALookNoOneKnowsIsRefused()
	{
		Action create = () => new Mermaid(new MermaidOptions { Look = "missing" });
		Action render = () => Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Look = "missing" });

		create.Should().Throw<ArgumentException>().WithMessage("*missing*");
		render.Should().Throw<ArgumentException>().WithMessage("*missing*");
	}

	[VerifyTest]
	public void TheModuleReadsTheLooksOptions()
	{
		var options = new LookOptions();
		var module = new ContextModule();
		var mermaid = new Mermaid(modules: [module], looks: [new OptionsLook(options)]);

		mermaid.RenderSvg("box", new RenderOptions { Look = "mermaid" });
		var mermaidJs = module.Context!.Look;
		mermaid.RenderSvg("box", new RenderOptions { Look = "options" });

		mermaidJs.Should().BeSameAs(LookOptions.Default);
		module.Context!.Look.Should().BeSameAs(options);
	}

	[VerifyTest]
	public void ResolveLayersTheLooksDefaultsUnderTheSiteConfig()
	{
		var document = Mermaid.Default.Parse(Flowchart);

		var config = MermaidConfig.Resolve(null, document, "flowchart-v2", MermaidThemes.Default, TestLook.Instance);

		config.Theme.Should().Be(TestLook.ThemeName);
		config.Flowchart.RankSpacing.Should().Be(TestLook.RankSpacing);
		config.FontFamily.Should().Be(TestLook.FontFamily);
		config.ThemeVariables!["primaryColor"]!.String.Should().Be(TestLook.PrimaryColor);
	}

	/// <summary>The <c>y</c> of the translate of the flowchart node <paramref name="id"/>.</summary>
	private static double NodeY(string svg, string id)
	{
		var at = svg.IndexOf("id=\"mermaid-flowchart-" + id + "-", StringComparison.Ordinal);
		at.Should().BeGreaterThan(0);
		var transform = svg.IndexOf("translate(", at, StringComparison.Ordinal) + "translate(".Length;
		var comma = svg.IndexOf(',', transform);
		var end = svg.IndexOf(')', comma);
		return double.Parse(svg.AsSpan(comma + 1, end - comma - 1).Trim(), CultureInfo.InvariantCulture);
	}

	private sealed class OptionsLook(LookOptions options) : IDiagramLook
	{
		public string Name => "options";

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options => options;
	}

	/// <summary><see cref="MermaidTests.BoxModule"/>, keeping the context of its last layout.</summary>
	private sealed class ContextModule : IDiagramModule
	{
		private readonly IDiagramModule _box = new MermaidTests.BoxModule();

		public DiagramRenderContext? Context { get; private set; }

		public string DiagramType => _box.DiagramType;

		public bool Detect(ReadOnlySpan<char> text) => _box.Detect(text);

		public MermaidDocument? ParseDocument(ReadOnlySpan<char> source, DiagramParseContext context) => _box.ParseDocument(source, context);

		public void WriteDocument(MermaidDocument document, System.Text.StringBuilder output) => _box.WriteDocument(document, output);

		public DiagramLayout LayoutDocument(MermaidDocument document, DiagramRenderContext context)
		{
			Context = context;
			return _box.LayoutDocument(document, context);
		}

		public void RenderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context) =>
			_box.RenderDocument(document, layout, svg, context);
	}
}
