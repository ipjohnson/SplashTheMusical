using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Gantt charts, timelines and user journeys: their targets and numbered names, their natural order and <c>auto</c>,
/// the gantt's <c>sweep</c> and its lowering to a playhead, growths and names, <c>note</c> beside rows and under
/// periods and tasks, <c>mark</c> on a journey task's face, and both outputs on a corpus case of each.
/// </summary>
public class AnimationTimeTypesTests
{
	private const string Gantt = "gantt/docs-gantt-001";
	private const string Timeline = "timeline/docs-timeline-001";
	private const string Journey = "user-journey/docs-userJourney-001";

	private const string Release = """
		gantt
		  dateFormat YYYY-MM-DD
		  section Design
		  Design the API :des1, 2024-01-01, 7d
		  Build UI :ui, after des1, 10d
		  section Launch
		  Ship :milestone, ship, after ui, 0d
		""";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	[VerifyTest]
	public void AGanttsTasksAreNamedByIdNameOrNumberAndBuildByStart()
	{
		var named = Animate("steps:\n  - show: a1\n  - show: Task in Another\n  - show: task:4\n  - show: Another", Corpus(Gantt));
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["a1", "task2", "task3", "section:2"]);

		// a1 starts on the 1st, Task in Another on the 12th, another task on the 24th and Another task on the 31st.
		var build = Animate("build", Corpus(Gantt));
		Steps(build, "0-1 A task", "1-2 Task in Another", "2-3 another task", "3-4 Another task");
		build.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["a1", "section:1", "task2", "section:2", "task3", "task1"]);

		var unknown = Animate("steps:\n  - show: A tsk", Corpus(Gantt)).Problems.Single();
		unknown.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		unknown.Message.Should().StartWith("'A tsk' names no task of the gantt chart: write a task's id or name, task:<n>");
		unknown.Suggestion.Should().Be("A task");
		Animate("steps:\n  - show: task:9", Corpus(Gantt)).Problems.Single().Message.Should().Be("'task:9' names no task: write task:<n> with n from 1 to 4");
	}

	[VerifyTest]
	public void SweepMovesThePlayheadToADateATaskOrTheEnd()
	{
		var animation = Animate("steps:\n  - label: Design starts\n    sweep: 2024-01-06\n  - sweep: Build UI\n  - sweep: end", Release);
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Design starts", "1-2 Build UI", "2-3 2024-01-18");
		var sweep = animation.Tracks.Single();
		sweep.Property.Should().Be(AnimationProperty.Sweep);
		sweep.Elements.Select(e => e.Id).Should().Equal(["des1", "ui", "ship"]);
		sweep.Keyframes.Select(k => Date(k.Value)).Should().Equal(["2024-01-01", "2024-01-06", "2024-01-18", "2024-01-18"]);
		sweep.Keyframes.Select(k => k.At.TotalSeconds).Should().Equal([0d, 1, 2, 3]);

		var expanded = Mermaid.Default.ExpandAnimation(Source("steps:\n  - sweep: 2024-01-06\n  - sweep: end", Release));
		expanded.Should().Contain("sweep:\n        - { at: 0s, value: 2024-01-01 }\n        - { at: 1s, value: 2024-01-06, ease: linear }\n        - { at: 2s, value: 2024-01-18, ease: linear }");
		var reread = Mermaid.Default.Parse(expanded).Animation!;
		reread.Tracks.Single().Keyframes.Should().Equal(Animate("steps:\n  - sweep: 2024-01-06\n  - sweep: end", Release).Tracks.Single().Keyframes);
	}

	[VerifyTest]
	public void ASweepThatNamesNoDateOrRunsOnAnotherTypeIsAProblem()
	{
		var invalid = Animate("steps:\n  - sweep: next week", Release).Problems.Single();
		invalid.Code.Should().Be(AnimationProblemCode.InvalidValue);
		invalid.Message.Should().Be("'next week' is no date or task of the gantt chart: write end, a date such as 2024-01-01, or a task's id or name, whose end the playhead moves to");

		var flowchart = Animate("steps:\n  - sweep: end", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		flowchart.Message.Should().StartWith("sweep moves the playhead of a gantt chart");
	}

	[VerifyTest]
	public void AGanttsAutoSweepsThePlanAStepPerStart()
	{
		var animation = Animate("preset: auto", Corpus(Gantt));
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 A task", "1-2 Task in Another", "2-3 another task", "3-4 Another task");
		animation.Tracks.Single().Keyframes.Select(k => Date(k.Value)).Should().Equal(["2014-01-01", "2014-01-12", "2014-01-24", "2014-01-31", "2014-02-20"]);
	}

	[VerifyTest]
	public void TheSweepsFramesGrowEachTaskBehindThePlayheadAndShowItsNameWhenReached()
	{
		var animated = Render("animation:\n  steps:\n    - sweep: 2024-01-04\n    - sweep: end", Release);
		var layers = animated.Layers.Select(l => l.Id).ToList();
		layers.Should().Contain("des1~grow-0");
		layers.Should().Contain("des1~name-0");
		layers.Should().Contain("des1~playhead-0");
		layers.Should().NotContain("ship~grow-0");

		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		// Three of the seven days: Design is growing and named, its bar hidden, and Build UI not reached.
		var first = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)));
		Opacity(first, "des1").Should().Be("0");
		Opacity(first, "ui").Should().Be("0");
		Grown(first).Should().BeInRange(0.4, 0.46);
		// Design's own name is hidden with its bar and its copy shows. Build UI and Ship and their copies are hidden.
		Hidden(first).Should().Equal(["Design the API", "Build UI", "Build UI", "Ship", "Jan 18", "Ship", "Jan 18"]);

		// Build UI starts where Design ends, so halfway to the end Design is whole and Build UI growing and named.
		var halfway = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(1.5))));
		Opacity(halfway, "des1").Should().BeNull();
		Opacity(halfway, "ui").Should().Be("0");
		Hidden(halfway).Should().Equal(["Design the API", "Build UI", "Ship", "Jan 18", "Ship", "Jan 18"]);

		// At the end every task is whole, and the growths and the copies of the names are gone.
		var last = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(1)));
		Opacity(last, "des1").Should().BeNull();
		Opacity(last, "ship").Should().BeNull();
		Hidden(last).Should().Equal(["Design the API", "Build UI", "Ship", "Jan 18"]);

		var stylesheet = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed("animation:\n  steps:\n    - sweep: 2024-01-04\n    - sweep: end", Release)));
		stylesheet.Should().Contain("stm-message-playhead");
		stylesheet.Should().Contain("stm-message-name");
	}

	[VerifyTest]
	public void ATimelinesPeriodsArriveAlongTheAxisWithTheirEvents()
	{
		var auto = Animate("preset: auto", Corpus(Timeline));
		Steps(auto, "0-1 2002", "1-2 2004", "2-3 2005", "3-4 2006");
		auto.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["period:1", "period:2", "period:3", "period:4"]);

		var shown = Animate("steps:\n  - show: \"2004\"\n  - show: period:3..period:4", Corpus(Timeline));
		shown.Problems.Should().BeEmpty($"{string.Join('\n', shown.Problems)}");
		shown.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["period:2", "period:3", "period:4"]);

		// A period's events are in its layer.
		var animated = Render("animation:\n  steps:\n    - show: \"2004\"", Timeline);
		var period = animated.Layers.Where(l => l.Id == "period:2").Select(l => l.Svg).ToList();
		string.Concat(period).Should().Contain("Facebook");
		string.Concat(period).Should().Contain("Google");
		Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)))).Should().Equal(["2004", "Facebook", "Google"]);
	}

	[VerifyTest]
	public void ATimelineWithSectionsLeavesOutThePeriodsBeforeItsFirstSection()
	{
		const string Sectioned = "timeline\n  2019 : Before\n  section A\n  2020 : Founded\n  section B\n  2021 : Grew";
		var auto = Animate("preset: auto", Sectioned);
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		Steps(auto, "0-1 2020", "1-2 2021");
		auto.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["period:1", "section:1", "period:2", "section:2"]);

		Animate("steps:\n  - show: \"2019\"", Sectioned).Problems.Single().Code.Should().Be(AnimationProblemCode.UnknownTarget);

		var animated = Render("animation:\n  steps:\n    - show: period:1", Sectioned);
		string.Concat(animated.Layers.Where(l => l.Id == "period:1").Select(l => l.Svg)).Should().Contain("Founded");
	}

	[VerifyTest]
	public void ANoteBracketsTasksBesideAGanttAndPeriodsUnderATimeline()
	{
		var gantt = Render("animation:\n  steps:\n    - note: { span: task:1..task:2, text: one month }", Gantt);
		var beside = Bracket(gantt.FrameAtStep(0));
		beside.Should().StartWith("M");
		beside.Should().Contain("V");

		var timeline = Render("animation:\n  steps:\n    - note: { span: \"2004\", text: two networks }", Timeline);
		var under = Bracket(timeline.FrameAtStep(0));
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(Framed("animation: auto", Timeline), Attributes));
		var diagramBottom = ViewBox(still)[1] + ViewBox(still)[3];
		var y = double.Parse(under[1..under.IndexOf('V')].Split(',')[1], System.Globalization.CultureInfo.InvariantCulture);
		y.Should().BeGreaterThan(diagramBottom);
	}

	[VerifyTest]
	public void AJourneysAutoRingsItsLowestScoredTaskAsAFailure()
	{
		var auto = Animate("preset: auto", Corpus(Journey));
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("task:3", AnimationProperty.Role), ("task:3", AnimationProperty.Scale)]);
		auto.Tracks[0].Keyframes.Single().Value.Should().Be(new AnimationRoleValue(AnimationRole.Fail));
		auto.Hold.Should().Be(TimeSpan.Zero);

		var word = Mermaid.Default.Parse($"---\nanimation: auto\n---\n{Corpus(Journey)}").Animation!;
		word.Tracks.Select(t => t.Target).Should().Equal(auto.Tracks.Select(t => t.Target));

		var biggest = Animate("highlights:\n  - biggest", Corpus(Journey));
		biggest.Tracks.Where(t => t.Property == AnimationProperty.Role).Select(t => t.Elements.Single().Id).Should().Equal(["task:1", "task:4", "task:5"]);

		var flowchart = Animate("highlights:\n  - lowest", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
	}

	[VerifyTest]
	public void AMarkOnAJourneyTaskRingsItsFace()
	{
		var animated = Render("animation:\n  steps:\n    - show: Make tea\n    - mark: { Do work: fail }", "%% @look mermaid\n" + Corpus(Journey));
		var ring = XDocument.Parse(animated.Layers.Single(l => l.Id == "task:3~mark-0").Svg);
		var face = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg))
			.SelectMany(svg => XDocument.Parse(svg).Descendants())
			.Where(e => e.Name.LocalName == "circle" && (string?)e.Attribute("class") == "face")
			.ElementAt(2);
		var faceX = double.Parse((string)face.Attribute("cx")!, System.Globalization.CultureInfo.InvariantCulture);
		var faceY = double.Parse((string)face.Attribute("cy")!, System.Globalization.CultureInfo.InvariantCulture);
		var drawn = ring.Descendants().Where(e => e.Name.LocalName is "rect" or "circle").Select(Centre).ToList();
		drawn.Should().Contain((faceX, faceY), $"{string.Join(' ', drawn)}");

		static (double, double) Centre(XElement shape) => shape.Name.LocalName == "circle"
			? (N(shape, "cx"), N(shape, "cy"))
			: (N(shape, "x") + (N(shape, "width") / 2), N(shape, "y") + (N(shape, "height") / 2));

		static double N(XElement shape, string name) => double.Parse((string?)shape.Attribute(name) ?? "0", System.Globalization.CultureInfo.InvariantCulture);
	}

	[VerifyTest]
	[Row(Gantt)]
	[Row(Timeline)]
	[Row(Journey)]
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
			if (block is "animation: build")
			{
				var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(AnimatedSvgTests.ElementsInOrder).ToList();
				stacked.Should().Equal(AnimatedSvgTests.ElementsInOrder(Mermaid.Default.RenderSvg(source, Attributes)), block);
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
		Gantt => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - sweep: 2014-01-20\n      mark: { a1: ok }\n    - sweep: end\n      callout: { at: Another task, text: late }"],
		Timeline => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - show: \"2002\"\n    - show: \"2004\"\n      badge: { at: \"2004\", text: two }\n      note: { span: period:1..period:2, text: early years }"],
		_ => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - mark: { Make tea: ok }\n    - mark: { Do work: fail }\n      note: { span: task:1..task:3, text: morning }"],
	};

	private static string Date(AnimationValue value) =>
		DateTime.UnixEpoch.AddMilliseconds(((AnimationDate)value).Time).ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

	private static AnimatedSvg Render(string block, string source) =>
		NotNull(Mermaid.Default.Render(Framed(block, source), Attributes).Animation);

	/// <summary>A source with the block in its front matter, from a corpus case or a source of its own.</summary>
	private static string Framed(string block, string source) => $"---\n{block}\n---\n{(source.Contains('\n', StringComparison.Ordinal) ? source : Corpus(source))}";

	private static string Corpus(string corpusCase) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);

	/// <summary>The opacity of the group FrameAt wraps the bar of the task with the id in, or <c>null</c> when it is at rest.</summary>
	private static string? Opacity(XDocument frame, string id)
	{
		var bar = frame.Descendants().First(e => ((string?)e.Attribute("id"))?.EndsWith("-" + id, StringComparison.Ordinal) == true);
		return bar.Ancestors().Where(a => a.Name.LocalName == "g").Select(a => (string?)a.Attribute("opacity")).FirstOrDefault(o => o is not null);
	}

	/// <summary>
	/// The share of its bar the growth of the first task draws: the first dash of its path, which FrameAt writes with
	/// the offset folded in, over the path's length.
	/// </summary>
	private static double Grown(XDocument frame)
	{
		var path = frame.Descendants()
			.Where(e => e.Name.LocalName == "g" && ((string?)e.Attribute("class"))?.Contains("stm-message-draw", StringComparison.Ordinal) == true)
			.Select(g => g.Descendants().First(d => d.Name.LocalName == "path"))
			.First();
		var d = (string)path.Attribute("d")!;
		var from = double.Parse(d[1..d.IndexOf(',')], System.Globalization.CultureInfo.InvariantCulture);
		var to = double.Parse(d[(d.IndexOf('H') + 1)..], System.Globalization.CultureInfo.InvariantCulture);
		var dash = double.Parse(((string)path.Attribute("stroke-dasharray")!).Split(',', ' ')[0], System.Globalization.CultureInfo.InvariantCulture);
		return dash / (to - from);
	}

	/// <summary>The <c>d</c> of the first note's bracket of a frame.</summary>
	private static string Bracket(string frame) =>
		(string)XDocument.Parse(SvgDocuments.Checked(frame)).Descendants()
			.First(e => e.Name.LocalName == "g" && ((string?)e.Attribute("class"))?.Contains("stm-attention-note", StringComparison.Ordinal) == true)
			.Descendants().First(e => e.Name.LocalName == "path").Attribute("d")!;

	private static double[] ViewBox(XDocument svg) =>
		[.. ((string)svg.Root!.Attribute("viewBox")!).Split(' ').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture))];

	/// <summary>The texts of a frame inside a group of opacity 0, in document order.</summary>
	private static List<string> Hidden(XDocument frame) => [.. frame.DescendantNodes().OfType<XText>()
		.Where(t => t.Parent is { Name.LocalName: not ("style" or "title" or "desc" or "metadata") })
		.Where(t => t.Value.Trim().Length > 0)
		.Where(t => t.Ancestors().Any(a => a.Name.LocalName == "g" && (string?)a.Attribute("opacity") == "0"))
		.Select(t => t.Value.Trim())];
}
