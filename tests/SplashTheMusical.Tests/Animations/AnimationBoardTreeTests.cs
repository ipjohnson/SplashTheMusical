using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Tests.Rendering;
using static SplashTheMusical.Tests.Animations.AnimationBasicTests;
using static SplashTheMusical.Tests.Animations.AnimationModelTests;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// Kanban boards, mindmaps and tree views: their targets, natural order and <c>auto</c>, a board's <c>move</c> and its
/// lowering to slides, counts and grown columns, a tree's <c>expand</c> and <c>focus</c>, and both outputs on a corpus
/// case of each.
/// </summary>
public class AnimationBoardTreeTests
{
	private const string Kanban = "kanban/docs-kanban-003";
	private const string Mindmap = "mindmap/docs-mindmap-001";
	private const string TreeView = "treeView/docs-treeView-001";

	private const string Board = """
		kanban
		  todo[Todo]
		    login[Fix login]
		    docs[Write docs]
		    tests[Add tests]
		  review[Review]
		    api[API review]
		  done[Done]
		""";

	private const string Ideas = """
		mindmap
		  root((Ideas))
		    Origins
		      History
		      Popularisation
		        Authors
		    Research
		      Effects
		""";

	private const string Files = """
		treeView-beta
		  src/
		    app.ts
		    lib/
		      util.ts
		  README.md
		""";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	[VerifyTest]
	public void AKanbansCardsAndColumnsAreNamedByIdOrLabelAndBuildColumnByColumn()
	{
		var named = Animate("steps:\n  - show: Fix login\n  - show: [review, Done]", Board);
		named.Problems.Should().BeEmpty($"{string.Join('\n', named.Problems)}");
		named.Tracks.SelectMany(t => t.Elements).Select(e => e.Id).Should().Equal(["login", "review", "done"]);

		var build = Animate("build", Board);
		Steps(build, "0-1 Todo", "1-2 Write docs", "2-3 Add tests", "3-4 Review", "4-5 Done");
		build.Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["todo", "login", "docs", "tests", "review", "api", "done"]);

		var unknown = Animate("steps:\n  - show: Fix logn", Board).Problems.Single();
		unknown.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		unknown.Suggestion.Should().Be("Fix login");
	}

	[VerifyTest]
	public void MoveSlidesEachCardToTheBottomOfAnotherColumn()
	{
		var animation = Animate("steps:\n  - label: Review picks up the login fix\n    move: { cards: [Fix login], to: Review }\n  - move: { cards: [docs, tests], to: Done }", Board);
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Review picks up the login fix", "1-2 Write docs, Add tests → Done");
		animation.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("login", AnimationProperty.Move), ("docs", AnimationProperty.Move), ("tests", AnimationProperty.Move)]);
		animation.Tracks[0].Keyframes.Select(k => (k.At.TotalSeconds, ((AnimationColumn)k.Value).Column)).Should().Equal([(0d, "todo"), (0.5, "review")]);
		animation.Tracks[0].Keyframes[1].Ease.Should().Be(AnimationEase.EaseInOut);

		var source = Source("steps:\n  - move: { cards: [Fix login], to: Review }\n  - move: { cards: [Fix login], to: Done }", Board);
		var expanded = Mermaid.Default.ExpandAnimation(source);
		expanded.Should().Contain("move:\n        - { at: 0s, value: todo }\n        - { at: 0.5s, value: review, ease: ease-in-out }\n        - { at: 1s, value: review }\n        - { at: 1.5s, value: done, ease: ease-in-out }");
		var reread = Mermaid.Default.Parse(expanded).Animation!;
		reread.Problems.Should().BeEmpty($"{string.Join('\n', reread.Problems)}");
		reread.Tracks.Single().Keyframes.Should().Equal(Mermaid.Default.Parse(source).Animation!.Tracks.Single().Keyframes);
	}

	[VerifyTest]
	public void AMoveToNoColumnOfACardOrOnAnotherTypeIsAProblem()
	{
		var column = Animate("steps:\n  - move: { cards: [Fix login], to: Reveiw }", Board).Problems.Single();
		column.Code.Should().Be(AnimationProblemCode.UnknownTarget);
		column.Message.Should().Be("'Reveiw' names no column of the kanban board: write the id or the label of one of its columns, Todo, Review, Done");
		column.Suggestion.Should().Be("Review");

		var group = Animate("steps:\n  - move: { cards: [Review], to: Done }", Board).Problems.Single();
		group.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);

		var keys = Animate("steps:\n  - move: { card: [Fix login], to: Done }", Board).Problems;
		keys.Select(p => p.Code).Should().Equal([AnimationProblemCode.InvalidValue, AnimationProblemCode.InvalidValue]);
		keys.Select(p => p.Suggestion).Should().Contain("cards");

		var flowchart = Animate("steps:\n  - move: { cards: [A], to: B }", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		flowchart.Message.Should().StartWith("move moves the cards of a kanban board");
	}

	[VerifyTest]
	public void AMovedCardSlidesTheCardsBelowCloseUpTheCountsChangeAndAColumnGrows()
	{
		var animated = Render("animation:\n  steps:\n    - move: { cards: [Fix login, Write docs], to: Review }", Board);
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var layers = animated.Layers.Select(l => l.Id).ToList();
		layers.Should().Contain("review~grow-0");
		layers.Should().Contain("todo~count-0");
		layers.Should().Contain("todo~count-1");
		layers.Should().Contain("done~count-0");
		layers.Should().NotContain("done~count-1");

		// The two cards go under API review in their order, and Add tests closes up to the top of Todo.
		var end = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)));
		var start = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)));
		var (loginX, loginY) = Centre(end, "login");
		var (docsX, docsY) = Centre(end, "docs");
		var (apiX, apiY) = Centre(end, "api");
		var (testsX, testsY) = Centre(end, "tests");
		var (startLoginX, startLoginY) = Centre(start, "login");
		loginX.Should().Be(apiX);
		docsX.Should().Be(apiX);
		loginY.Should().BeGreaterThan(apiY);
		docsY.Should().BeGreaterThan(loginY);
		testsX.Should().Be(startLoginX);
		testsY.Should().Be(startLoginY);
		// Todo keeps one card, Review has three and Done none.
		var texts = Texts(end);
		texts.Should().Contain("1");
		texts.Should().Contain("3");
		texts.Should().Contain("0");
		texts.Should().NotContain("2");

		// Review grows to Todo's height, which the view box holds. With all of Todo it grows past it, and so does the view box.
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(Board, Attributes));
		ViewBox(end)[3].Should().Be(ViewBox(still)[3]);
		var all = Render("animation:\n  steps:\n    - move: { cards: [Fix login, Write docs, Add tests], to: Review }", Board);
		ViewBox(XDocument.Parse(SvgDocuments.Checked(all.FrameAtStep(0))))[3].Should().BeGreaterThan(ViewBox(still)[3]);

		var stylesheet = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed("animation:\n  steps:\n    - move: { cards: [Fix login], to: Review }", Board)));
		stylesheet.Should().Contain("stm-message-grow");
		stylesheet.Should().Contain("stm-message-token");
	}

	[VerifyTest]
	public void AKanbansAutoHighlightsItsBusiestColumn()
	{
		var auto = Animate("preset: auto", Board);
		auto.Problems.Should().BeEmpty($"{string.Join('\n', auto.Problems)}");
		auto.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("todo", AnimationProperty.Scale)]);
		auto.Hold.Should().Be(TimeSpan.Zero);

		var word = Mermaid.Default.Parse($"---\nanimation: auto\n---\n{Board}").Animation!;
		word.Tracks.Select(t => t.Target).Should().Equal(["todo"]);

		Animate("highlights:\n  - biggest", Board).Tracks.Select(t => t.Elements.Single().Id).Should().Equal(["todo"]);
	}

	[VerifyTest]
	public void ExpandGrowsANodesSubtreeLevelByLevel()
	{
		var animation = Animate("steps:\n  - expand: Origins\n  - expand: Research", Ideas);
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		Steps(animation, "0-1 Origins", "1-2 Research");

		// Origins' children in the first half of the step, its grandchild in the second, each edge drawn as its node fades in.
		var shown = animation.Tracks.Where(t => t.Property == AnimationProperty.Opacity).ToList();
		shown.Select(t => (t.Elements.Single().Id, t.Keyframes[0].At.TotalSeconds)).Should().Equal([("2", 0d), ("3", 0d), ("4", 0.5), ("6", 1d)]);
		var drawn = animation.Tracks.Where(t => t.Property == AnimationProperty.Travel).ToList();
		drawn.Select(t => (t.Elements.Single().Id, t.Travel!.Begin.TotalSeconds, t.Travel.Link)).Should().Equal([
			("edge_1_2", 0d, AnimationLinkChange.Draw),
			("edge_1_3", 0d, AnimationLinkChange.Draw),
			("edge_3_4", 0.5, AnimationLinkChange.Draw),
			("edge_5_6", 1d, AnimationLinkChange.Draw),
		]);

		// A node a later step expands shows with its parent, and its subtree waits for its own step.
		var nested = Animate("steps:\n  - expand: Ideas\n  - expand: Origins", Ideas);
		nested.Tracks.Where(t => t.Property == AnimationProperty.Opacity).Select(t => (t.Elements.Single().Id, t.Keyframes[0].At.TotalSeconds))
			.Should().Equal([("1", 0d), ("5", 0d), ("6", 0.5), ("2", 1d), ("3", 1d), ("4", 1.5)]);

		var flowchart = Animate("steps:\n  - expand: A", "flowchart LR\n  A --> B").Problems.Single();
		flowchart.Code.Should().Be(AnimationProblemCode.PropertyNotApplicable);
		flowchart.Message.Should().StartWith("expand grows the subtree");
	}

	[VerifyTest]
	public void ATreeViewsNodesAreNamedByPathOrNameAndExpandRevealsThemHiddenUntilThen()
	{
		var animation = Animate("steps:\n  - expand: src\n  - show: README.md", Files);
		animation.Problems.Should().BeEmpty($"{string.Join('\n', animation.Problems)}");
		animation.Tracks.Select(t => (t.Elements.Single().Id, t.Keyframes[0].At.TotalSeconds)).Should().Equal([("src/app.ts", 0d), ("src/lib", 0d), ("src/lib/util.ts", 0.5), ("README.md", 1d)]);
		Animate("steps:\n  - show: src/lib/util.ts", Files).Tracks.Single().Elements.Single().Id.Should().Be("src/lib/util.ts");

		var animated = Render("animation:\n  steps:\n    - expand: src", Files);
		Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.Zero)))).Should().Equal(["app.ts", "lib", "util.ts"]);
		Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(0.5))))).Should().Equal(["util.ts"]);
		Hidden(XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)))).Should().BeEmpty();
	}

	[VerifyTest]
	public void EachAnimatedGroupOfATreeViewHoldsARow()
	{
		// Chromium draws a group of only a line, between composited groups, half a pixel off and grey.
		var stylesheet = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Framed("animation:\n  steps:\n    - expand: /\n    - focus: src", Files))));
		var groups = stylesheet.Descendants()
			.Where(e => e.Name.LocalName == "g" && ((string?)e.Attribute("class"))?.StartsWith("stm-anim ", StringComparison.Ordinal) == true)
			.ToList();
		groups.Should().HaveCount(6);
		groups.Where(g => !g.Descendants().Any(e => e.Name.LocalName == "text")).Select(g => g.ToString()).Should().BeEmpty();
	}

	[VerifyTest]
	public void AFocusOnATreesNodeKeepsItsSubtreeLit()
	{
		var mindmap = Animate("steps:\n  - focus: Origins", Ideas).Tracks.Single();
		mindmap.Elements.Select(e => e.Id).Should().Equal(["1", "2", "edge_1_2", "3", "edge_1_3", "4", "edge_3_4"]);

		var tree = Animate("tracks:\n  - target: src\n    focus:\n      - { at: 0s, value: on }", Files).Tracks.Single();
		tree.Elements.Select(e => e.Id).Should().Equal(["src", "src/app.ts", "src/lib", "src/lib/util.ts"]);

		// Every element outside the subtree dims, and the subtree keeps its opacity.
		var animated = Render("animation:\n  steps:\n    - focus: lib", Files);
		var frame = XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(0)));
		var dimmed = frame.DescendantNodes().OfType<XText>()
			.Where(t => t.Parent is { Name.LocalName: "text" } && t.Value.Trim().Length > 0)
			.Where(t => t.Ancestors().Any(a => a.Name.LocalName == "g" && (string?)a.Attribute("opacity") == "0.25"))
			.Select(t => t.Value.Trim())
			.ToList();
		dimmed.Should().Equal(["/", "src", "app.ts", "README.md"]);
	}

	[VerifyTest]
	public void AMindmapsAndATreeViewsPointRingsTheRootAndAutoBuildsThem()
	{
		var mindmap = Animate("preset: point", Ideas);
		mindmap.Problems.Should().BeEmpty($"{string.Join('\n', mindmap.Problems)}");
		mindmap.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("0", AnimationProperty.Role), ("0", AnimationProperty.Scale)]);

		var tree = Animate("preset: point", Files);
		tree.Tracks.Select(t => (t.Elements.Single().Id, t.Property)).Should().Equal([("/", AnimationProperty.Role), ("/", AnimationProperty.Scale)]);

		Steps(Animate("auto", Ideas), "0-1 Ideas", "1-2 Origins root>Origins", "2-3 History Origins>History", "3-4 Authors Popularisation>Authors");
		Steps(Animate("build", Ideas), "0-1 Ideas", "1-2 Origins root>Origins", "2-3 History Origins>History", "3-4 Authors Popularisation>Authors");
	}

	[VerifyTest]
	public void BuildOnAMindmapShowsEachLevelAsTheEdgesIntoItDraw()
	{
		const string grown = $"{Ideas}\n      Automatic creation";
		const string written = """
			animation:
			  steps:
			    - show: [Ideas]
			    - show: [Origins, Research]
			      draw: [Ideas -> Origins, Ideas -> Research]
			    - show: [History, Popularisation, Effects, Automatic creation]
			      draw: [Origins -> History, Origins -> Popularisation, Research -> Effects, Research -> Automatic creation]
			    - show: [Authors]
			      draw: Popularisation -> Authors
			""";
		var build = Mermaid.Default.ExpandAnimation(Framed("animation: build", grown));
		build.Should().Be(Mermaid.Default.ExpandAnimation(Framed(written, grown)));
		build.Should().Contain("travel:");

		var levels = Animate("build", grown);
		levels.Problems.Should().BeEmpty($"{string.Join('\n', levels.Problems)}");
		levels.Tracks.Where(t => t.Property == AnimationProperty.Travel).Select(t => (t.Elements.Single().Id, t.Travel!.Link)).Should().Equal([
			("edge_0_1", AnimationLinkChange.Draw),
			("edge_0_5", AnimationLinkChange.Draw),
			("edge_1_2", AnimationLinkChange.Draw),
			("edge_1_3", AnimationLinkChange.Draw),
			("edge_5_6", AnimationLinkChange.Draw),
			("edge_5_7", AnimationLinkChange.Draw),
			("edge_3_4", AnimationLinkChange.Draw),
		]);

		var from = Mermaid.Default.ExpandAnimation(Framed("animation:\n  preset: build\n  from: Origins", grown));
		from.Should().Be(Mermaid.Default.ExpandAnimation(Framed("animation:\n  steps:\n    - show: [Origins]\n    - show: [History, Popularisation]\n      draw: [Origins -> History, Origins -> Popularisation]\n    - show: [Authors]\n      draw: Popularisation -> Authors", grown)));
	}

	[VerifyTest]
	public void BuildOnATreeViewFadesEachLevelsRowsIn()
	{
		var build = Mermaid.Default.ExpandAnimation(Framed("animation: build", Files));
		build.Should().Be(Mermaid.Default.ExpandAnimation(Framed("animation:\n  steps:\n    - show: [\"/\"]\n    - show: [src, README.md]\n    - show: [src/app.ts, src/lib]\n    - show: [src/lib/util.ts]", Files)));
		build.Should().NotContain("travel:");
	}

	[VerifyTest]
	[Row(Kanban)]
	[Row(Mindmap)]
	[Row(TreeView)]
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
				// A mindmap's edges draw, and a drawing is a layer of its own over its edge that the still does not have.
				static bool Drawing(string element) => element.Contains("class=\"stm-message stm-message-draw\"", StringComparison.Ordinal);
				var still = Mermaid.Default.RenderSvg(source, Attributes);
				var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(AnimatedSvgTests.ElementsInOrder).Where(e => !Drawing(e)).ToList();
				stacked.Should().Equal(AnimatedSvgTests.ElementsInOrder(still), block);
				var final = AnimatedSvgTests.ElementsInOrder(animated.FrameAt(animated.Animation!.Duration));
				final.Where(e => !Drawing(e)).Should().Equal(AnimatedSvgTests.ElementsInOrder(still), block);
				if (!final.Any(Drawing))
				{
					animated.FrameAt(animated.Animation!.Duration).Should().Be(still, block);
				}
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

	[VerifyTest]
	[Row(Kanban)]
	[Row(Mindmap)]
	[Row(TreeView)]
	public void AStillDiagramDrawsWhatItDrewBefore(string corpusCase)
	{
		var source = Corpus(corpusCase);
		var plain = Mermaid.Default.RenderSvg(source);
		plain.Should().NotContain("stm-anim");
		Mermaid.Default.RenderSvg(source, Attributes).Should().NotContain("stm-");
	}

	private static string[] Blocks(string corpusCase) => corpusCase switch
	{
		Kanban => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - move: { cards: [Design grammar], to: Done }\n      mark: { Design grammar: ok }\n    - move: { cards: [docs, id6], to: id9 }\n      callout: { at: id9, text: ready }"],
		Mindmap => ["animation: auto", "animation: build", "animation: tour", "animation: walk", "animation:\n  steps:\n    - expand: Origins\n    - expand: Research\n      focus: Research\n      badge: { at: Uses, text: three }"],
		_ => ["animation: auto", "animation: build", "animation: tour", "animation:\n  steps:\n    - expand: src\n      mark: { index.ts: ok }\n    - focus: src\n      callout: { at: README.md, text: read me }"],
	};

	private static AnimatedSvg Render(string block, string source) =>
		NotNull(Mermaid.Default.Render(Framed(block, source), Attributes).Animation);

	/// <summary>
	/// A source with the block in its front matter, from a corpus case or a source of its own. A case with front matter
	/// of its own takes the block at its top.
	/// </summary>
	private static string Framed(string block, string source)
	{
		var body = source.Contains('\n', StringComparison.Ordinal) ? source : Corpus(source);
		return body.StartsWith("---\n", StringComparison.Ordinal) ? $"---\n{block}\n{body[4..]}" : $"---\n{block}\n---\n{body}";
	}

	private static string Corpus(string corpusCase) =>
		File.ReadAllText(Path.Combine(Repository.Resolve("corpus"), corpusCase + ".mmd")).Replace("\r\n", "\n", StringComparison.Ordinal);

	/// <summary>
	/// The centre of the rect of the card with the id, in the root's coordinates: its group's translate and the translate
	/// FrameAt wraps it in.
	/// </summary>
	private static (double X, double Y) Centre(XDocument frame, string id)
	{
		var card = frame.Descendants().First(e => e.Name.LocalName == "g" && ((string?)e.Attribute("id"))?.EndsWith("-" + id, StringComparison.Ordinal) == true);
		var (x, y) = (0.0, 0.0);
		foreach (var group in card.AncestorsAndSelf().Where(a => a.Name.LocalName == "g"))
		{
			if ((string?)group.Attribute("transform") is { } transform && transform.StartsWith("translate(", StringComparison.Ordinal))
			{
				var numbers = transform["translate(".Length..^1].Split([',', ' '], StringSplitOptions.RemoveEmptyEntries);
				x += double.Parse(numbers[0], System.Globalization.CultureInfo.InvariantCulture);
				y += numbers.Length > 1 ? double.Parse(numbers[1], System.Globalization.CultureInfo.InvariantCulture) : 0;
			}
		}

		return (Math.Round(x, 2), Math.Round(y, 2));
	}

	private static double[] ViewBox(XDocument svg) =>
		[.. ((string)svg.Root!.Attribute("viewBox")!).Split(' ').Select(v => double.Parse(v, System.Globalization.CultureInfo.InvariantCulture))];

	/// <summary>The texts of a frame outside a group of opacity 0, in document order.</summary>
	private static List<string> Texts(XDocument frame) => [.. frame.DescendantNodes().OfType<XText>()
		.Where(t => t.Parent is { Name.LocalName: not ("style" or "title" or "desc" or "metadata") })
		.Where(t => t.Value.Trim().Length > 0)
		.Where(t => !t.Ancestors().Any(a => a.Name.LocalName == "g" && (string?)a.Attribute("opacity") == "0"))
		.Select(t => t.Value.Trim())];

	/// <summary>The texts of a frame inside a group of opacity 0, in document order.</summary>
	private static List<string> Hidden(XDocument frame) => [.. frame.DescendantNodes().OfType<XText>()
		.Where(t => t.Parent is { Name.LocalName: not ("style" or "title" or "desc" or "metadata") })
		.Where(t => t.Value.Trim().Length > 0)
		.Where(t => t.Ancestors().Any(a => a.Name.LocalName == "g" && (string?)a.Attribute("opacity") == "0"))
		.Select(t => t.Value.Trim())];
}
