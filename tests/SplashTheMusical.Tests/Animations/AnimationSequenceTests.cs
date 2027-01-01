using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The sequence actions of docs/animation.md, play and note, the message ranges, the notes and activations as targets,
/// and ZenUML diagrams, which take the same forms: their expansion, problems, natural order, and both outputs and the
/// frames that draw them.
/// </summary>
public class AnimationSequenceTests
{
	private const string Orders = """
		sequenceDiagram
		  participant Browser
		  participant API
		  participant Cache
		  participant DB
		  Browser->>+API: GET /orders
		  API->>Cache: get orders
		  Cache-->>API: miss
		  Note right of Cache: cold start
		  API->>DB: SELECT orders
		  DB-->>API: rows
		  API->>Cache: set orders
		  API-->>-Browser: 200 OK
		""";

	private const string Story = """
		steps:
		  - label: The first request misses the cache
		    play: msg:1..msg:3
		    mark: { "msg:3": warn }
		  - label: The database answers, and the cache keeps a copy
		    play: msg:4..msg:7
		    note: { span: msg:4..msg:5, text: 38 ms, as: warn }
		""";

	private const string ZenUml = """
		zenuml
		  Client
		  API
		  DB
		  Client->API.getOrders() {
		    rows = DB.query()
		    return rows
		  }
		  Client->API: thanks
		""";

	[VerifyTest]
	public void PlayDrawsEachMessageOfARangeInAnEqualShareOfItsStep()
	{
		var animation = Animate(Story, Orders);

		Steps(animation, "0-1 The first request misses the cache Browser>API", "1-2 The database answers, and the cache keeps a copy API>DB");
		var travels = animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).ToList();
		travels.Select(t => t.Target).Should().Equal(["msg:1", "msg:2", "msg:3", "msg:4", "msg:5", "msg:6", "msg:7"]);
		travels.Select(t => t.Travel!.Link).Distinct().Should().Equal([AnimationLinkChange.Draw]);
		travels.Select(t => t.Travel!.Dot).Distinct().Should().Equal([(AnimationDot?)null]);
		travels[1].Begin.Should().Be(Seconds(1 / 3.0));
		travels[4].Begin.Should().Be(Seconds(1.25));
		travels[6].End.Should().Be(Seconds(2));
	}

	[VerifyTest]
	public void AMarkOfAPlayedMessageShowsFromTheMiddleOfItsShare()
	{
		var animation = Animate(Story, Orders);

		var role = animation.Tracks.Single(t => t.Property == AnimationProperty.Role);
		role.Elements.Select(e => e.Id).Should().Equal(["msg:3"]);
		role.Keyframes.Select(k => k.At).Should().Equal([TimeSpan.Zero, Seconds(0.8333333)]);
		role.Keyframes[0].Value.Should().Be(AnimationNone.Instance);
		var unplayed = Animate("steps:\n  - mark: { \"msg:3\": warn }\n    play: msg:1", Orders);
		unplayed.Tracks.Single(t => t.Property == AnimationProperty.Role).Keyframes.Select(k => k.At).Should().Equal([TimeSpan.Zero]);
	}

	[VerifyTest]
	public void ANoteBracketsItsSpanUntilTheNextStepBegins()
	{
		var animation = Animate(Story + "\n  - show: Browser", Orders);

		var note = animation.Tracks.Single(t => t.Property == AnimationProperty.Note);
		note.Elements.Select(e => e.Id).Should().Equal(["msg:4", "msg:5"]);
		note.Keyframes.Select(k => k.At).Should().Equal([TimeSpan.Zero, Seconds(1), Seconds(2)]);
		note.Keyframes[1].Value.Should().Be(new AnimationNote("38 ms", AnimationRole.Warn));
		note.Keyframes[2].Value.Should().Be(AnimationNone.Instance);
		var expanded = Mermaid.Default.ExpandAnimation(Source(Story, Orders));
		expanded.Should().Contain("- target: \"msg:4..msg:5\"\n      note:\n        - { at: 0s, value: none }\n        - { at: 1s, value: { text: 38 ms, as: warn } }", expanded);
		Mermaid.Default.Parse(expanded).Animation!.Tracks.Should().HaveCount(animation.Tracks.Count - 1);
	}

	[VerifyTest]
	public void ANoteIsDrawnRightOfTheDiagramInBothOutputsAndItsStepsFrame()
	{
		var source = Source(Story, Orders);
		var svg = Mermaid.Default.RenderSvg(source);
		var animated = Mermaid.Default.Render(source).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		svg.Should().Contain("class=\"stm-attention stm-attention-note\"");
		SvgDocuments.Checked(svg);
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		manifest.RootElement.GetProperty("names").GetProperty("msg:4~note-0").GetString().Should().Be("38 ms");
		Notes(animated.FrameAtStep(0)).Should().BeEmpty();
		Notes(animated.FrameAtStep(1)).Should().Equal(["38 ms"]);

		var frame = XDocument.Parse(animated.FrameAtStep(1));
		var bracket = frame.Descendants().First(e => e.Attribute("class")?.Value == "stm-attention stm-attention-note").Elements().First(e => e.Name.LocalName == "path");
		var x = double.Parse(bracket.Attribute("d")!.Value[1..bracket.Attribute("d")!.Value.IndexOf(',', StringComparison.Ordinal)], System.Globalization.CultureInfo.InvariantCulture);
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(Orders, new RenderOptions { Output = SvgOutput.Attributes }));
		var box = still.Root!.Attribute("viewBox")!.Value.Split(' ').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture)).ToList();
		x.Should().BeGreaterThan(box[0] + box[2], "the bracket is clear of the diagram");
	}

	[VerifyTest]
	public void ARangeNamesItsMessagesInOrderAndABadOneIsAProblem()
	{
		Animate("steps:\n  - show: msg:2..msg:4", Orders).Tracks.Single().Elements.Select(e => e.Id).Should().Equal(["msg:2", "msg:3", "msg:4"]);

		var backwards = Animate("steps:\n  - show: msg:4..msg:2", Orders).Problems.Single();
		backwards.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		backwards.Message.Should().Be("'msg:4..msg:2' names no range of messages: write msg:<first>..msg:<last> with the first from 1 to the last and the last up to 7");
		Animate("steps:\n  - show: msg:1..msg:9", Orders).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
		Animate("steps:\n  - show: msg:1..3", Orders).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);
	}

	[VerifyTest]
	public void NotesAndActivationsAreTargetsByNumberOrText()
	{
		Animate("steps:\n  - show: note:1", Orders).Tracks.Single().Elements.Should().Equal([new AnimationElement("note:1", AnimationElementKind.Note)]);
		Animate("steps:\n  - show: cold start", Orders).Tracks.Single().Target.Should().Be("note:1");
		Animate("steps:\n  - highlight: activation:1", Orders).Tracks.Single().Elements.Should().Equal([new AnimationElement("activation:1", AnimationElementKind.Activation)]);

		Animate("steps:\n  - show: note:2", Orders).Problems.Single().Message.Should().Be("'note:2' names no note: write note:<n> with n from 1 to 1");
		Animate("steps:\n  - show: activation:1", "sequenceDiagram\n  A->>B: hi").Problems.Single().Message
			.Should().Be("the sequence diagram has no activations: write activation:<n> only on a diagram that draws activations");
		var marked = Animate("steps:\n  - mark: { \"note:1\": warn }", Orders).Problems.Single();
		marked.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
	}

	[VerifyTest]
	public void ANoteOrAnActivationComesWithTheMessageBeforeIt()
	{
		var animation = Animate("build", Orders);

		var shown = animation.Tracks.Select(t => $"{t.Target}@{t.Begin.TotalSeconds}").ToList();
		shown.Should().Contain("msg:1@0", $"{string.Join(", ", shown)}");
		shown.Should().Contain("activation:1@0", $"{string.Join(", ", shown)}");
		shown.Should().Contain("note:1@2", $"{string.Join(", ", shown)}");
		var walk = Animate("walk", Orders);
		Steps(walk, "0-1 GET /orders Browser>API", "1-2 get orders API>Cache", "2-3 miss Cache>API", "3-4 SELECT orders API>DB", "4-5 rows DB>API", "5-6 set orders API>Cache", "6-7 200 OK API>Browser");
		walk.Tracks.Single(t => t.Target == "note:1").Begin.Should().Be(Seconds(2));
	}

	[VerifyTest]
	public void NotesAndActivationsAreLayersAndGroupsOfTheirOwn()
	{
		var source = Source("steps:\n  - show: [note:1, activation:1]\n  - highlight: note:1", Orders);
		var svg = Mermaid.Default.RenderSvg(source);
		var animated = Mermaid.Default.Render(source).Animation!;

		animated.Layers.Select(l => l.Id).Should().Contain("note:1");
		animated.Layers.Select(l => l.Id).Should().Contain("activation:1");
		animated.Layers.Single(l => l.Id == "note:1").Svg.Should().Contain("cold start");
		animated.Layers.Single(l => l.Id == "activation:1").Svg.Should().Contain("stm-seq-activation");
		svg.Should().Contain("<g class=\"stm-anim stm-anim-");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		SvgDocuments.Checked(svg);
	}

	[VerifyTest]
	public void AFocusLeavesNotesAndActivationsAtTheirOpacity()
	{
		var animation = Mermaid.Default.Render(Source("steps:\n  - focus: [Browser]", Orders)).Animation!;

		using var manifest = JsonDocument.Parse(animation.Manifest!);
		var dimmed = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("layer").GetString()).ToList();
		dimmed.Should().Contain("DB");
		dimmed.Should().NotContain("note:1");
		dimmed.Should().NotContain("activation:1");
	}

	[VerifyTest]
	public void ANoteTakesOnlyMessagesAndNeedsItsText()
	{
		var flowchart = Animate("steps:\n  - note: { span: A-->B, text: slow }", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		Animate("steps:\n  - note: { span: msg:1 }", Orders).Problems.Single().Message.Should().Be("the note has no text: write a map such as { span: msg:4..msg:5, text: 38 ms, as: warn }");
		Animate("tracks:\n  - target: [msg:1, msg:2]\n    note:\n      - { at: 0s, value: { text: 38 ms } }", Orders).Tracks.Single().Elements.Should().HaveCount(2);
	}

	[VerifyTest]
	public void ZenUmlNamesItsMessagesInTheOrderTheyHappen()
	{
		var animation = Animate("walk", ZenUml);

		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 getOrders() Client>API", "1-2 query() API>DB", "2-3 rows DB>API", "3-4 rows API>Client", "4-5 thanks Client>API");
		Animate("auto", ZenUml).Steps.Should().Equal(animation.Steps);
		Animate("steps:\n  - travel: API -> DB", ZenUml).Tracks.Single().Elements.Select(e => e.Id).Should().Equal(["msg:2"]);
		Animate("steps:\n  - show: activation:2", ZenUml).Problems.Should().BeEmpty();
	}

	[VerifyTest]
	public void ZenUmlPlaysAndNotesInBothOutputs()
	{
		var source = Source("steps:\n  - play: msg:1..msg:2\n    mark: { \"msg:2\": warn }\n  - mark: { API: ok }\n    play: msg:3..msg:5\n    note: { span: msg:2..msg:3, text: 38 ms }\n    callout: { at: msg:1, text: a sync call }", ZenUml);
		var svg = Mermaid.Default.RenderSvg(source);
		var animated = Mermaid.Default.Render(source).Animation!;

		Mermaid.Default.Parse(source).Animation!.Problems.Should().BeEmpty();
		var ids = animated.Layers.Select(l => l.Id).ToList();
		foreach (var id in (string[])["msg:1", "msg:2", "msg:3", "msg:4", "msg:5", "msg:1~draw-0", "msg:2~link-0", "msg:2~note-0", "msg:1~callout-0", "API~mark-0"])
		{
			ids.Should().Contain(id, $"{string.Join(", ", ids)}");
		}

		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		Notes(animated.FrameAtStep(1)).Should().Equal(["38 ms"]);
		svg.Should().Contain("class=\"stm-attention stm-attention-note\"");
		SvgDocuments.Checked(svg);
	}

	// The texts of the notes a frame shows.
	private static List<string> Notes(string frame) => [.. XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value == "stm-attention stm-attention-note")
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"))
		.Select(g => string.Join(" ", g.Descendants().Where(e => e.Name.LocalName == "text" && e.Nodes().Any()).Select(t => t.Value)))];
}
