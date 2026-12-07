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

	[Test]
	public void EachActionExpandsToATrackThatHoldsForTheRestOfItsStep()
	{
		var expanded = Mermaid.Default.ExpandAnimation(Source);

		Verify(() => expanded.Contains("- target: API\n      focus:\n        - { at: 0s, value: on }\n        - { at: 1s, value: none }", StringComparison.Ordinal), expanded);
		Verify(() => expanded.Contains("callout:\n        - { at: 0s, value: { text: pool exhausted after 30 s of waiting for a connection, as: fail } }\n        - { at: 1s, value: none }", StringComparison.Ordinal), expanded);
		Verify(() => expanded.Contains("- target:\n        - Billing\n        - Ledger\n      group:\n        - { at: 0s, value: none }\n        - { at: 1s, value: Payments }\n        - { at: 2s, value: none }", StringComparison.Ordinal), expanded);
		Verify(() => expanded.Contains("- target: \"Cron -> Orders\"\n      because:", StringComparison.Ordinal), expanded);
		Verify(() => expanded.Contains("- { at: 2s, value: close }", StringComparison.Ordinal), expanded);
		var expandedAnimation = Mermaid.Default.Parse(expanded).Animation!;
		var animation = Mermaid.Default.Parse(Source).Animation!;
		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		Verify(() => expandedAnimation.Tracks.Count == animation.Tracks.Count && expandedAnimation.Steps.SequenceEqual(animation.Steps));
	}

	[Test]
	public void AStepWithoutALabelTakesItsCalloutsGroupsOrReasonsText()
	{
		var steps = Mermaid.Default.Parse(Source).Animation!.Steps;
		var sequence = Mermaid.Default.Parse(Sequence).Animation!.Steps;

		Verify(() => steps.Select(s => s.Label).SequenceEqual(["The pool runs out", "Payments", "Billing", "Step 4"]), $"{string.Join(", ", steps.Select(s => s.Label))}");
		Verify(() => sequence.Select(s => s.Label).SequenceEqual(["Hello", "Both ends", "it was asked"]), $"{string.Join(", ", sequence.Select(s => s.Label))}");
	}

	[Test]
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

		Verify(() => states.Focus.Count == 1 && states.Focus[0].Lit.Count > 0, "the track focuses A from the start");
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
		Verify(() => lifted.Focus.Select(f => (f.At.TotalSeconds, f.Lit.Count)).SequenceEqual([(0.0, 1), (2.0, 0)]), $"{string.Join(", ", lifted.Focus.Select(f => $"{f.At.TotalSeconds}:{f.Lit.Count}"))}");
	}

	[Test]
	public void AFocusLightsTheEdgesBetweenItsNodesAndDimsTheRest()
	{
		var states = AnimationStates.Lower(Mermaid.Default.Parse(Source).Animation!, ScopeOf(Source));
		var first = states.Focus[0];

		Verify(() => first.Lit.Select(e => e.Id).Order(StringComparer.Ordinal).SequenceEqual(["API", "L_API_Orders_0", "Orders"]), $"{string.Join(", ", first.Lit.Select(e => e.Id))}");
		Verify(() => !first.Close && states.Focus.Any(f => f.Close));
		var cron = states.Lowered.Tracks.Single(t => t.Property == AnimationProperty.Opacity && t.Elements.SequenceEqual([new AnimationElement("Cron", AnimationElementKind.Node)]));
		Verify(() => Opacity(cron, TimeSpan.Zero) == FocusLowering.Dimmed, $"{Opacity(cron, TimeSpan.Zero)}");
		Verify(() => Opacity(cron, TimeSpan.FromSeconds(1)) == FocusLowering.Dimmed);
		Verify(() => Opacity(cron, TimeSpan.FromSeconds(1.5)) == 1);

		// Client is shown in the last step: its own fade is kept, multiplied by the dims before it.
		var client = states.Lowered.Tracks.Single(t => t.Property == AnimationProperty.Opacity && t.Elements.SequenceEqual([new AnimationElement("Client", AnimationElementKind.Node)]));
		Verify(() => Opacity(client, TimeSpan.Zero) == 0 && Opacity(client, TimeSpan.FromSeconds(3)) == 0 && Opacity(client, TimeSpan.FromSeconds(3.5)) == 1);
		Verify(() => !states.Lowered.Tracks.Any(t => t.Property == AnimationProperty.Opacity && t != client && t.Elements.Any(e => e.Id == "Client")), "Client's own opacity track gives way to the merged one");
		var api = states.Lowered.Tracks.Where(t => t.Elements.Any(e => e.Id == "API")).ToList();
		Verify(() => api.All(t => t.Property != AnimationProperty.Opacity || Opacity(t, TimeSpan.Zero) == 1));
	}

	[Test]
	public void EachStepsFrameShowsItsCalloutsGroupsAndReasons()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;

		Verify(() => Shown(animated.FrameAtStep(0)).SequenceEqual(["callout:pool exhausted after 30 s of waiting for a connection"]), $"{string.Join(" | ", Shown(animated.FrameAtStep(0)))}");
		Verify(() => Shown(animated.FrameAtStep(1)).SequenceEqual(["group:Payments", "because:table locks"]), $"{string.Join(" | ", Shown(animated.FrameAtStep(1)))}");
		Verify(() => Shown(animated.FrameAtStep(2)).SequenceEqual(["callout:charges the card", "callout:writes the entry"]), $"{string.Join(" | ", Shown(animated.FrameAtStep(2)))}");
		Verify(() => Shown(animated.FrameAtStep(3)).Count == 0);
		Verify(() => Shown(animated.FrameAt(TimeSpan.FromSeconds(2.5))).SequenceEqual(Shown(animated.FrameAtStep(2))), "a callout shows from just after its step's begin until the next step begins");
	}

	[Test]
	public void AFrameDimsWhatTheFocusDoesNotLight()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;

		// Client is hidden until the last step, so its opacity is 0, not the dim.
		Verify(() => DimmedNodes(animated.FrameAtStep(0)).SequenceEqual(["Billing", "Cron", "Ledger"]), $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(0)))}");
		Verify(() => DimmedNodes(animated.FrameAtStep(1)).Count == 0, $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(1)))}");
		Verify(() => DimmedNodes(animated.FrameAtStep(2)).SequenceEqual(["API", "Cron", "Orders"]), $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(2)))}");
		Verify(() => DimmedNodes(animated.FrameAtStep(3)).Count == 0);
	}

	[Test]
	public void ACloseFocusMovesTheViewInAndBack()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		var still = ViewBox(animated.Base);
		var close = ViewBox(animated.FrameAtStep(2));
		var after = ViewBox(animated.FrameAtStep(3));

		Verify(() => close[2] < still[2] && close[3] < still[3], $"{string.Join(' ', close)} in {string.Join(' ', still)}");
		Verify(() => Math.Abs((close[2] / close[3]) - (still[2] / still[3])) < 1e-3, "the view keeps the root's aspect");
		Verify(() => close[0] >= still[0] - 1e-6 && close[0] + close[2] <= still[0] + still[2] + 1e-6, "the view stays inside the diagram");
		Verify(() => after.SequenceEqual(still));
		Verify(() => ViewBox(animated.FrameAtStep(1)).SequenceEqual(still));
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var keys = manifest.RootElement.GetProperty("view").GetProperty("keys");
		Verify(() => keys.GetArrayLength() >= 3 && keys[0].GetProperty("t").GetDouble() == 0 && keys[0].GetProperty("v")[2].GetDouble() == 1);
	}

	[Test]
	public void TheManifestHasALayerPerOverlayNamedByWhatItIsDrawnFor()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		using var manifest = JsonDocument.Parse(animated.Manifest!);
		var names = manifest.RootElement.GetProperty("names");

		Verify(() => problems.Count == 0, $"{string.Join('\n', problems)}");
		Verify(() => animated.Layers.Any(l => l.Id == "Orders~callout-0" && l.Svg.Contains(">pool exhausted after 30 s of", StringComparison.Ordinal)));
		Verify(() => names.GetProperty("Orders~callout-0").GetString() == "Orders DB");
		Verify(() => names.GetProperty("Billing~group-0").GetString() == "Payments");
		Verify(() => names.GetProperty("Cron~because-0").GetString() == "Cron → Orders DB");
		var properties = manifest.RootElement.GetProperty("tracks").EnumerateArray().Select(t => t.GetProperty("property").GetString()).Distinct().ToList();
		Verify(() => properties.SequenceEqual(["opacity"]), $"{string.Join(", ", properties)}");
		Verify(() => ManifestRules.Problems(animated.WriteBundle(), bundle: true).Count == 0);
	}

	[Test]
	public void TheStylesheetOutputPlaysEachActionAndMovesTheView()
	{
		var svg = Mermaid.Default.RenderSvg(Source);
		var animated = Mermaid.Default.Render(Source).Animation!;
		var metadata = Regex.Match(svg, "<metadata class=\"stm-animation\">(.*?)</metadata>").Groups[1].Value.Replace("&quot;", "\"", StringComparison.Ordinal);
		using var json = JsonDocument.Parse(metadata);
		using var manifest = JsonDocument.Parse(animated.Manifest!);

		Verify(() => Regex.Count(svg, "class=\"stm-attention stm-attention-callout\"") == 3);
		Verify(() => Regex.Count(svg, "class=\"stm-attention stm-attention-group\"") == 1 && Regex.Count(svg, "class=\"stm-attention stm-attention-because\"") == 1);
		Verify(() => svg.Contains("<g class=\"stm-anim stm-anim-view\">", StringComparison.Ordinal));
		Verify(() => svg.Contains("translate:", StringComparison.Ordinal) && svg.Contains("scale:", StringComparison.Ordinal) && svg.Contains("transform-origin:0 0", StringComparison.Ordinal), "the view's keyframes");
		Verify(() => JsonElement.DeepEquals(json.RootElement.GetProperty("names"), manifest.RootElement.GetProperty("names")));
		Verify(() => ViewBox(svg).SequenceEqual(ViewBox(animated.Base)), "both outputs grow the root alike");
		SvgDocuments.Checked(svg);
	}

	[Test]
	public void CalloutsOfOneStepStackApartAndClearOfTheDiagram()
	{
		var animated = Mermaid.Default.Render(Source).Animation!;
		var frame = XDocument.Parse(animated.FrameAtStep(2));
		var boxes = Groups(frame, "stm-attention-callout")
			.Where(g => !g.Ancestors().Any(a => a.Attribute("opacity")?.Value == "0"))
			.Select(g => Rect(g.Elements().Single(e => e.Name.LocalName == "rect")))
			.ToList();
		var plain = ViewBox(Mermaid.Default.RenderSvg(Source.AsSpan(Source.LastIndexOf("---", StringComparison.Ordinal) + 4), Attributes));

		Verify(() => boxes.Count == 2);
		Verify(() => !Overlap(boxes[0], boxes[1]), $"{boxes[0]} and {boxes[1]}");
		Verify(() => boxes.All(b => b.X > plain[0] + plain[2] || b.X + b.Width < plain[0] || b.Y > plain[1] + plain[3] || b.Y + b.Height < plain[1]), $"{string.Join(", ", boxes)} against {string.Join(' ', plain)}");
	}

	[Test]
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

		Verify(() => still.Contains(">last<", StringComparison.Ordinal) && !still.Contains(">first<", StringComparison.Ordinal));
		Verify(() => !Mermaid.Default.RenderSvg(Last, off).Contains("stm-attention", StringComparison.Ordinal));
		Verify(() => !Mermaid.Default.RenderSvg(Last, off).Contains("stm-anim-view", StringComparison.Ordinal));
		SvgDocuments.Checked(still);
	}

	[Test]
	public void ASequenceDiagramPlaysEachAction()
	{
		var animated = Mermaid.Default.Render(Sequence).Animation!;
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);

		Verify(() => Mermaid.Default.Parse(Sequence).Animation!.Problems.Count == 0);
		Verify(() => problems.Count == 0, $"{string.Join('\n', problems)}");
		Verify(() => Shown(animated.FrameAtStep(0)).SequenceEqual(["callout:the first request"]), $"{string.Join(" | ", Shown(animated.FrameAtStep(0)))}");
		Verify(() => Shown(animated.FrameAtStep(1)).SequenceEqual(["callout:answers at once", "group:Both ends"]), $"{string.Join(" | ", Shown(animated.FrameAtStep(1)))}");
		Verify(() => Shown(animated.FrameAtStep(2)).SequenceEqual(["because:it was asked"]), $"{string.Join(" | ", Shown(animated.FrameAtStep(2)))}");
		Verify(() => ViewBox(animated.FrameAtStep(0))[2] < ViewBox(animated.Base)[2], "the close focus on the first message moves the view in");
		Verify(() => ViewBox(animated.FrameAtStep(1)).SequenceEqual(ViewBox(animated.Base)));
		var svg = Mermaid.Default.RenderSvg(Sequence);
		Verify(() => svg.Contains("stm-anim-view", StringComparison.Ordinal) && svg.Contains("stm-attention-because", StringComparison.Ordinal));
		SvgDocuments.Checked(svg);
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Sequence, Attributes));
	}

	[Test]
	[Arguments("callout: { at: API }", "the callout has no text")]
	[Arguments("callout: { at: Nope, text: hi }", "'Nope' names no node")]
	[Arguments("because: { route: API -> API, text: x }", "runs from API to itself")]
	[Arguments("because: { route: API, text: x }", "is not a route of two nodes")]
	[Arguments("group: { label: x }", "the group has no nodes")]
	[Arguments("group: { nodes: [API -> DB] }", "group does not apply to edge")]
	[Arguments("focus: { at: API, close: maybe }", "is not whether the view moves in")]
	[Arguments("focus: { on: API }", "'on' is not a key of focus")]
	public void AMistakeInAnActionIsAProblem(string action, string message)
	{
		var source = $"---\nanimation:\n  steps:\n    - {action}\n    - show: API\n---\nflowchart LR\n  API --> DB\n";
		var problems = Mermaid.Default.Parse(source).Animation!.Problems;

		Verify(() => problems.Any(p => p.Message.Contains(message, StringComparison.Ordinal)), $"{string.Join('\n', problems.Select(p => p.Message))}");
	}

	[Test]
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

		Verify(() => animation.Tracks.Count == 4, $"{animation.Tracks.Count}");
		Verify(() => animation.Tracks[0].Elements.Select(e => e.Id).SequenceEqual(["A", "B"]) && animation.Tracks[0].Target == "A, B");
		Verify(() => animation.Tracks[1].Elements.Select(e => e.Id).SequenceEqual(["A", "C"]), "because needs no edge");
		Verify(() => animation.Tracks[2].Keyframes[0].Value == new AnimationNote("look here", null));
		Verify(() => animation.Tracks[3].Keyframes[0].Value == AnimationFocus.CloseIn);
		Verify(() => animation.Problems.Count == 1 && animation.Problems[0].Code == AnimationProblemCode.PropertyNotApplicable, $"{string.Join('\n', animation.Problems.Select(p => p.Message))}");
		var animated = Mermaid.Default.Render(Tracks).Animation!;

		// The group and the callout show for the whole cycle, so they need no layer of their own.
		Verify(() => animated.Layers.Any(l => l.Id == "A~because-0" && l.Svg.Contains(">shared cache<", StringComparison.Ordinal)));
		Verify(() => animated.Layers.Any(l => l.Id.StartsWith("static:", StringComparison.Ordinal) && l.Svg.Contains(">Pair<", StringComparison.Ordinal) && l.Svg.Contains(">look here<", StringComparison.Ordinal)));
		Verify(() => ManifestRules.Problems(animated.Manifest!, bundle: false).Count == 0, $"{string.Join('\n', ManifestRules.Problems(animated.Manifest!, bundle: false))}");
	}

	private static AnimationScope ScopeOf(string source) =>
		((IAnimatedModule)new SplashTheMusical.Diagrams.Flowchart.FlowchartModule()).AnimationScope(Mermaid.Default.Parse(source));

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
			+ string.Join(" ", g.Descendants().Where(e => e.Name.LocalName == "text").Select(t => t.Value)))];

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
