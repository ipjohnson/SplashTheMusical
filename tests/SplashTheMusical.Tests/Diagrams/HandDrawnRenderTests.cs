using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The <c>handDrawn</c> look: nodes, clusters and edges drawn through the roughjs port as the <c>g</c> of paths
/// mermaid.js writes, from <c>handDrawnSeed</c>, or from the render's stand-in for <c>Math.random</c> when it is 0.
/// tests/SplashTheMusical.Conformance's HandDrawnTests hold the strokes to mermaid.js's.
/// </summary>
public class HandDrawnRenderTests
{
	private const string Flowchart = """
		---
		config:
		  look: handDrawn
		  handDrawn: heavy
		---
		flowchart LR
		  subgraph S [Group]
		    A[Start] --> B{Ready?}
		  end
		  B --> C((Done))
		  style S fill:#f99,stroke:#0f0
		""";

	[VerifyTest]
	public void DrawsNodesClustersAndEdgesThroughRoughjs()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { SvgId = "h" }));

		svg.Should().Contain("<g class=\"rough-node default\"");
		svg.Should().Contain("<g class=\"basic label-container\"><path d=\"M");
		svg.Should().Contain("stroke-dasharray=\"0 0\"");
		svg.Should().Contain("class=\" edge-thickness-normal edge-pattern-solid transition edge-thickness-normal edge-pattern-solid flowchart-link\"");
		svg.Should().NotContain("class=\"node default\"");
		svg.Should().Contain("#h .stm-style-0&gt;g&gt;path:first-of-type{stroke:rgb(255, 153, 153)!important;}");
		svg.Should().Contain("#h .stm-style-0&gt;g&gt;path:nth-of-type(2){stroke:rgb(0, 255, 0)!important;}");
	}

	[VerifyTest]
	public void AHostsRenderDrawsTheSameStrokesEachTime()
	{
		var first = Mermaid.Default.RenderSvg(Flowchart);
		var second = Mermaid.Default.RenderSvg(Flowchart);

		second.Should().Be(first);
		Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { MathRandomSeed = 0 }).Should().Be(first);
	}

	[VerifyTest]
	public void TheMathRandomSeedMovesTheStrokesOfHandDrawnSeedZero()
	{
		var host = Paths(Mermaid.Default.RenderSvg(Flowchart));
		var seeded = Paths(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { MathRandomSeed = 1092359785 }));

		seeded.Should().NotBe(host);
	}

	[VerifyTest]
	public void AHandDrawnSeedTakesNoNumberFromMathRandom()
	{
		var source = Flowchart.Replace("look: handDrawn", "look: handDrawn\n  handDrawnSeed: 7", StringComparison.Ordinal);

		var host = Mermaid.Default.RenderSvg(source);
		var seeded = Mermaid.Default.RenderSvg(source, new RenderOptions { MathRandomSeed = 1092359785 });

		seeded.Should().Be(host);
		Paths(host).Should().NotBe(Paths(Mermaid.Default.RenderSvg(Flowchart)));
	}

	[VerifyTest]
	public void TheClassicLookDrawsNoRoughjsGroups()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart.Replace("look: handDrawn", "look: classic", StringComparison.Ordinal));

		svg.Should().NotContain("class=\"rough-node");
		svg.Should().NotContain(" transition ");
		svg.Should().Contain("<g class=\"node default\"");
	}

	[VerifyTest]
	public void TheAttributeOutputDrawsTheRoughjsPaths()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		svg.Should().Contain("<g class=\"rough-node default\"");
		// The cluster's fill style strokes its hachure, and its stroke style its outline, as in the stylesheet output.
		svg.Should().Contain("stroke=\"#ff9999\" stroke-width=\"3\"");
		svg.Should().Contain("stroke=\"#00ff00\" stroke-width=\"1.3\"");
	}

	[VerifyTest]
	public void AFillLongerThanTheOutputStopsBeforeItsStrokesAreDrawn()
	{
		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Wide(2_000_000)));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxOutputLength));
		thrown.StackTrace!.Should().Contain("RoughStrokeBudget.Add", $"{thrown.StackTrace}");
		thrown.StackTrace!.Should().NotContain("RoughRenderer.DoubleLine", $"{thrown.StackTrace}");
	}

	[VerifyTest]
	public void APathLongerThanTheOutputStopsAsItIsWritten()
	{
		var limits = ResourceLimits.Default with { MaxOutputLength = 60_000 };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Wide(2_000), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxOutputLength));
		thrown.StackTrace!.Should().Contain("RoughPathData.TryFormat", $"{thrown.StackTrace}");
	}

	[VerifyTest]
	public void TheDeadlineStopsAFill()
	{
		var clock = new FillClock();
		var limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromSeconds(1), TimeProvider = clock };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Wide(200_200), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.RenderDeadline));
		thrown.StackTrace!.Should().Contain("SplashTheMusical.Layout.Rough.Fill", $"{thrown.StackTrace}");
	}

	[VerifyTest]
	public void AClassBoxDrawsItsFrameAndDividersThroughRoughjs()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(HandDrawnSource("""
			classDiagram
			  class Animal {
			    +name
			    +eat()
			  }
			  Animal <|-- Dog
			"""), new RenderOptions { SvgId = "h" }));

		svg.Should().Contain("<g class=\"rough-node default\"");
		svg.Should().Contain("<g class=\"basic label-container outer-path\"><path d=\"M");
		Path(svg, "<g class=\"divider\"><path d=\"").Should().Contain(" C");
	}

	[VerifyTest]
	public void AnEntityHasABackgroundCopyBeforeTheRoughNodes()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(HandDrawnSource("""
			erDiagram
			  CUSTOMER ||--o{ ORDER : places
			  CUSTOMER { string name }
			"""), new RenderOptions { SvgId = "h" }));

		var background = svg.IndexOf("-background\"", StringComparison.Ordinal);
		var plainBackground = svg.IndexOf("ORDER-1-background\"", StringComparison.Ordinal);
		var rough = svg.IndexOf("<g class=\"rough-node default\"", StringComparison.Ordinal);
		background.Should().BeGreaterThan(0);
		plainBackground.Should().BeGreaterThan(0);
		rough.Should().BeGreaterThan(plainBackground);
		var tag = svg[svg.LastIndexOf("<g ", background, StringComparison.Ordinal)..svg.IndexOf('>', background)];
		tag.Should().StartWith("<g class=\"node default");
		tag.Should().NotContain("data-look");
		Path(svg[rough..], "<g class=\"outer-path\"><path d=\"").Should().Contain(" C");
	}

	[VerifyTest]
	public void ARequirementDrawsItsFrameAndDividerThroughRoughjs()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(HandDrawnSource("""
			requirementDiagram
			  requirement test_req {
			    id: 1
			    text: the test text.
			  }
			  element test_entity {
			    type: simulation
			  }
			  test_entity - satisfies -> test_req
			"""), new RenderOptions { SvgId = "h" }));

		svg.Should().Contain("<g class=\"rough-node default\"");
		Path(svg, "<g class=\"basic label-container outer-path\"><path d=\"").Should().Contain(" C");
		Path(svg, "<g class=\"divider\"><path d=\"").Should().Contain(" C");
	}

	[VerifyTest]
	public void VennDrawsItsCirclesAndAStyledIntersectionThroughRoughjs()
	{
		const string Venn = """
			venn-beta
			  set A
			  set B
			  union A, B
			  style A,B fill:#ffe66d
			""";

		var hand = SvgDocuments.Checked(Mermaid.Default.RenderSvg(HandDrawnSource(Venn), new RenderOptions { SvgId = "h" }));
		var classic = Mermaid.Default.RenderSvg(Venn, new RenderOptions { SvgId = "h" });

		hand.Should().Contain("data-venn-sets=\"A\"><g><path d=\"M");
		hand.Should().Contain("data-venn-sets=\"A_B\"><g><path d=\"M");
		hand.Should().Contain("stroke=\"rgba(255, 230, 109, 0.7)\"");
		classic.Should().Contain("data-venn-sets=\"A\"><path d=\"");
	}

	[VerifyTest]
	public void QueuedCallsRunFewestTextsFirstAndThenInTheirOrder()
	{
		var config = new MermaidConfig { Look = "handDrawn" };
		var hand = HandDrawn.For(config, new DiagramRenderContext(config, "id", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Default));
		NotNull(hand);
		var order = new List<string>();

		hand.BeginQueue();
		hand.Queue(3, () => order.Add("a"));
		hand.Queue(1, () => order.Add("b"));
		hand.Queue(3, () => order.Add("c"));
		hand.Queue(2, () => order.Add("d"));
		order.Should().BeEmpty();
		hand.DrawQueued();
		hand.Queue(1, () => order.Add("e"));

		VerifyEquivalent(order, ["b", "d", "a", "c", "e"]);
	}

	[VerifyTest]
	public void ApplyDrawsTheRoughElementsInTheirRoughOrderAtTheirPlaces()
	{
		var rect = new ShapeElement { Kind = ShapeElementKind.Rect, Rough = true, RoughOrder = 1, X = -10, Y = -5, Width = 20, Height = 10 };
		var line = new ShapeElement { Kind = ShapeElementKind.Line, Rough = true, X = 0, Y = 0, Width = 5, Height = 5 };
		var text = new ShapeElement { Kind = ShapeElementKind.Text };
		var group = new ShapeElement { Kind = ShapeElementKind.Group, Rough = true, Children = [line, text] };

		var applied = UnseededHand().Apply(Geometry(rect, group), [], []);

		var expected = UnseededHand();
		var lineDrawn = HandDrawn.Draw(line, expected.Options(null, [], []));
		var rectDrawn = HandDrawn.Draw(rect, expected.Options(null, [], []));
		Paths(NotNull(applied.Elements[0].Drawable)).Should().Be(Paths(rectDrawn));
		var children = NotNull(applied.Elements[1].Children);
		applied.Elements[1].Drawable.Should().BeNull();
		Paths(NotNull(children[0].Drawable)).Should().Be(Paths(lineDrawn));
		children[1].Should().BeSameAs(text);
	}

	[VerifyTest]
	public void ApplyGivesAnElementHeldTwiceTheDrawableDrawnForItLast()
	{
		var line = new ShapeElement { Kind = ShapeElementKind.Line, Rough = true, X = 0, Y = 0, Width = 5, Height = 5 };

		var applied = UnseededHand().Apply(Geometry(line, line), [], []);

		var expected = UnseededHand();
		var first = HandDrawn.Draw(line, expected.Options(null, [], []));
		var last = HandDrawn.Draw(line, expected.Options(null, [], []));
		Paths(first).Should().NotBe(Paths(last));
		applied.Elements[0].Drawable.Should().BeSameAs(applied.Elements[1].Drawable);
		Paths(NotNull(applied.Elements[0].Drawable)).Should().Be(Paths(last));
	}

	/// <summary>A <see cref="HandDrawn"/> with <c>handDrawnSeed</c> 0, whose every call draws from the render's <c>Math.random</c>.</summary>
	private static HandDrawn UnseededHand()
	{
		var config = new MermaidConfig { Look = "handDrawn" };
		return NotNull(HandDrawn.For(config, new DiagramRenderContext(config, "id", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Default)));
	}

	private static ShapeGeometry Geometry(params ShapeElement[] elements) =>
		new() { Width = 20, Height = 10, Elements = elements, Intersect = ShapeIntersect.Rect };

	private static string Paths(SplashTheMusical.Layout.Rough.RoughDrawable drawable) =>
		string.Join('\n', drawable.Sets.Select(set => SplashTheMusical.Layout.Rough.RoughSvg.OpsToPath(set)));

	private static string HandDrawnSource(string diagram) => "---\nconfig:\n  look: handDrawn\n  handDrawn: heavy\n---\n" + diagram;

	/// <summary>The <c>d</c> of the first path that follows <paramref name="prefix"/>.</summary>
	private static string Path(string svg, string prefix)
	{
		var at = svg.IndexOf(prefix, StringComparison.Ordinal);
		at.Should().BeGreaterThan(0, $"no {prefix}");
		at += prefix.Length;
		return svg[at..svg.IndexOf('"', at)];
	}

	/// <summary>A flowchart whose node is <paramref name="width"/> wide, whose hachure has a line per 1.5 of its width.</summary>
	private static string Wide(int width) => $"""
		---
		config:
		  look: handDrawn
		  handDrawn: heavy
		  flowchart:
		    minNodeWidth: {width}
		---
		flowchart LR
		  A[Start]
		""";

	/// <summary>The <c>d</c> of every path, one per line.</summary>
	private static string Paths(string svg) =>
		string.Join('\n', svg.Split(" d=\"").Skip(1).Select(part => part[..part.IndexOf('"', StringComparison.Ordinal)]));

	/// <summary>A clock that stands still until a pattern fill reads it, and then jumps an hour on.</summary>
	private sealed class FillClock : TimeProvider
	{
		private long _now;

		public override long TimestampFrequency => TimeSpan.TicksPerSecond;

		public override long GetTimestamp()
		{
			if (Environment.StackTrace.Contains("SplashTheMusical.Layout.Rough.Fill", StringComparison.Ordinal))
			{
				_now += TimeSpan.TicksPerHour;
			}

			return _now;
		}
	}
}
