using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of an XY chart in the enhanced layout, where a bar grows on either side of zero, a line is its path and its
/// markers, and what a callout adds fades with its value, in the stylesheet, the layers and the manifest.
/// </summary>
public class XyChartEnhancedAnimationTests
{
	private const string Stock = """
		%% @target 40: Enough for the winter
		%% @event Feb: The road is shut
		xychart
		    title "Change in the wood store"
		    x-axis [Jan, Feb, Mar]
		    y-axis "Carts" -50 --> 50
		    %% @callout Mar: The saw was mended
		    bar "North barn" [10, -20, 30]
		    bar "South barn" [-10, -35, 15]
		    %% @callout last
		    line "Plan" [5, 10, 20]
		""";

	private const string Sideways = """
		xychart horizontal
		    title "Books lent"
		    x-axis [Harbour, Station]
		    y-axis "Books" 0 --> 1000
		    %% @callout Harbour: It lends to two schools
		    bar [720, 430]
		""";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	private static readonly XyChartPicture Still = new(Mermaid.Default.RenderSvg(Stock, Attributes));

	[VerifyTest]
	[Row("auto")]
	[Row("build")]
	[Row("tour")]
	[Row("point")]
	public void EachPresetPlaysInBothOutputs(string preset)
	{
		foreach (var chart in new[] { Stock, Sideways })
		{
			var source = $"---\nanimation: {preset}\n---\n{chart}";
			var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);
			var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			for (var step = 0; step < animated.Animation!.Steps.Count; step++)
			{
				SvgDocuments.Checked(animated.FrameAtStep(step));
			}

			SvgDocuments.Checked(Mermaid.Default.RenderSvg(source)).Should().Contain("stm-anim-0");
		}
	}

	[VerifyTest]
	public void TheLayersOfAnAnimationStackToTheStill()
	{
		const string Source = $"---\nanimation:\n  steps:\n    - show: [bar:3, line:1]\n---\n{Stock}";
		var animated = NotNull(Mermaid.Default.Render(Source, Attributes).Animation);

		// A group of the still that holds only layers is in the base with nothing in it.
		static IEnumerable<string> Shapes(string svg) => AnimatedSvgTests.ElementsInOrder(svg).Where(e => !e.StartsWith("g", StringComparison.Ordinal) && !e.StartsWith("<g", StringComparison.Ordinal));
		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(Shapes).ToList();
		var still = Mermaid.Default.RenderSvg(Source, Attributes);
		stacked.Should().Equal(Shapes(still).ToList());
		animated.FrameAt(animated.Animation!.Duration).Should().Be(still);
	}

	[VerifyTest]
	public void WhatACommentAddsFadesWithItsValue()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [bar:1]\n    - show: [bar:3]\n    - show: [line:1]");

		var first = Frame(animated, 0);
		Shown(first, "stm-xy-called").Should().BeEmpty();
		Shown(first, "stm-xy-callout").Should().BeEmpty();
		Shown(first, "stm-xy-series").Should().BeEmpty();
		Visible(first, "stm-xy-dot").Should().Be(0);

		var second = Frame(animated, 1);
		Shown(second, "stm-xy-called").Should().Equal(["30"]);
		string.Concat(Shown(second, "stm-xy-callout")).Should().Contain("The saw was mended");
		Shown(second, "stm-xy-series").Should().BeEmpty();
		Visible(second, "stm-xy-dot").Should().Be(1);

		var third = Frame(animated, 2);
		Shown(third, "stm-xy-called").Should().Equal(["30", "20"]);
		Shown(third, "stm-xy-series").Should().Equal(["Plan"]);
		Visible(third, "stm-xy-dot").Should().Be(2);

		// What belongs to the whole chart is always shown.
		foreach (var type in new[] { "stm-xy-target-text", "stm-xy-event-text", "stm-xy-name", "stm-xy-value", "stm-frame-legend" })
		{
			Shown(first, type).Should().Equal(Still.Texts.Where(t => t.Name == type).SelectMany(t => t.Lines).ToList(), type);
		}
	}

	[VerifyTest]
	public void ACalloutsPartsFadeInTheStylesheetToo()
	{
		var root = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg($"---\nanimation:\n  steps:\n    - show: [bar:3]\n---\n{Stock}"))).Root!;
		foreach (var type in new[] { "stm-xy-called", "stm-xy-callout", "stm-xy-dot" })
		{
			var element = root.Descendants().First(e => (string?)e.Attribute("class") == type);
			element.Ancestors().Any(a => ((string?)a.Attribute("class"))?.StartsWith("stm-anim ", StringComparison.Ordinal) == true).Should().BeTrue(type);
		}

		root.Descendants().First(e => (string?)e.Attribute("class") == "stm-xy-target").Ancestors()
			.Any(a => ((string?)a.Attribute("class"))?.StartsWith("stm-anim ", StringComparison.Ordinal) == true).Should().BeFalse();
	}

	[VerifyTest]
	[Row("bar:1", 45, 1)]
	[Row("bar:1", -40, -1)]
	[Row("bar:2", 30, 1)]
	[Row("bar:2", -45, -1)]
	[Row("bar:5", 35, 1)]
	[Row("bar:6", -25, -1)]
	public void ASetGrowsABarFromZeroToItsValueOnEitherSide(string bar, int value, int side)
	{
		var frame = Settled(Stock, bar, value, out var still);
		var grown = Growth(frame);
		var zero = still.Baselines.Single().Points[0].Y;

		still.ValueAt(grown.To.Y, false)!.Value.Should().BeApproximately(value, 0.5);
		grown.From.Y.Should().BeApproximately(zero, 0.05);
		(Math.Sign(zero - grown.To.Y)).Should().Be(side);
		grown.From.X.Should().BeApproximately((still.Bar(bar).Left + still.Bar(bar).Right) / 2, 0.05);

		// The pill with the value is past the end of the bar, and the bar as the still draws it is hidden.
		var pill = frame.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == value.ToString(CultureInfo.InvariantCulture) && e.Attribute("class") is null && Opacity(e) > 0);
		(side * (grown.To.Y - Place(pill).Y)).Should().BeGreaterThan(4);
		Opacity(frame.Descendants().Single(e => (string?)e.Attribute("data-id") == bar)).Should().Be(0);
	}

	[VerifyTest]
	public void ASetGrowsARowFromTheAxis()
	{
		var frame = Settled(Sideways, "bar:1", 250, out var still);
		var (from, to) = Growth(frame);

		still.ValueAt(to.X, true)!.Value.Should().BeApproximately(250, 2);
		from.X.Should().BeApproximately(still.Bar("bar:1").Left, 0.05);
		Shown(frame, "stm-xy-callout").Should().BeEmpty();
	}

	[VerifyTest]
	public void APaleBarGrowsWithItsOutline()
	{
		var frame = Settled(Stock, "bar:5", 35, out var still);
		var strokes = Growths(frame).Select(p => (string)p.Attribute("stroke")!).ToList();

		strokes.Should().Equal([still.Bar("bar:5").Stroke!, still.Bar("bar:5").Fill]);
	}

	[VerifyTest]
	[Row("bar:2", "fill", "stm-series-bar", 1)]
	[Row("line:1", "stroke", "stm-xy-line", 0)]
	public void APaintTrackPaintsOnlyItsElement(string target, string property, string type, int index)
	{
		var block = $"animation:\n  duration: 1s\n  tracks:\n    - target: {target}\n      {property}:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}";
		var frame = Frame(Animate(block), 0);

		var painted = frame.Descendants().Where(e => (string?)e.Attribute("class") == type && e.Attribute("data-id") is not null).Select((e, i) => (Value: (string?)e.Attribute(property), i)).Where(p => p.Value == "#00ff00").Select(p => p.i);
		painted.ToList().Should().Equal([index]);
		frame.Descendants().Count(e => (string?)e.Attribute("fill") == "#00ff00" || (string?)e.Attribute("stroke") == "#00ff00").Should().Be(1);
	}

	[VerifyTest]
	[Row("bar:2")]
	[Row("bar:3")]
	public void AMarkRingsItsBar(string id)
	{
		var bar = Still.Bar(id);
		var animated = Animate($"animation:\n  steps:\n    - highlight: bar:1\n    - mark: {{ {id}: fail }}");

		var ring = XDocument.Parse(animated.Layers.First(l => l.Id == id + "~mark-0").Svg).Descendants().First(e => e.Name.LocalName == "rect");
		var (left, top) = (Number(ring, "x"), Number(ring, "y"));
		left.Should().BeInRange(bar.Left - 8, bar.Left);
		top.Should().BeInRange(bar.Top - 10, bar.Top);
		(left + Number(ring, "width")).Should().BeInRange(bar.Right, bar.Right + 8);
		(top + Number(ring, "height")).Should().BeInRange(bar.Bottom, bar.Bottom + 8);
	}

	[VerifyTest]
	public void TheDotOfACalloutMovesWithTheLineItIsOn()
	{
		var animated = Animate("animation:\n  steps:\n    - highlight: line:1");
		var layers = animated.Layers.Where(l => l.Id == "line:1").Select(l => XDocument.Parse(l.Svg)).ToList();

		layers.Any(l => l.Descendants().Any(e => (string?)e.Attribute("class") == "stm-xy-dot")).Should().BeTrue();
		layers.Any(l => l.Descendants().Any(e => (string?)e.Attribute("class") == "stm-xy-line")).Should().BeTrue();
	}

	[VerifyTest]
	public void TheTextsOfTheActionsStandClearOfTheTextsOfTheChart()
	{
		const string Steps = "animation:\n  steps:\n    - callout: { at: bar:3, text: in the shed }\n    - badge: { at: bar:3, text: late, as: warn }\n    - count: { at: bar:5, from: 1, to: 12 }\n    - badge: { at: line:1, text: agreed, as: ok }";
		var animated = Animate(Steps);

		foreach (var (step, words) in new[] { (0, "in the shed"), (1, "late"), (2, "12"), (3, "agreed") })
		{
			var element = Frame(animated, step).Descendants().Single(e => e.Name.LocalName == "text" && e.Value == words && e.Attribute("class") is null && Opacity(e) > 0);
			var (x, y) = Place(element);
			var half = 3.5 * words.Length;
			Still.Texts.Where(t => t.Right > x - half && t.Left < x + half && t.Top < y && t.Bottom > y - 9).Should().BeEmpty(words);
		}
	}

	[VerifyTest]
	public void ACloseFocusMovesTheViewInOnItsBar()
	{
		var animated = Animate("animation:\n  steps:\n    - focus: { at: bar:1, close: true }\n    - focus: all");
		var view = ((string)Frame(animated, 0).Root!.Attribute("viewBox")!).Split(' ').Select(Number).ToArray();
		var bar = Still.Bar("bar:1");

		view[2].Should().BeLessThan(Still.Width);
		bar.Left.Should().BeGreaterThan(view[0]);
		bar.Right.Should().BeLessThan(view[0] + view[2]);
		bar.Top.Should().BeGreaterThan(view[1]);
		bar.Bottom.Should().BeLessThan(view[1] + view[3]);
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesItsOwnDrawingWithNoFollower()
	{
		var animated = NotNull(Mermaid.Default.Render($"---\nanimation: build\n---\n{Stock}", Attributes with { Look = "mermaid" }).Animation);

		animated.Layers.Where(l => l.Id.Contains("~texts", StringComparison.Ordinal)).Should().BeEmpty();
		string.Concat(animated.Layers.Select(l => l.Svg)).Should().NotContain("stm-xy-");
	}

	/// <summary>The focus of another bar dims the growth of a bar at a set value, and never shows the bar behind it.</summary>
	[VerifyTest]
	[Row("stm")]
	[Row("mermaid")]
	public void AFocusDimsTheGrowthOfABar(string look)
	{
		var source = $"---\nanimation:\n  steps:\n    - set: {{ bar: bar:1, value: 40 }}\n    - focus: bar:3\n---\n{Stock}";
		var animated = NotNull(Mermaid.Default.Render(source, Attributes with { Look = look }).Animation);
		OpacityAtTheEnd(animated, 1, "bar:1").Should().Be(0);
		OpacityAtTheEnd(animated, 1, "bar:1~grow-0").Should().Be(0.25);
		OpacityAtTheEnd(animated, 1, "bar:1~value-0").Should().Be(0.25);

		// Two tracks of one element would start its keyframes twice.
		Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look }).Should().NotContain("}0%{");
	}

	/// <summary>The outline of a dimmed pale bar is under its growth, and fainter, so its colour does not show through.</summary>
	[VerifyTest]
	public void AFocusDimsTheOutlineOfAPaleBarMore()
	{
		var animated = Animate("animation:\n  steps:\n    - set: { bar: bar:6, value: 45 }\n    - focus: bar:3");
		OpacityAtTheEnd(animated, 0, "bar:6~grow-0").Should().Be(1);
		OpacityAtTheEnd(animated, 1, "bar:6~grow-0").Should().Be(0.0625);
		OpacityAtTheEnd(animated, 1, "bar:6~grow-1").Should().Be(0.25);
	}

	/// <summary>The opacity that the manifest's one opacity track of <paramref name="layer"/> has at the end of the step.</summary>
	private static double OpacityAtTheEnd(AnimatedSvg animated, int step, string layer)
	{
		var manifest = JsonDocument.Parse(animated.Manifest).RootElement;
		var end = manifest.GetProperty("steps")[step].GetProperty("end").GetDouble();
		var track = manifest.GetProperty("tracks").EnumerateArray()
			.Single(t => t.GetProperty("layer").GetString() == layer && t.GetProperty("property").GetString() == "opacity");
		return track.GetProperty("keys").EnumerateArray().Last(k => k.GetProperty("t").GetDouble() <= end).GetProperty("v").GetDouble();
	}

	private static AnimatedSvg Animate(string block, string chart = Stock) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{chart}", Attributes).Animation);

	private static XDocument Frame(AnimatedSvg animated, int step) => XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(step)));

	/// <summary>A frame after the bar has reached the value, and the chart without an animation.</summary>
	private static XDocument Settled(string chart, string bar, int value, out XyChartPicture still)
	{
		var animated = Animate($"animation:\n  steps:\n    - set: {{ bar: {bar}, value: {value} }}\n    - highlight: bar:1", chart);
		still = new XyChartPicture(Mermaid.Default.RenderSvg(chart, Attributes));
		return Frame(animated, 1);
	}

	/// <summary>The paths of the growths a frame shows, from the back.</summary>
	private static List<XElement> Growths(XDocument frame) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName == "path" && e.Attribute("stroke-dasharray") is not null && e.Attribute("class") is null
			&& e.Ancestors().Any(a => ((string?)a.Attribute("class"))?.Contains("stm-message-draw", StringComparison.Ordinal) == true) && Opacity(e) > 0 && Drawn(e) > 1)];

	/// <summary>The ends of the part of the first growth that its dash draws.</summary>
	private static ((double X, double Y) From, (double X, double Y) To) Growth(XDocument frame)
	{
		var path = Growths(frame)[0];
		var d = (string)path.Attribute("d")!;
		var points = new XyPath(d);
		var share = Drawn(path) / points.Length;
		return (points.From, (points.From.X + (share * (points.To.X - points.From.X)), points.From.Y + (share * (points.To.Y - points.From.Y))));
	}

	/// <summary>Where the baseline of a text is, which the groups around it move.</summary>
	private static (double X, double Y) Place(XElement text)
	{
		var (x, y) = (text.Attribute("x") is null ? 0 : Number(text, "x"), text.Attribute("y") is null ? 0 : Number(text, "y"));
		foreach (var group in text.Ancestors())
		{
			if ((string?)group.Attribute("transform") is { } move && move.StartsWith("translate(", StringComparison.Ordinal))
			{
				var by = move["translate(".Length..move.IndexOf(')')].Split(',').Select(Number).ToArray();
				(x, y) = (x + by[0], y + by[1]);
			}
		}

		return (x, y);
	}

	private static double Drawn(XElement path) => Number(((string)path.Attribute("stroke-dasharray")!).Split(',', ' ')[0]);

	/// <summary>A path of one straight line, as <c>M1,2V3</c>, <c>M1,2H3</c> or <c>M1,2L3,4</c>.</summary>
	private sealed class XyPath
	{
		public XyPath(string d)
		{
			var turn = d.IndexOfAny(['V', 'H', 'L']);
			var start = d[1..turn].Split(',').Select(Number).ToArray();
			var end = d[(turn + 1)..].Split(',').Select(Number).ToArray();
			From = (start[0], start[1]);
			To = d[turn] switch { 'V' => (start[0], end[0]), 'H' => (end[0], start[1]), _ => (end[0], end[1]) };
		}

		public (double X, double Y) From { get; }

		public (double X, double Y) To { get; }

		public double Length => Math.Abs(To.X - From.X) + Math.Abs(To.Y - From.Y);
	}

	/// <summary>The opacity the groups around an element give it together.</summary>
	private static double Opacity(XElement element)
	{
		var opacity = 1d;
		foreach (var group in element.AncestorsAndSelf())
		{
			opacity *= group.Attribute("opacity") is { } value ? Number(value.Value) : 1;
		}

		return opacity;
	}

	/// <summary>The lines of the texts of a class that a frame shows.</summary>
	private static List<string> Shown(XDocument frame, string type) =>
		[.. frame.Descendants()
			.Where(e => e.Name.LocalName == "text" && (string?)e.Attribute("class") == type && Opacity(e) > 0)
			.SelectMany(e => e.Elements().Any() ? e.Elements().Select(l => l.Value) : [e.Value])];

	private static int Visible(XDocument frame, string type) => frame.Descendants().Count(e => (string?)e.Attribute("class") == type && Opacity(e) > 0);

	private static double Number(XElement element, string name) => Number((string)element.Attribute(name)!);

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
