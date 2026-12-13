using System.Text.Json;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animation of architecture and C4 diagrams in docs/animation.md: their targets, natural order and auto, a C4
/// dynamic diagram's numbered relations and their ranges, the problems of each, and both outputs.
/// </summary>
public class AnimationArchitectureC4Tests
{
	private const string Architecture = """
		architecture-beta
		  group api(cloud)[API]
		  service db(database)[Database] in api
		  service server(server)[Server] in api
		  service gateway(internet)[Gateway]
		  junction hub
		  gateway:R --> L:hub
		  hub:R -[requests]- L:server
		  server:R --> L:db
		""";

	private const string Dynamic = """
		C4Dynamic
		  ContainerDb(c4, "Client database", "SQLite")
		  Container_Boundary(b, "API Application") {
		    Component(c1, "Sign In Controller", "Spring MVC Rest Controller")
		    Component(c2, "Security Component", "Spring Bean")
		  }
		  Rel(c1, c2, "Calls isAuthenticated() on")
		  Rel(c2, c4, "select * from users")
		  RelIndex(1, c4, c2, "Returns user")
		""";

	private const string Context = """
		C4Context
		  Person(customer, "Customer")
		  System(banking, "Banking System")
		  System_Ext(mail, "E-mail system")
		  SystemDb_Ext(mainframe, "Mainframe")
		  Rel(customer, banking, "Uses")
		  Rel(banking, mail, "Sends e-mail")
		  Rel(banking, mainframe, "Reads from")
		  Rel(mail, customer, "Sends e-mails to")
		""";

	[VerifyTest]
	public void AnArchitectureEdgeIsNamedByItsEndsWhicheverSidesItLeavesAndEnters()
	{
		var forward = Animate("steps:\n  - travel: hub -> Server |requests|", Architecture).Tracks.Single();
		forward.Elements.Should().Equal([new AnimationElement("hub-server", AnimationElementKind.Edge)]);
		forward.Reversed.Should().BeEmpty();

		var reply = Animate("steps:\n  - travel: Server -> hub", Architecture).Tracks.Single();
		reply.Elements.Should().Equal([new AnimationElement("hub-server", AnimationElementKind.Edge)]);
		reply.Reversed.Should().Equal(reply.Elements);

		Animate("steps:\n  - show: [API, Database, hub]", Architecture).Tracks.SelectMany(t => t.Elements).ToList().Should().Equal(
		[
			new AnimationElement("api", AnimationElementKind.Group),
			new AnimationElement("db", AnimationElementKind.Node),
			new AnimationElement("hub", AnimationElementKind.Node),
		]);
	}

	[VerifyTest]
	public void ArchitectureAutoWalksEachEdgeAndBuildRevealsBreadthFirst()
	{
		var auto = Animate("auto", Architecture);
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => t.Property).Distinct().Should().Equal([AnimationProperty.Opacity, AnimationProperty.Travel]);
		auto.Steps.Should().Equal(Animate("walk", Architecture).Steps);

		var build = Animate("build", Architecture);
		var shown = build.Tracks.Select(t => $"{t.Target}@{t.Begin.TotalSeconds}").ToList();
		shown.Should().Equal(["gateway@0", "hub@1", "gateway-->hub@1", "server@2", "api@2", "hub-->server@2", "db@3", "server-->db@3"], $"{string.Join(", ", shown)}");
	}

	[VerifyTest]
	public void ArchitectureProblemsNameWhatTheDiagramHas()
	{
		var unknown = Animate("steps:\n  - show: Databse", Architecture).Problems.Single();
		unknown.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		unknown.Message.Should().StartWith("'Databse' names no service, junction, group or edge of the architecture diagram");
		unknown.Suggestion.Should().Be("Database");

		Animate("steps:\n  - travel: Gateway -> Database", Architecture).Problems.Single().Message
			.Should().Be("Gateway has no edge to Database. Gateway has edges to hub");
	}

	[VerifyTest]
	public void AC4DynamicDiagramPlaysItsRelationsInTheirNumberedOrder()
	{
		var auto = Animate("auto", Dynamic);

		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		Steps(auto, "0-1 Calls isAuthenticated() on c1>c2", "1-2 select * from users c2>c4", "2-3 Returns user c4>c2");
		auto.Tracks.Select(t => t.Target).Should().Equal(["1", "2", "3"]);
		auto.Tracks.Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);
		Animate("walk", Dynamic).Steps.Should().Equal(auto.Steps);
	}

	[VerifyTest]
	public void AC4DynamicRangeNamesItsRelationsInOrderAndABadOneIsAProblem()
	{
		var played = Animate("steps:\n  - play: 1..3\n    mark: { \"2\": warn }", Dynamic);
		played.Problems.Should().BeEmpty($"{string.Join('\n', played.Problems)}");
		played.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => t.Elements.Single().Id).Should().Equal(["rel:1", "rel:2", "rel:3"]);
		played.Tracks.Single(t => t.Property == AnimationProperty.Role).Elements.Select(e => e.Id).Should().Equal(["rel:2"]);
		Animate("steps:\n  - show: c2 -> c4", Dynamic).Tracks.Single().Elements.Select(e => e.Id).Should().Equal(["rel:2"]);
		Animate("steps:\n  - show: Security Component", Dynamic).Tracks.Single().Target.Should().Be("c2");

		Animate("steps:\n  - show: 3..1", Dynamic).Problems.Single().Message
			.Should().Be("'3..1' names no range of relations: write <first>..<last> with the first from 1 to the last and the last up to 3");
		Animate("steps:\n  - show: 4", Dynamic).Problems.Single().Message.Should().Be("'4' names no relation: write a number from 1 to 3");
		var expanded = Mermaid.Default.ExpandAnimation(Source("steps:\n  - play: 1..2", Dynamic));
		expanded.Should().Contain("- target: \"1\"\n      travel:", expanded);
		expanded.Should().Contain("- target: \"2\"\n      travel:", expanded);
	}

	[VerifyTest]
	public void OtherC4DiagramsNameARelationByItsEndsAndWalkTheirRelations()
	{
		Animate("steps:\n  - travel: Customer -> Banking System |Uses|", Context).Tracks.Single().Elements.Select(e => e.Id).Should().Equal(["rel:1"]);
		var numbered = Animate("steps:\n  - show: 1..2", Context).Problems.Single();
		numbered.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		numbered.Message.Should().StartWith("'1..2' names no element, boundary or relation of the C4 diagram");

		var auto = Animate("auto", Context);
		auto.Tracks.Select(t => t.Property).Distinct().Should().Equal([AnimationProperty.Opacity, AnimationProperty.Travel]);
		auto.Steps.Should().Equal(Animate("walk", Context).Steps);
	}

	[VerifyTest]
	public void ArchitectureStepsAndHighlightsPlayInBothOutputs()
	{
		var source = Source(
			"steps:\n  - travel: Gateway -> hub -> Server \"GET /orders\"\n    mark: { Server: ok, server -> db: warn }\n    badge: { at: Database, text: slow }\n  - callout: { at: API, text: one region }\n    draw: hub -> server\nhighlights:\n  - node: Database\n    as: fail\n  - flow: Server -> Database",
			Architecture);
		var svg = Mermaid.Default.RenderSvg(source);
		var animated = Mermaid.Default.Render(source).Animation!;

		Mermaid.Default.Parse(source).Animation!.Problems.Should().BeEmpty();
		var ids = animated.Layers.Select(l => l.Id).ToList();
		// The marks and the badge never change, so the static layers draw them.
		foreach (var id in (string[])["gateway-hub~token-0", "hub-server~token-0", "hub-server", "server-db", "db", "static:0", "api~callout-0", "hub-server~draw-0"])
		{
			ids.Should().Contain(id, $"{string.Join(", ", ids)}");
		}

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		svg.Should().Contain("class=\"stm-anim stm-anim-");
		svg.Should().Contain("data-edge=\"true\"");
		svg.Should().Contain("class=\"stm-states\"");
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(animated.FrameAtStep(0));
	}

	[VerifyTest]
	public void C4StepsPlayInBothOutputs()
	{
		var source = Source("steps:\n  - play: 1..2\n    mark: { \"2\": warn, c4: fail }\n  - play: 3\n    callout: { at: \"3\", text: one row }\n    focus: [b]", Dynamic);
		var svg = Mermaid.Default.RenderSvg(source);
		var animated = Mermaid.Default.Render(source).Animation!;

		var ids = animated.Layers.Select(l => l.Id).ToList();
		// The focus lights the boundary, so only the elements it dims have tracks.
		foreach (var id in (string[])["rel:1", "rel:2", "rel:3", "c1", "c2", "c4", "rel:1~draw-0", "rel:2~link-0", "c4~mark-0", "rel:3~callout-0"])
		{
			ids.Should().Contain(id, $"{string.Join(", ", ids)}");
		}

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		svg.Should().Contain("data-edge=\"true\"");
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(animated.FrameAtStep(1));
	}

	[VerifyTest]
	public void C4HighlightsAndFlowsPlayInBothOutputs()
	{
		var source = Source("preset: auto\nhighlights:\n  - node: Banking System\n    as: ok\n  - path: customer -> banking -> mail\n  - flow: banking -> mainframe", Context);
		var animation = Mermaid.Default.Parse(source).Animation!;
		var svg = Mermaid.Default.RenderSvg(source);
		var animated = Mermaid.Default.Render(source).Animation!;

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Where(t => t.Property == AnimationProperty.Scale).SelectMany(t => t.Elements).Select(e => e.Id).Should().Contain("banking");
		animated.Layers.Select(l => l.Id).Should().Contain("rel:3");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		svg.Should().Contain("data-edge=\"true\"");
		SvgDocuments.Checked(svg);
	}

	[VerifyTest]
	public void AStillDiagramDrawsNoAnimationMarkup()
	{
		foreach (var body in (string[])[Architecture, Dynamic, Context])
		{
			var svg = Mermaid.Default.RenderSvg(body);
			svg.Should().NotContain("stm-anim");
			svg.Should().NotContain("data-edge");
		}
	}

	[VerifyTest]
	public void AServiceScalesAboutItsIconAndTitleInTheManifest()
	{
		var animated = Mermaid.Default.Render(Source("steps:\n  - highlight: Database", Architecture)).Animation!;
		var still = Mermaid.Default.RenderSvg(Architecture);

		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var layer = manifest.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "db");
		var center = layer.GetProperty("center").EnumerateArray().Select(v => v.GetDouble()).ToList();
		var at = still.IndexOf("id=\"mermaid-service-db\"", StringComparison.Ordinal);
		var translate = still[(still.IndexOf("translate(", at, StringComparison.Ordinal) + "translate(".Length)..still.IndexOf(')', at)].Split(',');
		var (x, y) = (double.Parse(translate[0], System.Globalization.CultureInfo.InvariantCulture), double.Parse(translate[1], System.Globalization.CultureInfo.InvariantCulture));
		// The icon is 80 square and the title is centred under it.
		center[0].Should().BeApproximately(x + 40, 0.5);
		center[1].Should().BeGreaterThan(y + 45);
		center[1].Should().BeLessThan(y + 60);
	}
}
