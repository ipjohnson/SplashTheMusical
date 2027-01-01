using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of a gantt chart in the enhanced layout, where a task is its bar, and its name, its texts, its plan
/// and its waiting lines fade with it. Each effect stands on the bar of its own task, in the stylesheet and the layers.
/// </summary>
public class GanttEnhancedAnimationTests
{
	private const string Plan = """
		gantt
		    title A plan
		    dateFormat YYYY-MM-DD
		    section Design
		        Scope :done, scope, 2027-01-04, 3d
		        %% @owner Ada
		        %% @progress 40%
		        %% @planned 3d
		        %% @note The pages wait for the texts.
		        Draw the pages :active, pages, after scope, 5d
		    section Build
		        Build it :build, after pages, 8d
		        Payments :crit, pay, after pages, 10d
		        Freeze :vert, freeze, 2027-01-18, 0d
		    section Open
		        Opening :milestone, open, after build pay, 0d
		""";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Now = new DateTimeOffset(2030, 6, 1, 0, 0, 0, TimeSpan.Zero),
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	/// <summary>The chart at rest, which says where each bar and text stands.</summary>
	private static readonly GanttPicture Still = new(Mermaid.Default.RenderSvg(Plan, Attributes));

	[VerifyTest]
	public void AutoGrowsEachBarInItsOwnPlaceBehindThePlayhead()
	{
		var animated = Animate("animation: auto");
		animated.Animation!.Steps.Select(s => s.Label).Should().Equal(["Scope", "Draw the pages", "Build it, Payments", "Freeze", "2027-01-22"]);

		foreach (var id in new[] { "scope", "pages", "build", "pay" })
		{
			var bar = Still.Bar(id);
			var growth = XDocument.Parse(animated.Layers.Single(l => l.Id == id + "~grow-0").Svg).Descendants().Single(e => e.Name.LocalName == "path");
			// The rect of a bar stands half its outline inside the growth.
			var d = ((string)growth.Attribute("d")!)[1..].Split(',', 'H');
			Number(d[0]).Should().BeApproximately(bar.Left, 1.5, id);
			Number(d[1]).Should().BeApproximately((bar.Top + bar.Bottom) / 2, 0.1, id);
			Number(d[2]).Should().BeApproximately(bar.Right, 1.5, id);
			Number((string)growth.Attribute("stroke-width")!).Should().BeApproximately(bar.Bottom - bar.Top, 2, id);
		}

		// The first step ends where Draw the pages starts, so no part of a later task shows.
		var first = Frame(animated, 0);
		Shown(first, "stm-gantt-task").Should().Equal(["Scope"]);
		Shown(first, "stm-gantt-values").Should().BeEmpty();
		Shown(first, "stm-gantt-flag").Should().BeEmpty();
		VisibleShapes(first, "stm-gantt-wait").Should().Be(0);
		VisibleShapes(first, "stm-gantt-plan").Should().Be(0);

		var last = Frame(animated, 4);
		Shown(last, "stm-gantt-task").Should().Equal(["Scope", "Draw the pages", "Build it", "Payments", "Opening"]);
		VisibleShapes(last, "stm-gantt-wait").Should().Be(Still.Waits.Count);
		VisibleShapes(last, "stm-gantt-plan").Should().Be(1);
	}

	[VerifyTest]
	public void BuildShowsATaskWithItsNameItsTextsAndItsWaitingLine()
	{
		var animated = Animate("animation: build");

		var first = Frame(animated, 0);
		Shown(first, "stm-gantt-section").Should().Equal(["Design"]);
		Shown(first, "stm-gantt-task").Should().Equal(["Scope"]);
		VisibleShapes(first, "stm-gantt-wait").Should().Be(0);

		var second = Frame(animated, 1);
		Shown(second, "stm-gantt-task").Should().Equal(["Scope", "Draw the pages"]);
		Shown(second, "stm-gantt-values").Should().Equal(["40%, 2 days over plan"]);
		VisibleShapes(second, "stm-gantt-wait").Should().Be(1);
		VisibleShapes(second, "stm-gantt-plan").Should().Be(1);
		Shown(second, "stm-gantt-flag").Should().BeEmpty();
	}

	[VerifyTest]
	[Row("")]
	[Row("displayMode: compact\n")]
	public void TheLayersOfABuildStackToTheStill(string mode)
	{
		var source = $"---\nanimation: build\n{mode}---\n{Plan}";
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(AnimatedSvgTests.ElementsInOrder).ToList();
		var still = Mermaid.Default.RenderSvg(source, Attributes);
		stacked.Should().Equal(AnimatedSvgTests.ElementsInOrder(still));
		animated.FrameAt(animated.Animation!.Duration).Should().Be(still);
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	[Row("scope", "ok")]
	[Row("pay", "fail")]
	[Row("open", "warn")]
	public void AMarkRingsTheBarOfItsTask(string id, string role)
	{
		var animated = Animate($"animation:\n  steps:\n    - highlight: build\n    - mark: {{ {id}: {role} }}");

		var bar = Still.Bar(id);
		var ring = XDocument.Parse(animated.Layers.Single(l => l.Id == id + "~mark-0").Svg).Descendants().First(e => e.Name.LocalName == "rect");
		var (left, top) = (Number(ring, "x"), Number(ring, "y"));
		left.Should().BeInRange(bar.Left - 8, bar.Left);
		top.Should().BeInRange(bar.Top - 8, bar.Top);
		(left + Number(ring, "width")).Should().BeInRange(bar.Right, bar.Right + 8);
		(top + Number(ring, "height")).Should().BeInRange(bar.Bottom, bar.Bottom + 8);
	}

	[VerifyTest]
	public void ARaisedBarLeavesItsTextsInPlace()
	{
		const string Block = "animation:\n  steps:\n    - highlight: pages\n    - highlight: scope";
		var frame = Frame(Animate(Block), 0);
		Transforms(frame, e => (string?)e.Attribute("id") == "mermaid-pages").Should().ContainSingle();
		Transforms(frame, e => (string?)e.Attribute("id") == "mermaid-pages-text").Should().BeEmpty();
		Transforms(frame, e => e.Value == "40%, 2 days over plan").Should().BeEmpty();

		// The stylesheet scales the same bar, and no other part of the chart.
		var stylesheet = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg($"---\n{Block}\n---\n{Plan}", Attributes with { Output = SvgOutput.Stylesheet })));
		var groups = stylesheet.Descendants().Where(e => ((string?)e.Attribute("class"))?.StartsWith("stm-anim ", StringComparison.Ordinal) == true).ToList();
		groups.Select(g => (string?)g.Descendants().First(e => e.Attribute("id") is not null).Attribute("id")).Should().Equal(["mermaid-scope", "mermaid-pages"]);
	}

	[VerifyTest]
	[Row("Build", "Build")]
	[Row("freeze", "Freeze")]
	public void ARaisedTitleOrFlagScalesAboutItsOwnCentre(string target, string text)
	{
		var still = Still.Texts.Single(t => t.Lines[0] == text);
		var frame = Frame(Animate($"animation:\n  steps:\n    - highlight: \"{target}\""), 0);

		// translate(x, y) scale(s) leaves the point (x / (1 - s), y / (1 - s)) in place.
		var transform = Transforms(frame, e => e.Name.LocalName == "text" && e.Value == text).Single();
		var numbers = transform.Split(['(', ')', ',', ' '], StringSplitOptions.RemoveEmptyEntries);
		var rest = 1 - Number(numbers[4]);
		(Number(numbers[1]) / rest).Should().BeApproximately((still.Left + still.Right) / 2, 1, transform);
		(Number(numbers[2]) / rest).Should().BeInRange(still.Top, still.Bottom, transform);
	}

	[VerifyTest]
	public void APaintTrackPaintsTheBarAndNotItsProgress()
	{
		var frame = Frame(Animate("animation:\n  duration: 1s\n  tracks:\n    - target: pages\n      fill:\n        - { at: 0s, value: \"#00ff00\" }\n        - { at: 1s, value: \"#00ff00\" }"), 0);

		((string?)frame.Descendants().Single(e => (string?)e.Attribute("id") == "mermaid-pages").Attribute("fill")).Should().Be("#00ff00");
		((string?)frame.Descendants().Single(e => (string?)e.Attribute("class") == "stm-gantt-progress").Attribute("fill")).Should().NotBe("#00ff00");
	}

	[VerifyTest]
	public void ATaskOutOfFocusFadesWithEachOfItsTexts()
	{
		var frame = Frame(Animate("animation:\n  steps:\n    - focus: scope"), 0);

		foreach (var text in new[] { "Draw the pages", "Ada", "40%, 2 days over plan", "The pages wait for the texts.", "Freeze", "Build" })
		{
			Opacity(frame.Descendants().First(e => e.Name.LocalName == "text" && e.Value == text)).Should().BeLessThan(1, text);
		}

		Opacity(frame.Descendants().First(e => e.Name.LocalName == "text" && e.Value == "Scope")).Should().Be(1);
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesItsOwnBarsWithNoFollower()
	{
		var animated = NotNull(Mermaid.Default.Render($"---\nanimation: build\n---\n{Plan}", Attributes with { Look = "mermaid" }).Animation);

		animated.Layers.Where(l => l.Id.Contains("~texts", StringComparison.Ordinal)).Should().BeEmpty();
		string.Concat(animated.Layers.Select(l => l.Svg)).Should().Contain("taskText");
	}

	private static AnimatedSvg Animate(string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{Plan}", Attributes).Animation);

	private static XDocument Frame(AnimatedSvg animated, int step) => XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(step)));

	/// <summary>The opacity the groups around an element give it together.</summary>
	private static double Opacity(XElement element)
	{
		var opacity = 1d;
		foreach (var group in element.Ancestors())
		{
			opacity *= group.Attribute("opacity") is { } value ? Number(value.Value) : 1;
		}

		return opacity;
	}

	/// <summary>The texts of a class that a frame shows, each once.</summary>
	private static List<string> Shown(XDocument frame, string type) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName == "text" && ((string?)e.Attribute("class"))?.Split(' ')[0] == type && Opacity(e) > 0).Select(e => e.Value).Distinct()];

	private static int VisibleShapes(XDocument frame, string type) =>
		frame.Descendants().Count(e => e.Name.LocalName is "path" or "rect" && ((string?)e.Attribute("class"))?.Split(' ')[0] == type && Opacity(e) > 0);

	/// <summary>The transforms with a scale on the groups around the one element that <paramref name="match"/> finds.</summary>
	private static List<string> Transforms(XDocument frame, Func<XElement, bool> match) =>
		[.. frame.Descendants().First(match).Ancestors().Select(a => (string?)a.Attribute("transform")).OfType<string>().Where(t => t.Contains("scale", StringComparison.Ordinal))];

	private static double Number(XElement element, string name) => Number((string)element.Attribute(name)!);

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
