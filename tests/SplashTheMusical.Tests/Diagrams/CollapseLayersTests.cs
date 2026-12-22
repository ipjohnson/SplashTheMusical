namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// <see cref="CollapseLayers"/>: a flowchart with each node and group on a layer of its own, which a viewer without
/// a DOM plays the kernel's collapse plan with, and the options a collapsible flowchart is drawn with.
/// </summary>
public class CollapseLayersTests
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

	[VerifyTest]
	public void EachNodeAndGroupHasALayerWithItsBoxAndTheGroupItsFrame()
	{
		var layered = CollapseLayers.Render(Mermaid.Default, Source, Attributes);

		NotNull(layered);
		var boxes = new Dictionary<string, AnimationBox>(StringComparer.Ordinal);
		AnimatedShape? frame = null;
		foreach (var layer in layered.Layers)
		{
			if (layer.Box is { } box)
			{
				boxes[layer.Id] = box;
			}

			if (layer.Id == "S" && layer.Shape is { } shape)
			{
				frame = shape;
			}
		}

		VerifyEquivalent(boxes.Keys.ToHashSet(), new HashSet<string> { "A", "B", "C", "D", "S" });
		boxes["S"].Width.Should().BeGreaterThan(boxes["B"].Width + boxes["C"].Width);
		NotNull(frame);
		frame.Name.Should().Be("rect");
		frame.After.Should().Contain("Group");
	}

	[VerifyTest]
	public void TheLayersDrawTheStill()
	{
		var layered = CollapseLayers.Render(Mermaid.Default, Source, Attributes)!;

		layered.FrameAt(layered.Animation.Duration).Should().Be(Mermaid.Default.RenderSvg(Source, Attributes));
	}

	[VerifyTest]
	public void AClosedGroupIsOneNodeWithItsBox()
	{
		var layered = CollapseLayers.Render(Mermaid.Default, Source, Attributes with { CollapsedGroups = ["S"] })!;

		var ids = new HashSet<string>(StringComparer.Ordinal);
		foreach (var layer in layered.Layers)
		{
			if (layer.Box is not null)
			{
				ids.Add(layer.Id);
			}
		}

		VerifyEquivalent(ids, new HashSet<string> { "A", "D", "S" });
	}

	[VerifyTest]
	public void ACollapsibleFlowchartIsDrawnWithTheLevelsLayoutUnlessItsSourceNamesOne()
	{
		var collapsible = CollapseLayers.Collapsible(Attributes, ["S"]);
		var levels = "---\nconfig:\n  layout: dread.levels\n---\n" + Source;

		Mermaid.Default.RenderSvg(Source, collapsible).Should().Be(Mermaid.Default.RenderSvg(levels, Attributes with { CollapsedGroups = ["S"] }));
		var dagre = "---\nconfig:\n  layout: dagre\n---\n" + Source;
		Mermaid.Default.RenderSvg(dagre, collapsible).Should().Be(Mermaid.Default.RenderSvg(dagre, Attributes with { CollapsedGroups = ["S"] }));
	}

	[VerifyTest]
	public void ADiagramOfAnotherTypeHasNoLayers()
	{
		CollapseLayers.Render(Mermaid.Default, "sequenceDiagram\n  A->>B: hi\n", Attributes).Should().BeNull();
	}
}
