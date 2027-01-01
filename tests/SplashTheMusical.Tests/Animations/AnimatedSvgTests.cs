using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// <see cref="Mermaid.Render(MermaidDocument, RenderOptions?, CancellationToken)"/>: its SVG, and the base, the layers
/// and the manifest of docs/animation.md's attribute output, held to the contract's fixtures and to manifest.schema.json's
/// rules, and <see cref="AnimatedSvg.FrameAt"/> and <see cref="AnimatedSvg.FrameAtStep"/>.
/// </summary>
// A test running beside a measurement can take the array pool's arrays, start a background collection that the
// thread's byte count includes, or end the measurement's no-GC region.
[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
public class AnimatedSvgTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Flowchart = """
		flowchart LR
		  A[Start] e1@--> B[Check]
		  A e2@--> C
		  B e3@-->|ok| D[Done]
		  C --> D
		""";

	private const string Sequence = """
		sequenceDiagram
		  participant C as Client
		  C->>S: Hello
		  S-->>C: Hi
		""";

	// dagre draws the subgraph inner, which no edge crosses, as a g.root moved by a translate.
	private const string Nested = """
		%%{init: {"layout": "dagre"}}%%
		flowchart TD
		  subgraph one[One]
		    subgraph inner[Inner]
		      A[Inside] e1@--> B[Also inside]
		    end
		    X[In one]
		  end
		  X --> C[Outside]
		  C --> D[Last]
		""";

	[VerifyTest]
	[Row("request-flow")]
	[Row("request-sequence")]
	public void TheManifestIsTheFixtures(string name)
	{
		// The fixture is the contract with AgentDriver, so it stays the drawing of mermaid.js's layout.
		var animated = Mermaid.Default.Render(Fixture(name + ".mmd"), new RenderOptions { Look = "mermaid" }).Animation!;

		var differences = ManifestRules.Differences(Fixture(name + ".manifest.json"), animated.Manifest!);

		differences.Should().BeEmpty($"{string.Join('\n', differences)}");
	}

	[VerifyTest]
	public void TheManifestCarriesTheHostsAutoplayAndTheBlocksLoop()
	{
		var source = $"---\nanimation:\n  loop: false\n  steps:\n    - show: [A]\n    - travel: e1\n---\n{Flowchart}";
		using var manifest = JsonDocument.Parse(Mermaid.Default.Render(source, Attributes with { Animation = new AnimationOptions { Autoplay = false } }).Animation!.Manifest);
		var root = manifest.RootElement;

		root.GetProperty("autoplay").GetBoolean().Should().BeFalse();
		root.GetProperty("loop").GetBoolean().Should().BeFalse();
		root.GetProperty("intro").GetDouble().Should().Be(1);
	}

	[VerifyTest]
	[Row("request-flow")]
	[Row("request-sequence")]
	public void TheFixturesKeepTheSchemasRules(string name)
	{
		var problems = ManifestRules.Problems(Fixture(name + ".manifest.json"), bundle: false);

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("animation: build", Flowchart)]
	[Row("animation: walk", Flowchart)]
	[Row("animation: flow", Flowchart)]
	[Row("animation: tour", Flowchart)]
	[Row("animation:\n  preset: build\n  path: [A, B, D]\n  loop: true", Flowchart)]
	[Row("animation: build", Sequence)]
	[Row("animation: walk", Sequence)]
	[Row("animation: flow", Sequence)]
	[Row("animation: tour", Sequence)]
	[Row("animation: build", Nested)]
	[Row("animation: tour", Nested)]
	[Row(Advanced, Flowchart)]
	[Row(Advanced, Nested)]
	public void EveryManifestKeepsTheSchemasRulesInBothForms(string block, string diagram)
	{
		var animated = Render(block, diagram);

		var file = ManifestRules.Problems(animated.Manifest!, bundle: false);
		var bundle = ManifestRules.Problems(animated.WriteBundle(), bundle: true);

		file.Should().BeEmpty($"{string.Join('\n', file)}");
		bundle.Should().BeEmpty($"{string.Join('\n', bundle)}");
		animated.Layers.Count.Should().BeGreaterThan(0);
	}

	private const string Advanced = """
		animation:
		  duration: 3s
		  tracks:
		    - target: A
		      scale:
		        - { at: 0s, value: 1 }
		        - { at: 1s, value: 1.5, ease: ease-in-out }
		    - target: B
		      fill:
		        - { at: 0s, value: "#ff0000" }
		        - { at: 2s, value: inherit }
		    - target: B
		      translate:
		        - { at: 0s, value: [0, -10] }
		        - { at: 1s, value: [0, 0] }
		    - target: e1
		      dash:
		        - { at: 0s, value: { pattern: [9, 5], offset: 0 } }
		        - { at: 3s, value: { pattern: [9, 5], offset: -42 } }
		    - target: e1
		      stroke-width:
		        - { at: 0s, value: 4 }
		        - { at: 1s, value: 1 }
		""";

	[VerifyTest]
	public void TheBundleHoldsTheBaseAndEachLayersText()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;

		using var bundle = JsonDocument.Parse(animated.WriteBundle());
		var root = bundle.RootElement;

		root.GetProperty("svgText").GetString().Should().Be(animated.Base);
		root.TryGetProperty("svg", out _).Should().BeFalse();
		var layers = root.GetProperty("layers").EnumerateArray().ToList();
		layers.Should().HaveCount(animated.Layers.Count);
		for (var i = 0; i < layers.Count; i++)
		{
			layers[i].GetProperty("id").GetString().Should().Be(animated.Layers[i].Id);
			layers[i].GetProperty("svgText").GetString().Should().Be(animated.Layers[i].Svg);
		}

		var withoutText = ManifestRules.Differences(WithoutSvgs(animated.Manifest!), WithoutSvgs(animated.WriteBundle()));
		withoutText.Should().BeEmpty($"{string.Join('\n', withoutText)}");
	}

	// A subgraph whose filled box the still draws before its nodes, which no track touches.
	private const string AnimatedSubgraph = "---\nanimation:\n  steps:\n    - show: [one]\n---\nflowchart LR\n  subgraph one\n    Alpha --> Beta\n  end\n";

	// Two edges with labels, whose paths the still draws before both labels.
	private const string TwoEdges = "---\nanimation:\n  steps:\n    - travel: e1\n    - travel: e2\n---\nflowchart LR\n  A e1@-->|first| B\n  B e2@-->|second| C\n";

	// Two nodes that show one after the other, A of the class active, which a look with a shadow gives a glow.
	private const string Shadowed = "---\nanimation:\n  steps:\n    - show: [A]\n    - show: [B, e1]\n      travel: e1\n---\nflowchart LR\n  A e1@--> B\n  class A active\n";

	// A sequence diagram where one message moves and the participants do not.
	private const string OneMessage = "---\nanimation:\n  steps:\n    - travel: msg:2\n---\n" + Sequence;

	[VerifyTest]
	[Row("request-flow.mmd")]
	[Row("request-sequence.mmd")]
	[Row(AnimatedSubgraph)]
	[Row(TwoEdges)]
	[Row(OneMessage)]
	[Row("---\nanimation: build\n---\n" + Nested)]
	[Row("---\nanimation:\n  steps:\n    - travel: e1\n    - show: [D]\n---\n" + Nested)]
	public void TheBaseAndTheLayersStackedInManifestOrderAreTheStillsElementsInOrder(string source)
	{
		source = source.EndsWith(".mmd", StringComparison.Ordinal) ? Fixture(source) : source;
		var animated = Mermaid.Default.Render(source).Animation!;
		var still = Mermaid.Default.RenderSvg(source, Attributes);
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var files = manifest.RootElement.GetProperty("layers").EnumerateArray().Select(l => l.GetProperty("svg").GetString()).ToList();
		files.Should().Equal(animated.Layers.Select(l => l.FileName));

		var parts = new List<string> { animated.Base };
		parts.AddRange(animated.Layers.Select(l => l.Svg));
		var stacked = parts.SelectMany(ElementsInOrder).ToList();
		var whole = ElementsInOrder(still);

		var first = Enumerable.Range(0, Math.Min(stacked.Count, whole.Count)).FirstOrDefault(i => stacked[i] != whole[i], -1);
		stacked.Should().HaveCount(whole.Count, first < 0 ? $"{stacked.Count} against {whole.Count}" : $"at {first}:\n{stacked[first]}\n---\n{whole[first]}");
		first.Should().BeLessThan(0, first < 0 ? $"{stacked.Count} against {whole.Count}" : $"at {first}:\n{stacked[first]}\n---\n{whole[first]}");
		var root = RootTag(still);
		foreach (var part in parts)
		{
			RootTag(part).Should().Be(root);
			SvgDocuments.Checked(part);
		}
	}

	[VerifyTest]
	public void UntouchedElementsAfterAnAnimatedOneAreAStaticLayerAboveIt()
	{
		var animated = Mermaid.Default.Render(AnimatedSubgraph).Animation!;

		animated.Layers.Select(l => l.Id).Should().Equal(["one", "static:0"]);
		animated.Base.Should().NotContain("Alpha");
		animated.Layers[1].Svg.Should().Contain(">Alpha<");
		animated.Layers[1].Svg.Should().Contain(">Beta<");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
	}

	[VerifyTest]
	public void LayersFollowTheirElementsInTheStillAndHoldWhatTheyDraw()
	{
		var animated = Mermaid.Default.Render(Fixture("request-sequence.mmd"), new RenderOptions { Look = "mermaid" }).Animation!;

		animated.Layers.Select(l => l.Id).Should().Equal(["msg:1", "msg:2", "msg:3", "msg:4", "msg:5", "msg:6", "static:0"]);
		animated.Layers.Select(l => l.FileName).Should().Equal(Enumerable.Range(0, 7).Select(i => $"layer-{i}.svg"));
		var first = XDocument.Parse(animated.Layers[0].Svg).Root!;
		first.Elements().Select(e => e.Name.LocalName).Should().Equal(["text", "text", "line", "clipPath", "g"]);
		first.Element(Svg("text"))!.Value.Should().Be("POST /login");
		animated.Base.Should().NotContain("POST /login");
		animated.Base.Should().Contain("Users DB");
		XDocument.Parse(animated.Layers[6].Svg).Root!.Elements().Single().Value.Should().Be("Login request");
	}

	[VerifyTest]
	public void AnEdgesPathAndLabelAreTwoLayersWithItsIdAndThePainterDataOnThePath()
	{
		var animated = Mermaid.Default.Render(TwoEdges).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var layers = manifest.RootElement.GetProperty("layers").EnumerateArray().ToList();

		animated.Layers.Select(l => l.Id).Should().Equal(["e1", "e2", "e1", "e2", "static:0"], $"{string.Join(", ", animated.Layers.Select(l => l.Id))}");
		var path = XDocument.Parse(animated.Layers[0].Svg).Descendants().Where(e => !e.HasElements).Select(e => e.Name.LocalName).ToList();
		var label = XDocument.Parse(animated.Layers[2].Svg).Descendants().Where(e => !e.HasElements).Select(e => e.Name.LocalName).ToList();
		path.Should().Equal(["path", "rect", "path"], $"{string.Join(", ", path)}");
		label.Should().Equal(["path", "tspan"], $"{string.Join(", ", label)}");
		XDocument.Parse(animated.Layers[2].Svg).Descendants(Svg("tspan")).Single().Value.Should().Be("first");
		layers[0].TryGetProperty("path", out _).Should().BeTrue();
		layers[2].TryGetProperty("path", out _).Should().BeFalse();
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
	}

	[VerifyTest]
	public void ANodesShadowOrGlowIsInItsLayerUnderItAndHiddenUntilTheNodeShows()
	{
		// Nodes far enough apart that neon's glow and shadow reach no other node.
		var source = Shadowed.Replace("---\nanimation:", "---\nconfig:\n  flowchart:\n    rankSpacing: 120\nanimation:", StringComparison.Ordinal);
		var animated = Animate(Mermaid.Default, source, "neon");
		var ids = animated.Layers.Select(l => l.Id).ToList();

		ids.Should().Equal(["e1", "A", "B", "static:0"], $"{string.Join(", ", ids)}");
		Before(animated.Layers[1].Svg, "class=\"stm-glow\"", "data-id=\"A\"").Should().BeTrue();
		Before(animated.Layers[2].Svg, "class=\"stm-shadow\"", "data-id=\"B\"").Should().BeTrue();
		HasEffect(animated.Base).Should().BeFalse();
		HasEffect(animated.Layers[0].Svg).Should().BeFalse();
		HasEffect(animated.Layers[3].Svg).Should().BeFalse();
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		HoldsTheStillAndHidesTheEffectsWithTheirNodes(animated, source);
	}

	[VerifyTest]
	public void WhereAShadowWouldCoverAnEarlierNodeTheShadowsStayBeforeEveryNodeInTheirNodesLayers()
	{
		// Nodes 2 apart, which neon's glow and shadow reach past.
		var source = Shadowed.Replace("---\nanimation:", "---\nconfig:\n  layout: dagre\n  flowchart:\n    nodeSpacing: 2\n    rankSpacing: 2\nanimation:", StringComparison.Ordinal);
		var animated = Animate(Mermaid.Default, source, "neon");
		var ids = animated.Layers.Select(l => l.Id).ToList();

		ids.Should().Equal(["e1", "A", "B", "A", "B", "static:0"], $"{string.Join(", ", ids)}");
		animated.Layers[1].Svg.Should().Contain("class=\"stm-glow\"");
		animated.Layers[1].Svg.Should().NotContain("data-id=\"A\"");
		animated.Layers[2].Svg.Should().Contain("class=\"stm-shadow\"");
		animated.Layers[2].Svg.Should().NotContain("data-id=\"B\"");
		HasEffect(animated.Layers[3].Svg).Should().BeFalse();
		HasEffect(animated.Layers[4].Svg).Should().BeFalse();
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
		HoldsTheStillAndHidesTheEffectsWithTheirNodes(animated, source);
	}

	[VerifyTest]
	public void ANodeScalesAboutItsOwnCentreWhenItsShadowIsWrittenBeforeEveryNode()
	{
		// Nodes 2 apart, so the shadows go before every node, with A scaled.
		const string Source = "---\nconfig:\n  layout: dagre\n  flowchart:\n    nodeSpacing: 2\n    rankSpacing: 2\nanimation:\n  tracks:\n    - target: A\n      scale:\n        - { at: 0s, value: 1 }\n        - { at: 1s, value: 1.5 }\n---\nflowchart LR\n  A --> B\n";
		var shadowed = new OptionsLook("shadowed", StmLook.Midnight.Options);
		var flat = new OptionsLook("flat", StmLook.Midnight.Options with { Shadow = null });
		var mermaid = new Mermaid(looks: [shadowed, flat]);
		var animated = Animate(mermaid, Source, shadowed.Name);
		string Center(AnimatedSvg svg) =>
			JsonDocument.Parse(svg.Manifest!).RootElement.GetProperty("layers").EnumerateArray().Single(l => l.TryGetProperty("center", out _)).GetProperty("center").ToString();

		animated.Layers.Count(l => l.Id == "A").Should().Be(2);
		animated.Layers.First(l => l.Id == "A").Svg.Should().Contain("class=\"stm-shadow\"");
		var flatAnimated = Animate(mermaid, Source, flat.Name);
		Center(animated).Should().Be(Center(flatAnimated));
	}

	[VerifyTest]
	public void APaintedNodesPainterIsItsOutlineAndNotItsShadow()
	{
		var source = $"---\n{Advanced}\n---\n{Nested}";
		var shadowed = new OptionsLook("shadowed", StmLook.Midnight.Options);
		var flat = new OptionsLook("flat", StmLook.Midnight.Options with { Shadow = null });
		var mermaid = new Mermaid(looks: [shadowed, flat]);
		var animated = Animate(mermaid, source, shadowed.Name);
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		using var flatManifest = JsonDocument.Parse(Animate(mermaid, source, flat.Name).Manifest!);
		string? PathOf(JsonDocument document) =>
			document.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "B").GetProperty("path").GetString();

		animated.Layers.Single(l => l.Id == "B").Svg.Should().Contain("class=\"stm-shadow\"");
		PathOf(manifest).Should().Be(PathOf(flatManifest));
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
	}

	private static AnimatedSvg Animate(Mermaid mermaid, string source, string look) =>
		mermaid.Render(source, new RenderOptions { Look = look }).Animation!;

	private static bool HasEffect(string svg) =>
		svg.Contains("class=\"stm-shadow\"", StringComparison.Ordinal) || svg.Contains("class=\"stm-glow\"", StringComparison.Ordinal);

	private static bool Before(string svg, string first, string second) =>
		svg.IndexOf(first, StringComparison.Ordinal) is >= 0 and var at && at < svg.IndexOf(second, StringComparison.Ordinal);

	// The layers of Shadowed in neon stack up to the still, and A's glow and B's shadow show only with their nodes.
	private static void HoldsTheStillAndHidesTheEffectsWithTheirNodes(AnimatedSvg animated, string source)
	{
		// The animated render writes no compact output, so the still it stacks up to is that of neon's options without it.
		var plain = new Mermaid(looks: [new OptionsLook("neon-plain", StmLook.Neon.Options with { CompactOutput = false })]);
		var plainAnimated = Animate(plain, source, "neon-plain");
		var still = plain.RenderSvg(source, new RenderOptions { Look = "neon-plain", Output = SvgOutput.Attributes });
		var stacked = new[] { plainAnimated.Base }.Concat(plainAnimated.Layers.Select(l => l.Svg)).SelectMany(ElementsInOrder).ToList();
		plainAnimated.Layers.Select(l => l.Id).Should().Equal(animated.Layers.Select(l => l.Id));
		stacked.Should().Equal(ElementsInOrder(still));

		// Before the first step's end A and its glow fade in together, and B and its shadow stay hidden to the second's.
		var start = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)));
		Hidden(Effect(start, "stm-glow")).Should().BeTrue();
		Hidden(Effect(start, "stm-shadow")).Should().BeTrue();
		var first = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)));
		Hidden(Effect(first, "stm-glow")).Should().BeFalse();
		Hidden(Effect(first, "stm-shadow")).Should().BeTrue();
		var last = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(1)));
		Hidden(Effect(last, "stm-glow")).Should().BeFalse();
		Hidden(Effect(last, "stm-shadow")).Should().BeFalse();

		static XElement Effect(XDocument frame, string name) => frame.Descendants(Svg("g")).Single(g => (string?)g.Attribute("class") == name);
		static bool Hidden(XElement element) => element.Ancestors().Any(a => (string?)a.Attribute("opacity") == "0");
	}

	[VerifyTest]
	public void AFrameAtTheEndIsTheStillWhenNoHighlightLastsToIt()
	{
		foreach (var (block, diagram) in new[] { ("animation: build", Flowchart), ("animation: build", Sequence), ("animation: build", Nested), ("animation:\n  steps:\n    - travel: e1\n    - show: [D]", Nested) })
		{
			var source = $"---\n{block}\n---\n{diagram}";
			var animated = Mermaid.Default.Render(source).Animation!;
			var still = Mermaid.Default.RenderSvg(source, Attributes);

			animated.FrameAt(animated.Animation!.Duration).Should().Be(still, block);
			animated.FrameAt(animated.Animation!.Duration + TimeSpan.FromSeconds(5)).Should().Be(still, block);
		}
	}

	[VerifyTest]
	public void AFrameAtTheEndOfTheFixtureIsTheStillWithItsLastHighlight()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;
		var still = Mermaid.Default.RenderSvg(Fixture("request-flow.mmd"), Attributes);

		var frame = animated.FrameAt(TimeSpan.FromSeconds(6));

		var highlight = Regex.Match(frame, "<path d=\"[^\"]*\" fill=\"none\" stroke=\"#000000\" stroke-width=\"4\" stroke-opacity=\"0.6\" stroke-linecap=\"round\"/>");
		highlight.Success.Should().BeTrue();
		frame.Remove(highlight.Index, highlight.Length).Should().Be(still);
		frame.Should().NotContain("<circle");
	}

	[VerifyTest]
	public void EachStepsFrameShowsItsHighlightAndHidesTheStepsAfterIt()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;

		var frame = SvgDocuments.Checked(animated.FrameAtStep(1));

		frame.Should().Be(animated.FrameAt(TimeSpan.FromSeconds(1.6)));
		Count(frame, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(1);
		frame.Should().NotContain("<circle");

		// Auth and DB have a span each, and e2 to e6 their path and their label.
		Count(frame, "<g opacity=\"0\" display=\"none\">").Should().Be(12);
		var highlight = Regex.Match(frame, "<path d=\"([^\"]*)\" fill=\"none\" stroke=\"#000000\" stroke-width=\"4\"");
		highlight.Groups[1].Value.Should().StartWith("M160,39.335L170.436");

		for (var step = 0; step < animated.Animation!.Steps.Count; step++)
		{
			SvgDocuments.Checked(animated.FrameAtStep(step));
		}

		Throws<ArgumentOutOfRangeException>(() => animated.FrameAtStep(7));
		Throws<ArgumentOutOfRangeException>(() => animated.FrameAtStep(-1));
	}

	[VerifyTest]
	public void AFrameInAStepShowsItsDotOnThePathAndItsFadesPart()
	{
		var animated = Mermaid.Default.Render(Fixture("request-sequence.mmd"), new RenderOptions { Look = "mermaid" }).Animation!;

		// msg:1 runs linearly along M76,117L295,117 from 0s to 1s.
		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.25)));

		frame.Should().Contain("<circle cx=\"130.75\" cy=\"117\" r=\"4\" fill=\"#28253d\"/>", frame);
		Count(frame, "stroke-width=\"4\" stroke-opacity=\"0.6\"").Should().Be(1);

		// The highlight is drawn up to the dot, a quarter of the path's 219 units, as the stylesheet output's stroke-dashoffset draws it.
		frame.Should().Contain("stroke-dasharray=\"54.75,219\"", frame);

		var flow = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;
		var fading = SvgDocuments.Checked(flow.FrameAt(TimeSpan.FromSeconds(1)));
		var expected = LayeredDocument.Ease(AnimationEase.EaseOut, 0.5);
		expected.Should().BeGreaterThan(0.5);
		expected.Should().BeLessThan(1);
		Count(fading, $"<g opacity=\"{Math.Round(expected, 6).ToString(System.Globalization.CultureInfo.InvariantCulture)}\">").Should().Be(3);
	}

	[VerifyTest]
	public void AReplyRunsItsDotAndHighlightFromThePathsEnd()
	{
		var animated = Mermaid.Default.Render("---\nanimation:\n  steps:\n    - travel: S -> C\n---\nsequenceDiagram\n  C->>S: Hello\n").Animation!;
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var track = manifest.RootElement.GetProperty("tracks").EnumerateArray().Single();
		track.GetProperty("layer").GetString().Should().Be("msg:1");
		track.GetProperty("reverse").GetBoolean().Should().BeTrue();

		var layer = manifest.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "msg:1");
		var line = Regex.Match(layer.GetProperty("path").GetString()!, "^M([-0-9.]+),([-0-9.]+)L([-0-9.]+),([-0-9.]+)$");
		line.Success.Should().BeTrue();
		var (x1, y, x2) = (Double(line.Groups[1].Value), Double(line.Groups[2].Value), Double(line.Groups[3].Value));
		var length = Math.Abs(x2 - x1);

		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.25)));
		var dot = Regex.Match(frame, "<circle cx=\"([-0-9.]+)\" cy=\"([-0-9.]+)\" r=\"4\"");
		dot.Success.Should().BeTrue(frame);
		Math.Abs(Double(dot.Groups[1].Value) - (x2 - ((x2 - x1) * 0.25))).Should().BeLessThan(0.01, frame);
		Math.Abs(Double(dot.Groups[2].Value) - y).Should().BeLessThan(0.01, frame);

		// The highlight runs from the path's end, so its dash starts at the reversed path's start and draws no dot at the other end.
		var highlight = Regex.Match(frame, "<path d=\"M([-0-9.]+),[-0-9.]+L([-0-9.]+),[-0-9.]+\"[^>]*stroke-dasharray=\"([-0-9.]+),([-0-9.]+)\"");
		highlight.Success.Should().BeTrue(frame);
		Math.Abs(Double(highlight.Groups[1].Value) - x2).Should().BeLessThan(0.01, frame);
		Math.Abs(Double(highlight.Groups[2].Value) - x1).Should().BeLessThan(0.01, frame);
		Math.Abs(Double(highlight.Groups[3].Value) - (length * 0.25)).Should().BeLessThan(0.01, frame);
	}

	[VerifyTest]
	public void AFrameScalesAboutTheCentreMovesAndRepaints()
	{
		var animated = Render(Advanced, Nested);
		var layer = JsonDocument.Parse(animated.Manifest!).RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "A");
		var center = layer.GetProperty("center");

		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(1)));

		// A is inside the group's root, so its g is placed in the root's coordinates and scales about A's centre.
		var wrapper = Regex.Match(frame, "<g transform=\"translate\\(([-0-9.e]+), ([-0-9.e]+)\\) scale\\(1.5, 1.5\\)\">");
		wrapper.Success.Should().BeTrue(frame);
		var still = Mermaid.Default.RenderSvg($"---\n{Advanced}\n---\n{Nested}", Attributes);
		var rootOffset = Regex.Match(still, "<g class=\"root\" id=\"[^\"]*\" transform=\"translate\\(([-0-9.e]+), ([-0-9.e]+)\\)\"");
		rootOffset.Success.Should().BeTrue();
		var (rx, ry) = (Double(rootOffset.Groups[1].Value), Double(rootOffset.Groups[2].Value));
		var (cx, cy) = (center[0].GetDouble() - rx, center[1].GetDouble() - ry);
		Math.Abs(Double(wrapper.Groups[1].Value) - (cx * -0.5)).Should().BeLessThan(1e-6);
		Math.Abs(Double(wrapper.Groups[2].Value) - (cy * -0.5)).Should().BeLessThan(1e-6);

		// B's fill goes from red back to its own, half way at 1s, and it has arrived from 10 units above.
		frame.Should().Contain("fill=\"#");
		var atStart = SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero));
		atStart.Should().Contain("fill=\"#ff0000\" fill-opacity=\"1\"");
		atStart.Should().Contain("<g transform=\"translate(0, -10)\">");
		atStart.Should().Contain("stroke-width=\"4\"");
		atStart.Should().Contain("stroke-dasharray=\"9,5\"");
	}

	[VerifyTest]
	public void APaintedLayerCarriesItsPathInTheRootsCoordinates()
	{
		var source = "---\nanimation: walk\n---\n" + Nested;
		var animated = Mermaid.Default.Render(source).Animation!;
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(source, Attributes));
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		var inner = manifest.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "e1");
		var path = inner.GetProperty("path").GetString()!;
		var drawn = still.Descendants(Svg("path")).First(p => p.Attribute("data-id")?.Value == inner.GetProperty("id").GetString());
		var offset = drawn.Ancestors(Svg("g")).Select(g => g.Attribute("transform")?.Value).OfType<string>()
			.Select(t => Regex.Match(t, "translate\\(([-0-9.e]+), ([-0-9.e]+)\\)"))
			.Aggregate((X: 0.0, Y: 0.0), (sum, m) => (sum.X + Double(m.Groups[1].Value), sum.Y + Double(m.Groups[2].Value)));

		offset.Should().NotBe((0, 0));
		var first = Regex.Match(drawn.Attribute("d")!.Value, "^M([-0-9.]+),([-0-9.]+)");
		var moved = Regex.Match(path, "^M([-0-9.]+),([-0-9.]+)");
		Math.Abs(Double(moved.Groups[1].Value) - (Double(first.Groups[1].Value) + offset.X)).Should().BeLessThan(0.001, path);
		Math.Abs(Double(moved.Groups[2].Value) - (Double(first.Groups[2].Value) + offset.Y)).Should().BeLessThan(0.001, path);
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
	}

	[VerifyTest]
	public void EdgesWithoutAnIdAndGroupsHaveLayers()
	{
		var animated = Render("animation:\n  steps:\n    - show: [inner, one]\n    - travel: C-->D", Nested);

		var ids = animated.Layers.Select(l => l.Id).ToList();

		ids.Should().Contain("inner", $"{string.Join(", ", ids)}");
		ids.Should().Contain("one", $"{string.Join(", ", ids)}");
		ids.Exists(id => id.StartsWith("L_C_D", StringComparison.Ordinal)).Should().BeTrue($"{string.Join(", ", ids)}");
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty();
	}

	[VerifyTest]
	public void ADiagramThatDoesNotAnimateGivesItsSvgAlone()
	{
		var disabled = new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } };
		var cases = new (string Source, RenderOptions Options)[]
		{
			(Flowchart, new RenderOptions()),
			(Flowchart, Attributes),
			("---\nanimation: build\n---\n" + Flowchart, disabled),
			("---\nanimation: build\n---\n" + Flowchart, disabled with { Output = SvgOutput.Attributes }),
		};

		foreach (var (source, options) in cases)
		{
			var rendered = Mermaid.Default.Render(source, options);
			rendered.IsAnimated.Should().BeFalse();
			rendered.Animation.Should().BeNull();
			rendered.Svg.Should().Be(Mermaid.Default.RenderSvg(source, options));
		}
	}

	[VerifyTest]
	public void TheSvgIsWhatRenderSvgWritesInTheOutputTheOptionsName()
	{
		var source = Fixture("request-flow.mmd");
		var calm = new Mermaid(new MermaidOptions { Look = "calm" });
		foreach (var (mermaid, options) in new[] { (Mermaid.Default, new RenderOptions()), (Mermaid.Default, Attributes), (calm, Attributes) })
		{
			var rendered = mermaid.Render(source, options);
			rendered.IsAnimated.Should().BeTrue();
			rendered.Svg.Should().Be(mermaid.RenderSvg(source, options));
		}

		Mermaid.Default.Render(source).Svg.Should().Contain("class=\"stm-animation\"");
	}

	[VerifyTest]
	public void BothRendersReportTheAnimationsProblemsOnce()
	{
		var source = "---\nanimation:\n  steps:\n    - show: [A]\n    - travel: nowhere\n---\n" + Flowchart;
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var expected = new List<MermaidDiagnostic>();
			Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output, Diagnostics = expected });
			var diagnostics = new List<MermaidDiagnostic>();
			var rendered = Mermaid.Default.Render(source, new RenderOptions { Output = output, Diagnostics = diagnostics });

			rendered.IsAnimated.Should().BeTrue();
			expected.Count.Should().BeGreaterThan(0);
			diagnostics.Select(d => d.ToString()).Should().Equal(expected.Select(d => d.ToString()), $"{string.Join('\n', diagnostics)}");
		}
	}

	[VerifyTest]
	public void ItWritesTheAttributeOutputWithoutCompactOutputWhateverTheOptionsName()
	{
		var source = Fixture("request-flow.mmd");
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		var fromStylesheet = Mermaid.Default.Render(source, new RenderOptions { Output = SvgOutput.Stylesheet }).Animation!;
		var compact = new Mermaid(new MermaidOptions { Look = "calm" }).Render(source, Attributes).Animation!;
		var calmStill = new Mermaid(new MermaidOptions { Look = "calm" }).RenderSvg(source, Attributes);

		fromStylesheet.FrameAt(TimeSpan.FromSeconds(4.8)).Should().Be(Mermaid.Default.Render(source, Attributes).Animation!.FrameAt(TimeSpan.FromSeconds(4.8)));
		fromStylesheet.Base.Should().NotContain("<style");
		DrawnElements(still).Should().HaveCount(DrawnElements(fromStylesheet.Base).Count + fromStylesheet.Layers.Sum(l => DrawnElements(l.Svg).Count));
		(compact.Base.Length + compact.Layers.Sum(l => l.Svg.Length)).Should().BeGreaterThan(calmStill.Length);
		ManifestRules.Problems(compact.Manifest, bundle: false).Should().BeEmpty();
	}

	[VerifyTest]
	public void ItHoldsTheOutputsToTheLimitsAndStopsAtTheDeadlineAndTheToken()
	{
		var source = Fixture("request-flow.mmd");
		var document = Mermaid.Default.Parse(source);
		var still = Mermaid.Default.RenderSvg(document, Attributes);

		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var tooLong = Throws<MermaidResourceLimitException>(() => Mermaid.Default.Render(
				document,
				new RenderOptions { Output = output, Limits = ResourceLimits.Default with { MaxOutputLength = still.Length + 100 } }));
			tooLong.LimitName.Should().Be(nameof(ResourceLimits.MaxOutputLength));

			var late = Throws<MermaidResourceLimitException>(() => Mermaid.Default.Render(
				document,
				new RenderOptions { Output = output, Limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromSeconds(10), TimeProvider = new SteppingClock() } }));
			late.LimitName.Should().Be(nameof(ResourceLimits.RenderDeadline));
		}

		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		Throws<OperationCanceledException>(() => Mermaid.Default.Render(document, cancellationToken: cancelled.Token));
		Throws<OperationCanceledException>(() => Mermaid.Default.Render(source, cancellationToken: cancelled.Token));
	}

	[VerifyTest]
	[Row(false)]
	[Row(true)]
	public void AStillDiagramThroughRenderAllocatesNoMoreThanRenderSvg(bool attributes)
	{
		var mermaid = new Mermaid(new MermaidOptions { Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet });
		var disabled = new Mermaid(new MermaidOptions
		{
			Output = attributes ? SvgOutput.Attributes : SvgOutput.Stylesheet,
			Animation = AnimationOptions.Default with { Enabled = false },
		});
		var source = Fixture("request-flow.mmd");
		var plainSource = "---\ntitle: Login request\nconfig:\n  layout: dagre\n---\n" + source.Substring(source.IndexOf("flowchart", StringComparison.Ordinal));
		var plain = mermaid.Parse(plainSource);
		var off = disabled.Parse(source);

		// The pooled scratch and the caches grow on the first renders: an instance's bytes settle at its 11th.
		for (var i = 0; i < 6; i++)
		{
			mermaid.Render(plain);
			mermaid.RenderSvg(plain);
			disabled.Render(off);
			disabled.RenderSvg(off);
		}

		var cases = new (string Name, Action Render, Action RenderSvg)[]
		{
			("document", () => mermaid.Render(plain), () => mermaid.RenderSvg(plain)),
			("source", () => mermaid.Render(plainSource), () => mermaid.RenderSvg(plainSource)),
			("disabled", () => disabled.Render(off), () => disabled.RenderSvg(off)),
		};
		foreach (var (name, render, renderSvg) in cases)
		{
			var renderBytes = Allocations.Measure(render);
			var svgBytes = Allocations.Measure(renderSvg);
			renderBytes.Should().BeLessThanOrEqualTo(svgBytes, $"{name}: {renderBytes} against {svgBytes}");
		}
	}

	[VerifyTest]
	public void AStillRenderRecordsNothingAndTheAnimatedRenderAllocatesInProportion()
	{
		var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes });
		var document = mermaid.Parse(Fixture("request-flow.mmd"));
		var body = Fixture("request-flow.mmd");
		var plain = mermaid.Parse("---\ntitle: Login request\nconfig:\n  layout: dagre\n---\n" + body.Substring(body.IndexOf("flowchart", StringComparison.Ordinal)));

		// The pooled scratch and the caches grow on the first renders: an instance's bytes settle at its 11th.
		for (var i = 0; i < 4; i++)
		{
			mermaid.Render(document);
			mermaid.RenderSvg(document);
			mermaid.RenderSvg(plain);
		}

		var stillBytes = Allocations.Measure(() => mermaid.RenderSvg(document));
		var plainBytes = Allocations.Measure(() => mermaid.RenderSvg(plain));
		var animatedBytes = Allocations.Measure(() => mermaid.Render(document));

		// A still render of a diagram with an animation records no layer, and allocates what it does without the block.
		stillBytes.Should().Be(plainBytes, $"{stillBytes} against {plainBytes}");
		animatedBytes.Should().BeLessThan(stillBytes * 4, $"{animatedBytes} against {stillBytes}");
	}

	private static AnimatedSvg Render(string block, string diagram) => Mermaid.Default.Render($"---\n{block}\n---\n{diagram}").Animation!;

	private sealed class OptionsLook(string name, LookOptions options) : IDiagramLook
	{
		public string Name => name;

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options => options;
	}

	// The manifest without the members that name or hold the SVGs, in which its two forms differ.
	private static string WithoutSvgs(string manifest)
	{
		var node = System.Text.Json.Nodes.JsonNode.Parse(manifest)!.AsObject();
		node.Remove("svg");
		node.Remove("svgText");
		foreach (var layer in node["layers"]!.AsArray())
		{
			layer!.AsObject().Remove("svg");
			layer.AsObject().Remove("svgText");
		}

		return node.ToJsonString();
	}

	// Each element without element children, other than a g, written with the start tags of its ancestors but the root.
	private static List<string> DrawnElements(string svg)
	{
		var document = XDocument.Parse(svg);
		return [.. document.Root!.Descendants()
			.Where(e => !e.HasElements && e.Name.LocalName != "g")
			.Select(e => string.Join(" > ", e.Ancestors().Reverse().Skip(1).Select(StartTag)) + " > " + e.ToString(SaveOptions.DisableFormatting))];

		static string StartTag(XElement element) =>
			element.Name.LocalName + string.Concat(element.Attributes().Select(a => $" {a.Name}=\"{a.Value}\""));
	}

	// Each element without element children, as its bytes in the SVG after the bytes of the start tags around it, in the
	// SVG's order. The writer escapes every < and > in attribute values and text, so a tag ends at the next >.
	internal static List<string> ElementsInOrder(string svg)
	{
		var elements = new List<string>();
		var open = new List<(int Start, string Tag, bool HasChildren)>();
		var at = 0;
		while (svg.IndexOf('<', at) is var start and >= 0)
		{
			var end = svg.IndexOf('>', start) + 1;
			if (svg[start + 1] == '/')
			{
				var element = open[^1];
				open.RemoveAt(open.Count - 1);
				if (!element.HasChildren)
				{
					elements.Add(string.Concat(open.Select(o => o.Tag)) + svg[element.Start..end]);
				}
			}
			else
			{
				if (open.Count > 0)
				{
					open[^1] = open[^1] with { HasChildren = true };
				}

				if (svg[end - 2] == '/')
				{
					elements.Add(string.Concat(open.Select(o => o.Tag)) + svg[start..end]);
				}
				else
				{
					open.Add((start, svg[start..end], false));
				}
			}

			at = end;
		}

		return elements;
	}

	private static string RootTag(string svg) => svg.Substring(0, svg.IndexOf('>', StringComparison.Ordinal) + 1);

	private static XName Svg(string name) => XName.Get(name, "http://www.w3.org/2000/svg");

	private static int Count(string text, string part) => (text.Length - text.Replace(part, "", StringComparison.Ordinal).Length) / part.Length;

	private static double Double(string text) => double.Parse(text, System.Globalization.CultureInfo.InvariantCulture);

	private sealed class SteppingClock : TimeProvider
	{
		private long _now;

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp() => _now += TimeSpan.TicksPerSecond;
	}
}
