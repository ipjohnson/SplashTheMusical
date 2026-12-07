using SplashTheMusical.Animations;

namespace SplashTheMusical.Tests.Animations;

/// <summary>The advanced syntax of docs/animation.md resolved to <see cref="DiagramAnimation"/>: tracks, times, targets and marks.</summary>
public class AnimationModelTests
{
	private const string Flowchart = """
		flowchart LR
		  A e1@--> B:::hot
		  B e2@--> C:::hot
		  C --> D
		  subgraph S [Group]
		    D
		  end
		""";

	private const string Sequence = """
		sequenceDiagram
		  participant Client as Browser
		  participant API
		  Client->>API: POST /login
		  API->>Auth: Check password
		  Auth-->>API: Token
		  API-->>Client: 200 OK
		""";

	[Test]
	public void ResolvesTheDesignsExample()
	{
		var animation = Animate(
			"""
			duration: 6s
			tracks:
			  - target: A
			    opacity:
			      - { at: 0s, value: 0 }
			      - { at: 0.5s, value: 1, ease: ease-out }
			  - id: request
			    target: e1
			    travel: { begin: A.end + 0.2s, dur: 1.2s, ease: linear, dot: { r: 5, fill: "#d33" } }
			  - target: class:hot
			    stroke:
			      - { at: request.end, value: "#d33" }
			      - { at: request.end + 1s, value: inherit }
			marks:
			  - { at: A.end, label: Client ready }
			  - { at: request.end, label: Token issued }
			""",
			Flowchart);

		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Duration == Seconds(6));
		Verify(() => animation.Tracks.Count == 3);

		var fade = animation.Tracks[0];
		Verify(() => fade.Property == AnimationProperty.Opacity && fade.Begin == TimeSpan.Zero && fade.End == Seconds(0.5));
		Verify(() => fade.Keyframes[1] == new AnimationKeyframe(Seconds(0.5), new AnimationNumber(1), AnimationEase.EaseOut));
		Verify(() => fade.Elements.SequenceEqual(new[] { new AnimationElement("A", AnimationElementKind.Node) }));

		var request = animation.Tracks[1];
		Verify(() => request.Id == "request" && request.Begin == Seconds(0.7) && request.End == Seconds(1.9));
		Verify(() => request.Travel == new AnimationTravel(Seconds(0.7), Seconds(1.2), AnimationEase.Linear, new AnimationDot(5, "#dd3333"), null));
		Verify(() => request.Elements.SequenceEqual(new[] { new AnimationElement("e1", AnimationElementKind.Edge) }));

		var stroke = animation.Tracks[2];
		Verify(() => stroke.Elements.Select(e => e.Id).SequenceEqual(new[] { "B", "C" }));
		Verify(() => stroke.Keyframes.Select(k => k.At).SequenceEqual(new[] { Seconds(1.9), Seconds(2.9) }));
		Verify(() => stroke.Keyframes[0].Value == new AnimationColor("#dd3333") && ((AnimationColor)stroke.Keyframes[1].Value).IsInherit);

		Verify(() => animation.Steps.SequenceEqual(new[]
		{
			new AnimationStep(TimeSpan.Zero, Seconds(0.5), "Client ready", null, null),
			new AnimationStep(Seconds(0.5), Seconds(1.9), "Token issued", null, null),
			new AnimationStep(Seconds(1.9), Seconds(6), "Step 3", null, null),
		}));
	}

	[Test]
	public void ADocumentWithoutABlockParsesAsBefore()
	{
		var document = Mermaid.Default.Parse("---\ntitle: T\n---\n" + Flowchart);
		Verify(() => document.Animation == null && document.FrontMatterAnimation == null && document.Title == "T");

		var empty = Mermaid.Default.Parse("---\nanimation:\n---\n" + Flowchart);
		Verify(() => empty.Animation == null && empty.FrontMatterAnimation == null);

		var plain = Mermaid.Default.Parse(Flowchart);
		Verify(() => plain.Animation == null);
	}

	[Test]
	public void TheWriterKeepsTheBlock()
	{
		var source = Source(
			"""
			loop: true
			tracks:
			  - target: A
			    opacity: [{ at: 0s, value: 0 }, { at: 500ms, value: 1 }]
			""",
			Flowchart);
		var document = Mermaid.Default.Parse(source);
		var written = Mermaid.Default.Write(document);
		var again = Mermaid.Default.Parse(written);

		Verify(() => written.Contains("animation:", StringComparison.Ordinal));
		Verify(() => again.FrontMatterAnimation!.Equals(document.FrontMatterAnimation));
		Verify(() => again.Animation!.Tracks.Count == 1 && again.Animation.Loop);
	}

	[Test]
	[Arguments("opacity", "0.25", AnimationProperty.Opacity)]
	[Arguments("scale", "1.5", AnimationProperty.Scale)]
	[Arguments("stroke-width", "3", AnimationProperty.StrokeWidth)]
	public void ReadsANumberProperty(string property, string value, AnimationProperty expected)
	{
		var track = OneTrack($"target: A\n{property}:\n  - {{ at: 1s, value: {value} }}");
		Verify(() => track.Property == expected);
		Verify(() => track.Keyframes.Single().Value == new AnimationNumber(double.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));
	}

	[Test]
	public void ReadsTranslate()
	{
		var track = OneTrack("target: A\ntranslate:\n  - { at: 0s, value: [0, -10.5] }");
		Verify(() => track.Property == AnimationProperty.Translate && track.Keyframes[0].Value == new AnimationPoint(0, -10.5));
	}

	[Test]
	[Arguments("fill", "A", "\"#d33\"", "#dd3333")]
	[Arguments("fill", "A", "\"rgba(255, 0, 0, 0.5)\"", "#ff000080")]
	[Arguments("fill", "A", "red", "#ff0000")]
	[Arguments("stroke", "e1", "inherit", "inherit")]
	[Arguments("stroke", "e1", "\"hsl(120, 100%, 25%)\"", "#008000")]
	public void ReadsAColour(string property, string target, string value, string expected)
	{
		var track = OneTrack($"target: {target}\n{property}:\n  - {{ at: 0s, value: {value} }}");
		Verify(() => track.Keyframes[0].Value == new AnimationColor(expected));
	}

	[Test]
	public void ReadsDash()
	{
		var track = OneTrack("target: e1\ndash:\n  - at: 0s\n    value: { pattern: [9, 5], offset: 0 }\n  - at: 1s\n    value: { pattern: [9, 5], offset: -14 }");
		Verify(() => track.Property == AnimationProperty.Dash);
		Verify(() => track.Keyframes[1].Value == new AnimationDash([9, 5], -14));
	}

	[Test]
	public void ReadsTravelWithItsDefaults()
	{
		var dot = OneTrack("target: e1\ntravel: { begin: 1s, dur: 2s, dot: true }");
		Verify(() => dot.Travel == new AnimationTravel(Seconds(1), Seconds(2), AnimationEase.Linear, AnimationDot.Default, null));
		Verify(() => dot.Begin == Seconds(1) && dot.End == Seconds(3) && dot.Keyframes.Count == 0);

		var highlight = OneTrack("target: e1\ntravel: { begin: 1s, dur: 2s, highlight: true }");
		Verify(() => highlight.Travel!.Highlight == new AnimationHighlight(4, 0.6, Seconds(3)) && highlight.Travel.Dot == null);

		var until = OneTrack("id: t\ntarget: e1\ntravel:\n  begin: 0s\n  dur: 1s\n  highlight: { width: 6, opacity: 0.4, until: t.end + 0.5s }");
		Verify(() => until.Travel!.Highlight == new AnimationHighlight(6, 0.4, Seconds(1.5)));
	}

	[Test]
	[Arguments("1.5s", 1.5)]
	[Arguments("1500ms", 1.5)]
	[Arguments("0s", 0)]
	[Arguments("12ms", 0.012)]
	[Arguments("first.begin", 2)]
	[Arguments("first.end", 3)]
	[Arguments("first.end + 0.5s", 3.5)]
	[Arguments("first.end+250ms", 3.25)]
	[Arguments("first.end - 1s", 2)]
	[Arguments("first.end - 1500ms", 1.5)]
	[Arguments("B.end + 1s", 5)]
	public void ResolvesATime(string at, double seconds)
	{
		var animation = Animate(
			$$"""
			tracks:
			  - id: first
			    target: A
			    opacity: [{ at: 2s, value: 0 }, { at: 3s, value: 1 }]
			  - target: B
			    scale: [{ at: 4s, value: 1 }]
			  - target: e1
			    opacity:
			      - at: {{at}}
			        value: 1
			""",
			Flowchart);
		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Tracks[2].Keyframes[0].At == Seconds(seconds));
	}

	[Test]
	public void ResolvesAChainOfReferencesInAnyOrder()
	{
		var animation = Animate(
			"""
			tracks:
			  - id: c
			    target: C
			    opacity: [{ at: b.end + 1s, value: 1 }]
			  - id: b
			    target: B
			    opacity: [{ at: a.end, value: 1 }, { at: a.end + 1s, value: 0 }]
			  - id: a
			    target: A
			    opacity: [{ at: 1s, value: 1 }]
			""",
			Flowchart);
		Verify(() => animation.Problems.Count == 0);
		Verify(() => animation.Tracks.Select(t => t.Begin).SequenceEqual(new[] { Seconds(3), Seconds(1), Seconds(1) }));
		Verify(() => animation.Duration == Seconds(3));
	}

	[Test]
	[Arguments("linear", 0, 0, 1, 1)]
	[Arguments("ease", 0.25, 0.1, 0.25, 1)]
	[Arguments("ease-in", 0.42, 0, 1, 1)]
	[Arguments("ease-out", 0, 0, 0.58, 1)]
	[Arguments("ease-in-out", 0.42, 0, 0.58, 1)]
	[Arguments("cubic-bezier(0.1, 0.7, 1.0, -0.1)", 0.1, 0.7, 1, -0.1)]
	[Arguments("cubic-bezier(0,1.5,1,0)", 0, 1.5, 1, 0)]
	public void ReadsAnEase(string ease, double x1, double y1, double x2, double y2)
	{
		var track = OneTrack($"target: A\nopacity:\n  - at: 0s\n    value: 0\n  - at: 1s\n    value: 1\n    ease: \"{ease}\"");
		Verify(() => track.Keyframes[1].Ease == new AnimationEase(x1, y1, x2, y2));
		Verify(() => track.Keyframes[0].Ease == AnimationEase.Linear);
	}

	[Test]
	[Arguments("A", "A:Node")]
	[Arguments("S", "S:Group")]
	[Arguments("e2", "e2:Edge")]
	[Arguments("class:hot", "B:Node C:Node")]
	[Arguments("nodes", "A:Node B:Node C:Node D:Node")]
	[Arguments("edges", "e1:Edge e2:Edge L_C_D_0:Edge")]
	[Arguments("C-->D", "L_C_D_0:Edge")]
	[Arguments("A --> B", "e1:Edge")]
	public void ResolvesAFlowchartTarget(string target, string elements)
	{
		var track = OneTrack($"target: \"{target}\"\nopacity: [{{ at: 0s, value: 1 }}]");
		Verify(() => string.Join(' ', track.Elements.Select(e => $"{e.Id}:{e.Kind}")) == elements);
		Verify(() => track.Target == target);
	}

	[Test]
	[Arguments("Client", "Client:Participant")]
	[Arguments("Auth", "Auth:Participant")]
	[Arguments("msg:1", "msg:1:Message")]
	[Arguments("msg:4", "msg:4:Message")]
	[Arguments("nodes", "Client:Participant API:Participant Auth:Participant")]
	[Arguments("edges", "msg:1:Message msg:2:Message msg:3:Message msg:4:Message")]
	[Arguments("API-->Auth", "msg:2:Message")]
	public void ResolvesASequenceTarget(string target, string elements)
	{
		var animation = Animate($"tracks:\n  - target: \"{target}\"\n    opacity: [{{ at: 0s, value: 1 }}]", Sequence);
		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => string.Join(' ', animation.Tracks[0].Elements.Select(e => $"{e.Id}:{e.Kind}")) == elements);
	}

	[Test]
	public void TravelsAlongASequenceMessage()
	{
		var animation = Animate(
			"""
			tracks:
			  - id: post
			    target: msg:1
			    travel: { begin: 0s, dur: 1s, dot: true, highlight: true }
			  - target: msg:2
			    travel: { begin: post.end, dur: 1s, dot: true }
			marks:
			  - { at: post.end, label: Posted, from: Client, to: API }
			  - at: msg:2.end
			    from: API
			    to: Auth
			""",
			Sequence);
		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		Verify(() => animation.Steps.SequenceEqual(new[]
		{
			new AnimationStep(TimeSpan.Zero, Seconds(1), "Posted", "Client", "API"),
			new AnimationStep(Seconds(1), Seconds(2), "Step 2", "API", "Auth"),
		}));
	}

	[Test]
	public void ADocumentWithoutMarksHasOneStepTheWholeCycle()
	{
		var animation = Animate("loop: true\nhold: 2s\ntracks:\n  - target: A\n    opacity: [{ at: 0s, value: 0 }, { at: 4s, value: 1 }]", Flowchart);
		Verify(() => animation.Steps.SequenceEqual(new[] { new AnimationStep(TimeSpan.Zero, Seconds(4), "Step 1", null, null) }));
		Verify(() => animation.Loop && animation.Hold == Seconds(2) && animation.Duration == Seconds(4));
	}

	[Test]
	public void MarksGiveStepsInTimeOrderWithoutGaps()
	{
		var animation = Animate(
			"""
			duration: 5s
			tracks:
			  - target: A
			    opacity: [{ at: 0s, value: 0 }, { at: 3s, value: 1 }]
			marks:
			  - { at: 2s, label: Second }
			  - { at: 1s, label: First, from: A, to: B }
			  - { at: 1s, label: Same time }
			""",
			Flowchart);
		Verify(() => animation.Steps.SequenceEqual(new[]
		{
			new AnimationStep(TimeSpan.Zero, Seconds(1), "First", "A", "B"),
			new AnimationStep(Seconds(1), Seconds(2), "Second", null, null),
			new AnimationStep(Seconds(2), Seconds(5), "Step 3", null, null),
		}));
	}

	[Test]
	public void TheLastMarkEndsTheCycleWhenNoTrackRunsAfterIt()
	{
		var animation = Animate(
			"tracks:\n  - target: A\n    opacity: [{ at: 0s, value: 0 }, { at: 2s, value: 1 }]\nmarks:\n  - { at: 1s }\n  - { at: 2s }",
			Flowchart);
		Verify(() => animation.Steps.Count == 2 && animation.Steps[1].Label == "Step 2" && animation.Steps[1].End == Seconds(2));
	}

	[Test]
	public void AStepDurationSetsTheHoldOfATrackDocument()
	{
		var animation = Animate("stepDuration: 0.8s\ntracks:\n  - target: A\n    opacity: [{ at: 0s, value: 0 }]", Flowchart);
		Verify(() => animation.Hold == Seconds(0.8) && animation.Loop && animation.Intro == TimeSpan.Zero);
	}

	[Test]
	public void APresetNameParsesWithoutProblems()
	{
		var animation = Mermaid.Default.Parse("---\nanimation: build\n---\n" + Flowchart).Animation!;
		Verify(() => animation.Problems.Count == 0 && animation.Steps.Count == 4);
	}

	internal static DiagramAnimation Animate(string block, string body, Mermaid? mermaid = null) =>
		(mermaid ?? Mermaid.Default).Parse(Source(block, body)).Animation!;

	internal static string Source(string block, string body) =>
		"---\nanimation:\n" + string.Join('\n', block.Split('\n').Select(line => "  " + line)) + "\n---\n" + body + "\n";

	internal static TimeSpan Seconds(double seconds) => TimeSpan.FromTicks((long)Math.Round(seconds * TimeSpan.TicksPerSecond));

	private static AnimationTrack OneTrack(string track)
	{
		var lines = track.Split('\n');
		var block = "tracks:\n  - " + lines[0] + string.Concat(lines.Skip(1).Select(line => "\n    " + line));
		var animation = Animate(block, Flowchart);
		Verify(() => animation.Problems.Count == 0, $"{string.Join('\n', animation.Problems)}");
		return animation.Tracks.Single();
	}
}
