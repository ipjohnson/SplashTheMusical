using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Looks;

/// <summary>
/// <see cref="LookOptions.EnhancedTypes"/> and the two ways back to mermaid.js's drawing, the look <c>mermaid</c> and
/// <c>%% @look mermaid</c>, with a pie chart that has an enhanced drawing for the test.
/// </summary>
public class EnhancedTypesTests
{
	private const string Pie = "pie\n\"a\" : 1\n\"b\" : 2\n";
	private const string AsMermaid = "%% @look mermaid\n" + Pie;
	private const string Mark = "enhanced-pie";

	private static readonly SvgOutput[] Outputs = [SvgOutput.Stylesheet, SvgOutput.Attributes];

	private static readonly EnhancedLook Enhanced = new();

	private static Mermaid Host(bool locked = false) =>
		new(new MermaidOptions { Look = Enhanced.Name, LockLook = locked }, [new EnhancedPieModule()], looks: [Enhanced]);

	[VerifyTest]
	public void TheEnhancedDrawingGivesWayToTheSourcesLookMermaid()
	{
		foreach (var output in Outputs)
		{
			var options = new RenderOptions { Output = output };
			var mermaidJs = new Mermaid(new MermaidOptions { Look = "mermaid" }, [new EnhancedPieModule()]).RenderSvg(Pie, options);

			mermaidJs.Should().NotContain(Mark);
			SvgDocuments.Checked(Host().RenderSvg(Pie, options)).Should().Contain(Mark);
			Host().RenderSvg(AsMermaid, options).Should().Be(mermaidJs);
			Host().RenderSvg(Pie, options with { Look = "mermaid" }).Should().Be(mermaidJs);
			Host().Render(AsMermaid, options).Svg.Should().Be(mermaidJs);
		}
	}

	[VerifyTest]
	public void ALockedLookIsKept()
	{
		var host = Host(locked: true);
		var enhanced = host.RenderSvg(Pie);

		enhanced.Should().Contain(Mark);
		host.RenderSvg(AsMermaid).Should().Be(enhanced);
		host.RenderSvg(AsMermaid, new RenderOptions { Look = "calm" }).Should().Be(host.RenderSvg(Pie, new RenderOptions { Look = "calm" }));
		host.RenderSvg(AsMermaid, new RenderOptions { DiagramLook = StmLook.Calm }).Should().Be(host.RenderSvg(Pie, new RenderOptions { Look = "calm" }));
		host.ResolveStyles(host.Parse("%% @look calm\n" + Pie)).Key.Should().Be(host.ResolveStyles("pie").Key);
	}

	[VerifyTest]
	public void TheSourcesLookWinsOverTheLookOfTheRender()
	{
		var calm = Mermaid.Default.RenderSvg(Pie, new RenderOptions { Look = "calm" });
		const string Source = "%% @look calm\n" + Pie;

		Mermaid.Default.RenderSvg(Source).Should().Be(calm);
		Mermaid.Default.RenderSvg(Source, new RenderOptions { Look = "neon" }).Should().Be(calm);
		Mermaid.Default.RenderSvg(Source, new RenderOptions { DiagramLook = StmLook.Neon }).Should().Be(calm);
		Mermaid.Default.ResolveStyles(Mermaid.Default.Parse(Source)).Key.Should().Be(Mermaid.Default.ResolveStyles("pie", new RenderOptions { Look = "calm" }).Key);
	}

	[VerifyTest]
	[Row("gantt\ndateFormat YYYY-MM-DD\n%% @look calm\nTask :a, 2027-01-04, 3d\n")]
	[Row("flowchart TD\nA --> B\n%% @look neon\n%% @look calm\n")]
	public void TheLastLookCountsWhereverItStands(string source)
	{
		var options = new RenderOptions { Now = new DateTimeOffset(2027, 1, 5, 0, 0, 0, TimeSpan.Zero) };
		var plain = string.Concat(source.Split('\n').Where(line => !line.StartsWith("%%", StringComparison.Ordinal)).Select(line => line + "\n"));

		Mermaid.Default.RenderSvg(source, options).Should().Be(Mermaid.Default.RenderSvg(plain, options with { Look = "calm" }));
	}

	[VerifyTest]
	public void AnAnimatedSourceDrawsInItsLook()
	{
		const string FrontMatter = "---\nanimation: auto\n---\n";
		const string Flowchart = "flowchart LR\nA --> B\n";
		foreach (var output in Outputs)
		{
			var named = Mermaid.Default.Render(FrontMatter + Flowchart, new RenderOptions { Look = "calm", Output = output });

			var rendered = Mermaid.Default.Render(FrontMatter + "%% @look calm\n" + Flowchart, new RenderOptions { Output = output });

			rendered.IsAnimated.Should().BeTrue();
			rendered.Svg.Should().Be(named.Svg);
			rendered.Animation!.Base.Should().Be(named.Animation!.Base);
		}
	}

	[VerifyTest]
	public void ALookOfAnotherInstanceIsFoundByTheOneThatDraws()
	{
		const string Source = "%% @look " + TestLook.LookName + "\n" + Pie;
		var host = new Mermaid(looks: [TestLook.Instance]);

		Mermaid.Default.TryParse(Source, out var document, out var diagnostics).Should().BeTrue();
		diagnostics.Should().HaveCount(1);
		host.TryParse(Source, out _, out var known).Should().BeTrue();
		known.Should().BeEmpty();

		var warnings = new List<MermaidDiagnostic>();
		host.RenderSvg(NotNull(document), new RenderOptions { Diagnostics = warnings }).Should().Be(host.RenderSvg(Pie, new RenderOptions { Look = TestLook.LookName }));
		warnings.Should().BeEmpty();
	}

	[VerifyTest]
	public void AColourSchemeIsALook()
	{
		Mermaid.Default.TryParse("%% @look scheme-nord\n" + Pie, out var document, out var diagnostics).Should().BeTrue();

		diagnostics.Should().BeEmpty();
		Mermaid.Default.RenderSvg(NotNull(document)).Should().Be(Mermaid.Default.RenderSvg(Pie, new RenderOptions { Look = "scheme-nord" }));
	}

	[VerifyTest]
	public void ANameThatIsNoLookIsOneWarningAndDrawsTheHostsLook()
	{
		const string Source = "%% @look plaid\n" + Pie;
		const string Warning = "1:10: warning: '@look' takes the name of a look, and no look is named 'plaid'.";

		Host().TryParse(Source, out var document, out var parsed).Should().BeTrue();
		parsed.Select(d => d.ToString()).Should().Equal([Warning]);
		parsed[0].Length.Should().Be("plaid".Length);

		// A host that gives the render the parse's problems, as the Flutter viewer does, has the warning once.
		var both = new List<MermaidDiagnostic>(parsed);
		Host().RenderSvg(NotNull(document), new RenderOptions { Diagnostics = both }).Should().Be(Host().RenderSvg(Pie));
		both.Should().HaveCount(1);

		var rendered = new List<MermaidDiagnostic>();
		Host().Render(Source, new RenderOptions { Diagnostics = rendered });
		rendered.Select(d => d.ToString()).Should().Equal([Warning]);

		var locked = new List<MermaidDiagnostic>();
		Host(locked: true).RenderSvg(Source, new RenderOptions { Diagnostics = locked });
		locked.Should().BeEmpty();
	}

	[VerifyTest]
	public void StrictStylingDropsTheSourcesLook()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var strict = new RenderOptions { StrictStyling = new StrictStyling(), Diagnostics = diagnostics };

		Host().RenderSvg(AsMermaid, strict).Should().Be(Host().RenderSvg(Pie));
		diagnostics.Select(d => d.Message).Should().Equal(["Strict styling dropped @look mermaid."]);
		Host().ResolveStyles(Host().Parse("%% @look calm\n" + Pie), strict).Config.Theme.Should().Be(Host().ResolveStyles("pie").Config.Theme);

		var refused = Throws<MermaidParseException>(() => Host().RenderSvg(AsMermaid, new RenderOptions { StrictStyling = new StrictStyling { Mode = StrictStylingMode.Refuse } }));
		refused.Message.Should().Contain("@look mermaid");
	}

	[VerifyTest]
	public void EveryLookOfStmsOwnHoldsTheSameTypesAndTheLookMermaidNone()
	{
		LookOptions.Default.EnhancedTypes.Should().BeEmpty();
		((IDiagramLook)MermaidJsLook.Default).Options.EnhancedTypes.Should().BeEmpty();
		IDiagramLook[] looks = [StmDefaultLook.Instance, .. StmLook.All, .. ColorSchemeLook.BuiltIn, new ColorSchemeLook("host", new ColorScheme("#ffffff", "#111827"))];
		foreach (var look in looks)
		{
			VerifyEquivalent(look.Options.EnhancedTypes, EnhancedDiagrams.Types);
		}

		var types = Mermaid.CoreModules.Select(m => m.DiagramType).ToHashSet();
		EnhancedDiagrams.Types.Where(type => !types.Contains(type)).Should().BeEmpty();
	}

	/// <summary>The look <c>stm</c> with the pie chart among its enhanced types.</summary>
	private sealed class EnhancedLook : IDiagramLook
	{
		public string Name => "enhanced";

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options { get; } = new() { EnhancedTypes = ["pie"] };
	}

	/// <summary>The core's pie chart, with a group of its own after it in the enhanced drawing.</summary>
	private sealed class EnhancedPieModule : IDiagramModule
	{
		private static readonly IDiagramModule Core = PieModule.Instance;

		public string DiagramType => Core.DiagramType;

		public bool Detect(ReadOnlySpan<char> text) => Core.Detect(text);

		public MermaidDocument? ParseDocument(ReadOnlySpan<char> source, DiagramParseContext context) => Core.ParseDocument(source, context);

		public void WriteDocument(MermaidDocument document, System.Text.StringBuilder output) => Core.WriteDocument(document, output);

		public DiagramLayout LayoutDocument(MermaidDocument document, DiagramRenderContext context) => Core.LayoutDocument(document, context);

		public void RenderDocument(MermaidDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context)
		{
			Core.RenderDocument(document, layout, svg, context);
			if (context.Look.Enhances(DiagramType))
			{
				svg.StartElement("g");
				svg.WriteAttribute("id", Mark);
				svg.EndElement();
			}
		}
	}
}
