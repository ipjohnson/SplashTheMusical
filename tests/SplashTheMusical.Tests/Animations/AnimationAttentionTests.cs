using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The attention actions of docs/animation.md, focus, callout, group and because: their expansion, their lowering to
/// overlays, dims and the view, and the stylesheet output, the manifest and the frames that draw them on a flowchart and
/// a sequence diagram.
/// </summary>
public class AnimationAttentionTests
{
	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private const string Source = """
		---
		animation:
		  steps:
		    - label: The pool runs out
		      focus: [API, Orders DB]
		      callout: { at: Orders DB, text: pool exhausted after 30 s of waiting for a connection, as: fail }
		    - group: { nodes: [Billing, Ledger], label: Payments }
		      because: { route: Cron -> Orders DB, text: table locks }
		    - focus: { at: [Billing, Ledger], close: true }
		      callout: [{ at: Billing, text: charges the card }, { at: Ledger, text: writes the entry, as: ok }]
		    - focus: all
		      show: Client
		---
		flowchart LR
		  Client --> API --> Orders[(Orders DB)]
		  API --> Billing --> Ledger
		  Cron --> Ledger
		""";

	private const string Sequence = """
		---
		animation:
		  steps:
		    - focus: { at: msg:1, close: true }
		      callout: { at: msg:1, text: the first request }
		    - group: { nodes: [Client, S], label: Both ends, as: info }
		      callout: { at: S, text: answers at once, as: ok }
		    - because: { route: S -> Client, text: it was asked }
		      focus: [Client]
		---
		sequenceDiagram
		  participant C as Client
		  C->>S: Hello
		  S-->>C: Hi
		  C->>C: Think
		""";

	[VerifyTest]
	public void EachActionExpandsToATrackThatHoldsForTheRestOfItsStep()
	{
		var expanded = Mermaid.Default.ExpandAnimation(Source);

		expanded.Should().Contain("- target: API\n      focus:\n        - { at: 0s, value: on }\n        - { at: 1s, value: none }", expanded);
		expanded.Should().Contain("callout:\n        - { at: 0s, value: { text: pool exhausted after 30 s of waiting for a connection, as: fail } }\n        - { at: 1s, value: none }", expanded);
		expanded.Should().Contain("- target:\n        - Billing\n        - Ledger\n      group:\n        - { at: 0s, value: none }\n        - { at: 1s, value: Payments }\n        - { at: 2s, value: none }", expanded);
		expanded.Should().Contain("- target: \"Cron -> Orders\"\n      because:", expanded);
		expanded.Should().Contain("- { at: 2s, value: close }", expanded);
		var expandedAnimation = Mermaid.Default.Parse(expanded).Animation!;
		var animation = Mermaid.Default.Parse(Source).Animation!;
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		expandedAnimation.Tracks.Should().HaveCount(animation.Tracks.Count);
		expandedAnimation.Steps.Should().Equal(animation.Steps);
	}

	[VerifyTest]
	public void AStepWithoutALabelTakesItsCalloutsGroupsOrReasonsText()
	{
		var steps = Mermaid.Default.Parse(Source).Animation!.Steps;
		var sequence = Mermaid.Default.Parse(Sequence).Animation!.Steps;

		steps.Select(s => s.Label).Should().Equal(["The pool runs out", "Payments", "Billing", "Step 4"], $"{string.Join(", ", steps.Select(s => s.Label))}");
		sequence.Select(s => s.Label).Should().Equal(["Hello", "Both ends", "it was asked"], $"{string.Join(", ", sequence.Select(s => s.Label))}");
	}

	[VerifyTest]
	public void FocusAllLiftsAFocusATrackHolds()
	{
		const string Held = """
			---
			animation:
			  tracks:
			    - target: A
			      focus:
			        - { at: 0s, value: on }
			  steps:
			    - show: B
			    - focus: all
			---
			flowchart LR
			  A --> B
			""";
		var animation = Mermaid.Default.Parse(Held).Animation!;
		var states = AnimationStates.Lower(animation, ScopeOf(Held));

		states.Focus.Should().HaveCount(1, "the track focuses A from the start");
		states.Focus[0].Lit.Count.Should().BeGreaterThan(0, "the track focuses A from the start");
		const string Lifted = """
			---
			animation:
			  steps:
			    - focus: A
			      label: one
			    - focus: A
			      label: two
			    - focus: all
			---
			flowchart LR
			  A --> B
			""";
		var lifted = AnimationStates.Lower(Mermaid.Default.Parse(Lifted).Animation!, ScopeOf(Lifted));
		lifted.Focus.Select(f => (f.At.TotalSeconds, f.Lit.Count)).Should().Equal([(0.0, 1), (2.0, 0)], $"{string.Join(", ", lifted.Focus.Select(f => $"{f.At.TotalSeconds}:{f.Lit.Count}"))}");
	}

	[VerifyTest]
	public void AFocusLightsTheEdgesBetweenItsNodesAndDimsTheRest()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Source).Animation!, ScopeOf(Source));
		var first = states.Focus[0];

		first.Lit.Select(e => e.Id).Order(StringComparer.Ordinal).ToList().Should().Equal(["API", "L_API_Orders_0", "Orders"], $"{string.Join(", ", first.Lit.Select(e => e.Id))}");
		first.Close.Should().BeFalse();
		states.Focus.Any(f => f.Close).Should().BeTrue();
		var cron = states.Lowered.Tracks.Single(t => t.Property == AnimationProperty.Opacity && t.Elements.SequenceEqual([new AnimationElement("Cron", AnimationElementKind.Node)]));
		Opacity(cron, TimeSpan.Zero).Should().Be(FocusLowering.Dimmed, $"{Opacity(cron, TimeSpan.Zero)}");
		Opacity(cron, TimeSpan.FromSeconds(1)).Should().Be(FocusLowering.Dimmed);
		Opacity(cron, TimeSpan.FromSeconds(1.5)).Should().Be(1);

		// Client is shown in the last step: its own fade is kept, multiplied by the dims before it.
		var client = states.Lowered.Tracks.Single(t => t.Property == AnimationProperty.Opacity && t.Elements.SequenceEqual([new AnimationElement("Client", AnimationElementKind.Node)]));
		Opacity(client, TimeSpan.Zero).Should().Be(0);
		Opacity(client, TimeSpan.FromSeconds(3)).Should().Be(0);
		Opacity(client, TimeSpan.FromSeconds(3.5)).Should().Be(1);
		states.Lowered.Tracks.Any(t => t.Property == AnimationProperty.Opacity && t != client && t.Elements.Any(e => e.Id == "Client")).Should().BeFalse("Client's own opacity track gives way to the merged one");
		var api = states.Lowered.Tracks.Where(t => t.Elements.Any(e => e.Id == "API")).ToList();
		api.All(t => t.Property != AnimationProperty.Opacity || Opacity(t, TimeSpan.Zero) == 1).Should().BeTrue();
	}

	[VerifyTest]
	public void EachStepsFrameShowsItsCalloutsGroupsAndReasons()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;

		Shown(animated.FrameAtStep(0)).Should().Equal(["callout:pool exhausted after 30 s of waiting for a connection"], $"{string.Join(" | ", Shown(animated.FrameAtStep(0)))}");
		Shown(animated.FrameAtStep(1)).Should().Equal(["group:Payments", "because:table locks"], $"{string.Join(" | ", Shown(animated.FrameAtStep(1)))}");
		Shown(animated.FrameAtStep(2)).Should().Equal(["callout:charges the card", "callout:writes the entry"], $"{string.Join(" | ", Shown(animated.FrameAtStep(2)))}");
		Shown(animated.FrameAtStep(3)).Should().BeEmpty();
		Shown(animated.FrameAt(TimeSpan.FromSeconds(2.5))).Should().Equal(Shown(animated.FrameAtStep(2)), "a callout shows from just after its step's begin until the next step begins");
	}

	[VerifyTest]
	public void AFrameDimsWhatTheFocusDoesNotLight()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;

		// Client is hidden until the last step, so its opacity is 0, not the dim.
		DimmedNodes(animated.FrameAtStep(0)).Should().Equal(["Billing", "Cron", "Ledger"], $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(0)))}");
		DimmedNodes(animated.FrameAtStep(1)).Should().BeEmpty($"{string.Join(", ", DimmedNodes(animated.FrameAtStep(1)))}");
		DimmedNodes(animated.FrameAtStep(2)).Should().Equal(["API", "Cron", "Orders"], $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(2)))}");
		DimmedNodes(animated.FrameAtStep(3)).Should().BeEmpty();
	}

	[VerifyTest]
	public void ACloseFocusMovesTheViewInAndBack()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		var still = ViewBox(animated.Base);
		var close = ViewBox(animated.FrameAtStep(2));
		var after = ViewBox(animated.FrameAtStep(3));

		close[2].Should().BeLessThan(still[2], $"{string.Join(' ', close)} in {string.Join(' ', still)}");
		close[3].Should().BeLessThan(still[3], $"{string.Join(' ', close)} in {string.Join(' ', still)}");
		Math.Abs((close[2] / close[3]) - (still[2] / still[3])).Should().BeLessThan(1e-3, "the view keeps the root's aspect");
		close[0].Should().BeGreaterThanOrEqualTo(still[0] - 1e-6, "the view stays inside the diagram");
		(close[0] + close[2]).Should().BeLessThanOrEqualTo(still[0] + still[2] + 1e-6, "the view stays inside the diagram");
		after.Should().Equal(still);
		ViewBox(animated.FrameAtStep(1)).Should().Equal(still);
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var keys = manifest.RootElement.GetProperty("view").GetProperty("keys");
		keys.GetArrayLength().Should().BeGreaterThanOrEqualTo(3);
		keys[0].GetProperty("t").GetDouble().Should().Be(0);
		keys[0].GetProperty("v")[2].GetDouble().Should().Be(1);
	}

	[VerifyTest]
	public void TheManifestHasALayerPerOverlayNamedByWhatItIsDrawnFor()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var names = manifest.RootElement.GetProperty("names");

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		animated.Layers.Any(l => l.Id == "Orders~callout-0" && l.Svg.Contains(">pool exhausted after 30 s of", StringComparison.Ordinal)).Should().BeTrue();
		names.GetProperty("Orders~callout-0").GetString().Should().Be("Orders DB");
		names.GetProperty("Billing~group-0").GetString().Should().Be("Payments");
		names.GetProperty("Cron~because-0").GetString().Should().Be("Cron → Orders DB");
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().ToList();
		properties.Should().Equal(["opacity"], $"{string.Join(", ", properties)}");
		ManifestRules.Problems(animated.WriteBundle(), bundle: true).Should().BeEmpty();
	}

	[VerifyTest]
	public void TheStylesheetOutputPlaysEachActionAndMovesTheView()
	{
		var svg = Mermaid.Default.RenderSvg(Source);
		var animated = Mermaid.Default.Render(Source).Animation!;
		var metadata = Regex.Match(svg, "<metadata class=\"stm-animation\">(.*?)</metadata>").Groups[1].Value.Replace("&quot;", "\"", StringComparison.Ordinal);
		using var json = JsonDocument.Parse(metadata);
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		Regex.Count(svg, "class=\"stm-attention stm-attention-callout\"").Should().Be(3);
		Regex.Count(svg, "class=\"stm-attention stm-attention-group\"").Should().Be(1);
		Regex.Count(svg, "class=\"stm-attention stm-attention-because\"").Should().Be(1);
		svg.Should().Contain("<g class=\"stm-anim stm-anim-view\">");
		svg.Should().Contain("translate:", "the view's keyframes");
		svg.Should().Contain("scale:", "the view's keyframes");
		svg.Should().Contain("transform-origin:0 0", "the view's keyframes");
		JsonElement.DeepEquals(json.RootElement.GetProperty("names"), manifest.RootElement.GetProperty("names")).Should().BeTrue();
		ViewBox(svg).Should().Equal(ViewBox(animated.Base), "both outputs grow the root alike");
		SvgDocuments.Checked(svg);
	}

	[VerifyTest]
	public void CalloutsOfOneStepStackApartAndClearOfTheDiagram()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		var frame = XDocument.Parse(animated.FrameAtStep(2));
		var boxes = Groups(frame, "stm-attention-callout")
			.Where(g => !g.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"))
			.Select(g => Rect(g.Elements().Single(e => e.Name.LocalName == "rect")))
			.ToList();
		var plain = ViewBox(Mermaid.Default.RenderSvg(Source.AsSpan(Source.LastIndexOf("---", StringComparison.Ordinal) + 4), Attributes));

		boxes.Should().HaveCount(2);
		Overlap(boxes[0], boxes[1]).Should().BeFalse($"{boxes[0]} and {boxes[1]}");
		boxes.All(b => b.X > plain[0] + plain[2] || b.X + b.Width < plain[0] || b.Y > plain[1] + plain[3] || b.Y + b.Height < plain[1]).Should().BeTrue($"{string.Join(", ", boxes)} against {string.Join(' ', plain)}");
	}

	[VerifyTest]
	public void AStillDrawsOnlyWhatShowsAtTheEnd()
	{
		const string Last = """
			---
			animation:
			  steps:
			    - callout: { at: A, text: first }
			    - callout: { at: B, text: last }
			      focus: B
			---
			flowchart LR
			  A --> B
			""";
		var still = Mermaid.Default.RenderSvg(Last, Attributes);
		var off = new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } };

		still.Should().Contain(">last<");
		still.Should().NotContain(">first<");
		Mermaid.Default.RenderSvg(Last, off).Should().NotContain("stm-attention");
		Mermaid.Default.RenderSvg(Last, off).Should().NotContain("stm-anim-view");
		SvgDocuments.Checked(still);
	}

	[VerifyTest]
	public void ASequenceDiagramPlaysEachAction()
	{
		// SequenceEnhancedAnimationTests holds the same actions in the enhanced layout, whose callout stands beside the diagram.
		var mermaid = new RenderOptions { Look = "mermaid" };
		var animated = Mermaid.Default.Render(Sequence, mermaid).Animation!;
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);

		Mermaid.Default.Parse(Sequence).Animation!.Problems.Should().BeEmpty();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		Shown(animated.FrameAtStep(0)).Should().Equal(["callout:the first request"], $"{string.Join(" | ", Shown(animated.FrameAtStep(0)))}");
		Shown(animated.FrameAtStep(1)).Should().Equal(["callout:answers at once", "group:Both ends"], $"{string.Join(" | ", Shown(animated.FrameAtStep(1)))}");
		Shown(animated.FrameAtStep(2)).Should().Equal(["because:it was asked"], $"{string.Join(" | ", Shown(animated.FrameAtStep(2)))}");
		ViewBox(animated.FrameAtStep(0))[2].Should().BeLessThan(ViewBox(animated.Base)[2], "the close focus on the first message moves the view in");
		ViewBox(animated.FrameAtStep(1)).Should().Equal(ViewBox(animated.Base));
		var svg = Mermaid.Default.RenderSvg(Sequence, mermaid);
		svg.Should().Contain("stm-anim-view");
		svg.Should().Contain("stm-attention-because");
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Sequence, Attributes with { Look = "mermaid" }));
	}

	[VerifyTest]
	[Row("callout: { at: API }", "the callout has no text")]
	[Row("callout: { at: Nope, text: hi }", "'Nope' names no node")]
	[Row("because: { route: API -> API, text: x }", "runs from API to itself")]
	[Row("because: { route: API, text: x }", "is not a route of two nodes")]
	[Row("group: { label: x }", "the group has no nodes")]
	[Row("group: { nodes: [API -> DB] }", "group does not apply to edge")]
	[Row("focus: { at: API, close: maybe }", "is not whether the view moves in")]
	[Row("focus: { on: API }", "'on' is not a key of focus")]
	public void AMistakeInAnActionIsAProblem(string action, string message)
	{
		var source = $"---\nanimation:\n  steps:\n    - {action}\n    - show: API\n---\nflowchart LR\n  API --> DB\n";
		var problems = Mermaid.Default.Parse(source).Animation!.Problems;

		problems.Any(p => p.Message.Contains(message, StringComparison.Ordinal)).Should().BeTrue($"{string.Join('\n', problems.Select(p => p.Message))}");
	}

	[VerifyTest]
	public void TracksTakeEachActionsPropertyAndAListTarget()
	{
		const string Tracks = """
			---
			animation:
			  duration: 2s
			  tracks:
			    - target: [A, B]
			      group:
			        - { at: 0s, value: { label: Pair, as: info } }
			    - target: A -> C
			      because:
			        - { at: 0s, value: none }
			        - { at: 1s, value: { text: shared cache, as: warn } }
			    - target: B
			      callout:
			        - { at: 0s, value: look here }
			    - target: [A, C]
			      focus:
			        - { at: 0.5s, value: close }
			        - { at: 1.5s, value: none }
			    - target: A-->B
			      group:
			        - { at: 0s, value: x }
			---
			flowchart LR
			  A --> B
			  C
			""";
		var animation = Mermaid.Default.Parse(Tracks).Animation!;

		animation.Tracks.Should().HaveCount(4, $"{animation.Tracks.Count}");
		animation.Tracks[0].Elements.Select(e => e.Id).Should().Equal(["A", "B"]);
		animation.Tracks[0].Target.Should().Be("A, B");
		animation.Tracks[1].Elements.Select(e => e.Id).Should().Equal(["A", "C"], "because needs no edge");
		animation.Tracks[2].Keyframes[0].Value.Should().Be(new AnimationNote("look here", null));
		animation.Tracks[3].Keyframes[0].Value.Should().Be(AnimationFocus.CloseIn);
		animation.Problems.Should().HaveCount(1, $"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		animation.Problems[0].Code.Should().Be(AnimationProblemCode.PropertyNotApplicable, $"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		var animated = Mermaid.Default.Render(Tracks).Animation!;

		// The group and the callout show for the whole cycle, so they need no layer of their own.
		animated.Layers.Any(l => l.Id == "A~because-0" && l.Svg.Contains(">shared cache<", StringComparison.Ordinal)).Should().BeTrue();
		animated.Layers.Any(l => l.Id.StartsWith("static:", StringComparison.Ordinal) && l.Svg.Contains(">Pair<", StringComparison.Ordinal) && l.Svg.Contains(">look here<", StringComparison.Ordinal)).Should().BeTrue();
		ManifestRules.Problems(animated.Manifest!, bundle: false).Should().BeEmpty($"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
	}

	private static AnimationScope ScopeOf(string source) =>
		new SplashTheMusical.Diagrams.Flowchart.FlowchartModule().AnimationScope(Mermaid.Default.Parse(source));

	// The opacity of a track at the time, as a player reads it.
	private static double Opacity(AnimationTrack track, TimeSpan time)
	{
		var keys = track.Keyframes;
		if (time <= keys[0].At)
		{
			return ((AnimationNumber)keys[0].Value).Value;
		}

		for (var i = 1; i < keys.Count; i++)
		{
			if (time < keys[i].At)
			{
				var from = ((AnimationNumber)keys[i - 1].Value).Value;
				var to = ((AnimationNumber)keys[i].Value).Value;
				var p = LayeredDocument.Ease(keys[i].Ease, (time - keys[i - 1].At).Ticks / (double)(keys[i].At - keys[i - 1].At).Ticks);
				return from + ((to - from) * p);
			}
		}

		return ((AnimationNumber)keys[^1].Value).Value;
	}

	// The kind and the text of each callout, group and reason a frame shows: not in a group of opacity 0.
	private static List<string> Shown(string frame) => [.. XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("stm-attention ", StringComparison.Ordinal) == true)
		.Where(e => !e.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"))
		.Select(g => g.Attribute("class")!.Value["stm-attention stm-attention-".Length..] + ":"
			+ string.Join(" ", g.Descendants().Where(e => e.Name.LocalName == "text" && e.Nodes().Any()).Select(t => t.Value)))];

	// The ids of the nodes a frame draws under a group of the dim's opacity, in order.
	private static List<string> DimmedNodes(string frame) => [.. XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("node ", StringComparison.Ordinal) == true)
		.Where(e => e.Ancestors().Any(a => a.Attribute("opacity") is { } o && double.Parse(o.Value, CultureInfo.InvariantCulture) == FocusLowering.Dimmed))
		.Select(e => e.Attribute("id")!.Value.Split('-')[^2])
		.Order(StringComparer.Ordinal)];

	private static double[] ViewBox(string svg) =>
		[.. Regex.Match(svg, "viewBox=\"([^\"]*)\"").Groups[1].Value.Split(' ').Select(v => double.Parse(v, CultureInfo.InvariantCulture))];

	private static IEnumerable<XElement> Groups(XDocument frame, string kind) =>
		frame.Descendants().Where(e => e.Attribute("class")?.Value == "stm-attention " + kind);

	private static (double X, double Y, double Width, double Height) Rect(XElement rect) => (
		double.Parse(rect.Attribute("x")!.Value, CultureInfo.InvariantCulture),
		double.Parse(rect.Attribute("y")!.Value, CultureInfo.InvariantCulture),
		double.Parse(rect.Attribute("width")!.Value, CultureInfo.InvariantCulture),
		double.Parse(rect.Attribute("height")!.Value, CultureInfo.InvariantCulture));

	private static bool Overlap((double X, double Y, double Width, double Height) a, (double X, double Y, double Width, double Height) b) =>
		a.X < b.X + b.Width && b.X < a.X + a.Width && a.Y < b.Y + b.Height && b.Y < a.Y + a.Height;
}
