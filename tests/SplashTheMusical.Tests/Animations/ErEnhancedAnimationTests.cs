using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Tests.Sql;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of an ER diagram in the enhanced layout, where a relationship travels on its own line, a table is its card
/// with its rows and a <c>subgraph</c> is its area with its title, in the stylesheet, the layers and the manifest.
/// </summary>
public class ErEnhancedAnimationTests
{
	private const string Shop = """
		%% @group People: CUSTOMER, CLERK
		erDiagram
		    CUSTOMER {
		        int id PK
		        string name
		    }
		    subgraph sales [Sales]
		        %% @about One purchase.
		        %% @rows 8.4M
		        ORDER {
		            int id PK
		            int customer_id FK
		        }
		        LINE_ITEM {
		            int order_id PK, FK
		            int quantity
		        }
		    end
		    %% @note A customer may have no order yet. The shop then keeps the address for one year, sends one letter in that year, and removes the address and the name after it, as the law says.
		    CUSTOMER ||--o{ ORDER : places
		    ORDER ||--|{ LINE_ITEM : ""
		    CLERK |o..o{ CLERK : trains
		    CLERK ||--o{ ORDER : packs
		""";

	private static readonly string[] Routes = ["CUSTOMER -> ORDER", "ORDER -> LINE_ITEM", "CLERK -> CLERK", "CLERK -> ORDER"];

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	/// <summary>The diagram at rest, which says where each line, card and text stands.</summary>
	private static readonly ErPicture Still = new(Mermaid.Default.RenderSvg(Shop, Attributes));

	[VerifyTest]
	public void EachDotTravelsOnTheLineOfItsOwnRelationship()
	{
		Still.Lines.Should().HaveCount(Routes.Length);
		for (var i = 0; i < Routes.Length; i++)
		{
			var block = $"animation:\n  steps:\n    - travel: {Routes[i]}";
			var animated = Animate(block);
			foreach (var at in new[] { 0.1, 0.35, 0.5, 0.8 })
			{
				var dot = Dots(Parsed(animated.FrameAt(TimeSpan.FromSeconds(at)))).Single();
				Distance(Still.Lines[i], dot.X, dot.Y).Should().BeLessThan(3, $"{Routes[i]} at {at} s");
			}

			// The stylesheet's dot follows the line that is drawn, and so does the manifest's.
			var line = LineOf(i);
			var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($"---\n{block}\n---\n{Shop}"));
			svg.Should().Contain($"offset-path:path(\"{line}\")", Routes[i]);
			animated.Manifest!.Should().Contain($"\"{line}\"", Routes[i]);
		}
	}

	[VerifyTest]
	public void ATravelAgainstARelationshipRunsBackOnItsLine()
	{
		var animated = Animate("animation:\n  steps:\n    - travel: ORDER -> CUSTOMER");
		var line = Still.Lines[0];

		double FromStart(double seconds)
		{
			var dot = Dots(Parsed(animated.FrameAt(TimeSpan.FromSeconds(seconds)))).Single();
			return Math.Abs(dot.X - line.Start.X) + Math.Abs(dot.Y - line.Start.Y);
		}

		FromStart(0.9).Should().BeLessThan(FromStart(0.1));
	}

	[VerifyTest]
	[Row("auto")]
	[Row("build")]
	[Row("walk")]
	[Row("flow")]
	[Row("tour")]
	public void EachPresetPlaysInBothOutputs(string preset)
	{
		var source = $"---\nanimation: {preset}\n---\n{Shop}";
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

		SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
		svg.Should().Contain("stm-er-card");
		svg.Should().Contain("class=\"stm-anim stm-anim-");
	}

	[VerifyTest]
	public void TheLayersOfABuildStackToTheStill()
	{
		const string Source = $"---\nanimation: build\n---\n{Shop}";
		var animated = NotNull(Mermaid.Default.Render(Source, Attributes).Animation);

		// A group of the still that holds only layers is in the base with nothing in it.
		static IEnumerable<string> Shapes(string svg) => AnimatedSvgTests.ElementsInOrder(svg).Where(e => !e.StartsWith("g", StringComparison.Ordinal) && !e.StartsWith("<g", StringComparison.Ordinal));
		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(Shapes).ToList();
		var still = Mermaid.Default.RenderSvg(Source, Attributes);
		stacked.Should().Equal(Shapes(still).ToList());
		animated.FrameAt(animated.Animation!.Duration).Should().Be(still);
	}

	[VerifyTest]
	public void EachPartShowsWithItsElementAndTheAreaOfACommentStays()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [CUSTOMER]\n    - show: [sales, ORDER]\n    - show: [CUSTOMER -> ORDER]");

		var first = Frame(animated, 0);
		Shown(first, "stm-er-name").Should().Equal(["CUSTOMER", "LINE_ITEM", "CLERK"], "the two that no step names are there from the start");
		Shown(first, "stm-er-group-title").Should().Equal(["People"]);
		Shown(first, "stm-er-about").Should().BeEmpty();
		Shown(first, "stm-er-label").Should().NotContain("places");
		VisibleShapes(first, "stm-er-area").Should().Be(1);

		var second = Frame(animated, 1);
		Shown(second, "stm-er-name").Should().Contain("ORDER");
		Shown(second, "stm-er-about").Should().Equal(["One purchase."]);
		Shown(second, "stm-er-column").Should().Contain("customer_id");
		Shown(second, "stm-er-group-title").Order(StringComparer.Ordinal).ToList().Should().Equal(["People", "Sales"]);
		VisibleShapes(second, "stm-er-area").Should().Be(2);
		VisibleShapes(second, "stm-er-line").Should().Be(VisibleShapes(Still.Root.Document!, "stm-er-line") - 1);
		Numbers(second).Should().Be(1, "the number on the line is not there, and the one under the picture is");

		var third = Frame(animated, 2);
		Shown(third, "stm-er-label").Should().Contain("places");
		VisibleShapes(third, "stm-er-line").Should().Be(VisibleShapes(Still.Root.Document!, "stm-er-line"));
		Numbers(third).Should().Be(2);
	}

	[VerifyTest]
	[Row("sales")]
	[Row("Sales")]
	public void ASubgraphIsFoundBesideAGroupOfItsName(string target)
	{
		var source = Shop.Replace("@group People:", "@group sales:", StringComparison.Ordinal);
		var still = new ErPicture(Mermaid.Default.RenderSvg(source, Attributes));
		var area = still.Groups.Single(g => g.Holds(still["ORDER"].Box));
		var animated = NotNull(Mermaid.Default.Render($"---\nanimation:\n  tracks:\n    - target: {target}\n      fill:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}\n---\n{source}", Attributes).Animation);

		var painted = Parsed(animated.FrameAt(TimeSpan.FromSeconds(0.5))).Descendants().Where(e => (string?)e.Attribute("fill") == "#00ff00").ToList();
		painted.Should().HaveCount(1);
		((string?)painted[0].Attribute("class")).Should().Be("stm-er-area");
		Number(painted[0], "x").Should().BeApproximately(area.Left, 0.05);
		Number(painted[0], "y").Should().BeApproximately(area.Top, 0.05);
	}

	[VerifyTest]
	[Row("CUSTOMER", "ok")]
	[Row("LINE_ITEM", "fail")]
	public void AMarkRingsTheCardOfItsTable(string table, string role)
	{
		var card = Still[table].Box;
		var animated = Animate($"animation:\n  steps:\n    - highlight: CLERK\n    - mark: {{ {table}: {role} }}");

		var ring = Parsed(animated.Layers.First(l => l.Id.Contains($"{table}-", StringComparison.Ordinal) && l.Id.EndsWith("~mark-0", StringComparison.Ordinal)).Svg).Descendants().First(e => e.Name.LocalName == "rect");
		var (left, top) = (Number(ring, "x"), Number(ring, "y"));
		left.Should().BeInRange(card.Left - 8, card.Left);
		top.Should().BeInRange(card.Top - 8, card.Top);
		(left + Number(ring, "width")).Should().BeInRange(card.Right, card.Right + 8);
		(top + Number(ring, "height")).Should().BeInRange(card.Bottom, card.Bottom + 8);
	}

	[VerifyTest]
	[Row("ORDER", "fill", "stm-er-card", 1)]
	[Row("ORDER", "stroke", "stm-er-card", 1)]
	[Row("sales", "fill", "stm-er-area", 0)]
	[Row("CUSTOMER -> ORDER", "stroke", "stm-er-line", 0)]
	public void APaintTrackPaintsOnlyItsElementInBothOutputs(string target, string property, string type, int index)
	{
		var block = $"animation:\n  duration: 1s\n  tracks:\n    - target: {target}\n      {property}:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}";
		var frame = Frame(Animate(block), 0);

		// The legend's samples are lines of the same class, after the diagram's own.
		var painted = frame.Descendants().Where(e => (string?)e.Attribute(property) == "#00ff00").ToList();
		painted.Should().HaveCount(1);
		frame.Descendants().Where(e => (string?)e.Attribute("class") == type).ToList().IndexOf(painted[0]).Should().Be(index);

		// The stylesheet paints the shapes its selectors reach in the element's group.
		var root = Parsed(Mermaid.Default.RenderSvg($"---\n{block}\n---\n{Shop}")).Root!;
		var group = root.Descendants().First(e => (string?)e.Attribute("class") == "stm-anim stm-anim-0");
		var reached = type switch
		{
			"stm-er-line" => group.Elements().Where(e => e.Attribute("data-edge") is not null),
			"stm-er-area" => group.Elements().Where(e => e.Name.LocalName == "g").SelectMany(g => g.Elements()).Where(e => e.Name.LocalName == "rect"),
			_ => group.Elements().Where(e => e.Name.LocalName == "g").SelectMany(g => g.Elements()).Where(e => ((string?)e.Attribute("class"))?.Split(' ').Contains("label") != true),
		};
		reached.Select(e => (string?)e.Attribute("class")).ToList().Should().Equal([type]);
	}

	[VerifyTest]
	public void TheLineAndTheLabelOfARelationshipScaleAboutOneMiddle()
	{
		var block = "animation:\n  duration: 1s\n  tracks:\n    - target: CUSTOMER -> ORDER\n      scale:\n        - { at: 0s, value: 1.2 }\n        - { at: 1s, value: 1.2 }";
		var root = Parsed(Mermaid.Default.RenderSvg($"---\n{block}\n---\n{Shop}")).Root!;
		var groups = root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-anim stm-anim-0").ToList();

		groups.Should().HaveCount(2);
		var extents = groups.Select(g => g.Elements().Single(e => e.Name.LocalName == "rect" && (string?)e.Attribute("fill") == "none")).ToList();
		extents[0].ToString().Should().Be(extents[1].ToString());
		(Number(extents[0], "x") < Still.LabelBoxes[0].Left && Number(extents[0], "y") < Still.Lines[0].Box.Top).Should().BeTrue();
	}

	/// <summary>The shadow of a card is under the lines, so it is a group of its own, which every track of the card reaches as well.</summary>
	[VerifyTest]
	public void ATravelRunsOverTheSignsOfItsLineInTheLayersAsItDoesInTheStylesheet()
	{
		const string Source = "---\nanimation:\n  steps:\n    - travel: CLERK -> CLERK\n---\nerDiagram\n  CLERK |o..o{ CLERK : trains";
		static bool IsSign(XElement e) => e.Name.LocalName == "circle" && (string?)e.Attribute("r") == "3.5";

		var sheet = Parsed(Mermaid.Default.RenderSvg(Source)).Root!.Descendants().ToList();
		var frame = Parsed(NotNull(Mermaid.Default.Render(Source, new RenderOptions { Output = SvgOutput.Attributes }).Animation).FrameAt(TimeSpan.FromSeconds(0.5))).Root!.Descendants().ToList();

		var played = sheet.FindIndex(e => ((string?)e.Attribute("class"))?.Contains("stm-anim-dot", StringComparison.Ordinal) == true);
		var drawn = frame.FindIndex(e => e.Name.LocalName == "circle" && (string?)e.Attribute("r") == "4");
		played.Should().BeGreaterThan(0);
		drawn.Should().BeGreaterThan(0);

		// The first two signs are the line's, and the legend draws its own after them.
		sheet.FindIndex(sheet.FindIndex(IsSign) + 1, IsSign).Should().BeLessThan(played);
		frame.FindIndex(frame.FindIndex(IsSign) + 1, IsSign).Should().BeLessThan(drawn);
	}

	[VerifyTest]
	public void TheShadowOfATableStandsUnderTheLinesAndScalesAndFadesWithItsCard()
	{
		static string Track(string property, string value) => $"    - target: CUSTOMER\n      {property}:\n        - {{ at: 0s, value: {value} }}\n        - {{ at: 1s, value: {value} }}\n";

		var source = $"---\nanimation:\n  duration: 1s\n  tracks:\n{Track("scale", "0.5")}{Track("opacity", "0.5")}{Track("fill", "\"#00ff00\"")}---\n{Shop}";
		static bool IsShadow(XElement e) => (string?)e.Attribute("class") == "stm-shadow";
		foreach (var look in new[] { "studio", "midnight" })
		{
			var root = Parsed(Mermaid.Default.RenderSvg(source, new RenderOptions { Look = look })).Root!;
			var groups = root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-anim stm-anim-0").ToList();
			groups.Should().HaveCount(2, look);
			groups[0].Elements().Any(IsShadow).Should().BeTrue(look);
			var extents = groups.Select(g => g.Elements().Single(e => e.Name.LocalName == "rect" && (string?)e.Attribute("fill") == "none")).ToList();
			extents[0].ToString().Should().Be(extents[1].ToString());
			var order = root.Descendants().ToList();
			order.FindLastIndex(IsShadow).Should().BeLessThan(order.FindIndex(e => (string?)e.Attribute("class") == "stm-er-line" && e.Parent!.Name.LocalName == "g"), look);

			var frame = Parsed(NotNull(Mermaid.Default.Render(source, new RenderOptions { Look = look, Output = SvgOutput.Attributes }).Animation).FrameAt(TimeSpan.FromSeconds(0.5)));
			var moved = frame.Descendants().Where(e => ((string?)e.Attribute("transform"))?.Contains("scale(0.5", StringComparison.Ordinal) == true).ToList();
			moved.Should().HaveCount(2, look);
			moved[0].Attribute("transform")!.Value.Should().Be(moved[1].Attribute("transform")!.Value);
			var painted = frame.Descendants().Where(e => (string?)e.Attribute("fill") == "#00ff00").Select(e => (string?)e.Attribute("class"));
			painted.Should().Equal(["stm-er-card"]);
		}
	}

	[VerifyTest]
	public void CalloutsGroupsAndBadgesStandClearOfTheTexts()
	{
		var animated = Animate("animation:\n  steps:\n    - callout: { at: CUSTOMER -> ORDER, text: one each day }\n      group: { nodes: [ORDER, LINE_ITEM], label: Kept ten years, as: info }\n    - because: { route: CLERK -> ORDER, text: the robot rests }\n      badge: { at: CLERK, text: busy, as: warn }");

		var (first, second) = (Frame(animated, 0), Frame(animated, 1));
		foreach (var (frame, words) in new[] { (first, "one each day"), (first, "Kept ten years"), (second, "the robot rests"), (second, "busy") })
		{
			var element = frame.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == words && Opacity(e) > 0);
			element.Should().NotBeNull();
		}

		// The leader starts at the edge of the label and not in its text.
		var leader = first.Descendants().First(e => ((string?)e.Attribute("class"))?.Contains("stm-attention-callout", StringComparison.Ordinal) == true).Descendants().First(e => e.Name.LocalName == "path");
		var from = ((string)leader.Attribute("d")!).TrimStart('M').Split('L')[0].Split(',').Select(Number).ToArray();
		var label = Still.LabelBoxes[0];
		(from[0] > label.Left + 0.1 && from[0] < label.Right - 0.1 && from[1] > label.Top + 0.1 && from[1] < label.Bottom - 0.1).Should().BeFalse($"{from[0]},{from[1]} is in {label}");
	}

	[VerifyTest]
	public void ACloseFocusOnATableMovesTheViewInOnItsCard()
	{
		var animated = Animate("animation:\n  steps:\n    - focus: { at: LINE_ITEM, close: true }\n    - focus: all");
		var view = ((string)Frame(animated, 0).Root!.Attribute("viewBox")!).Split(' ').Select(Number).ToArray();
		var card = Still["LINE_ITEM"].Box;

		view[2].Should().BeLessThan(Still.Width);
		new SequencePicture.Box("the view", "", view[0], view[1], view[0] + view[2], view[1] + view[3]).Holds(card).Should().BeTrue();
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesItsOwnDrawing()
	{
		var animated = NotNull(Mermaid.Default.Render($"---\nanimation: build\n---\n{Shop}", Attributes with { Look = "mermaid" }).Animation);

		animated.Layers.Should().NotBeEmpty();
		string.Concat(animated.Layers.Select(l => l.Svg)).Should().NotContain("stm-er-");
	}

	[VerifyTest]
	[Row("auto")]
	[Row("walk")]
	[Row("tour")]
	public void ASqlFilePlaysOnTheCardsOfItsTables(string preset)
	{
		var source = SqlCorpus.Source("shop.sql");
		var still = new ErPicture(SqlCorpus.Stm.RenderSvg(source, Attributes));
		var framed = $"---\nanimation: {preset}\n---\n{source}";
		var animated = NotNull(SqlCorpus.Stm.Render(framed, Attributes).Animation);

		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		var last = new ErPicture(animated.FrameAt(animated.Animation!.Duration));
		last.Tables.Select(t => t.Box).Should().Equal(still.Tables.Select(t => t.Box).ToList());
		last.Lines.Select(l => l.Box).Should().Equal(still.Lines.Select(l => l.Box).ToList());
		SvgDocuments.Checked(SqlCorpus.Stm.RenderSvg(framed)).Should().Contain("class=\"stm-anim stm-anim-");
		SqlCorpus.Stm.RenderSvg(framed, Attributes with { Look = "mermaid" }).Should().NotContain("stm-er-");
	}

	/// <summary>The path of the line that the still draws for a relationship.</summary>
	private static string LineOf(int relationship) =>
		(string)Still.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-er-line").ElementAt(relationship).Attribute("d")!;

	private static AnimatedSvg Animate(string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{Shop}", Attributes).Animation);

	private static XDocument Parsed(string svg) => XDocument.Parse(SvgDocuments.Checked(svg));

	private static XDocument Frame(AnimatedSvg animated, int step) => Parsed(animated.FrameAtStep(step));

	/// <summary>The travel dots a frame shows: the circles without a class.</summary>
	private static List<(double X, double Y)> Dots(XDocument frame) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName == "circle" && e.Attribute("class") is null && Opacity(e) > 0).Select(e => (Number(e, "cx"), Number(e, "cy")))];

	/// <summary>How far a point is from a line.</summary>
	private static double Distance(ErPicture.Line line, double x, double y)
	{
		var least = double.MaxValue;
		for (var i = 1; i < line.Points.Count; i++)
		{
			var (a, b) = (line.Points[i - 1], line.Points[i]);
			var (dx, dy) = (b.X - a.X, b.Y - a.Y);
			var length = (dx * dx) + (dy * dy);
			var t = length == 0 ? 0 : Math.Clamp((((x - a.X) * dx) + ((y - a.Y) * dy)) / length, 0, 1);
			least = Math.Min(least, Math.Sqrt(Math.Pow(x - a.X - (t * dx), 2) + Math.Pow(y - a.Y - (t * dy), 2)));
		}

		return least;
	}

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

	private static List<string> Shown(XDocument frame, string type) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName == "text" && (string?)e.Attribute("class") == type && Opacity(e) > 0).Select(e => e.Value)];

	private static int VisibleShapes(XDocument frame, string type) =>
		frame.Descendants().Count(e => e.Name.LocalName is "path" or "rect" && (string?)e.Attribute("class") == type && Opacity(e) > 0);

	private static int Numbers(XDocument frame) => frame.Descendants().Count(e => (string?)e.Attribute("class") == "stm-mark" && Opacity(e) > 0);

	private static double Number(XElement element, string name) => Number((string)element.Attribute(name)!);

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
