namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="GroupTransitions.Render"/>: the drawing after a flowchart's group opens or closes and the motion that
/// plays from the drawing before to it.
/// </summary>
public class GroupTransitionTests
{
	private const string Source = """
		flowchart LR
		  A --> B
		  subgraph S [Group]
		    B --> C
		  end
		  C --> D
		""";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static int Layer(AnimatedSvg animated, string id)
	{
		for (var i = 0; i < animated.Layers.Count; i++)
		{
			if (animated.Layers[i].Id == id)
			{
				return i;
			}
		}

		return -1;
	}

	[VerifyTest]
	public void TheMotionEndsWithTheDrawingAfter()
	{
		var transition = GroupTransitions.Render(Mermaid.Default, Source, Attributes, [], ["S"], "S");

		NotNull(transition.Motion);
		transition.Still.Svg.Should().Be(Mermaid.Default.RenderSvg(Source, Attributes with { CollapsedGroups = ["S"] }));
		transition.Motion.FrameAt(transition.Motion.Animation.Duration).Should().Be(transition.Still.Svg);
		transition.Motion.Animation.Duration.Should().Be(TimeSpan.FromSeconds(GroupTransitions.DefaultDuration));
		transition.FadeOut.Should().Be(GroupTransitions.DefaultDuration / 2);
	}

	[VerifyTest]
	public void ClosingStartsEachNodeWhereItWasWithTheTitleHeld()
	{
		var transition = GroupTransitions.Render(Mermaid.Default, Source, Attributes, [], ["S"], "S");
		var motion = transition.Motion!;

		var start = motion.StateAt(TimeSpan.Zero);
		var end = motion.StateAt(motion.Animation.Duration);
		var d = Layer(motion, "D");
		d.Should().BeGreaterThanOrEqualTo(0);
		NotNull(start.Layers[d].Transform);
		start.Layers[d].Transform!.E.Should().BeGreaterThan(0);
		end.Layers[d].Transform.Should().BeNull();

		// The closed group's title is the middle of its node, and the open group's is near the top of its frame.
		transition.ShiftY.Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void OpeningBringsTheNodesOutOfTheClosedGroupAndFadesThemIn()
	{
		var transition = GroupTransitions.Render(Mermaid.Default, Source, Attributes, ["S"], [], "S");
		var motion = transition.Motion!;

		var start = motion.StateAt(TimeSpan.Zero);
		var b = Layer(motion, "B");
		b.Should().BeGreaterThanOrEqualTo(0);
		start.Layers[b].Opacity.Should().Be(0);
		NotNull(start.Layers[b].Transform);
		motion.StateAt(motion.Animation.Duration).Layers[b].Opacity.Should().Be(1);
	}

	[VerifyTest]
	public void ADiagramOfAnotherTypeGivesTheStillAlone()
	{
		var transition = GroupTransitions.Render(Mermaid.Default, "sequenceDiagram\n  A->>B: hi\n", Attributes, [], ["S"], "S");

		transition.Motion.Should().BeNull();
		transition.Still.Svg.Should().StartWith("<svg");
	}
}
