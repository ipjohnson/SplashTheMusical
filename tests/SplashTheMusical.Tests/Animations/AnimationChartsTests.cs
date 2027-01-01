using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// XY charts, pie charts, radar charts and quadrant charts: their targets by label and number, their natural order,
/// <c>auto</c> and the highlights the data picks, a pie slice's pull, the XY chart's <c>set</c> and its lowering to a
/// growth and a value's pill, and both outputs on a corpus case of each.
/// </summary>
public class AnimationChartsTests
{
	private const string Pie = "pie/docs-pie-001";
	private const string Quadrant = "quadrant-chart/docs-quadrantChart-001";
	private const string Radar = "radar/docs-radar-002";
	private const string XyChart = "xychart/docs-xyChart-001";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	[VerifyTest]
	public void APiesSlicesAreNamedByLabelOrNumberAndItsAutoPullsTheBiggestOut()
	{
		var named = Animate("steps:\n  - show: Cats\n  - show: slice:3", Corpus(Pie));
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([
			("slice:2", AnimationProperty.Opacity), ("slice:2", AnimationProperty.Translate), ("slice:3", AnimationProperty.Opacity), ("slice:3", AnimationProperty.Translate)]);

		var build = Animate("build", Corpus(Pie));
		Steps(build, "0-1 Dogs", "1-2 Cats", "2-3 Rats");

		var auto = Animate("preset: auto", Corpus(Pie));
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("slice:1", AnimationProperty.Translate)]);

		// Dogs takes 386 of 486 from 12 o'clock clockwise, so its middle is at 143 degrees and it pulls out down and right.
		var pulled = (AnimationPoint)auto.Tracks[0].Keyframes[1].Value;
		pulled.X.Should().BeGreaterThan(0);
		pulled.Y.Should().BeGreaterThan(0);
		Math.Sqrt((pulled.X * pulled.X) + (pulled.Y * pulled.Y)).Should().BeInRange(9.99, 10.01);
		((AnimationPoint)auto.Tracks[0].Keyframes[^1].Value).Should().Be(new AnimationPoint(0, 0));

		var lowest = Animate("highlights:\n  - lowest", Corpus(Pie));
		lowest.Problems.Should().BeEmpty($"{string.Join('\n', lowest.Problems)}");
		lowest.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("slice:3", AnimationProperty.Translate)]);

		var unknown = Animate("steps:\n  - show: Cast", Corpus(Pie)).Problems.Single();
		unknown.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		unknown.Message.Should().StartWith("'Cast' names no slice of the pie chart: write a slice's label, slice:<n>");
		unknown.Suggestion.Should().Be("Cats");
	}

	[VerifyTest]
	public void APiesBuildStartsEmptyAndSlidesEachSliceInWhileItsLegendEntryFadesInBesideIt()
	{
		var build = Animate("build", Corpus(Pie));
		build.Problems.Should().BeEmpty($"{string.Join('\n', build.Problems)}");
		build.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([
			("slice:1", AnimationProperty.Opacity), ("slice:1", AnimationProperty.Translate),
			("slice:2", AnimationProperty.Opacity), ("slice:2", AnimationProperty.Translate),
			("slice:3", AnimationProperty.Opacity), ("slice:3", AnimationProperty.Translate)]);

		// Dogs slides in from 40 out along the middle of its arc, down and right, as it fades in.
		var fade = build.Tracks[0];
		var slide = build.Tracks[1];
		slide.Keyframes.Select(k => k.At).Should().Equal(fade.Keyframes.Select(k => k.At));
		var outside = (AnimationPoint)slide.Keyframes[0].Value;
		outside.X.Should().BeGreaterThan(0);
		outside.Y.Should().BeGreaterThan(0);
		Distance(outside).Should().Be(40);
		slide.Keyframes[^1].Value.Should().Be(new AnimationPoint(0, 0));

		var animated = Render("animation: build", Pie);
		var start = Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero))));
		start.Should().Contain("Dogs");
		start.Should().Contain("Cats");
		start.Should().Contain("Rats");
		Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(Seconds(3))))).Should().BeEmpty();
		Keys(animated, "slice:2~legend", "opacity").Should().Equal(Keys(animated, "slice:2", "opacity"));
		Keys(animated, "slice:2~legend", "translate").Should().Equal(["1=[-4,0]", "1.5=[0,0]"]);
	}

	[VerifyTest]
	public void APiesTourPullsEachSliceOutForItsStepAndNudgesItsLitLegendEntryTowardsThePie()
	{
		var tour = Animate("tour", Corpus(Pie));
		tour.Problems.Should().BeEmpty($"{string.Join('\n', tour.Problems)}");
		tour.Tracks.Where(t => t.Property is AnimationProperty.Scale or AnimationProperty.Role).Should().BeEmpty();
		Pulls(tour, "slice:1").Should().Equal(["0=0", "0.25=15", "0.5=10", "1=10", "1.25=0"]);
		Pulls(tour, "slice:2").Should().Equal(["1=0", "1.25=15", "1.5=10", "2=10", "2.25=0"]);
		Pulls(tour, "slice:3").Should().Equal(["2=0", "2.25=15", "2.5=10"]);

		var animated = Render("animation: tour", Pie);
		Keys(animated, "slice:1~legend", "translate").Should().Equal(["0=[0,0]", "0.25=[-4,0]", "0.5=[-4,0]", "1=[-4,0]", "1.25=[0,0]"]);

		// In the first step Dogs' entry stays lit and the other entries dim with their slices.
		Keys(animated, "slice:1~legend", "opacity")[0].Should().Be("0=1");
		Keys(animated, "slice:2~legend", "opacity")[0].Should().Be("0=0.25");
		Keys(animated, "slice:3~legend", "opacity").Should().Equal(Keys(animated, "slice:3", "opacity"));
	}

	[VerifyTest]
	public void APiesPointMovesTheBiggestSliceAndItsLegendEntryOutAndBackTogetherAndDrawsNoBox()
	{
		var animated = Render("animation: point", Pie);
		var slice = Keys(animated, "slice:1", "translate");
		var legend = Keys(animated, "slice:1~legend", "translate");
		legend.Select(k => k[..k.IndexOf('=')]).Should().Equal(slice.Select(k => k[..k.IndexOf('=')]));
		legend.Should().Equal(["0=[0,0]", "1=[-4,0]", "2=[0,0]", "3=[-4,0]", "4=[0,0]"]);
		animated.Layers.Select(l => l.Id).Distinct().Order(StringComparer.Ordinal).Should().Equal(["slice:1", "slice:1~legend", "static:0", "static:1", "static:2"]);

		var still = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed("animation: point", Pie)));
		still.Should().NotContain("stm-state");
	}

	[VerifyTest]
	public void AHighlightStepPulsesASliceOutAndAMarkStepPullsItOutForItsStepWithTheirLegendEntriesAndNoRing()
	{
		const string written = "steps:\n  - highlight: Dogs\n  - mark: { Cats: fail }\n  - show: Rats";
		const string block = "animation:\n  steps:\n    - highlight: Dogs\n    - mark: { Cats: fail }\n    - show: Rats";
		var steps = Animate(written, Corpus(Pie));
		steps.Problems.Should().BeEmpty($"{string.Join('\n', steps.Problems)}");
		steps.Tracks.Where(t => t.Property is AnimationProperty.Scale or AnimationProperty.Role).Should().BeEmpty();
		Pulls(steps, "slice:1").Should().Equal(["0=0", "0.25=15", "0.5=10", "1=10", "1.25=0"]);
		Pulls(steps, "slice:2").Should().Equal(["1=0", "1.5=10", "2=10", "2.25=0"]);

		var animated = Render(block, Pie);
		Keys(animated, "slice:1~legend", "translate").Should().Equal(["0=[0,0]", "0.25=[-4,0]", "0.5=[-4,0]", "1=[-4,0]", "1.25=[0,0]"]);
		Keys(animated, "slice:2~legend", "translate").Should().Equal(["1=[0,0]", "1.5=[-4,0]", "2=[-4,0]", "2.25=[0,0]"]);

		var still = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed(block, Pie)));
		still.Should().NotContain("stm-state");
	}

	[VerifyTest]
	public void HangAndFailPullASliceOutWithoutARingAndKeepTheirCountAndBadge()
	{
		const string written = "steps:\n  - hang: Dogs\n  - fail: Dogs\n  - show: Rats";
		const string block = "animation:\n  steps:\n    - hang: Dogs\n    - fail: Dogs\n    - show: Rats";
		var steps = Animate(written, Corpus(Pie));
		steps.Problems.Should().BeEmpty($"{string.Join('\n', steps.Problems)}");
		steps.Tracks.Where(t => t.Property == AnimationProperty.Role).Should().BeEmpty();
		steps.Tracks.Where(t => t.Target == "slice:1").Select(t => t.Property).Should().Equal([AnimationProperty.Translate, AnimationProperty.Count, AnimationProperty.Badge]);

		// The slice is out from the middle of the hang until the step after the fail, which does not pull it.
		var pulls = Pulls(steps, "slice:1");
		pulls[0].Should().Be("0=0");
		pulls[1].Should().Be("0.5=10");
		pulls[^2].Should().Be("2=10");
		pulls[^1].Should().Be("2.25=0");

		var animated = Render(block, Pie);
		Keys(animated, "slice:1~legend", "translate")[^1].Should().Be("2.25=[0,0]");
		Keys(animated, "slice:1~legend", "translate")[1].Should().Be("0.5=[-4,0]");

		var still = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed(block, Pie)));
		still.Should().NotContain("stm-state-mark");
		still.Should().Contain("stm-state-count");
		still.Should().Contain("stm-state-badge");
	}

	[VerifyTest]
	public void TheStylesheetMovesEachLegendEntryInAGroupOfItsOwn()
	{
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed("animation: tour", Pie)));
		var groups = XDocument.Parse(svg).Descendants()
			.Where(e => e.Name.LocalName == "g" && (string?)e.Attribute("class") == "legend")
			.Select(e => (string?)e.Parent!.Attribute("class"))
			.ToList();
		groups.Should().HaveCount(3);
		groups.Where(c => c is null || !c.StartsWith("stm-anim stm-anim-", StringComparison.Ordinal)).Should().BeEmpty();
		groups.Distinct().Should().HaveCount(3);
		svg.Should().Contain("translate:-4px 0px");
	}

	[VerifyTest]
	[Row("right", "[-4,0]")]
	[Row("left", "[4,0]")]
	[Row("top", "[0,4]")]
	[Row("bottom", "[0,-4]")]
	public void ALegendEntryMovesTowardsThePie(string position, string nudge)
	{
		var animated = Render($"config:\n  pie:\n    legendPosition: {position}\nanimation: point", Pie);
		Keys(animated, "slice:1~legend", "translate")[1].Should().Be($"1={nudge}");
	}

	[VerifyTest]
	public void APiesSliceAndItsPercentageAreItsLayers()
	{
		var animated = Render("animation:\n  steps:\n    - show: Cats", Pie);
		var slice = string.Concat(animated.Layers.Where(l => l.Id == "slice:2").Select(l => l.Svg));
		slice.Should().Contain("<path");
		slice.Should().Contain("17%");
		Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)))).Should().Equal(["17%", "Cats"]);
		string.Concat(animated.Layers.Where(l => l.Id == "slice:2~legend").Select(l => l.Svg)).Should().Contain("Cats");
	}

	[VerifyTest]
	public void AQuadrantsAutoRingsThePointNearestTheTopRight()
	{
		var auto = Animate("preset: auto", Corpus(Quadrant));
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("point:3", AnimationProperty.Role), ("point:3", AnimationProperty.Translate)]);
		var nudged = (AnimationPoint)auto.Tracks[1].Keyframes[1].Value;
		nudged.X.Should().BeGreaterThan(0);
		nudged.Y.Should().BeLessThan(0);

		var lowest = Animate("highlights:\n  - lowest", Corpus(Quadrant));
		lowest.Tracks.Where(t => t.Property == AnimationProperty.Role).Select(t => t.Elements.Single().Id).Should().Equal(["point:2"]);

		// The layout draws the last point first, and each point's layer holds its own circle and text.
		var animated = Render("animation:\n  steps:\n    - show: Campaign A\n    - show: point:6", Quadrant);
		string.Concat(animated.Layers.Where(l => l.Id == "point:1").Select(l => l.Svg)).Should().Contain("Campaign A");
		string.Concat(animated.Layers.Where(l => l.Id == "point:6").Select(l => l.Svg)).Should().Contain("Campaign F");
	}

	[VerifyTest]
	public void ARadarsCurvesAreNamedByNameLabelOrNumberAndItsAutoBreathesTheWidest()
	{
		var named = Animate("steps:\n  - show: b\n  - show: Restaurant A\n  - show: curve:3", Corpus(Radar));
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["curve:2", "curve:1", "curve:3"]);

		var auto = Animate("preset: auto", Corpus(Radar));
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		// A and B both enclose 42 of the products of neighbouring values, and C and D 30.
		auto.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([
			("curve:1", AnimationProperty.Role), ("curve:1", AnimationProperty.Scale), ("curve:2", AnimationProperty.Role), ("curve:2", AnimationProperty.Scale)]);
		var lowest = Animate("highlights:\n  - lowest", Corpus(Radar));
		lowest.Tracks.Where(t => t.Property == AnimationProperty.Role).Select(t => t.Elements.Single().Id).Should().Equal(["curve:3", "curve:4"]);
	}

	[VerifyTest]
	public void AnXyChartsBarsAreNamedByCategoryOrNumberAndItsAutoRingsTheBiggest()
	{
		var named = Animate("steps:\n  - show: mar\n  - show: bar:4..bar:5\n  - show: line:1", Corpus(XyChart));
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["bar:3", "bar:4", "bar:5", "line:1"]);

		var auto = Animate("preset: auto", Corpus(XyChart));
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("bar:7", AnimationProperty.Role), ("bar:7", AnimationProperty.Scale)]);

		// build grows each bar from 0 to its value, and the line shows after them.
		var build = Animate("build", Corpus(XyChart));
		build.Problems.Should().BeEmpty($"{string.Join('\n', build.Problems)}");
		build.Steps.Should().HaveCount(13);
		build.Steps[0].Label.Should().Be("jan");
		var grown = build.Tracks.First(t => t.Property == AnimationProperty.Value);
		grown.Keyframes.Select(k => ((AnimationNumber)k.Value).Value).Should().Equal([0d, 5000]);
		build.Tracks.Last().Property.Should().Be(AnimationProperty.Opacity);
	}

	[VerifyTest]
	public void SetGrowsABarFromTheValueItShows()
	{
		var animation = Animate("steps:\n  - set: { bar: jul, value: 6000 }\n  - set: { bar: jul, value: 9000 }", Corpus(XyChart));
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 jul", "1-2 jul");
		var value = animation.Tracks.Single();
		value.Property.Should().Be(AnimationProperty.Value);
		value.Elements.Single().Id.Should().Be("bar:7");
		value.Keyframes.Select(k => (k.At.TotalSeconds, ((AnimationNumber)k.Value).Value)).Should().Equal([(0d, 11000d), (0.5, 6000), (1, 6000), (1.5, 9000)]);

		var expanded = Mermaid.Default.ExpandAnimation(Source("steps:\n  - set: { bar: jul, value: 6000 }", Corpus(XyChart)));
		expanded.Should().Contain("value:\n        - { at: 0s, value: 11000 }\n        - { at: 0.5s, value: 6000, ease: ease-out }");
		Mermaid.Default.Parse(expanded).Animation!.Tracks.Single().Keyframes.Should().Equal(Animate("steps:\n  - set: { bar: jul, value: 6000 }", Corpus(XyChart)).Tracks.Single().Keyframes);
	}

	[VerifyTest]
	public void ASetThatNamesNoBarOrRunsOnAnotherTypeIsAProblem()
	{
		var line = Animate("steps:\n  - set: { bar: line:1, value: 3 }", Corpus(XyChart)).Problems.Single();
		line.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		line.Message.Should().StartWith("'line:1' names no bar");

		var missing = Animate("steps:\n  - set: { bar: jul }", Corpus(XyChart)).Problems.Single();
		missing.Code.Should().Be(AnimationProblemCode.InvalidValue);
		missing.Message.Should().Be("the set has no value: write a map such as { bar: Q3, value: 75 }");

		var pie = Animate("steps:\n  - set: { bar: Dogs, value: 3 }", Corpus(Pie)).Problems.Single();
		pie.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		pie.Message.Should().StartWith("value grows the bars of an XY chart");
	}

	[VerifyTest]
	public void TheFramesOfASetGrowTheBarAndShowItsValue()
	{
		const string Block = "animation:\n  steps:\n    - set: { bar: jul, value: 6000 }\n    - set: { bar: jul, value: 11000 }";
		var mermaid = Attributes with { Look = "mermaid" };
		var animated = NotNull(Mermaid.Default.Render(Framed(Block, XyChart), mermaid).Animation);
		var layers = animated.Layers.Select(l => l.Id).ToList();
		layers.Should().Contain("bar:7~grow-0");
		layers.Should().Contain("bar:7~value-0");
		string.Concat(animated.Layers.Where(l => l.Id == "bar:7~value-0").Select(l => l.Svg)).Should().Contain("6000");

		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		// At the first step's end the bar is hidden, the growth reaches 6000 of 11000 and the pill shows.
		var first = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)));
		Grown(first).Should().BeInRange(0.25, 0.3);
		first.Descendants().Where(e => e.Name.LocalName == "text" && e.Value == "6000").Should().NotBeEmpty();

		// Back at its own value, the bar shows as the still chart draws it, and the growth and the pill are hidden.
		var end = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration)));
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(Framed(Block, XyChart), mermaid));
		var bars = still.Descendants().Where(e => e.Name.LocalName == "rect").Select(e => e.ToString()).ToList();
		end.Descendants().Where(e => e.Name.LocalName == "rect" && !e.Ancestors().Any(a => (string?)a.Attribute("opacity") == "0")).Select(e => e.ToString()).Should().Equal(bars);
		Hidden(end).Should().Equal(["6000"]);

		var stylesheet = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed("animation:\n  steps:\n    - set: { bar: jul, value: 6000 }", XyChart)));
		stylesheet.Should().Contain("stm-message-value");
		stylesheet.Should().Contain("stm-message-draw");
	}

	[VerifyTest]
	[Row(Pie)]
	[Row(Quadrant)]
	[Row(Radar)]
	[Row(XyChart)]
	public void BothOutputsPlayEachFormAndTheLayersStackToTheStill(string corpusCase)
	{
		foreach (var block in Blocks(corpusCase))
		{
			var source = Framed(block, corpusCase);
			var rendered = Mermaid.Default.Render(source, Attributes with { Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse } });
			var animated = NotNull(rendered.Animation);

			var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
			problems.Should().BeEmpty($"{block}\n{string.Join('\n', problems)}");
			animated.Layers.Where(l => !l.Id.StartsWith("static:", StringComparison.Ordinal)).Should().NotBeEmpty(block);
			if (block is "animation: build" && corpusCase != XyChart)
			{
				animated.FrameAt(animated.Animation!.Duration).Should().Be(Mermaid.Default.RenderSvg(source, Attributes), block);
			}

			var stylesheet = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
			stylesheet.Should().Contain("class=\"stm-anim stm-anim-0\"", block);
			stylesheet.Should().Contain("-stm-anim-0", block);
			for (var step = 0; step < animated.Animation!.Steps.Count; step++)
			{
				SvgDocuments.Checked(animated.FrameAtStep(step));
			}
		}
	}

	private static string[] Blocks(string corpusCase) => corpusCase switch
	{
		Pie => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - focus: Dogs\n    - mark: { Rats: warn }\n      callout: { at: Cats, text: small }"],
		Quadrant => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - focus: Campaign C\n    - mark: { Campaign B: fail }"],
		Radar => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - focus: Restaurant A\n    - mark: { Restaurant B: ok }"],
		_ => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - focus: jul\n    - set: { bar: jul, value: 6000 }\n      mark: { jan: warn }"],
	};

	private static AnimatedSvg Render(string block, string source) =>
		NotNull(Mermaid.Default.Render(Framed(block, source), Attributes).Animation);

	/// <summary>A source with the block in its front matter, from a corpus case.</summary>
	private static string Framed(string block, string corpusCase) => $"---\n{block}\n---\n{Corpus(corpusCase)}";

	private static string Corpus(string corpusCase) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);

	/// <summary>
	/// The share of its path the first growth draws: the first dash of its path, which FrameAt writes with the offset
	/// folded in, over the path's length.
	/// </summary>
	private static double Grown(XDocument frame)
	{
		var path = frame.Descendants()
			.Where(e => e.Name.LocalName == "g" && ((string?)e.Attribute("class"))?.Contains("stm-message-draw", StringComparison.Ordinal) == true)
			.Select(g => g.Descendants().First(d => d.Name.LocalName == "path"))
			.First();
		var d = (string)path.Attribute("d")!;
		var from = double.Parse(d[(d.IndexOf(',') + 1)..d.IndexOf('V')], System.Globalization.CultureInfo.InvariantCulture);
		var to = double.Parse(d[(d.IndexOf('V') + 1)..], System.Globalization.CultureInfo.InvariantCulture);
		var dash = double.Parse(((string)path.Attribute("stroke-dasharray")!).Split(',', ' ')[0], System.Globalization.CultureInfo.InvariantCulture);
		return dash / Math.Abs(to - from);
	}

	/// <summary>The keys of the manifest's track of the property on the layer, each its time and its value's JSON.</summary>
	private static List<string> Keys(AnimatedSvg animated, string layer, string property)
	{
		using var manifest = JsonDocument.Parse(animated.Manifest);
		var track = manifest.RootElement.GetProperty("tracks").EnumerateArray()
			.Single(t => t.GetProperty("layer").GetString() == layer && t.GetProperty("property").GetString() == property);
		return [.. track.GetProperty("keys").EnumerateArray()
			.Select(k => k.GetProperty("t").GetDouble().ToString(System.Globalization.CultureInfo.InvariantCulture) + "=" + Compact(k.GetProperty("v")))];

		static string Compact(JsonElement value) => value.ValueKind == JsonValueKind.Array
			? "[" + string.Join(',', value.EnumerateArray().Select(Compact)) + "]"
			: value.GetRawText();
	}

	/// <summary>The keys of the slice's translate track, each its time and how far out it is, to a tenth.</summary>
	private static List<string> Pulls(DiagramAnimation animation, string slice) => [.. animation.Tracks
		.Single(t => t.Property == AnimationProperty.Translate && t.Elements.Single().Id == slice).Keyframes
		.Select(k => k.At.TotalSeconds.ToString(System.Globalization.CultureInfo.InvariantCulture) + "=" + Distance((AnimationPoint)k.Value).ToString(System.Globalization.CultureInfo.InvariantCulture))];

	private static double Distance(AnimationPoint point) => Math.Round(Math.Sqrt((point.X * point.X) + (point.Y * point.Y)), 1);

	/// <summary>The texts of a frame inside a group of opacity 0, in document order.</summary>
	private static List<string> Hidden(XDocument frame) => [.. frame.DescendantNodes().OfType<XText>()
		.Where(t => t.Parent is { Name.LocalName: not ("style" or "title" or "desc" or "metadata") })
		.Where(t => t.Value.Trim().Length > 0)
		.Where(t => t.Ancestors().Any(a => a.Name.LocalName == "g" && (string?)a.Attribute("opacity") == "0"))
		.Select(t => t.Value.Trim())];
}
