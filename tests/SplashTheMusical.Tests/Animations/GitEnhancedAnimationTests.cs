using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams.Git;
using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of a git graph in the enhanced layout, where a commit is its sign with its texts, its tags and its notes,
/// and a line in two rows is one arrow, in the stylesheet, the layers and the manifest.
/// </summary>
public class GitEnhancedAnimationTests
{
	private const string Release = """
		%% @about What customers run
		gitGraph
		    %% @date 2027-02-01
		    commit id: "Release 1" tag: "v1.0"
		    %% @about New search
		    branch search
		    %% @date 2027-02-03
		    commit id: "Search index"
		    checkout main
		    branch fix-login
		    %% @date 2027-02-09
		    %% @note Reported by nine customers in one morning.
		    commit id: "Accept long names"
		    checkout main
		    %% @date 2027-02-10
		    merge fix-login id: "Fix is in" tag: "v1.0.1"
		    checkout search
		    %% @date 2027-02-11
		    cherry-pick id: "Accept long names"
		    checkout main
		    %% @date 2027-12-01
		    merge search id: "Search is in" type: HIGHLIGHT
		""";

	// Two rows, with the lanes of main and search in both.
	private const string Narrow = """
		---
		config:
		  gitGraph:
		    useWidth: 420
		---
		gitGraph
		    commit id: "Release 1"
		    branch search
		    commit id: "Search index"
		    checkout main
		    commit id: "Texts"
		    branch fix-login
		    commit id: "Accept long names"
		    checkout main
		    merge fix-login id: "Fix is in" tag: "v1.0.1"
		    checkout search
		    commit id: "Search page"
		    checkout main
		    commit id: "More"
		    merge search id: "Search is in" tag: "v1.1"
		""";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	[VerifyTest]
	[Row("Release 1", "Search index")]
	[Row("Accept long names", "Fix is in")]
	[Row("Fix is in", "Search is in")]
	public void ADotTravelsOnTheLineOfItsArrow(string from, string to)
	{
		var line = PathsOf(Still(Release), GitAnimation.ArrowId(from, to)).Single();
		var block = $"animation:\n  steps:\n    - travel: {from} -> {to}";
		var animated = Animate(block, Release);
		foreach (var at in new[] { 0.1, 0.35, 0.5, 0.8 })
		{
			var dot = Dots(Parsed(animated.FrameAt(TimeSpan.FromSeconds(at)))).Single();
			Distance(line, dot).Should().BeLessThan(1, $"at {at} s");
		}

		SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed(block, Release))).Should().Contain($"offset-path:path(\"{line}\")");
		animated.Manifest!.Should().Contain($"\"{line}\"");
	}

	[VerifyTest]
	public void ATravelOverTwoRowsRunsThroughTheOneAndThenTheOther()
	{
		var line = PathsOf(Still(Narrow), GitAnimation.ArrowId("Search index", "Search page")).Single();
		var rows = line.Split('M', StringSplitOptions.RemoveEmptyEntries).Select(r => "M" + r).ToList();
		rows.Should().HaveCount(2);

		var animated = Animate("animation:\n  steps:\n    - travel: Search index -> Search page", Narrow);
		var seen = new List<int>();
		for (var at = 0.05; at < 1; at += 0.05)
		{
			var dot = Dots(Parsed(animated.FrameAt(TimeSpan.FromSeconds(at)))).Single();
			var distances = rows.ConvertAll(r => Distance(r, dot));
			distances.Min().Should().BeLessThan(1, $"at {at} s");
			seen.Add(distances.IndexOf(distances.Min()));
		}

		seen.Should().Equal(seen.Order().ToList());
		seen.Distinct().Should().Equal([0, 1]);
	}

	[VerifyTest]
	public void AnArrowOverTwoRowsIsDrawnInTheOneAndThenTheOther()
	{
		var animated = Animate("animation: auto", Narrow);
		var id = GitAnimation.ArrowId("Search index", "Search page");
		var drawn = animated.Layers.Where(l => l.Id.StartsWith(id + "~draw", StringComparison.Ordinal)).ToList();

		drawn.Should().HaveCount(2);
		var paths = drawn.ConvertAll(l => (string)Parsed(l.Svg).Descendants().First(e => e.Name.LocalName == "path").Attribute("d")!);
		var travel = animated.Animation!.Tracks.Single(t => t.Property == AnimationProperty.Travel && t.Elements.Single().Id == id).Travel!;
		var (early, late) = (Drawn(0.25), Drawn(0.95));
		early[0].Should().BeInRange(10, Length(0) - 10);
		early[1].Should().BeLessThan(1);
		late[0].Should().BeGreaterThan(Length(0) - 1);
		late[1].Should().BeInRange(1, Length(1) - 1);

		double Length(int row) => NotNull(PathSampler.Read(paths[row])).TotalLength;

		// The first dash of a line is the part of it that is drawn.
		List<double> Drawn(double part)
		{
			var frame = Parsed(animated.FrameAt(travel.Begin + (travel.Duration * part)));
			return paths.ConvertAll(d => frame.Descendants().Where(e => (string?)e.Attribute("d") == d && Opacity(e) > 0).Select(e => (string?)e.Attribute("stroke-dasharray") is { } dashes ? Number(dashes.Split(',')[0]) : Length(paths.IndexOf(d))).DefaultIfEmpty(0).Max());
		}
	}

	[VerifyTest]
	[Row("auto")]
	[Row("build")]
	[Row("walk")]
	[Row("flow")]
	[Row("tour")]
	public void EachPresetPlaysInBothOutputs(string preset)
	{
		foreach (var graph in new[] { Release, Narrow, Upright(Release, "TB"), Upright(Release, "BT") })
		{
			var source = Framed($"animation: {preset}", graph);
			var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

			SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
			var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
			svg.Should().Contain("stm-git-commit");
			svg.Should().Contain("class=\"stm-anim stm-anim-");
		}
	}

	[VerifyTest]
	[Row("auto", Release)]
	[Row("build", Release)]
	[Row("build", Narrow)]
	public void TheLayersStackToTheStill(string preset, string graph)
	{
		var source = Framed($"animation: {preset}", graph);
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

		// A group of the still that holds only layers is in the base with nothing in it, and the overlays of a travel are in no still.
		static IEnumerable<string> Shapes(string svg) => AnimatedSvgTests.ElementsInOrder(svg).Where(e => !e.StartsWith("g", StringComparison.Ordinal) && !e.StartsWith("<g", StringComparison.Ordinal));
		var stacked = new[] { animated.Base }.Concat(animated.Layers.Where(l => !l.Id.Contains('~', StringComparison.Ordinal) || l.Id.EndsWith("~texts", StringComparison.Ordinal)).Select(l => l.Svg)).SelectMany(Shapes).Order(StringComparer.Ordinal).ToList();
		var still = Mermaid.Default.RenderSvg(source, Attributes);
		stacked.Should().Equal(Shapes(still).Order(StringComparer.Ordinal).ToList());
		if (preset == "build")
		{
			animated.FrameAt(animated.Animation!.Duration).Should().Be(still);
		}
	}

	[VerifyTest]
	public void CommitsLandInOrderEachAfterTheArrowsIntoIt()
	{
		var animated = Animate("animation: auto", Release);
		var document = Mermaid.Default.Parse(Release);
		var order = new GitPicture(Mermaid.Default.RenderSvg(document, Attributes)).Commits.Select(c => c.Id).ToList();
		var tracks = animated.Animation!.Tracks;
		TimeSpan Start(string id, AnimationProperty property)
		{
			var track = tracks.First(t => t.Property == property && t.Elements.Any(e => e.Id == id));
			return track.Travel?.Begin ?? track.Keyframes[0].At;
		}

		var landed = order.ConvertAll(id => Start(id, AnimationProperty.Opacity));
		landed.Should().Equal(landed.Order().ToList());
		foreach (var (from, to) in new[] { ("Accept long names", "Fix is in"), ("Release 1", "Fix is in") })
		{
			Start(GitAnimation.ArrowId(from, to), AnimationProperty.Travel).Should().BeLessThan(Start(to, AnimationProperty.Opacity));
		}
	}

	[VerifyTest]
	public void WhatACommentAddsShowsWithItsCommitOrBranch()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [Release 1]\n    - show: [search, Accept long names]\n    - show: [Search is in]", Release);

		var first = Frame(animated, 0);
		Shown(first, "stm-git-date").Should().Equal(["Feb 1, 2027", "Feb 3", "Feb 10", "Feb 11"], "the commits that no step names are there from the start");
		Shown(first, "stm-git-about").Should().Equal(["What customers run"]);
		Shown(first, "stm-git-name").Should().Equal(["main", "fix-login"]);
		Shown(first, "stm-git-note-text").Should().BeEmpty();
		Visible(first, "stm-git-break").Should().Be(0);

		var second = Frame(animated, 1);
		Shown(second, "stm-git-about").Order(StringComparer.Ordinal).ToList().Should().Equal(["New search", "What customers run"]);
		Shown(second, "stm-git-name").Order(StringComparer.Ordinal).ToList().Should().Equal(["fix-login", "main", "search"]);
		Shown(second, "stm-git-date").Should().Contain("Feb 9");
		string.Join(' ', Shown(second, "stm-git-note-text")).Should().Be("Reported by nine customers in one morning.");

		// A break is the time before its commit.
		Visible(second, "stm-git-break").Should().Be(1);
		var third = Frame(animated, 2);
		Shown(third, "stm-git-date").Should().Contain("Dec 1");
		Visible(third, "stm-git-break").Should().Be(2);
	}

	[VerifyTest]
	public void ABranchKeepsItsNameInEachRow()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [Release 1]\n    - show: [search]", Narrow);

		Shown(Frame(animated, 0), "stm-git-name").Should().NotContain("search");
		Shown(Frame(animated, 1), "stm-git-name").Count(n => n == "search").Should().Be(2);
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	public void AMarkRingsTheSignAndNoText(string direction)
	{
		var graph = Upright(Release, direction);
		var still = Still(graph);
		foreach (var id in new[] { "Release 1", "Accept long names", "Fix is in", "Search is in" })
		{
			var animated = Animate($"animation:\n  steps:\n    - mark: {{ {id}: fail }}", graph);
			var ring = States(Frame(animated, 0), "mark").Single();

			ring.Holds(still[id].Box).Should().BeTrue($"{ring} {still[id]}");
			still.Labels.Select(l => l.Box).Concat(still.Dates.Select(d => d.Box)).Where(ring.Meets).Should().BeEmpty($"{ring}");
			still.Commits.Where(c => c.Id != id && c.Box.Meets(ring)).Should().BeEmpty($"{ring}");
		}
	}

	[VerifyTest]
	[Row("LR")]
	[Row("TB")]
	[Row("BT")]
	public void ABadgeAndACountStandClearOfTheTextsAndInThePicture(string direction)
	{
		var graph = Upright(Release, direction);
		var still = Still(graph);
		foreach (var id in still.Commits.Select(c => c.Id).Where(c => !c.Contains('-', StringComparison.Ordinal)))
		{
			var animated = Animate($"animation:\n  steps:\n    - badge: {{ at: {id}, text: checked by two people, as: ok }}\n      count: {{ at: {id}, from: 1, to: 30, unit: users }}", graph);
			var frame = Frame(animated, 0);
			var view = ((string)frame.Root!.Attribute("viewBox")!).Split(' ').Select(Number).ToArray();
			var (badges, counts) = (States(frame, "badge"), States(frame, "count"));
			badges.Should().HaveCount(1, id);
			counts.Should().NotBeEmpty(id);
			counts.Where(badges[0].Meets).Should().BeEmpty($"{id}: {badges[0]}");
			List<GitPicture.Box> pills = [.. badges, .. counts];
			foreach (var pill in pills)
			{
				new GitPicture.Box("the view", view[0], view[1], view[0] + view[2], view[1] + view[3]).Holds(pill).Should().BeTrue($"{id}: {pill}");
				still.Labels.Select(l => l.Box).Concat(still.Dates.Select(d => d.Box)).Concat(still.Names.Select(n => n.Box)).Concat(still.Tags.Select(t => t.Box)).Concat(still.Notes.Select(n => n.Box))
					.Where(pill.Meets).Should().BeEmpty($"{id}: {pill}");
			}
		}
	}

	[VerifyTest]
	[Row("Release 1", "fill", 1)]
	[Row("Fix is in", "stroke", 1)]
	[Row("Search is in", "fill", 1)]
	[Row("search", "fill", 1)]
	[Row("Release 1 -> Search index", "stroke", 1)]
	public void APaintTrackPaintsOneShapeInBothOutputs(string target, string property, int count)
	{
		var block = $"animation:\n  duration: 1s\n  tracks:\n    - target: {target}\n      {property}:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}";
		var painted = Frame(Animate(block, Release), 0).Descendants().Where(e => (string?)e.Attribute(property) == "#00ff00").ToList();
		painted.Should().HaveCount(count);

		// The stylesheet's selectors reach the same shape in the element's group.
		var group = Parsed(Mermaid.Default.RenderSvg(Framed(block, Release))).Descendants().First(e => (string?)e.Attribute("class") == "stm-anim stm-anim-0");
		var inner = group.Elements().Where(e => e.Name.LocalName == "g").SelectMany(g => g.Elements()).ToList();
		var reached = target.Contains("->", StringComparison.Ordinal)
			? group.Elements().Where(e => e.Attribute("data-edge") is not null)
			: target == "search" ? inner.Where(e => e.Name.LocalName == "rect") : inner.Where(e => ((string?)e.Attribute("class"))?.Split(' ').Contains("label") != true);
		reached.Select(Geometry).ToList().Should().Equal(painted.ConvertAll(Geometry));
	}

	[VerifyTest]
	public void AScaleLeavesTheSignOnItsLane()
	{
		var block = "animation:\n  duration: 1s\n  tracks:\n    - target: Accept long names\n      scale:\n        - { at: 0s, value: 1.5 }\n        - { at: 1s, value: 1.5 }";
		var root = Parsed(Mermaid.Default.RenderSvg(Framed(block, Release))).Root!;
		var group = root.Descendants().Single(e => (string?)e.Attribute("class") == "stm-anim stm-anim-0");
		var extent = Box(group.Elements().Single(e => e.Name.LocalName == "rect" && (string?)e.Attribute("fill") == "none"));
		var commit = Still(Release)["Accept long names"];

		((extent.Left + extent.Right) / 2).Should().BeApproximately(commit.X, 0.1);
		((extent.Top + extent.Bottom) / 2).Should().BeApproximately(commit.Y, 0.1);
	}

	[VerifyTest]
	public void CalloutsGroupsAndNotesStandClearOfTheTexts()
	{
		var still = Still(Release);
		var animated = Animate("animation:\n  steps:\n    - callout: { at: Fix is in, text: out in a day }\n      group: { nodes: [Release 1, Search index], label: The first week, as: info }\n    - note: { span: Accept long names..Fix is in, text: two days }", Release);

		var (first, second) = (Frame(animated, 0), Frame(animated, 1));
		foreach (var (frame, words) in new[] { (first, "out in a day"), (first, "The first week"), (second, "two days") })
		{
			var element = frame.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == words && Opacity(e) > 0);
			var card = Box(element.Parent!.Elements().First(e => e.Name.LocalName == "rect"));
			if (words != "The first week")
			{
				still.Labels.Select(l => l.Box).Concat(still.Dates.Select(d => d.Box)).Concat(still.Notes.Select(n => n.Box)).Where(card.Meets).Should().BeEmpty($"{words}: {card}");
			}
		}
	}

	[VerifyTest]
	public void ACloseFocusOnABranchMovesTheViewInOnItsCommits()
	{
		var animated = Animate("animation:\n  steps:\n    - focus: { at: fix-login, close: true }\n    - focus: all", Release);
		var view = ((string)Frame(animated, 0).Root!.Attribute("viewBox")!).Split(' ').Select(Number).ToArray();
		var still = Still(Release);

		view[2].Should().BeLessThan(still.Width);
		var seen = new GitPicture.Box("the view", view[0], view[1], view[0] + view[2], view[1] + view[3]);
		seen.Holds(still["Accept long names"].Box).Should().BeTrue($"{seen}");
		seen.Holds(still.NameOf("fix-login").Box).Should().BeTrue($"{seen}");
	}

	[VerifyTest]
	public void ABranchWithoutANameOrACommitPlaysToo()
	{
		const string Hidden = "---\nconfig:\n  gitGraph:\n    showBranches: false\n---\ngitGraph\n  commit id: \"a\"\n  branch empty\n  checkout main\n  commit id: \"b\"\n";
		const string Empty = "gitGraph\n  commit id: \"a\"\n  branch empty\n  checkout main\n  commit id: \"b\"\n";
		foreach (var graph in new[] { Hidden, Empty })
		{
			foreach (var block in new[] { "animation: build", "animation:\n  steps:\n    - highlight: empty\n    - focus: { at: empty, close: true }\n      callout: { at: empty, text: not begun }" })
			{
				var animated = Animate(block, graph);
				SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
				SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed(block, graph)));
			}
		}

		var shown = Animate("animation:\n  steps:\n    - show: a\n    - show: empty", Empty);
		Shown(Frame(shown, 0), "stm-git-name").Should().Equal(["main"]);
		Visible(Frame(shown, 0), "stm-git-fork").Should().Be(0);
		Visible(Frame(shown, 1), "stm-git-fork").Should().Be(1);
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesItsOwnDrawing()
	{
		var animated = NotNull(Mermaid.Default.Render(Framed("animation: build", Release), Attributes with { Look = "mermaid" }).Animation);

		animated.Layers.Should().NotBeEmpty();
		string.Concat(animated.Layers.Select(l => l.Svg)).Should().NotContain("stm-git-");
	}

	private static string Upright(string graph, string direction) => graph.Replace("gitGraph\n", $"gitGraph {direction}:\n", StringComparison.Ordinal);

	/// <summary>The graph at rest, which says where each line, commit and text stands.</summary>
	private static GitPicture Still(string graph) => new(Mermaid.Default.RenderSvg(graph, Attributes));

	private static IEnumerable<string> PathsOf(GitPicture still, string arrow) =>
		still.Root.Descendants().Where(e => e.Name.LocalName == "path" && (string?)e.Attribute("data-id") == arrow).Select(e => (string)e.Attribute("d")!);

	/// <summary>The source with an animation in its front matter, beside the config it has there.</summary>
	private static string Framed(string block, string graph) =>
		graph.StartsWith("---\n", StringComparison.Ordinal) ? $"---\n{block}\n{graph[4..]}" : $"---\n{block}\n---\n{graph}";

	private static AnimatedSvg Animate(string block, string graph) => NotNull(Mermaid.Default.Render(Framed(block, graph), Attributes).Animation);

	private static XDocument Parsed(string svg) => XDocument.Parse(SvgDocuments.Checked(svg));

	private static XDocument Frame(AnimatedSvg animated, int step) => Parsed(animated.FrameAtStep(step));

	/// <summary>The travel dots a frame shows: the circles of the dots' radius.</summary>
	private static List<(double X, double Y)> Dots(XDocument frame) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName == "circle" && (string?)e.Attribute("r") == "4" && Opacity(e) > 0).Select(e => { var (x, y) = Moved(e); return (Number(e, "cx") + x, Number(e, "cy") + y); })];

	/// <summary>How far a point is from a path.</summary>
	private static double Distance(string path, (double X, double Y) point)
	{
		var sampler = NotNull(PathSampler.Read(path));
		var least = double.MaxValue;
		for (var at = 0.0; at <= sampler.TotalLength; at += 0.5)
		{
			var on = sampler.PointAtLength(at)!.Value;
			least = Math.Min(least, Math.Sqrt(Math.Pow(point.X - on.X, 2) + Math.Pow(point.Y - on.Y, 2)));
		}

		return least;
	}

	private static string Geometry(XElement element) =>
		string.Join(' ', new[] { "x", "y", "width", "height", "cx", "cy", "r", "d" }.Select(a => (string?)element.Attribute(a)));

	private static GitPicture.Box Box(XElement rect)
	{
		var (x, y) = Moved(rect);
		(x, y) = (x + Number(rect, "x"), y + Number(rect, "y"));
		return new("rect", x, y, x + Number(rect, "width"), y + Number(rect, "height"));
	}

	/// <summary>How far the groups around an element move it together.</summary>
	private static (double X, double Y) Moved(XElement element)
	{
		var (x, y) = (0d, 0d);
		foreach (var group in element.Ancestors())
		{
			if ((string?)group.Attribute("transform") is { } transform && transform.StartsWith("translate(", StringComparison.Ordinal))
			{
				var by = transform["translate(".Length..transform.IndexOf(')', StringComparison.Ordinal)].Split(',');
				(x, y) = (x + Number(by[0]), y + Number(by[1]));
			}
		}

		return (x, y);
	}

	/// <summary>The box of each state of a kind that a frame shows, such as <c>mark</c>.</summary>
	private static List<GitPicture.Box> States(XDocument frame, string kind) =>
		[.. frame.Descendants().Where(e => (string?)e.Attribute("class") == $"stm-state stm-state-{kind}" && Opacity(e) > 0).Select(e => Box(e.Descendants().First(r => r.Name.LocalName == "rect")))];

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

	/// <summary>The words of each text of a class that a frame shows, a text of more lines as one.</summary>
	private static List<string> Shown(XDocument frame, string type) =>
		[.. frame.Descendants().Where(e => (string?)e.Attribute("class") == type && Opacity(e) > 0 && e.Value.Length > 0).Select(e => e.HasElements ? string.Join(' ', e.Elements().Select(l => l.Value)) : e.Value)];

	private static int Visible(XDocument frame, string type) => frame.Descendants().Count(e => (string?)e.Attribute("class") == type && Opacity(e) > 0);

	private static double Number(XElement element, string name) => Number((string)element.Attribute(name)!);

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
