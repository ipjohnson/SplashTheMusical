using SplashTheMusical.Benchmarks;
using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

public class ViewerRenderTests
{
	private const string Shop = "flowchart LR\n  subgraph shop [Shop]\n    orders --> db\n    subgraph inner [Inner]\n      x --> y\n    end\n  end\n  gateway --> orders\n  shop@{ view: collapsed }\n";

	private static readonly Mermaid Renderer = new(modules: [Mockup.Module]);

	private static string Read(string path) => File.ReadAllText(Path.Combine(Repository.Root(), path));

	private static ViewerDrawing Draw(string source, ViewerRequest request, RenderOptions? options = null) =>
		ViewerRender.Draw(Renderer, source, Renderer.Parse(source), request, options);

	[VerifyTest]
	public void AMockupWithStatesIsDrawnInItsFirstState()
	{
		var source = Read("corpus/mockup/states.mockup");

		var drawing = Draw(source, new ViewerRequest());

		VerifyEquivalent(drawing.States, new[] { "Empty", "List", "In Review" });
		drawing.State.Should().Be("Empty");
		drawing.Rendered.Svg.Should().Be(Renderer.Render(source, new RenderOptions { State = "Empty" }).Svg);
	}

	[VerifyTest]
	public void AStateOfTheRequestIsDrawnAndAllStatesDrawsEveryOne()
	{
		var source = Read("corpus/mockup/states.mockup");

		var list = Draw(source, new ViewerRequest { State = "List" });
		var all = Draw(source, new ViewerRequest { AllStates = true });

		list.State.Should().Be("List");
		list.Rendered.Svg.Should().Be(Renderer.Render(source, new RenderOptions { State = "List" }).Svg);
		all.State.Should().BeNull();
		all.Rendered.Svg.Should().Be(Renderer.Render(source).Svg);
	}

	[VerifyTest]
	public void AnAnimatedMockupIsGivenNoState()
	{
		var source = Read("tests/SplashTheMusical.Tests/Fixtures/Animation/settings-walk.mockup");

		var drawing = Draw(source, new ViewerRequest());

		drawing.Rendered.IsAnimated.Should().BeTrue();
		drawing.State.Should().BeNull();
		drawing.States.Should().HaveCount(2);
	}

	[VerifyTest]
	public void ADiagramWithoutStatesIsDrawnAsTheOptionsSay()
	{
		var source = "flowchart LR\n  A --> B\n";

		var drawing = Draw(source, new ViewerRequest());

		drawing.States.Should().BeEmpty();
		drawing.State.Should().BeNull();
		drawing.Groups.Should().BeEmpty();
		drawing.Rendered.Svg.Should().Be(Renderer.Render(source).Svg);
	}

	[VerifyTest]
	public void ACollapsibleFlowchartIsDrawnWithTheLevelsLayoutAndGivesItsGroups()
	{
		var levels = new RenderOptions { SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString("dread.levels") }) };

		var drawing = Draw(Shop, new ViewerRequest { Collapsible = true });
		var open = Draw(Shop, new ViewerRequest { Collapsible = true, CollapsedGroups = [] });

		drawing.Rendered.Svg.Should().Be(Renderer.Render(Shop, levels).Svg);
		open.Rendered.Svg.Should().Be(Renderer.Render(Shop, levels with { CollapsedGroups = [] }).Svg);

		// The default layout lays out by levels by itself once a render says which groups are closed.
		open.Rendered.Svg.Should().Be(Renderer.Render(Shop, new RenderOptions { CollapsedGroups = [] }).Svg);
		drawing.Groups.Should().HaveCount(2);
		VerifyEquivalent(CollapseState.FromGroups(drawing.Groups).Closed, new[] { "shop" });
	}

	[VerifyTest]
	public void TheClosedGroupsOfTheRequestReplaceTheSources()
	{
		var drawing = Draw(Shop, new ViewerRequest { Collapsible = true, CollapsedGroups = ["inner"] });

		VerifyEquivalent(CollapseState.FromGroups(drawing.Groups).Closed, new[] { "inner" });
		drawing.Rendered.Svg.Should().Contain("data-id=\"orders\"");
		drawing.Rendered.Svg.Should().NotContain("data-id=\"x\"");
	}

	[VerifyTest]
	public void WithoutCollapsibleTheClosedGroupsAndTheLayoutAreTheSources()
	{
		var drawing = Draw(Shop, new ViewerRequest { CollapsedGroups = ["inner"] });

		drawing.Groups.Should().BeEmpty();
		drawing.Rendered.Svg.Should().Be(Renderer.Render(Shop).Svg);
	}

	[VerifyTest]
	public void ADiagramWithoutGroupsKeepsItsLayoutWhenCollapsible()
	{
		var source = "stateDiagram-v2\n  [*] --> Idle\n  Idle --> Busy\n";

		var drawing = Draw(source, new ViewerRequest { Collapsible = true });

		drawing.Groups.Should().BeEmpty();
		drawing.Rendered.Svg.Should().Be(Renderer.Render(source).Svg);
	}

	[VerifyTest]
	public void TheLayoutJoinsAHostsSiteConfigUnlessItNamesALayout()
	{
		var themed = new RenderOptions { SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["theme"] = MermaidValue.FromString("forest") }) };
		var both = new RenderOptions
		{
			SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
			{
				["theme"] = MermaidValue.FromString("forest"),
				["layout"] = MermaidValue.FromString("dread.levels"),
			}),
		};
		var dagre = new RenderOptions { SiteConfig = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["layout"] = MermaidValue.FromString("dagre") }) };

		Draw(Shop, new ViewerRequest { Collapsible = true }, themed).Rendered.Svg.Should().Be(Renderer.Render(Shop, both).Svg);
		Draw(Shop, new ViewerRequest { Collapsible = true }, dagre).Rendered.Svg.Should().Be(Renderer.Render(Shop, dagre).Svg);
	}

	[VerifyTest]
	public void TheEndingAndTheLookOfTheRequestGoOnTopOfTheOptions()
	{
		var source = Read("site/public/animation/flowchart-endings.mmd");
		var paused = new RenderOptions { Animation = AnimationOptions.Default with { Autoplay = false } };

		var ending = Draw(source, new ViewerRequest { Ending = "API 1 times out" }, paused);
		var look = Draw("flowchart LR\n  A --> B\n", new ViewerRequest { Look = "midnight" });

		ending.Rendered.Svg.Should().Be(Renderer.Render(source, new RenderOptions { Animation = AnimationOptions.Default with { Autoplay = false, Ending = "API 1 times out" } }).Svg);
		ending.Rendered.Svg.Should().Contain("animation-play-state:paused");
		look.Rendered.Svg.Should().Be(Renderer.Render("flowchart LR\n  A --> B\n", new RenderOptions { Look = "midnight" }).Svg);
		look.Rendered.Svg.Should().NotBe(Renderer.Render("flowchart LR\n  A --> B\n").Svg);
	}

	[VerifyTest]
	[Row("mockup")]
	[Row("collapsible")]
	public void TheOptionsOfADrawingRenderItAgain(string kind)
	{
		var (source, request) = kind == "mockup"
			? (Read("corpus/mockup/states.mockup"), new ViewerRequest())
			: (Shop, new ViewerRequest { Collapsible = true, CollapsedGroups = ["inner"], Look = "calm" });

		var drawing = Draw(source, request, new RenderOptions { Output = SvgOutput.Attributes });

		Renderer.Render(Renderer.Parse(source), drawing.Options).Svg.Should().Be(drawing.Rendered.Svg);
	}

	[VerifyTest]
	public void TheLevelOfTheRequestIsDrawnAndGiven()
	{
		var source = Read("corpus/openapi/cells.yaml");
		var focus = "/steps/{id} > PATCH > 200 > application/json";
		var request = new ViewerRequest { Focus = focus, LevelPage = 1, LevelFilter = "request" };

		var drawing = Draw(source, request);

		var options = new RenderOptions { Focus = focus, LevelPage = 1, LevelFilter = "request" };
		drawing.Rendered.Svg.Should().Be(Renderer.Render(source, options).Svg);
		var level = NotNull(drawing.Level);
		var expected = NotNull(Renderer.Level(Renderer.Parse(source), options));
		(level.Focus, level.Page, level.Filter, level.Rows.Count).Should().Be((expected.Focus, expected.Page, expected.Filter, expected.Rows.Count));
		level.Focus.Should().Be(focus);
		drawing.Options.LevelFilter.Should().Be("request");
		Draw(source, new ViewerRequest()).Level!.Focus.Should().Be("");
		Draw(Shop, new ViewerRequest()).Level.Should().BeNull();
	}
}
