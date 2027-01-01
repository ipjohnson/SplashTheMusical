using System.Globalization;
using System.Xml.Linq;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// <see cref="AnimatedSvg.StateAt"/>, the values <see cref="AnimatedSvg.FrameAt"/> writes, and
/// <see cref="AnimatedLayer.Shape"/>, the shape a player redraws cut out of its layer.
/// </summary>
public class AnimationFrameTests
{
	private const string Flow = """
		flowchart LR
		  A[Start] e1@--> B[Done]
		  e1@{ animate: true }
		""";

	[VerifyTest]
	public void AStateHasALayerForEachLayerAndLeavesTheStaticLayersAtRest()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;

		var state = animated.StateAt(TimeSpan.FromSeconds(1));

		state.Layers.Should().HaveCount(animated.Layers.Count);
		for (var i = 0; i < animated.Layers.Count; i++)
		{
			if (animated.Layers[i].Id.StartsWith("static:", StringComparison.Ordinal))
			{
				var layer = state.Layers[i];
				layer.Opacity.Should().Be(1);
				layer.Transform.Should().BeNull();
				layer.Paint.Should().BeNull();
				layer.Marks.Should().BeEmpty();
			}
		}

		state.View.Should().BeNull();
	}

	[VerifyTest]
	public void AFadingLayersOpacityIsTheOneTheFrameWrapsItIn()
	{
		var animated = Mermaid.Default.Render(Fixture("request-flow.mmd")).Animation!;
		var time = TimeSpan.FromSeconds(1);

		var state = animated.StateAt(time);
		var frame = animated.FrameAt(time);

		var fading = new List<double>();
		foreach (var layer in state.Layers)
		{
			if (layer.Opacity < 1)
			{
				fading.Add(layer.Opacity);
			}
		}

		fading.Should().NotBeEmpty();
		foreach (var opacity in fading)
		{
			var written = Math.Round(opacity, 6).ToString(CultureInfo.InvariantCulture);
			frame.Should().Contain(written == "0" ? "<g opacity=\"0\" display=\"none\">" : $"<g opacity=\"{written}\">");
		}
	}

	[VerifyTest]
	public void ARunningTravelsDotAndHighlightAreTheFramesOnTheShapesLayer()
	{
		var animated = Mermaid.Default.Render(Fixture("request-sequence.mmd"), new RenderOptions { Look = "mermaid" }).Animation!;

		// msg:1 runs linearly along M76,117L295,117 from 0s to 1s, as AnimatedSvgTests holds of the frame.
		var state = animated.StateAt(TimeSpan.FromSeconds(0.25));

		var marked = new List<int>();
		for (var i = 0; i < state.Layers.Count; i++)
		{
			if (state.Layers[i].Marks.Count > 0)
			{
				marked.Add(i);
			}
		}

		marked.Should().HaveCount(1);
		var layer = animated.Layers[marked[0]];
		layer.Id.Should().Be("msg:1");
		NotNull(layer.Shape);
		var mark = state.Layers[marked[0]].Marks[0];
		NotNull(mark.Dot);
		mark.Dot.X.Should().Be(130.75);
		mark.Dot.Y.Should().Be(117);
		mark.Dot.Radius.Should().Be(4);
		mark.Dot.Fill.Should().Be("#28253d");
		NotNull(mark.Highlight);
		mark.Highlight.Width.Should().Be(4);
		mark.Highlight.Opacity.Should().Be(0.6);
		NotNull(mark.Highlight.Dashes);
		VerifyEquivalent(mark.Highlight.Dashes.ToArray(), new[] { 54.75, 219 });
	}

	[VerifyTest]
	public void AFlowingEdgeGetsItsShapesPaintWithTheDashMovedAndALayerAtRestNone()
	{
		var animated = Mermaid.Default.Render(Flow, new RenderOptions { Output = SvgOutput.Attributes }).Animation!;
		var path = -1;
		for (var i = 0; i < animated.Layers.Count; i++)
		{
			if (animated.Layers[i].Id == "e1" && animated.Layers[i].Shape is not null)
			{
				path = i;
			}
		}

		path.Should().BeGreaterThanOrEqualTo(0);
		var shape = animated.Layers[path].Shape!;
		shape.Name.Should().Be("path");

		var cycle = animated.Animation.Duration;
		var first = animated.StateAt(TimeSpan.FromTicks(cycle.Ticks / 4)).Layers[path].Paint;
		var second = animated.StateAt(TimeSpan.FromTicks(cycle.Ticks / 2)).Layers[path].Paint;

		NotNull(first);
		NotNull(second);
		NotNull(first.Dashes);
		first.Stroke.Should().NotBeNull();
		first.StrokeWidth.Should().BeGreaterThan(0);
		first.DashOffset.Should().NotBe(second.DashOffset);
	}

	[VerifyTest]
	[Row("request-flow.mmd")]
	[Row("request-sequence.mmd")]
	public void AShapesFourCutsHoldTheLayersDrawnElementsInOrder(string fixture)
	{
		var animated = Mermaid.Default.Render(Fixture(fixture)).Animation!;
		var shapes = 0;
		foreach (var layer in animated.Layers)
		{
			if (layer.Shape is not { } shape)
			{
				continue;
			}

			shapes++;
			var cut = new List<string>();
			foreach (var svg in (ReadOnlySpan<string>)[shape.Before, shape.ShapeSvg, shape.Markers, shape.After])
			{
				cut.AddRange(Drawn(svg));
			}

			VerifyEquivalent(cut, Drawn(layer.Svg));
			var alone = Drawn(shape.ShapeSvg);
			alone.Should().HaveCount(1);
			alone[0].Should().StartWith("<" + shape.Name + " ");
		}

		shapes.Should().BeGreaterThan(0);
	}

	// Each element with no children but an empty group, with the transforms of its groups, in document order.
	private static List<string> Drawn(string svg)
	{
		var drawn = new List<string>();
		Walk(XElement.Parse(svg), "");
		return drawn;

		void Walk(XElement element, string transforms)
		{
			foreach (var child in element.Elements())
			{
				var own = transforms + (string?)child.Attribute("transform");
				if (child.HasElements)
				{
					Walk(child, own + "|");
				}
				else if (child.Name.LocalName != "g")
				{
					drawn.Add(StripNamespace(child) + " @" + transforms);
				}
			}
		}

		static string StripNamespace(XElement element) =>
			element.ToString(SaveOptions.DisableFormatting).Replace(" xmlns=\"http://www.w3.org/2000/svg\"", "", StringComparison.Ordinal);
	}
}
