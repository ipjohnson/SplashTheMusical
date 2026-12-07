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

	[Test]
	[Arguments("request-flow")]
	[Arguments("request-sequence")]
	public void TheManifestIsTheFixtures(string name)
	{
		var animated = Mermaid.Default.Render(Fixture(name + ".mmd")).Animation!;

		var differences = ManifestRules.Differences(Fixture(name + ".manifest.json"), animated.Manifest!);

		Verify(() => differences.Count == 0, $"{string.Join('\n', differences)}");
	}

	[Test]
	public void TheManifestCarriesTheHostsAutoplayAndTheBlocksLoop()
	{
		var source = $"---\nanimation:\n  loop: false\n  steps:\n    - show: [A]\n    - travel: e1\n---\n{Flowchart}";
		using var manifest = JsonDocument.Parse(Mermaid.Default.Render(source, Attributes with { Animation = new AnimationOptions { Autoplay = false } }).Animation!.Manifest);
		var root = manifest.RootElement;

		Verify(() => !root.GetProperty("autoplay").GetBoolean() && !root.GetProperty("loop").GetBoolean());
		Verify(() => root.GetProperty("intro").GetDouble() == 1);
	}

	[Test]
	[Arguments("request-flow")]
	[Arguments("request-sequence")]
	public void TheFixturesKeepTheSchemasRules(string name)
	{
		var problems = ManifestRules.Problems(Fixture(name + ".manifest.json"), bundle: false);

		Verify(() => problems.Count == 0, $"{string.Join('\n', problems)}");
	}

	[Test]
	[Arguments("animation: build", Flowchart)]
	[Arguments("animation: trace", Flowchart)]
	[Arguments("animation: flow", Flowchart)]
	[Arguments("animation: pulse", Flowchart)]
	[Arguments("animation:\n  preset: build\n  path: [A, B, D]\n  loop: true", Flowchart)]
	[Arguments("animation: build", Sequence)]
	[Arguments("animation: trace", Sequence)]
	[Arguments("animation: flow", Sequence)]
	[Arguments("animation: pulse", Sequence)]
	[Arguments("animation: build", Nested)]
	[Arguments("animation: pulse", Nested)]
	[Arguments(Advanced, Flowchart)]
	[Arguments(Advanced, Nested)]
	public void EveryManifestKeepsTheSchemasRulesInBothForms(string block, string diagram)
	{
		var animated = Render(block, diagram);

		var file = ManifestRules.Problems(animated.Manifest!, bundle: false);
		var bundle = ManifestRules.Problems(animated.WriteBundle(), bundle: true);

		Verify(() => file.Count == 0, $"{string.Join('\n', file)}");
		Verify(() => bundle.Count == 0, $"{string.Join('\n', bundle)}");
		Verify(() => animated.Layers.Count > 0);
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

	[Test]
	public void TheBundleHoldsTheBaseAndEachLayersText()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;

		using var bundle = JsonDocument.Parse(animated.WriteBundle());
		var root = bundle.RootElement;

		Verify(() => root.GetProperty("svgText").GetString() == animated.Base);
		Verify(() => !root.TryGetProperty("svg", out _));
		var layers = root.GetProperty("layers").EnumerateArray().ToList();
		Verify(() => layers.Count == animated.Layers.Count);
		for (var i = 0; i < layers.Count; i++)
		{
			Verify(() => layers[i].GetProperty("id").GetString() == animated.Layers[i].Id);
			Verify(() => layers[i].GetProperty("svgText").GetString() == animated.Layers[i].Svg);
		}

		var withoutText = ManifestRules.Differences(WithoutSvgs(animated.Manifest!), WithoutSvgs(animated.WriteBundle()));
		Verify(() => withoutText.Count == 0, $"{string.Join('\n', withoutText)}");
	}

	// A subgraph whose filled box the still draws before its nodes, which no track touches.
	private const string AnimatedSubgraph = "---\nanimation:\n  steps:\n    - show: [one]\n---\nflowchart LR\n  subgraph one\n    Alpha --> Beta\n  end\n";

	// Two edges with labels, whose paths the still draws before both labels.
	private const string TwoEdges = "---\nanimation:\n  steps:\n    - travel: e1\n    - travel: e2\n---\nflowchart LR\n  A e1@-->|first| B\n  B e2@-->|second| C\n";

	// Two nodes that show one after the other, A of the class active, which a look with a shadow gives a glow.
	private const string Shadowed = "---\nanimation:\n  steps:\n    - show: [A]\n    - show: [B, e1]\n      travel: e1\n---\nflowchart LR\n  A e1@--> B\n  class A active\n";

	// A sequence diagram where one message moves and the participants do not.
	private const string OneMessage = "---\nanimation:\n  steps:\n    - travel: msg:2\n---\n" + Sequence;

	[Test]
	[Arguments("request-flow.mmd")]
	[Arguments("request-sequence.mmd")]
	[Arguments(AnimatedSubgraph)]
	[Arguments(TwoEdges)]
	[Arguments(OneMessage)]
	[Arguments("---\nanimation: build\n---\n" + Nested)]
	[Arguments("---\nanimation:\n  steps:\n    - travel: e1\n    - show: [D]\n---\n" + Nested)]
	public void TheBaseAndTheLayersStackedInManifestOrderAreTheStillsElementsInOrder(string source)
	{
		source = source.EndsWith(".mmd", StringComparison.Ordinal) ? Fixture(source) : source;
		var animated = Mermaid.Default.Render(source).Animation!;
		var still = Mermaid.Default.RenderSvg(source, Attributes);
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var files = manifest.RootElement.GetProperty("layers").EnumerateArray().Select(l => l.GetProperty("svg").GetString()).ToList();
		Verify(() => files.SequenceEqual(animated.Layers.Select(l => l.FileName)));

		var parts = new List<string> { animated.Base };
		parts.AddRange(animated.Layers.Select(l => l.Svg));
		var stacked = parts.SelectMany(ElementsInOrder).ToList();
		var whole = ElementsInOrder(still);

		var first = Enumerable.Range(0, Math.Min(stacked.Count, whole.Count)).FirstOrDefault(i => stacked[i] != whole[i], -1);
		Verify(() => stacked.Count == whole.Count && first < 0, first < 0 ? $"{stacked.Count} against {whole.Count}" : $"at {first}:\n{stacked[first]}\n---\n{whole[first]}");
		var root = RootTag(still);
		foreach (var part in parts)
		{
			Verify(() => RootTag(part) == root);
			SvgDocuments.Checked(part);
		}
	}

	[Test]
	public void UntouchedElementsAfterAnAnimatedOneAreAStaticLayerAboveIt()
	{
		var animated = Mermaid.Default.Render(AnimatedSubgraph).Animation!;

		Verify(() => animated.Layers.Select(l => l.Id).SequenceEqual(["one", "static:0"]));
		Verify(() => !animated.Base.Contains("Alpha", StringComparison.Ordinal));
		Verify(() => animated.Layers[1].Svg.Contains(">Alpha<", StringComparison.Ordinal) && animated.Layers[1].Svg.Contains(">Beta<", StringComparison.Ordinal));
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
	}

	[Test]
	public void LayersFollowTheirElementsInTheStillAndHoldWhatTheyDraw()
	{
		var animated = Mermaid.Default.Render(Fixture("request-sequence.mmd")).Animation!;

		Verify(() => animated.Layers.Select(l => l.Id).SequenceEqual(["msg:1", "msg:2", "msg:3", "msg:4", "msg:5", "msg:6", "static:0"]));
		Verify(() => animated.Layers.Select(l => l.FileName).SequenceEqual(Enumerable.Range(0, 7).Select(i => $"layer-{i}.svg")));
		var first = XDocument.Parse(animated.Layers[0].Svg).Root!;
		Verify(() => first.Elements().Select(e => e.Name.LocalName).SequenceEqual(["text", "line", "clipPath", "g"]));
		Verify(() => first.Element(Svg("text"))!.Value == "POST /login");
		Verify(() => !animated.Base.Contains("POST /login", StringComparison.Ordinal));
		Verify(() => animated.Base.Contains("Users DB", StringComparison.Ordinal));
		Verify(() => XDocument.Parse(animated.Layers[6].Svg).Root!.Elements().Single().Value == "Login request");
	}

	[Test]
	public void AnEdgesPathAndLabelAreTwoLayersWithItsIdAndThePainterDataOnThePath()
	{
		var animated = Mermaid.Default.Render(TwoEdges).Animation!;
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var layers = manifest.RootElement.GetProperty("layers").EnumerateArray().ToList();

		Verify(() => animated.Layers.Select(l => l.Id).SequenceEqual(["e1", "e2", "e1", "e2", "static:0"]), $"{string.Join(", ", animated.Layers.Select(l => l.Id))}");
		var path = XDocument.Parse(animated.Layers[0].Svg).Descendants().Where(e => !e.HasElements).Select(e => e.Name.LocalName).ToList();
		var label = XDocument.Parse(animated.Layers[2].Svg).Descendants().Where(e => !e.HasElements).Select(e => e.Name.LocalName).ToList();
		Verify(() => path.SequenceEqual(["path", "rect", "path"]), $"{string.Join(", ", path)}");
		Verify(() => label.SequenceEqual(["path", "tspan"]), $"{string.Join(", ", label)}");
		Verify(() => XDocument.Parse(animated.Layers[2].Svg).Descendants(Svg("tspan")).Single().Value == "first");
		Verify(() => layers[0].TryGetProperty("path", out _) && !layers[2].TryGetProperty("path", out _));
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
	}

	[Test]
	public void ANodesShadowOrGlowIsInItsLayerUnderItAndHiddenUntilTheNodeShows()
	{
		var animated = Animate(Mermaid.Default, Shadowed, "neon");
		var ids = animated.Layers.Select(l => l.Id).ToList();

		Verify(() => ids.SequenceEqual(["e1", "A", "B", "static:0"]), $"{string.Join(", ", ids)}");
		Verify(() => Before(animated.Layers[1].Svg, "class=\"stm-glow\"", "data-id=\"A\""));
		Verify(() => Before(animated.Layers[2].Svg, "class=\"stm-shadow\"", "data-id=\"B\""));
		Verify(() => !HasEffect(animated.Base) && !HasEffect(animated.Layers[0].Svg) && !HasEffect(animated.Layers[3].Svg));
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
		HoldsTheStillAndHidesTheEffectsWithTheirNodes(animated, Shadowed);
	}

	[Test]
	public void WhereAShadowWouldCoverAnEarlierNodeTheShadowsStayBeforeEveryNodeInTheirNodesLayers()
	{
		// Nodes 2 apart, which neon's glow and shadow reach past.
		var source = Shadowed.Replace("---\nanimation:", "---\nconfig:\n  layout: dagre\n  flowchart:\n    nodeSpacing: 2\n    rankSpacing: 2\nanimation:", StringComparison.Ordinal);
		var animated = Animate(Mermaid.Default, source, "neon");
		var ids = animated.Layers.Select(l => l.Id).ToList();

		Verify(() => ids.SequenceEqual(["e1", "A", "B", "A", "B", "static:0"]), $"{string.Join(", ", ids)}");
		Verify(() => animated.Layers[1].Svg.Contains("class=\"stm-glow\"", StringComparison.Ordinal) && !animated.Layers[1].Svg.Contains("data-id=\"A\"", StringComparison.Ordinal));
		Verify(() => animated.Layers[2].Svg.Contains("class=\"stm-shadow\"", StringComparison.Ordinal) && !animated.Layers[2].Svg.Contains("data-id=\"B\"", StringComparison.Ordinal));
		Verify(() => !HasEffect(animated.Layers[3].Svg) && !HasEffect(animated.Layers[4].Svg));
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
		HoldsTheStillAndHidesTheEffectsWithTheirNodes(animated, source);
	}

	[Test]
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

		Verify(() => animated.Layers.Count(l => l.Id == "A") == 2 && animated.Layers.First(l => l.Id == "A").Svg.Contains("class=\"stm-shadow\"", StringComparison.Ordinal));
		var flatAnimated = Animate(mermaid, Source, flat.Name);
		Verify(() => Center(animated) == Center(flatAnimated));
	}

	[Test]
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

		Verify(() => animated.Layers.Single(l => l.Id == "B").Svg.Contains("class=\"stm-shadow\"", StringComparison.Ordinal));
		Verify(() => PathOf(manifest) == PathOf(flatManifest));
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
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
		Verify(() => plainAnimated.Layers.Select(l => l.Id).SequenceEqual(animated.Layers.Select(l => l.Id)));
		Verify(() => stacked.SequenceEqual(ElementsInOrder(still)));

		// Before the first step's end A and its glow fade in together, and B and its shadow stay hidden to the second's.
		var start = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)));
		Verify(() => Hidden(Effect(start, "stm-glow")) && Hidden(Effect(start, "stm-shadow")));
		var first = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)));
		Verify(() => !Hidden(Effect(first, "stm-glow")) && Hidden(Effect(first, "stm-shadow")));
		var last = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(1)));
		Verify(() => !Hidden(Effect(last, "stm-glow")) && !Hidden(Effect(last, "stm-shadow")));

		static XElement Effect(XDocument frame, string name) => frame.Descendants(Svg("g")).Single(g => (string?)g.Attribute("class") == name);
		static bool Hidden(XElement element) => element.Ancestors().Any(a => (string?)a.Attribute("opacity") == "0");
	}

	[Test]
	public void AFrameAtTheEndIsTheStillWhenNoHighlightLastsToIt()
	{
		foreach (var (block, diagram) in new[] { ("animation: build", Flowchart), ("animation: build", Sequence), ("animation: build", Nested), ("animation:\n  steps:\n    - travel: e1\n    - show: [D]", Nested) })
		{
			var source = $"---\n{block}\n---\n{diagram}";
			var animated = Mermaid.Default.Render(source).Animation!;
			var still = Mermaid.Default.RenderSvg(source, Attributes);

			Verify(() => animated.FrameAt(animated.Animation!.Duration) == still, block);
			Verify(() => animated.FrameAt(animated.Animation!.Duration + TimeSpan.FromSeconds(5)) == still, block);
		}
	}

	[Test]
	public void AFrameAtTheEndOfTheFixtureIsTheStillWithItsLastHighlight()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;
		var still = Mermaid.Default.RenderSvg(Fixture("request-flow.mmd"), Attributes);

		var frame = animated.FrameAt(TimeSpan.FromSeconds(6));

		var highlight = Regex.Match(frame, "<path d=\"[^\"]*\" fill=\"none\" stroke=\"#000000\" stroke-width=\"4\" stroke-opacity=\"0.6\" stroke-linecap=\"round\"/>");
		Verify(() => highlight.Success);
		Verify(() => frame.Remove(highlight.Index, highlight.Length) == still);
		Verify(() => !frame.Contains("<circle", StringComparison.Ordinal));
	}

	[Test]
	public void EachStepsFrameShowsItsHighlightAndHidesTheStepsAfterIt()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;

		var frame = SvgDocuments.Checked(animated.FrameAtStep(1));

		Verify(() => frame == animated.FrameAt(TimeSpan.FromSeconds(1.6)));
		Verify(() => Count(frame, "stroke-width=\"4\" stroke-opacity=\"0.6\"") == 1);
		Verify(() => !frame.Contains("<circle", StringComparison.Ordinal));

		// Auth and DB have a span each, and e2 to e6 their path and their label.
		Verify(() => Count(frame, "<g opacity=\"0\">") == 12);
		var highlight = Regex.Match(frame, "<path d=\"([^\"]*)\" fill=\"none\" stroke=\"#000000\" stroke-width=\"4\"");
		Verify(() => highlight.Groups[1].Value.StartsWith("M160,39.335L170.436", StringComparison.Ordinal));

		for (var step = 0; step < animated.Animation!.Steps.Count; step++)
		{
			SvgDocuments.Checked(animated.FrameAtStep(step));
		}

		Throws<ArgumentOutOfRangeException>(() => animated.FrameAtStep(7));
		Throws<ArgumentOutOfRangeException>(() => animated.FrameAtStep(-1));
	}

	[Test]
	public void AFrameInAStepShowsItsDotOnThePathAndItsFadesPart()
	{
		var animated = Mermaid.Default.Render(Fixture("request-sequence.mmd")).Animation!;

		// msg:1 runs linearly along M76,117L295,117 from 0s to 1s.
		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.25)));

		Verify(() => frame.Contains("<circle cx=\"130.75\" cy=\"117\" r=\"4\" fill=\"#28253d\"/>", StringComparison.Ordinal), frame);
		Verify(() => Count(frame, "stroke-width=\"4\" stroke-opacity=\"0.6\"") == 1);

		// The highlight is drawn up to the dot, a quarter of the path's 219 units, as the stylesheet output's stroke-dashoffset draws it.
		Verify(() => frame.Contains("stroke-dasharray=\"54.75,219\"", StringComparison.Ordinal), frame);

		var flow = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;
		var fading = SvgDocuments.Checked(flow.FrameAt(TimeSpan.FromSeconds(1)));
		var expected = LayeredDocument.Ease(AnimationEase.EaseOut, 0.5);
		Verify(() => expected > 0.5 && expected < 1);
		Verify(() => Count(fading, $"<g opacity=\"{Math.Round(expected, 6).ToString(System.Globalization.CultureInfo.InvariantCulture)}\">") == 3);
	}

	[Test]
	public void AReplyRunsItsDotAndHighlightFromThePathsEnd()
	{
		var animated = Mermaid.Default.Render("---\nanimation:\n  steps:\n    - travel: S -> C\n---\nsequenceDiagram\n  C->>S: Hello\n").Animation!;
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var track = manifest.RootElement.GetProperty("tracks").EnumerateArray().Single();
		Verify(() => track.GetProperty("layer").GetString() == "msg:1" && track.GetProperty("reverse").GetBoolean());

		var layer = manifest.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "msg:1");
		var line = Regex.Match(layer.GetProperty("path").GetString()!, "^M([-0-9.]+),([-0-9.]+)L([-0-9.]+),([-0-9.]+)$");
		Verify(() => line.Success);
		var (x1, y, x2) = (Double(line.Groups[1].Value), Double(line.Groups[2].Value), Double(line.Groups[3].Value));
		var length = Math.Abs(x2 - x1);

		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.25)));
		var dot = Regex.Match(frame, "<circle cx=\"([-0-9.]+)\" cy=\"([-0-9.]+)\" r=\"4\"");
		Verify(() => dot.Success, frame);
		Verify(() => Math.Abs(Double(dot.Groups[1].Value) - (x2 - ((x2 - x1) * 0.25))) < 0.01 && Math.Abs(Double(dot.Groups[2].Value) - y) < 0.01, frame);

		// The highlight runs from the path's end, so its dash starts at the reversed path's start and draws no dot at the other end.
		var highlight = Regex.Match(frame, "<path d=\"M([-0-9.]+),[-0-9.]+L([-0-9.]+),[-0-9.]+\"[^>]*stroke-dasharray=\"([-0-9.]+),([-0-9.]+)\"");
		Verify(() => highlight.Success, frame);
		Verify(() => Math.Abs(Double(highlight.Groups[1].Value) - x2) < 0.01 && Math.Abs(Double(highlight.Groups[2].Value) - x1) < 0.01, frame);
		Verify(() => Math.Abs(Double(highlight.Groups[3].Value) - (length * 0.25)) < 0.01, frame);
	}

	[Test]
	public void AFrameScalesAboutTheCentreMovesAndRepaints()
	{
		var animated = Render(Advanced, Nested);
		var layer = JsonDocument.Parse(animated.Manifest!).RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "A");
		var center = layer.GetProperty("center");

		var frame = SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(1)));

		// A is inside the group's root, so its g is placed in the root's coordinates and scales about A's centre.
		var wrapper = Regex.Match(frame, "<g transform=\"translate\\(([-0-9.e]+), ([-0-9.e]+)\\) scale\\(1.5, 1.5\\)\">");
		Verify(() => wrapper.Success, frame);
		var still = Mermaid.Default.RenderSvg($"---\n{Advanced}\n---\n{Nested}", Attributes);
		var rootOffset = Regex.Match(still, "<g class=\"root\" id=\"[^\"]*\" transform=\"translate\\(([-0-9.e]+), ([-0-9.e]+)\\)\"");
		Verify(() => rootOffset.Success);
		var (rx, ry) = (Double(rootOffset.Groups[1].Value), Double(rootOffset.Groups[2].Value));
		var (cx, cy) = (center[0].GetDouble() - rx, center[1].GetDouble() - ry);
		Verify(() => Math.Abs(Double(wrapper.Groups[1].Value) - (cx * -0.5)) < 1e-6);
		Verify(() => Math.Abs(Double(wrapper.Groups[2].Value) - (cy * -0.5)) < 1e-6);

		// B's fill goes from red back to its own, half way at 1s, and it has arrived from 10 units above.
		Verify(() => frame.Contains("fill=\"#", StringComparison.Ordinal));
		var atStart = SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero));
		Verify(() => atStart.Contains("fill=\"#ff0000\" fill-opacity=\"1\"", StringComparison.Ordinal));
		Verify(() => atStart.Contains("<g transform=\"translate(0, -10)\">", StringComparison.Ordinal));
		Verify(() => atStart.Contains("stroke-width=\"4\"", StringComparison.Ordinal));
		Verify(() => atStart.Contains("stroke-dasharray=\"9,5\"", StringComparison.Ordinal));
	}

	[Test]
	public void APaintedLayerCarriesItsPathInTheRootsCoordinates()
	{
		var source = "---\nanimation: trace\n---\n" + Nested;
		var animated = Mermaid.Default.Render(source).Animation!;
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(source, Attributes));
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		var inner = manifest.RootElement.GetProperty("layers").EnumerateArray().Single(l => l.GetProperty("id").GetString() == "e1");
		var path = inner.GetProperty("path").GetString()!;
		var drawn = still.Descendants(Svg("path")).First(p => p.Attribute("data-id")?.Value == inner.GetProperty("id").GetString());
		var offset = drawn.Ancestors(Svg("g")).Select(g => g.Attribute("transform")?.Value).OfType<string>()
			.Select(t => Regex.Match(t, "translate\\(([-0-9.e]+), ([-0-9.e]+)\\)"))
			.Aggregate((X: 0.0, Y: 0.0), (sum, m) => (sum.X + Double(m.Groups[1].Value), sum.Y + Double(m.Groups[2].Value)));

		Verify(() => offset != (0, 0));
		var first = Regex.Match(drawn.Attribute("d")!.Value, "^M([-0-9.]+),([-0-9.]+)");
		var moved = Regex.Match(path, "^M([-0-9.]+),([-0-9.]+)");
		Verify(() => Math.Abs(Double(moved.Groups[1].Value) - (Double(first.Groups[1].Value) + offset.X)) < 0.001, path);
		Verify(() => Math.Abs(Double(moved.Groups[2].Value) - (Double(first.Groups[2].Value) + offset.Y)) < 0.001, path);
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
	}

	[Test]
	public void EdgesWithoutAnIdAndGroupsHaveLayers()
	{
		var animated = Render("animation:\n  steps:\n    - show: [inner, one]\n    - travel: C-->D", Nested);

		var ids = animated.Layers.Select(l => l.Id).ToList();

		Verify(() => ids.Contains("inner") && ids.Contains("one"), $"{string.Join(", ", ids)}");
		Verify(() => ids.Exists(id => id.StartsWith("L_C_D", StringComparison.Ordinal)), $"{string.Join(", ", ids)}");
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0);
	}

	[Test]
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
			Verify(() => !rendered.IsAnimated && rendered.Animation is null);
			Verify(() => rendered.Svg == Mermaid.Default.RenderSvg(source, options));
		}
	}

	[Test]
	public void TheSvgIsWhatRenderSvgWritesInTheOutputTheOptionsName()
	{
		var source = Fixture("request-flow.mmd");
		var calm = new Mermaid(new MermaidOptions { Look = "calm" });
		foreach (var (mermaid, options) in new[] { (Mermaid.Default, new RenderOptions()), (Mermaid.Default, Attributes), (calm, Attributes) })
		{
			var rendered = mermaid.Render(source, options);
			Verify(() => rendered.IsAnimated);
			Verify(() => rendered.Svg == mermaid.RenderSvg(source, options));
		}

		Verify(() => Mermaid.Default.Render(source).Svg.Contains("class=\"stm-animation\"", StringComparison.Ordinal));
	}

	[Test]
	public void BothRendersReportTheAnimationsProblemsOnce()
	{
		var source = "---\nanimation:\n  steps:\n    - show: [A]\n    - travel: nowhere\n---\n" + Flowchart;
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var expected = new List<MermaidDiagnostic>();
			Mermaid.Default.RenderSvg(source, new RenderOptions { Output = output, Diagnostics = expected });
			var diagnostics = new List<MermaidDiagnostic>();
			var rendered = Mermaid.Default.Render(source, new RenderOptions { Output = output, Diagnostics = diagnostics });

			Verify(() => rendered.IsAnimated && expected.Count > 0);
			Verify(() => diagnostics.Select(d => d.ToString()).SequenceEqual(expected.Select(d => d.ToString())), $"{string.Join('\n', diagnostics)}");
		}
	}

	[Test]
	public void ItWritesTheAttributeOutputWithoutCompactOutputWhateverTheOptionsName()
	{
		var source = Fixture("request-flow.mmd");
		var still = Mermaid.Default.RenderSvg(source, Attributes);

		var fromStylesheet = Mermaid.Default.Render(source, new RenderOptions { Output = SvgOutput.Stylesheet }).Animation!;
		var compact = new Mermaid(new MermaidOptions { Look = "calm" }).Render(source, Attributes).Animation!;
		var calmStill = new Mermaid(new MermaidOptions { Look = "calm" }).RenderSvg(source, Attributes);

		Verify(() => fromStylesheet.FrameAt(TimeSpan.FromSeconds(4.8)) == Mermaid.Default.Render(source, Attributes).Animation!.FrameAt(TimeSpan.FromSeconds(4.8)));
		Verify(() => !fromStylesheet.Base.Contains("<style", StringComparison.Ordinal));
		Verify(() => DrawnElements(still).Count == DrawnElements(fromStylesheet.Base).Count + fromStylesheet.Layers.Sum(l => DrawnElements(l.Svg).Count));
		Verify(() => compact.Base.Length + compact.Layers.Sum(l => l.Svg.Length) > calmStill.Length);
		Verify(() => ManifestRules.Problems(compact.Manifest, bundle: false).Count == 0);
	}

	[Test]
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
			Verify(() => tooLong.LimitName == nameof(ResourceLimits.MaxOutputLength));

			var late = Throws<MermaidResourceLimitException>(() => Mermaid.Default.Render(
				document,
				new RenderOptions { Output = output, Limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromSeconds(10), TimeProvider = new SteppingClock() } }));
			Verify(() => late.LimitName == nameof(ResourceLimits.RenderDeadline));
		}

		using var cancelled = new CancellationTokenSource();
		cancelled.Cancel();
		Throws<OperationCanceledException>(() => Mermaid.Default.Render(document, cancellationToken: cancelled.Token));
		Throws<OperationCanceledException>(() => Mermaid.Default.Render(source, cancellationToken: cancelled.Token));
	}

	[Test]
	[Arguments(false)]
	[Arguments(true)]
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

		// The pooled scratch and the caches grow on the first renders.
		for (var i = 0; i < 3; i++)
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
			Verify(() => renderBytes <= svgBytes, $"{name}: {renderBytes} against {svgBytes}");
		}
	}

	[Test]
	public void AStillRenderRecordsNothingAndTheAnimatedRenderAllocatesInProportion()
	{
		var mermaid = new Mermaid(new MermaidOptions { Output = SvgOutput.Attributes });
		var document = mermaid.Parse(Fixture("request-flow.mmd"));
		var body = Fixture("request-flow.mmd");
		var plain = mermaid.Parse("---\ntitle: Login request\nconfig:\n  layout: dagre\n---\n" + body.Substring(body.IndexOf("flowchart", StringComparison.Ordinal)));

		// The pooled scratch and the caches grow on the first renders.
		for (var i = 0; i < 3; i++)
		{
			mermaid.Render(document);
			mermaid.RenderSvg(document);
			mermaid.RenderSvg(plain);
		}

		var stillBytes = Allocations.Measure(() => mermaid.RenderSvg(document));
		var plainBytes = Allocations.Measure(() => mermaid.RenderSvg(plain));
		var animatedBytes = Allocations.Measure(() => mermaid.Render(document));

		// A still render of a diagram with an animation records no layer, and allocates what it does without the block.
		Verify(() => stillBytes == plainBytes, $"{stillBytes} against {plainBytes}");
		Verify(() => animatedBytes < stillBytes * 4, $"{animatedBytes} against {stillBytes}");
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
	private static List<string> ElementsInOrder(string svg)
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
