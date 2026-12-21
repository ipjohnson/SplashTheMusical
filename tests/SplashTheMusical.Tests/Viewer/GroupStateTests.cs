using SplashTheMusical.Viewer;

namespace SplashTheMusical.Tests.Viewer;

/// <summary><see cref="GroupState"/>, the open and closed groups a viewer renders, and <see cref="Camera.Reveal"/>.</summary>
public class GroupStateTests
{
	private const string Nested = """
		flowchart LR
		  A --> B
		  subgraph S [Outer]
		    B --> C
		    subgraph T [Inner]
		      C --> D
		    end
		  end
		  subgraph U [Other]
		    E
		  end
		  D --> E
		""";

	private static GroupState State(string source) => new(Mermaid.Default.Groups(source));

	[VerifyTest]
	public void TheFirstStateClosesWhatTheSourceCloses()
	{
		var state = State(Nested + "\n  U@{ view: collapsed }\n");

		VerifyEquivalent(state.Collapsed.ToArray(), new[] { "U" });
		state.IsClosed("U").Should().BeTrue();
		state.IsClosed("S").Should().BeFalse();
	}

	[VerifyTest]
	public void ToggleClosesAnOpenGroupAndOpensAClosedOne()
	{
		var state = State(Nested);

		var closed = state.Toggle("S");
		VerifyEquivalent(closed.Collapsed.ToArray(), new[] { "S" });
		closed.Toggle("S").Collapsed.Should().BeEmpty();
		state.Collapsed.Should().BeEmpty();
	}

	[VerifyTest]
	public void AGroupInsideAClosedGroupIsNotShownAndDoesNotToggle()
	{
		var state = State(Nested).Toggle("S");

		state.IsShown("T").Should().BeFalse();
		state.Toggle("T").SameAs(state).Should().BeTrue();
		state.Toggle("A").SameAs(state).Should().BeTrue();
	}

	[VerifyTest]
	public void AnInnerGroupKeepsItsStateWhileItsOuterGroupIsClosed()
	{
		var state = State(Nested).Toggle("T").Toggle("S").Toggle("S");

		VerifyEquivalent(state.Collapsed.ToArray(), new[] { "T" });
	}

	[VerifyTest]
	public void OpeningInEitherOrderGivesTheSameDrawing()
	{
		var closed = State(Nested).With(["S", "U"]);
		var first = closed.Toggle("S").Toggle("U");
		var second = closed.Toggle("U").Toggle("S");

		first.SameAs(second).Should().BeTrue();
		var options = new RenderOptions { Output = SvgOutput.Attributes };
		Mermaid.Default.RenderSvg(Nested, options with { CollapsedGroups = first.Collapsed })
			.Should().Be(Mermaid.Default.RenderSvg(Nested, options with { CollapsedGroups = second.Collapsed }));
	}

	[VerifyTest]
	public void RevealPansByTheLeastThatShowsTheBox()
	{
		var camera = new Camera(2, 0, 0);
		var viewport = new ViewerSize(400, 300);

		camera.Reveal(new ViewerRect(10, 10, 50, 50), viewport, 10).Should().Be(camera);
		var right = camera.Reveal(new ViewerRect(180, 10, 50, 50), viewport, 10);
		right.OffsetX.Should().Be(390 - 460);
		right.OffsetY.Should().Be(0);
		var left = camera.Reveal(new ViewerRect(-20, 10, 50, 50), viewport, 10);
		left.OffsetX.Should().Be(50);
		var wide = camera.Reveal(new ViewerRect(100, 10, 500, 50), viewport, 10);
		wide.OffsetX.Should().Be(10 - 200);
	}
}
