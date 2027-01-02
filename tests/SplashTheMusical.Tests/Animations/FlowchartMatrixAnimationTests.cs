using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of a flowchart with <c>%% @view matrix</c>, where a node is its two names and an edge is its cell.
/// </summary>
public class FlowchartMatrixAnimationTests
{
	private const string View = "%% @view matrix\n";

	/// <summary>Web has two edges to Orders in one cell, and Stock and Report point at each other with one edge.</summary>
	private const string Shop = """
		flowchart LR
		    subgraph shop [Shop]
		        Web[Web shop] e1@-->|orders| Orders
		        Orders e2@--> Stock
		    end
		    Stock e3@<--> Report
		    Web e4@--> Orders
		    Orders e5@--> Mail
		""";

	private const string NoLine = "a matrix draws an edge as a cell, with no line for a dot, a token or dashes to run along, so each of them highlights the cell there";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	[VerifyTest]
	[Row("auto")]
	[Row("walk")]
	[Row("build")]
	[Row("tour")]
	[Row("flow")]
	public void EachPresetPlaysItsStepsInBothOutputs(string preset)
	{
		var source = $"---\nanimation: {preset}\n---\n";
		var animated = NotNull(Mermaid.Default.Render(source + View + Shop, Attributes).Animation);

		SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		animated.Animation.Steps.Should().Equal(NotNull(Mermaid.Default.Render(source + Shop, Attributes).Animation).Animation!.Steps);
		var sheet = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source + View + Shop));
		sheet.Should().Contain("@keyframes");
		sheet.Should().Contain("stm-matrix-cell");
		Shown(XDocument.Parse(animated.FrameAt(animated.Animation.Duration))).Should().Equal(Shown(XDocument.Parse(Mermaid.Default.RenderSvg(View + Shop, Attributes))));
	}

	[VerifyTest]
	public void ANodeShowsWithBothOfItsNamesAndItsCounts()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [Orders]\n    - show: [Web, Stock, Report, Mail, shop]");

		Shown(Frame(animated, 0)).Where(t => t != "1" && t != "orders").Should().Equal(
			["Orders", "Orders", "2", "Points at", "Pointed at by", "The row points at the column", "Points back, which closes a cycle", "Web shop → Orders"]);
		Shown(Frame(animated, 1)).Count(t => t is "Orders" or "Web shop" or "Stock" or "Report" or "Mail").Should().Be(10);
	}

	[VerifyTest]
	public void AnEdgeShowsItsCell()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [e2]\n    - show: [e3]");

		Cells(Frame(animated, 0)).Should().Equal(["e1", "e4", "e2", "e5"]);
		Cells(Frame(animated, 1)).Should().Equal(["e1", "e4", "e2", "e5", "e3", "e3"]);
	}

	/// <summary>The texts under the matrix stay, and the marks in it show with the name, the title or the cell they are about.</summary>
	[VerifyTest]
	public void AMarkOfANoteShowsWithItsPart()
	{
		const string Noted = """
			flowchart LR
			    %% @note The only shop.
			    subgraph shop [Shop]
			        %% @note Open all night.
			        Web
			        Orders
			    end
			    %% @note Once an hour.
			    Web e1@--> Orders
			""";
		const string Block = "---\nanimation:\n  steps:\n    - show: [Web]\n    - show: [Orders, e1]\n    - show: [shop]\n---\n";
		var animated = NotNull(Mermaid.Default.Render(Block + View + Noted, Attributes).Animation);

		Marks(Frame(animated, 0)).Should().Equal(["2", "1", "2", "3"]);
		Marks(Frame(animated, 1)).Should().Equal(["3", "2", "1", "2", "3"]);
		Marks(Frame(animated, 2)).Should().Equal(["3", "1", "2", "1", "2", "3"]);
	}

	/// <summary>The cell of two edges is drawn for each, so it is there while one of them is.</summary>
	[VerifyTest]
	public void ACellOfTwoEdgesPlaysEach()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [e1]\n    - show: [e4]");

		Cells(XDocument.Parse(animated.FrameAt(TimeSpan.Zero))).Should().Equal(["e2", "e5", "e3", "e3"]);
		Cells(Frame(animated, 0)).Should().Equal(["e1", "e2", "e5", "e3", "e3"]);
		Cells(Frame(animated, 1)).Should().Equal(["e1", "e4", "e2", "e5", "e3", "e3"]);

		// A matrix that plays nothing has the cell once.
		Cells(XDocument.Parse(Mermaid.Default.RenderSvg(View + Shop))).Should().Equal(["e1", "e2", "e5", "e3", "e3"]);
	}

	[VerifyTest]
	[Row("travel: Web -> Orders", 2)]
	[Row("travel: { route: Orders -> Stock, token: basket }", 1)]
	[Row("travel: Stock -> Report", 2)]
	[Row("flow: Orders -> Stock", 1)]
	[Row("stream: Orders -> Stock", 1)]
	[Row("highlight: Orders -> Stock", 1)]
	public void WhatRunsAlongAnEdgeHighlightsItsCells(string action, int trails)
	{
		var animated = Animate($"animation:\n  steps:\n    - {action}");

		animated.Layers.Count(l => l.Id.Contains("~trail-", StringComparison.Ordinal)).Should().Be(trails);
		animated.Layers.Where(l => l.Id.Contains("~token-", StringComparison.Ordinal) || l.Id.Contains("~stream-", StringComparison.Ordinal)).Should().BeEmpty();
		animated.Manifest!.Should().NotContain("\"dot\"");
		var step = animated.Animation!.Steps[0];
		var lit = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(step.Begin + ((step.End - step.Begin) * 0.95))));
		lit.Descendants().Count(e => (string?)e.Attribute("stroke-opacity") == "0.6" && Shows(e)).Should().Be(trails);

		var sheet = Mermaid.Default.RenderSvg($"---\nanimation:\n  steps:\n    - {action}\n---\n{View}{Shop}");
		sheet.Should().NotContain("offset-path");
		XDocument.Parse(sheet).Descendants().Count(e => (string?)e.Attribute("stroke-opacity") == "0.6").Should().Be(trails);
	}

	[VerifyTest]
	public void AHighlightIsTheOutlineOfTheCellAndTakesTheRoleOfWhatItStandsFor()
	{
		var animated = Animate("animation:\n  steps:\n    - travel: { route: Orders -> Stock, token: late, as: fail }");

		var trail = XDocument.Parse(Layer(animated, "e2~trail-0").Svg).Descendants().Single(e => e.Name.LocalName == "path");
		var ring = XDocument.Parse(Layer(Animate("animation:\n  steps:\n    - highlight: Web\n    - mark: { Mail: fail }"), "Mail~mark-0").Svg).Descendants().First(e => e.Name.LocalName == "rect");
		((string?)trail.Attribute("stroke")).Should().Be((string?)ring.Attribute("stroke"));

		var cell = Frame(animated, 0).Descendants().Single(e => IsCell(e) && (string?)e.Attribute("data-id") == "e2");
		((string)trail.Attribute("d")!).Should().StartWith(string.Create(CultureInfo.InvariantCulture, $"M{Number(cell, "x") - 1.5},"));
	}

	[VerifyTest]
	[Row("animation: walk", "2:12")]
	[Row("animation: flow", "2:12")]
	[Row("animation:\n  steps:\n    - show: [Web]\n    - travel: Web -> Orders\n    - travel: Orders -> Mail", "5:15")]
	[Row("animation:\n  duration: 1s\n  tracks:\n    - target: e2\n      dash: [{ at: 0s, value: { pattern: [9, 5], offset: 0 } }, { at: 1s, value: { pattern: [9, 5], offset: -14 } }]", "5:7")]
	[Row("animation:\n  duration: 1s\n  tracks:\n    - target: e2\n      travel: { begin: 0s, dur: 1s, dot: true }", "5:7")]
	public void TheCheckSaysOnceThatARunIsAHighlight(string block, string place)
	{
		Problems(block, View).Should().Equal([$"{place} STM-A006 Warning {NoLine}"]);
		Problems(block, "").Should().BeEmpty();
	}

	[VerifyTest]
	[Row("animation: auto")]
	[Row("animation: true")]
	[Row("animation: build")]
	[Row("animation: tour")]
	[Row("animation:\n  steps:\n    - highlight: [Web, Orders -> Mail]\n    - draw: Orders -> Stock\n    - mark: { Orders -> Mail: ok }")]
	public void WhatAMatrixPlaysAsItIsGivesNoWarning(string block) => Problems(block, View).Should().BeEmpty();

	[VerifyTest]
	public void AFlowchartThatIsNotDrawnAsAMatrixGivesNoWarning()
	{
		var chain = "flowchart LR\n" + string.Concat(Enumerable.Range(1, 60).Select(i => $"N{i} --> N{i + 1}\n"));
		var document = Mermaid.Default.Parse($"---\nanimation: walk\n---\n{View}{chain}");
		document.Animation!.Problems.Should().BeEmpty();

		var lanes = Mermaid.Default.Parse($"---\nanimation: walk\n---\n{View}swimlane-beta LR\nsubgraph one\nA --> B\nend\n");
		lanes.Animation!.Problems.Should().BeEmpty();
	}

	[VerifyTest]
	public void AMarkRingsBothNamesAndOneOfThemHasTheGlyph()
	{
		var animated = Animate("animation:\n  steps:\n    - highlight: Web\n    - mark: { Orders: fail }");

		var mark = animated.Layers.Where(l => l.Id == "Orders~mark-0").SelectMany(l => XDocument.Parse(l.Svg).Descendants()).ToList();
		var rings = mark.Where(e => e.Name.LocalName == "rect").ToList();
		rings.Should().HaveCount(2);
		mark.Count(e => (string?)e.Attribute("class") == "stm-state-glyph").Should().Be(1);
		Number(rings[0], "width").Should().BeGreaterThan(Number(rings[0], "height"));
		Number(rings[1], "height").Should().BeGreaterThan(Number(rings[1], "width"));
	}

	[VerifyTest]
	public void TheBadgeTheCountTheReplicasAndTheMeterStandAfterTheRowOnOneLine()
	{
		var animated = Animate("animation:\n  steps:\n    - badge: { at: Orders, text: late, as: warn }\n      count: { at: Orders, from: 1, to: 20, unit: ms }\n      fill: { at: Orders, value: 3/8 }\n      scale: { Orders: 3 }");

		var frame = Frame(animated, 0);
		var counts = frame.Descendants().Where(e => (string?)e.Attribute("class") == "stm-matrix-count").Max(e => Number(e, "x"));
		var pills = frame.Descendants().Where(e => Shows(e) && e.Ancestors().Any(a => ((string?)a.Attribute("class"))?.StartsWith("stm-state ", StringComparison.Ordinal) ?? false)).Select(e => (string?)e.Attribute("transform")).OfType<string>()
			.Where(t => t.StartsWith("translate(", StringComparison.Ordinal) && !t.Contains("rotate", StringComparison.Ordinal) && !t.Contains("scale", StringComparison.Ordinal))
			.Select(t => t["translate(".Length..^1].Split(',').Select(n => double.Parse(n, CultureInfo.InvariantCulture)).ToArray())
			.ToList();
		pills.Min(p => p[0]).Should().BeGreaterThan(counts);
		pills.Should().HaveCount(3);
		pills.Select(p => p[1]).Distinct().Should().HaveCount(1);
		pills.Select(p => p[0]).Should().Equal(pills.Select(p => p[0]).Order());
		var slots = animated.Layers.Where(l => l.Id.StartsWith("Orders~", StringComparison.Ordinal)).SelectMany(l => XDocument.Parse(l.Svg).Descendants())
			.Where(e => e.Name.LocalName == "rect" && (string?)e.Attribute("height") == "6").ToList();
		slots.Min(s => Number(s, "x")).Should().BeGreaterThan(pills[^1][0]);
		animated.Layers.Where(l => l.Id.Contains("~replica-", StringComparison.Ordinal)).Should().BeEmpty();

		// The root grows to what stands after the rows.
		var view = ((string)frame.Root!.Attribute("viewBox")!).Split(' ').Select(n => double.Parse(n, CultureInfo.InvariantCulture)).ToArray();
		slots.Max(s => Number(s, "x") + Number(s, "width")).Should().BeLessThan(view[0] + view[2]);
	}

	[VerifyTest]
	public void TracksOfANodePlayOnBothNames()
	{
		var animated = Animate("animation:\n  duration: 1s\n  tracks:\n    - target: Mail\n      scale: [{ at: 0s, value: 1 }, { at: 1s, value: 1.5 }]\n    - target: Mail\n      fill: [{ at: 0s, value: \"#00ff00\" }, { at: 1s, value: \"#00ff00\" }]\n    - target: Mail\n      translate: [{ at: 0s, value: [0, 0] }, { at: 1s, value: [3, 0] }]");

		var end = XDocument.Parse(animated.FrameAt(TimeSpan.FromSeconds(1)));
		end.Descendants().Count(e => (string?)e.Attribute("fill") == "#00ff00").Should().Be(2);
		Layer(animated, "Mail").Svg.Should().Contain("stm-matrix-name");
		Layer(animated, "Mail~column").Svg.Should().Contain("stm-matrix-column");
		animated.Layers.Select(l => l.Id).Should().NotContain("Mail~texts");
	}

	[VerifyTest]
	public void TracksOfAnEdgePaintTheOutlineOfItsCell()
	{
		var animated = Animate("animation:\n  duration: 1s\n  tracks:\n    - target: e2\n      stroke: [{ at: 0s, value: \"#00ff00\" }, { at: 1s, value: \"#00ff00\" }]\n    - target: shop\n      fill: [{ at: 0s, value: \"#0000ff\" }, { at: 1s, value: \"#0000ff\" }]\n    - target: shop\n      scale: [{ at: 0s, value: 1 }, { at: 1s, value: 1.06 }]");

		var frame = Frame(animated, 0);
		frame.Descendants().Single(e => (string?)e.Attribute("stroke") == "#00ff00").Name.LocalName.Should().Be("path");
		((string?)frame.Descendants().Single(e => (string?)e.Attribute("fill") == "#0000ff").Attribute("class")).Should().Be("stm-matrix-bar");
	}

	/// <summary>mermaid.js's own <c>step</c> plays in both outputs of a matrix, and its dashes, which have no step, do not.</summary>
	[VerifyTest]
	public void TheStepsOfMermaidsEdgesPlay()
	{
		const string Steps = $"{View}flowchart LR\n  A e1@--> B\n  B e2@--> C\n  e1@{{ step: 1 }}\n  e2@{{ step: 2 }}\n";
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var rendered = Mermaid.Default.Render(Steps, new RenderOptions { Output = output });
			var animated = NotNull(rendered.Animation);
			animated.Animation!.Steps.Select(s => s.Label).Should().Equal(["A → B", "B → C"]);
			animated.Layers.Select(l => l.Id).Where(id => id.Contains("~trail", StringComparison.Ordinal)).Should().Equal(["e1~trail-0", "e2~trail-0"]);
			rendered.Svg.Contains("stm-anim-", StringComparison.Ordinal).Should().Be(output == SvgOutput.Stylesheet);
			rendered.Svg.Should().Be(Mermaid.Default.RenderSvg(Steps, new RenderOptions { Output = output }));
		}

		Mermaid.Default.RenderSvg(Steps, new RenderOptions { Animation = AnimationOptions.Default with { Enabled = false } }).Should().NotContain("stm-anim-");
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesTheFlowchart()
	{
		const string Block = "---\nanimation: walk\n---\n";
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var options = new RenderOptions { Look = "mermaid", Output = output };
			Mermaid.Default.RenderSvg(Block + View + Shop, options).Should().Be(Mermaid.Default.RenderSvg(Block + Shop, options));
			var (matrix, flowchart) = (NotNull(Mermaid.Default.Render(Block + View + Shop, options).Animation), NotNull(Mermaid.Default.Render(Block + Shop, options).Animation));
			matrix.Manifest.Should().Be(flowchart.Manifest);
		}
	}

	/// <summary>A source that picks a look which draws the flowchart has links with a line, so the check has nothing to say.</summary>
	[VerifyTest]
	public void ASourceThatPicksTheLookMermaidGivesNoWarning()
	{
		Problems("animation: walk", "%% @look mermaid\n" + View).Should().BeEmpty();
		Problems("animation: walk", View + "%% @look mermaid\n").Should().BeEmpty();
		Problems("animation: walk", "%% @look calm\n" + View).Should().HaveCount(1);

		// The instance's look counts where the source picks none or may not.
		const string Source = $"---\nanimation: walk\n---\n{View}{Shop}";
		new Mermaid(new MermaidOptions { Look = "mermaid" }).Parse(Source).Animation!.Problems.Should().BeEmpty();
		new Mermaid(new MermaidOptions { LockLook = true }).Parse(Source.Replace(View, "%% @look mermaid\n" + View)).Animation!.Problems.Should().HaveCount(1);
	}

	/// <summary>A subgraph whose cells end at the right edge, beside 20 other nodes.</summary>
	private static string Wide(string block) =>
		$"---\n{block}\n---\n{View}flowchart LR\n{string.Concat(Enumerable.Range(1, 19).Select(i => $"P{i} --> P{i + 1}\n"))}P20 --> C1\nsubgraph Base\nC1 --> C2 --> C3 --> C4\nend\n";

	[VerifyTest]
	public void AHighlightedSubgraphStaysOnItsCellsAndItsOutlineGrows()
	{
		var source = Wide("animation:\n  steps:\n    - highlight: Base\n    - highlight: P1");
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);
		var still = XDocument.Parse(Mermaid.Default.RenderSvg(Wide("animation:\n  steps:\n    - show: P1"), Attributes));
		var (frame, after) = (Frame(animated, 0), Frame(animated, 1));
		foreach (var part in new[] { "stm-matrix-bar", "stm-matrix-block", "stm-matrix-guide", "stm-matrix-title" })
		{
			var element = Part(frame, part);
			Transforms(element).Should().BeEmpty(part);
			Places(element).Should().Equal(Places(Part(still, part)));
		}

		// The line is over the block's, which stands around the four columns of 28 wide cells.
		var (outline, block) = (Part(frame, "stm-matrix-outline"), Part(frame, "stm-matrix-block"));
		Transforms(outline).Should().BeEmpty();
		var (x, y, size) = (Number(block, "x"), Number(block, "y"), Number(block, "width"));
		((string?)outline.Attribute("d")).Should().Be(string.Create(CultureInfo.InvariantCulture, $"M{x},{y}L{x + size},{y}L{x + size},{y + size}L{x},{y + size}Z"));
		Number(outline, "stroke-width").Should().Be(2.45);
		Number(Part(after, "stm-matrix-outline"), "stroke-width").Should().Be(1.25);

		Mermaid.Default.RenderSvg(source).Should().Contain("stm-matrix-outline");
	}

	[VerifyTest]
	public void TheOutlinesOfAPartedSubgraphGrowAsOne()
	{
		const string Source = $"---\nanimation:\n  steps:\n    - highlight: outer\n---\n{View}flowchart LR\nsubgraph outer\nA\nC\nend\nA --> B --> C\n";
		var frame = Frame(NotNull(Mermaid.Default.Render(Source, Attributes).Animation), 0);

		frame.Descendants().Count(e => (string?)e.Attribute("class") == "stm-matrix-block").Should().Be(2);
		((string)Part(frame, "stm-matrix-outline").Attribute("d")!).Count(c => c == 'M').Should().Be(2);
		Number(Part(frame, "stm-matrix-outline"), "stroke-width").Should().Be(2.45);
	}

	/// <summary>A subgraph that an edge ends at has a row of its own, whose name stands in the band and over a column.</summary>
	[VerifyTest]
	public void TheRowOfAHighlightedSubgraphStaysAndItsColumnNamePulses()
	{
		const string Source = $"---\nanimation:\n  steps:\n    - highlight: outer\n    - hide: outer\n---\n{View}flowchart LR\nsubgraph outer\nA --> C\nend\nB --> outer\n";
		var animated = NotNull(Mermaid.Default.Render(Source, Attributes).Animation);
		var (frame, hidden) = (Frame(animated, 0), Frame(animated, 1));
		var names = frame.Descendants().Where(e => e.Name.LocalName == "text" && e.Value == "outer").ToList();

		names.Should().HaveCount(2);
		Transforms(names[0]).Should().BeEmpty();
		Transforms(names[1]).Count(t => t.Contains("scale", StringComparison.Ordinal)).Should().Be(1);
		Number(Part(frame, "stm-matrix-outline"), "stroke-width").Should().Be(2.45);
		foreach (var part in new[] { "stm-matrix-bar", "stm-matrix-block", "stm-matrix-guide", "stm-matrix-outline" })
		{
			Shows(Part(frame, part)).Should().BeTrue(part);
			Shows(Part(hidden, part)).Should().BeFalse(part);
		}

		hidden.Descendants().Count(e => e.Name.LocalName == "text" && e.Value == "outer" && Shows(e)).Should().Be(0);
	}

	[VerifyTest]
	public void AMatrixWhoseSubgraphNothingScalesHasNoSecondOutline()
	{
		Animate("animation:\n  steps:\n    - highlight: Web").FrameAtStep(0).Should().NotContain("stm-matrix-outline");
		Mermaid.Default.RenderSvg(View + Shop).Should().NotContain("stm-matrix-outline");
	}

	private static XElement Part(XDocument frame, string name) => frame.Descendants().First(e => (string?)e.Attribute("class") == name);

	private static List<string> Transforms(XElement element) => [.. element.AncestorsAndSelf().Select(e => (string?)e.Attribute("transform")).OfType<string>()];

	private static List<string?> Places(XElement element) => [.. new[] { "x", "y", "width", "height", "d", "stroke-width" }.Select(n => (string?)element.Attribute(n))];

	private static List<string> Problems(string block, string view) =>
		[.. Mermaid.Default.Parse($"---\n{block}\n---\n{view}{Shop}").Animation!.Problems.Select(p => $"{p.Line}:{p.Column} {p.CodeName} {p.Severity} {p.Message}")];

	private static AnimatedSvg Animate(string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{View}{Shop}", Attributes).Animation);

	private static AnimatedLayer Layer(AnimatedSvg animated, string id) =>
		animated.Layers.FirstOrDefault(l => l.Id == id) ?? throw new InvalidOperationException($"No layer {id} in {string.Join(", ", animated.Layers.Select(l => l.Id))}");

	private static XDocument Frame(AnimatedSvg animated, int step) => XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(step)));

	private static double Number(XElement element, string name) => double.Parse((string)element.Attribute(name)!, CultureInfo.InvariantCulture);

	private static bool Shows(XElement element) => element.AncestorsAndSelf().All(a => (string?)a.Attribute("opacity") != "0");

	private static bool IsCell(XElement element) => ((string?)element.Attribute("class"))?.StartsWith("stm-matrix-cell", StringComparison.Ordinal) ?? false;

	private static List<string> Marks(XDocument frame) =>
		[.. frame.Descendants().Where(e => (string?)e.Attribute("class") == "stm-mark" && Shows(e)).Select(e => e.Value)];

	private static List<string?> Cells(XDocument frame) => [.. frame.Descendants().Where(e => IsCell(e) && e.Attribute("data-id") is not null && Shows(e)).Select(e => (string?)e.Attribute("data-id"))];

	/// <summary>The texts that show, without the numbers in the cells, which each edge of a cell draws.</summary>
	private static List<string> Shown(XDocument frame) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName is "text" && e.Value.Length > 0 && Shows(e) && e.Ancestors().All(a => (string?)a.Attribute("class") != "stm-mark")).Select(e => e.Value)];
}
