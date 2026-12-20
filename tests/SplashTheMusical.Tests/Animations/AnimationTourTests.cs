using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The preset <c>tour</c> of docs/animation.md: each step a <c>focus</c> and a <c>highlight</c> of one part, what a part
/// is on a flowchart, an ER diagram, a pie, a kanban board and a sequence diagram, the dim at each step's end, and the
/// whole diagram at full opacity after the last step.
/// </summary>
public class AnimationTourTests
{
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
		  participant S as Server
		  participant D as DB
		  C->>S: Hello
		  Note over C,S: greeting
		  S->>D: query
		  D-->>S: rows
		""";

	private const string Er = """
		erDiagram
		  CUSTOMER ||--o{ ORDER : places
		  ORDER ||--|{ LINE-ITEM : contains
		""";

	private const string Pie = """
		pie title Pets
		  "Dogs" : 386
		  "Cats" : 85
		  "Rats" : 15
		""";

	private const string Board = """
		kanban
		  todo[Todo]
		    login[Fix login]
		    docs[Write docs]
		  review[Review]
		    api[API review]
		  done[Done]
		""";

	[VerifyTest]
	public void EachStepOfATourFocusesAndHighlightsTheNodesOfOnePosition()
	{
		var animation = Animate("tour", Flowchart);

		Steps(animation, "0-1 Start", "1-2 Check", "2-3 Done");
		Tracks(
			animation,
			"A Focus 0s=on, 1s=none",
			"A scale 0s=1, 0.25s=1.12/ease-out, 0.5s=1.06/ease-in-out, 1s=1.06, 1.25s=1/ease-in-out",
			"B Focus 0s=none, 1s=on, 2s=none",
			"C Focus 0s=none, 1s=on, 2s=none",
			"B scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1.06/ease-in-out, 2s=1.06, 2.25s=1/ease-in-out",
			"C scale 1s=1, 1.25s=1.12/ease-out, 1.5s=1.06/ease-in-out, 2s=1.06, 2.25s=1/ease-in-out",
			"D Focus 0s=none, 2s=on, 2.75s=none",
			"D scale 2s=1, 2.25s=1.12/ease-out, 2.5s=1.06/ease-in-out");
	}

	[VerifyTest]
	public void TheLastFocusEndsAtHalfAStepShorterThanTwoFades()
	{
		var animation = Animate("preset: tour\nstepDuration: 0.4s", Flowchart);

		Lines(animation).Single(l => l.StartsWith("D Focus", StringComparison.Ordinal)).Should().Be("D Focus 0s=none, 0.8s=on, 1s=none");
	}

	[VerifyTest]
	public void AFlowchartsTourDimsEverythingButEachStepsPartAndEndsUndimmed()
	{
		var source = Source("tour", Flowchart);
		var lit = LitAtEachStepsEnd(source, new SplashTheMusical.Diagrams.Flowchart.FlowchartModule());

		lit.Should().Equal(["A", "B C", "A B C D L_C_D_0 e1 e2 e3"], $"{string.Join(" | ", lit)}");
		LitAt(source, new SplashTheMusical.Diagrams.Flowchart.FlowchartModule(), Seconds(2.5)).Should().Be("D", "the last step dims the rest until its focus ends");
	}

	[VerifyTest]
	public void TheStillAtEachStepsEndDimsAFlowchartButItsPart()
	{
		var animated = Mermaid.Default.Render(Source("tour", Flowchart)).Animation!;

		DimmedNodes(animated.FrameAtStep(0)).Should().Equal(["B", "C", "D"], $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(0)))}");
		DimmedNodes(animated.FrameAtStep(1)).Should().Equal(["A", "D"], $"{string.Join(", ", DimmedNodes(animated.FrameAtStep(1)))}");
		DimmedNodes(animated.FrameAtStep(2)).Should().BeEmpty($"{string.Join(", ", DimmedNodes(animated.FrameAtStep(2)))}");
		Dimmed(animated.FrameAtStep(2)).Should().Be(0);
	}

	[VerifyTest]
	public void AnErDiagramsTourLightsEachEntityInTurn()
	{
		var source = Source("tour", Er);
		var animation = Mermaid.Default.Parse(source).Animation!;
		Steps(animation, "0-1 CUSTOMER", "1-2 ORDER", "2-3 LINE-ITEM");

		var lit = LitAtEachStepsEnd(source, new SplashTheMusical.Diagrams.Er.ErModule());
		lit.Should().Equal(
			[
				"entity-CUSTOMER-0",
				"entity-ORDER-1",
				"entity-CUSTOMER-0 entity-LINE-ITEM-2 entity-ORDER-1 id_entity-CUSTOMER-0_entity-ORDER-1_0 id_entity-ORDER-1_entity-LINE-ITEM-2_1",
			],
			$"{string.Join(" | ", lit)}");
		StillsDim(source);
	}

	[VerifyTest]
	public void APiesTourLightsEachSliceInTurn()
	{
		var source = Source("tour", Pie);
		var animation = Mermaid.Default.Parse(source).Animation!;
		Steps(animation, "0-1 Dogs", "1-2 Cats", "2-3 Rats");

		// Each slice's highlight pulls it out rather than scaling it.
		animation.Tracks.Where(t => t.Property != AnimationProperty.Focus).Select(t => (t.Target, t.Property)).Should().Equal([
			("slice:1", AnimationProperty.Translate), ("slice:2", AnimationProperty.Translate), ("slice:3", AnimationProperty.Translate)]);

		var lit = LitAtEachStepsEnd(source, new SplashTheMusical.Diagrams.Pie.PieModule());

		lit.Should().Equal(["slice:1", "slice:2", "slice:1 slice:2 slice:3"], $"{string.Join(" | ", lit)}");
		StillsDim(source);
	}

	[VerifyTest]
	public void AKanbanBoardsTourLightsEachColumnWithItsCards()
	{
		var source = Source("tour", Board);
		var animation = Mermaid.Default.Parse(source).Animation!;
		Steps(animation, "0-1 Todo", "1-2 Review", "2-3 Done");

		var lit = LitAtEachStepsEnd(source, new SplashTheMusical.Diagrams.Kanban.KanbanModule());

		lit.Should().Equal(["docs login todo", "api review", "api docs done login review todo"], $"{string.Join(" | ", lit)}");
		LitAt(source, new SplashTheMusical.Diagrams.Kanban.KanbanModule(), Seconds(2.5)).Should().Be("done");
		StillsDim(source);
	}

	[VerifyTest]
	public void ASequenceDiagramsTourLightsOneMessageWithItsTwoParticipants()
	{
		var source = Source("tour", Sequence);
		var animation = Mermaid.Default.Parse(source).Animation!;
		Steps(animation, "0-1 Hello", "1-2 query", "2-3 rows");
		Tracks(
			animation,
			"msg:1 Focus 0s=on, 1s=none",
			"msg:1 travel 0s+1s until 1s",
			"msg:2 Focus 0s=none, 1s=on, 2s=none",
			"msg:2 travel 1s+1s until 2s",
			"msg:3 Focus 0s=none, 2s=on, 2.75s=none",
			"msg:3 travel 2s+1s until 3s");

		var states = AnimationStates.Lower(animation, ScopeOf(source, new SplashTheMusical.Diagrams.Sequence.SequenceModule()));
		var lit = states.Focus.Select(f => string.Join(' ', f.Lit.Select(e => e.Id).Order(StringComparer.Ordinal))).ToList();

		lit.Should().Equal(["C S msg:1", "D S msg:2", "D S msg:3", ""], $"{string.Join(" | ", lit)}");
		states.Focus[^1].At.Should().Be(Seconds(2.75));
	}

	[VerifyTest]
	public void ATourAlongAPathFocusesEachNodeAndOnASequenceDiagramTheMessagesOfEachHop()
	{
		var flowchart = Animate("preset: tour\npath: [A, B, D]", Flowchart);
		Steps(flowchart, "0-1 Start", "1-2 Check", "2-3 Done");
		Lines(flowchart).Where(l => l.Contains(" Focus ", StringComparison.Ordinal)).Should().Equal(
			["A Focus 0s=on, 1s=none", "B Focus 0s=none, 1s=on, 2s=none", "D Focus 0s=none, 2s=on, 2.75s=none"]);

		var sequence = Animate("preset: tour\npath: [Client, Server, DB]", Sequence);
		Steps(sequence, "0-1 Hello", "1-2 query");
		Lines(sequence).Where(l => l.Contains(" Focus ", StringComparison.Ordinal)).Should().Equal(
			["msg:1 Focus 0s=on, 1s=none", "msg:2 Focus 0s=none, 1s=on, 1.75s=none"]);
	}

	[VerifyTest]
	public void OnlyLeavesOutWhatItDoesNotName()
	{
		var animation = Animate("preset: tour\nonly: [A, D]", Flowchart);

		Steps(animation, "0-1 Start", "1-2 Done");
	}

	/// <summary>
	/// The ids of the elements at full opacity at each step's end, in order and joined by spaces, from the opacity the
	/// lowered tracks give, which <see cref="AnimatedSvg.FrameAt"/> draws.
	/// </summary>
	private static List<string> LitAtEachStepsEnd(string source, SplashTheMusical.Diagrams.DiagramModuleBase module)
	{
		var animation = Mermaid.Default.Parse(source).Animation!;
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		var scope = ScopeOf(source, module);
		var lowered = AnimationStates.Lower(animation, scope).Lowered;
		return [.. animation.Steps.Select(step => string.Join(' ', scope.Elements
			.Where(e => e.Element.Kind is not (AnimationElementKind.Note or AnimationElementKind.Activation))
			.Where(e => OpacityAt(lowered, e.Element, step.End) == 1)
			.Select(e => e.Element.Id)
			.Order(StringComparer.Ordinal)))];
	}

	/// <summary>The ids of the elements at full opacity at <paramref name="time"/>, in order and joined by spaces.</summary>
	private static string LitAt(string source, SplashTheMusical.Diagrams.DiagramModuleBase module, TimeSpan time)
	{
		var scope = ScopeOf(source, module);
		var lowered = AnimationStates.Lower(Mermaid.Default.Parse(source).Animation!, scope).Lowered;
		return string.Join(' ', scope.Elements.Where(e => OpacityAt(lowered, e.Element, time) == 1).Select(e => e.Element.Id).Order(StringComparer.Ordinal));
	}

	/// <summary>Each step's still but the last draws something at the dim, and the last, the final state, draws nothing at it.</summary>
	private static void StillsDim(string source)
	{
		var animated = Mermaid.Default.Render(source).Animation!;
		var steps = Mermaid.Default.Parse(source).Animation!.Steps.Count;
		for (var i = 0; i + 1 < steps; i++)
		{
			Dimmed(animated.FrameAtStep(i)).Should().BeGreaterThan(0, $"step {i}");
		}

		Dimmed(animated.FrameAtStep(steps - 1)).Should().Be(0);
	}

	private static AnimationScope ScopeOf(string source, SplashTheMusical.Diagrams.DiagramModuleBase module) => module.AnimationScope(Mermaid.Default.Parse(source));

	private static double OpacityAt(DiagramAnimation lowered, AnimationElement element, TimeSpan time)
	{
		var track = lowered.Tracks.SingleOrDefault(t => t.Property == AnimationProperty.Opacity && t.Elements.SequenceEqual([element]));
		if (track is null)
		{
			return 1;
		}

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

	/// <summary>The number of elements a frame draws at the dim's opacity.</summary>
	private static int Dimmed(string frame) => XDocument.Parse(frame).Descendants()
		.Count(e => e.Attribute("opacity") is { } o && double.Parse(o.Value, CultureInfo.InvariantCulture) == FocusLowering.Dimmed);

	// The ids of the nodes a frame draws under a group of the dim's opacity, in order.
	private static List<string> DimmedNodes(string frame) => [.. XDocument.Parse(frame).Descendants()
		.Where(e => e.Attribute("class")?.Value.StartsWith("node ", StringComparison.Ordinal) == true)
		.Where(e => e.Ancestors().Any(a => a.Attribute("opacity") is { } o && double.Parse(o.Value, CultureInfo.InvariantCulture) == FocusLowering.Dimmed))
		.Select(e => e.Attribute("id")!.Value.Split('-')[^2])
		.Order(StringComparer.Ordinal)];
}
