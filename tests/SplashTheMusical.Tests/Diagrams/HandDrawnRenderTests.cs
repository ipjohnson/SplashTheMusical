using SplashTheMusical.Tests.Rendering;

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
		---
		flowchart LR
		  subgraph S [Group]
		    A[Start] --> B{Ready?}
		  end
		  B --> C((Done))
		  style S fill:#f99,stroke:#0f0
		""";

	[Test]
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

	[Test]
	public void AHostsRenderDrawsTheSameStrokesEachTime()
	{
		var first = Mermaid.Default.RenderSvg(Flowchart);
		var second = Mermaid.Default.RenderSvg(Flowchart);

		second.Should().Be(first);
		Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { MathRandomSeed = 0 }).Should().Be(first);
	}

	[Test]
	public void TheMathRandomSeedMovesTheStrokesOfHandDrawnSeedZero()
	{
		var host = Paths(Mermaid.Default.RenderSvg(Flowchart));
		var seeded = Paths(Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { MathRandomSeed = 1092359785 }));

		seeded.Should().NotBe(host);
	}

	[Test]
	public void AHandDrawnSeedTakesNoNumberFromMathRandom()
	{
		var source = Flowchart.Replace("look: handDrawn", "look: handDrawn\n  handDrawnSeed: 7", StringComparison.Ordinal);

		var host = Mermaid.Default.RenderSvg(source);
		var seeded = Mermaid.Default.RenderSvg(source, new RenderOptions { MathRandomSeed = 1092359785 });

		seeded.Should().Be(host);
		Paths(host).Should().NotBe(Paths(Mermaid.Default.RenderSvg(Flowchart)));
	}

	[Test]
	public void TheClassicLookDrawsNoRoughjsGroups()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart.Replace("look: handDrawn", "look: classic", StringComparison.Ordinal));

		svg.Should().NotContain("class=\"rough-node");
		svg.Should().NotContain(" transition ");
		svg.Should().Contain("<g class=\"node default\"");
	}

	[Test]
	public void TheAttributeOutputDrawsTheRoughjsPaths()
	{
		var svg = Mermaid.Default.RenderSvg(Flowchart, new RenderOptions { Output = SvgOutput.Attributes });

		svg.Should().Contain("<g class=\"rough-node default\"");
		// The cluster's fill style strokes its hachure, and its stroke style its outline, as in the stylesheet output.
		svg.Should().Contain("stroke=\"#ff9999\" stroke-width=\"3\"");
		svg.Should().Contain("stroke=\"#00ff00\" stroke-width=\"1.3\"");
	}

	[Test]
	public void AFillLongerThanTheOutputStopsBeforeItsStrokesAreDrawn()
	{
		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Wide(2_000_000)));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxOutputLength));
		thrown.StackTrace!.Should().Contain("RoughStrokeBudget.Add", $"{thrown.StackTrace}");
		thrown.StackTrace!.Should().NotContain("RoughRenderer.DoubleLine", $"{thrown.StackTrace}");
	}

	[Test]
	public void APathLongerThanTheOutputStopsAsItIsWritten()
	{
		var limits = ResourceLimits.Default with { MaxOutputLength = 60_000 };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Wide(2_000), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.MaxOutputLength));
		thrown.StackTrace!.Should().Contain("RoughPathData.TryFormat", $"{thrown.StackTrace}");
	}

	[Test]
	public void TheDeadlineStopsAFill()
	{
		var clock = new FillClock();
		var limits = ResourceLimits.Unlimited with { RenderDeadline = TimeSpan.FromSeconds(1), TimeProvider = clock };

		var thrown = Throws<MermaidResourceLimitException>(() => Mermaid.Default.RenderSvg(Wide(200_200), new RenderOptions { Limits = limits }));

		thrown.LimitName.Should().Be(nameof(ResourceLimits.RenderDeadline));
		thrown.StackTrace!.Should().Contain("SplashTheMusical.Layout.Rough.Fill", $"{thrown.StackTrace}");
	}

	/// <summary>A flowchart whose node is <paramref name="width"/> wide, whose hachure has a line per 1.5 of its width.</summary>
	private static string Wide(int width) => $"""
		---
		config:
		  look: handDrawn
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
