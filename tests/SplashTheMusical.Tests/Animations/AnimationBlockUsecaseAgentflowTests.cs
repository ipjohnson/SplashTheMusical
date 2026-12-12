using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Block, use case and agentflow diagrams, which animate as a flowchart does: what a route and a <c>|text|</c> name on
/// each, their natural order and auto, and both outputs and the frames that draw a corpus case of each.
/// </summary>
public class AnimationBlockUsecaseAgentflowTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static string Block => Corpus("block/mermaider-block-labelled-edges.mmd");

	private static string Usecase => Corpus("usecase/docs-usecase-002.mmd");

	private static string Agentflow => Corpus("agentflow/docs-agentflow-002.mmd");

	private const string BlockStory = """
		steps:
		  - travel: Client -> API -> Queue
		  - mark: { Worker: fail }
		    highlight: Database
		  - travel: Worker -> DB |write|
		""";

	private const string UsecaseStory = """
		steps:
		  - travel: Customer -> Checkout
		    label: The customer checks out
		  - travel: Checkout -> Browse |include|
		  - mark: { Track delivery: ok, Support -> Track: ok }
		""";

	private const string AgentflowStory = """
		steps:
		  - travel: Release brief -> Drafting Agent -> Review Agent
		  - travel: check -> Accurate? -> Publish
		    label: Reviewed and published
		  - fail: lookup
		""";

	private const string Composite = """
		block-beta
		  columns 3
		  A space:2
		  block:G
		    B
		    C
		  end
		  A --> B
		  B --> C
		""";

	private const string Collapsed = """
		agentflow-beta TB
		  flow researcher["Research Agent"]
		    patterns["Pattern Research"]
		  end
		  flow reviewer["Review Agent"]
		    validate["validate_patterns"]
		    patterns --> validate
		  end
		  reviewer@{ view: "collapsed" }
		""";

	[Test]
	public void ABlockRouteNamesEdgesByTheirEndsAndText()
	{
		var animation = Animate(BlockStory, Block);

		Steps(animation, "0-1 request Client>Queue", "1-2 Worker", "2-3 write Worker>DB");
		animation.Tracks.Select(t => (t.Target, string.Join(' ', t.Elements.Select(e => e.Id)))).Should().Equal(
		[
			("Client-->API", "1-Client-API"),
			("API-->Queue", "1-API-Queue"),
			("Worker", "Worker"),
			("DB", "DB"),
			("Worker-->DB |write|", "1-Worker-DB"),
		]);
		Animate("steps:\n  - travel: Worker -> DB |read|", Block).Problems.Single().Message.Should().Be("Worker has no edge to DB with the text 'read'. Its edges with DB have 'write'");
	}

	[Test]
	public void ABlockAutoWalksEachEdgeAndBuildShowsAComposite()
	{
		Walks(Animate("auto", Block), Animate("walk", Block));

		// A composite block is a group, which comes with its first block.
		var build = Mermaid.Default.Parse(Source("build", Composite)).Animation!;
		Shown(build).Should().Equal(["A", "B G 1-A-B", "C 1-B-C"]);
	}

	[Test]
	public void AUseCaseRouteNamesARelationshipByItsEndsAndItsLabel()
	{
		var animation = Animate(UsecaseStory, Usecase);

		Steps(animation, "0-1 The customer checks out Customer>Checkout", "1-2 include Checkout>Browse", "2-3 Track delivery");
		animation.Tracks.Select(t => (t.Target, string.Join(' ', t.Elements.Select(e => e.Id)))).Should().Equal(
		[
			("Customer-->Checkout", "edge-1"),
			("Checkout-->Browse |include|", "edge-4"),
			("Track", "Track"),
			("Support-->Track", "edge-3"),
		]);
		Walks(Animate("auto", Usecase), Animate("walk", Usecase));

		// A boundary is a group, which comes with its first member.
		Shown(Mermaid.Default.Parse(Source("build", Usecase)).Animation!).Should().Equal(
			["Customer Support", "Browse Checkout Track Storefront Fulfilment edge-0 edge-1 edge-2 edge-3", "edge-4"]);
	}

	[Test]
	public void AnAgentflowRouteNamesItsFlowsAndACollapsedOne()
	{
		var animation = Animate(AgentflowStory, Agentflow);

		Steps(animation, "0-1 Release brief → Review Agent brief>reviewer", "1-2 Reviewed and published check>publish", "2-3 changelog_search");
		animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => (t.Target, string.Join(' ', t.Elements.Select(e => e.Id)))).Should().Equal(
		[
			("brief-->writer", "L_brief_writer_0"),
			("writer-->reviewer", "L_writer_reviewer_0"),
			("check-->ok", "L_check_ok_0"),
			("ok-->publish", "L_ok_publish_0"),
		]);
		Walks(Animate("auto", Agentflow), Animate("walk", Agentflow));

		// A collapsed flow is a node that hides what it holds, and an edge to what it hides runs to it.
		var collapsed = Animate("steps:\n  - travel: Pattern Research -> Review Agent", Collapsed);
		collapsed.Problems.Should().BeEmpty($"{string.Join('\n', collapsed.Problems)}");
		collapsed.Tracks.Single().Elements.Single().Id.Should().Be("L_patterns_validate_0");
		Animate("steps:\n  - show: validate", Collapsed).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[Test]
	[Arguments("block")]
	[Arguments("usecase")]
	[Arguments("agentflow")]
	public void EachTypeBuildsToItsStill(string type)
	{
		var source = Source("build", Diagram(type));
		var animated = Mermaid.Default.Render(source).Animation!;
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		animated.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation.Problems)}");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		animated.FrameAt(animated.Animation.Duration).Should().Be(still);

		// At the start every element the build shows is hidden, an edge's label apart from its path, and each step's end
		// shows more of them.
		var shown = animated.Animation.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).ToHashSet();
		var hidden = Enumerable.Range(0, animated.Animation.Steps.Count).Select(n => HiddenLayers(XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(n))))).ToList();
		HiddenLayers(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)))).Should().BeGreaterThanOrEqualTo(shown.Count);
		hidden.Should().Equal(hidden.Distinct().OrderDescending().ToList());
		hidden[^1].Should().Be(HiddenLayers(XDocument.Parse(still)));
	}

	[Test]
	[Arguments("block", "Worker~mark-0", "1-Client-API")]
	[Arguments("usecase", "Track~mark-0", "edge-1")]
	[Arguments("agentflow", "lookup~mark-0", "L_brief_writer_0")]
	public void BothOutputsPlayTheStory(string type, string mark, string travelled)
	{
		var source = Source(Story(type), Diagram(type));
		var rendered = Mermaid.Default.Render(source);
		var animated = rendered.Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		var layers = manifest.RootElement.GetProperty("layers").EnumerateArray().Select(l => l.GetProperty("id").GetString()).ToList();
		layers.Should().Contain(mark);
		layers.Should().Contain(travelled);
		rendered.Svg.Should().Contain("class=\"stm-animation\"");
		rendered.Svg.Should().Contain("stm-anim-dot");
		still.Should().NotContain("stm-anim-");
		SvgDocuments.Checked(rendered.Svg);

		// Each step's end shows the highlights of its own travels and no other's, and the frame at its end is its still.
		var steps = animated.Animation!.Steps;
		var frames = new List<string>();
		for (var n = 0; n < steps.Count; n++)
		{
			var step = steps[n];
			var frame = SvgDocuments.Checked(animated.FrameAtStep(n));
			var travels = animated.Animation.Tracks.Count(t => t.Property == AnimationProperty.Travel && t.Travel!.Begin >= step.Begin && t.Travel.Begin < step.End);
			Count(frame, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(travels, $"step {n}");
			frame.Should().Be(animated.FrameAt(step.End));
			frames.Should().NotContain(frame);
			frames.Add(frame);
		}
	}

	[Test]
	[Arguments("block", "path: Client -> API -> Queue")]
	[Arguments("usecase", "path: Customer -> Checkout -> Browse")]
	[Arguments("agentflow", "path: Drafting Agent -> Review Agent")]
	public void EachTypeTakesHighlights(string type, string path)
	{
		var source = Source($"highlights:\n  - {path}\n    as: ok", Diagram(type));
		var rendered = Mermaid.Default.Render(source);

		rendered.Animation!.Animation!.Problems.Should().BeEmpty($"{string.Join('\n', rendered.Animation.Animation.Problems)}");
		rendered.Svg.Should().Contain("stm-anim-");
		SvgDocuments.Checked(rendered.Animation.FrameAtStep(0));
	}

	[Test]
	public void AnIncludeRelationshipTravelsInItsOwnLineColourInBothOutputs()
	{
		var source = Source("steps:\n  - travel: Checkout -> Browse |include|", Usecase);
		var rendered = Mermaid.Default.Render(source);
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(source, Attributes));
		var frame = XDocument.Parse(SvgDocuments.Checked(rendered.Animation!.FrameAtStep(0)));
		var include = Stroke(still.Descendants().Single(e => (string?)e.Attribute("data-id") == "edge-4" && e.Name.LocalName == "path"));

		include.Should().NotBe(Stroke(still.Descendants().Single(e => (string?)e.Attribute("data-id") == "edge-1" && e.Name.LocalName == "path")));
		XDocument.Parse(rendered.Svg).Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Contains("stm-anim-trail", StringComparison.Ordinal))
			.Select(Stroke).Should().Equal([include]);
		frame.Descendants().Where(e => (string?)e.Attribute("stroke-opacity") == "0.6").Select(Stroke).Should().Equal([include]);

		static string? Stroke(XElement element) => ((string?)element.Attribute("stroke"))?.ToLowerInvariant();
	}

	[Test]
	public void ANoteOfAUseCaseIsNoTarget()
	{
		var problem = Animate("steps:\n  - show: note-0", "usecase-beta\n  actor A\n  A --> B\n  note for B \"hi\"\n").Problems.Single();

		problem.Message.Should().Be("'note-0' names no node, subgraph or edge of the use case diagram: write an id or a label the source gives, class:<name>, nodes, edges or a route such as A -> B. Its nodes are A and B");
	}

	private static string Diagram(string type) => type switch
	{
		"block" => Block,
		"usecase" => Usecase,
		_ => Agentflow,
	};

	private static string Story(string type) => type switch
	{
		"block" => BlockStory,
		"usecase" => UsecaseStory,
		_ => AgentflowStory,
	};

	private static string Corpus(string name) => File.ReadAllText(Repository.Resolve("corpus/" + name));

	/// <summary>The elements each step of a build shows, by the time each is fully shown.</summary>
	private static List<string> Shown(DiagramAnimation animation) =>
		[.. animation.Steps.Select(step => string.Join(' ', animation.Tracks
			.Where(t => t.Property == AnimationProperty.Opacity && t.Keyframes[^1].At > step.Begin && t.Keyframes[^1].At <= step.End)
			.SelectMany(t => t.Elements.Select(e => e.Id))))];

	/// <summary>The groups a frame draws at an opacity of 0.</summary>
	private static int HiddenLayers(XDocument frame) => frame.Descendants().Count(e => (string?)e.Attribute("opacity") == "0");

	private static int Count(string text, string part)
	{
		var count = 0;
		for (var at = text.IndexOf(part, StringComparison.Ordinal); at >= 0; at = text.IndexOf(part, at + part.Length, StringComparison.Ordinal))
		{
			count++;
		}

		return count;
	}

	/// <summary>Checks that <paramref name="auto"/> shows and travels each link as <paramref name="walk"/> does.</summary>
	private static void Walks(DiagramAnimation auto, DiagramAnimation walk)
	{
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => t.Property).Distinct().Should().Equal([AnimationProperty.Opacity, AnimationProperty.Travel]);
		auto.Steps.Should().Equal(walk.Steps);
	}
}
