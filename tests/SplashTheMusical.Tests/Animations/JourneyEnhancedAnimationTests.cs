using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of a user journey in the enhanced layout, where a task is its face, and the curve that runs to it, its
/// texts, its people and its cards fade with it, in the stylesheet, the layers and the manifest.
/// </summary>
public class JourneyEnhancedAnimationTests
{
	private const string Library = """
		journey
		    title Joining the town library
		    section Find it
		        %% @quote It is open when I finish work.
		        %% @lane Where: Phone
		        Look up the hours: 4: Dana
		    %% @note The library must see a proof of address by law.
		    section Join
		        %% @quote Two pages, for one book?
		        %% @fix Ask for the address on the second visit.
		        %% @lane Where: Front desk
		        Fill in the form: 1: Dana, Librarian
		        Get the card: 3: Dana, Librarian
		    section Borrow
		        %% @quote I found two more on the way.
		        %% @lane Where: Second floor
		        Take a book home: 5: Dana
		""";

	// Two rows, a section in both, one that is written twice and a task without a score.
	private const string Day = """
		journey
		    section Morning
		        Wake up: 2: Ada
		        Make tea: 4: Ada
		        Walk to the bus: 3: Ada, Ben
		    section Work
		        Read the post: 3: Ben
		        Write the report: 1: Ada
		        Talk it over: none: Ada, Ben
		        Eat lunch: 5: Ada, Ben
		        Send the report: 4: Ada
		    section Morning
		        Plan the next day: 3: Ada
		        Water the plants: 4: Ben
		        Lock the door: 2: Ben
		""";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	[VerifyTest]
	[Row("auto")]
	[Row("build")]
	[Row("walk")]
	[Row("tour")]
	[Row("point")]
	public void EachPresetPlaysInBothOutputs(string preset)
	{
		foreach (var journey in new[] { Library, Day })
		{
			var source = $"---\nanimation: {preset}\n---\n{journey}";
			var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

			SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
			var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			SvgDocuments.Checked(Mermaid.Default.RenderSvg(source)).Should().Contain("@keyframes");
		}
	}

	[VerifyTest]
	[Row(Library)]
	[Row(Day)]
	public void TheLayersOfABuildStackToTheStill(string journey)
	{
		var source = $"---\nanimation: build\n---\n{journey}";
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

		// A group of the still that holds only layers is in the base with nothing in it.
		static IEnumerable<string> Shapes(string svg) => AnimatedSvgTests.ElementsInOrder(svg).Where(e => !e.StartsWith("g", StringComparison.Ordinal) && !e.StartsWith("<g", StringComparison.Ordinal));
		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(Shapes).Order(StringComparer.Ordinal).ToList();
		var still = Mermaid.Default.RenderSvg(source, Attributes);
		stacked.Should().Equal(Shapes(still).Order(StringComparer.Ordinal).ToList());
		animated.FrameAt(animated.Animation!.Duration).Should().Be(still);
	}

	[VerifyTest]
	public void WhatATaskHasShowsWithItsFace()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [task:1]\n    - show: [task:2]\n    - show: [task:3, task:4]");

		var first = Frame(animated, 0);
		Shown(first, "stm-journey-task").Should().Equal(["Look up the", "hours"]);
		Shown(first, "stm-journey-score").Should().BeEmpty();
		Shown(first, "stm-journey-fix-heading").Should().BeEmpty();
		Visible(first, "stm-journey-face").Should().Be(1);
		Visible(first, "stm-journey-quote-card").Should().Be(1);
		Visible(first, "stm-journey-curve").Should().Be(0);

		// The curve comes to a task from the one before it.
		var second = Frame(animated, 1);
		Shown(second, "stm-journey-score").Should().Equal(["1"]);
		Shown(second, "stm-journey-fix-heading").Should().Equal(["Fix"]);
		Visible(second, "stm-journey-face").Should().Be(2);
		Visible(second, "stm-journey-quote-card").Should().Be(2);
		Visible(second, "stm-journey-curve").Should().Be(1);
		var third = Frame(animated, 2);
		Visible(third, "stm-journey-curve").Should().Be(3);
		Visible(third, "stm-journey-quote-card").Should().Be(3);
	}

	[VerifyTest]
	public void TheArrowToTheNextRowShowsWithTheTaskItGoesTo()
	{
		var source = "journey\n" + string.Concat(Enumerable.Range(1, 12).Select(i => $"  Step {i}: {1 + (i % 5)}: Ada\n"));
		var animated = Animate("animation:\n  steps:\n    - show: [task:1..task:6]\n    - show: [task:7..task:12]", source);

		Visible(Frame(animated, 0), "stm-journey-onward").Should().Be(0);
		Visible(Frame(animated, 1), "stm-journey-onward").Should().Be(1);
	}

	[VerifyTest]
	[Row(0, "task:1")]
	[Row(1, "task:2")]
	[Row(3, "task:4")]
	public void AMarkRingsTheFaceWithItsNumberAndNoQuote(int task, string id)
	{
		var picture = Still(Library);
		var animated = Animate($"animation:\n  steps:\n    - highlight: task:3\n    - mark: {{ {id}: fail }}");

		var ring = Box(XDocument.Parse(animated.Layers.Single(l => l.Id == id + "~mark-0").Svg).Descendants().First(e => e.Name.LocalName == "rect"));
		ring.Holds(picture.FaceOf(task).Box).Should().BeTrue($"{ring}");
		foreach (var number in picture.Rows[0].Texts.Where(t => t.Name == "stm-journey-score" && Math.Abs(t.Center - picture.FaceOf(task).X) < 1))
		{
			ring.Holds((number.Center, number.Middle)).Should().BeTrue($"{ring} {number}");
		}

		picture.Rows[0].Panels.Where(p => p.Meets(ring)).Should().BeEmpty($"{ring}");
	}

	[VerifyTest]
	[Row("task:1")]
	[Row("task:2")]
	[Row("task:4")]
	public void ABadgeAndACountStandAwayFromTheQuote(string id)
	{
		var picture = Still(Library);
		var animated = Animate($"animation:\n  steps:\n    - highlight: task:3\n    - badge: {{ at: {id}, text: two days late, as: warn }}\n      count: {{ at: {id}, from: 1, to: 3, unit: visits }}");

		var boxes = animated.Layers.Where(l => l.Id == id + "~badge-0" || l.Id == id + "~count-1").Select(l => Painted(l.Svg)).ToList();
		boxes.Should().HaveCount(2);
		for (var i = 0; i < boxes.Count; i++)
		{
			picture.Rows[0].Panels.Where(p => p.Meets(boxes[i])).Should().BeEmpty($"{boxes[i]}");
			picture.Rows[0].Bands.Where(b => b.Box.Meets(boxes[i])).Should().BeEmpty($"{boxes[i]}");
			boxes.Skip(i + 1).Where(b => b.Meets(boxes[i])).Should().BeEmpty($"{boxes[i]}");
		}
	}

	[VerifyTest]
	[Row("task:2", "stm-journey-face", new[] { 1 })]
	[Row("section:1", "stm-journey-band", new[] { 0 })]
	[Row("section:2", "stm-journey-band", new[] { 1 })]
	public void APaintTrackPaintsOnlyItsFaceOrItsFirstBand(string target, string type, int[] indexes)
	{
		var block = $"animation:\n  duration: 1s\n  tracks:\n    - target: {target}\n      fill:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}";
		var frame = Frame(Animate(block, Day), 0);

		frame.Descendants().Where(e => (string?)e.Attribute("class") == type).Select((e, i) => (Fill: (string?)e.Attribute("fill"), i)).Where(p => p.Fill == "#00ff00").Select(p => p.i).ToList().Should().Equal([.. indexes]);
		frame.Descendants().Count(e => (string?)e.Attribute("fill") == "#00ff00").Should().Be(indexes.Length);
	}

	[VerifyTest]
	public void ACalloutWithNotesUnderTheJourneyStandsAtTheRightWithItsLeaderOverNoText()
	{
		var picture = Still(Library);
		var animated = Animate("animation:\n  steps:\n    - callout: { at: task:2, text: the slow part }\n      note: { span: task:1..task:3, text: 11 minutes }");

		var leader = Leader(animated, 0);
		leader.Should().HaveCount(4);
		leader[^1].X.Should().BeGreaterThan(picture.Width);
		var problems = Crossed(leader, picture);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		Shown(Frame(animated, 0), null).Should().Contain("11 minutes");
	}

	[VerifyTest]
	public void ACalloutStandsUnderTheJourneyOrBesideTheRowsThatFollow()
	{
		var picture = Still(Day);
		var animated = Animate("animation:\n  steps:\n    - callout: { at: Make tea, text: with milk }\n    - callout: { at: Water the plants, text: twice a week }", Day);

		var upper = Leader(animated, 0);
		upper.Should().HaveCount(4);
		upper[1].Y.Should().BeInRange(picture.Rows[0].Marks.Max(m => m.Box.Bottom), picture.Rows[1].Top);
		var problems = Crossed(upper, picture);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		var lower = Leader(animated, 1);
		lower.Should().HaveCount(2);
		lower[1].Y.Should().BeGreaterThan(picture.Height);
		lower[1].X.Should().Be(lower[0].X);
		Crossed(lower, picture).Should().BeEmpty();
	}

	[VerifyTest]
	public void AGroupOutlinesTheColumnsOfItsTasks()
	{
		var picture = Still(Library);
		var animated = Animate("animation:\n  steps:\n    - group: { nodes: [Get the card, Take a book home], label: At the desk, as: info }");

		var outline = Box(Frame(animated, 0).Descendants().Single(e => ((string?)e.Attribute("class"))?.EndsWith("stm-attention-group", StringComparison.Ordinal) == true).Elements().First(e => e.Name.LocalName == "rect"));
		foreach (var task in new[] { 2, 3 })
		{
			outline.Holds(picture.FaceOf(task).Box).Should().BeTrue();
		}

		var row = picture.Rows[0];
		outline.Bottom.Should().BeGreaterThan(row.Panels.Max(p => p.Bottom));
		row.Panels.Where(p => p.Name != "stm-journey-quote-card" && p.Meets(outline) && !outline.Holds(p)).Should().BeEmpty();
		row.Bands.Where(b => b.Box.Meets(outline)).Should().BeEmpty();
	}

	[VerifyTest]
	public void ACloseFocusMovesTheViewInOnTheTask()
	{
		var picture = Still(Library);
		var animated = Animate("animation:\n  steps:\n    - focus: { at: task:2, close: true }\n    - focus: all");
		var view = ((string)Frame(animated, 0).Root!.Attribute("viewBox")!).Split(' ').Select(Number).ToArray();

		view[2].Should().BeLessThan(picture.Width);
		var face = picture.FaceOf(1);
		face.X.Should().BeInRange(view[0], view[0] + view[2]);
		face.Y.Should().BeInRange(view[1], view[1] + view[3]);
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesItsOwnDrawingWithNoFollower()
	{
		var animated = NotNull(Mermaid.Default.Render($"---\nanimation: build\n---\n{Library}", Attributes with { Look = "mermaid" }).Animation);

		animated.Layers.Where(l => l.Id.Contains("~texts", StringComparison.Ordinal)).Should().BeEmpty();
		string.Concat(animated.Layers.Select(l => l.Svg)).Should().NotContain("stm-journey-");
	}

	private static JourneyPicture Still(string journey) => new(Mermaid.Default.RenderSvg(journey, Attributes));

	private static AnimatedSvg Animate(string block, string journey = Library) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{journey}", Attributes).Animation);

	private static XDocument Frame(AnimatedSvg animated, int step) => XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(step)));

	/// <summary>The corners of the leader of the callout that a step shows.</summary>
	private static List<(double X, double Y)> Leader(AnimatedSvg animated, int step)
	{
		var callout = Frame(animated, step).Descendants().Single(e => ((string?)e.Attribute("class"))?.EndsWith("stm-attention-callout", StringComparison.Ordinal) == true && Opacity(e) > 0);
		return [.. ((string)callout.Elements().First(e => e.Name.LocalName == "path").Attribute("d")!).TrimStart('M').Split('L').Select(p => p.Split(',')).Select(p => (Number(p[0]), Number(p[1])))];
	}

	/// <summary>The texts, cards, marks and bands of the picture that a line of upright and level parts runs over.</summary>
	private static List<string> Crossed(List<(double X, double Y)> line, JourneyPicture picture)
	{
		var boxes = picture.FrameTexts.Select(t => t.Box)
			.Concat(picture.Rows.SelectMany(r => r.Texts.Select(t => t.Box).Concat(r.Panels).Concat(r.Notes).Concat(r.Bands.Select(b => b.Box)).Concat(r.Marks.Select(m => m.Box))))
			.ToList();
		return [.. line.Zip(line.Skip(1)).SelectMany(p => boxes.Where(b => b.Meets(new JourneyPicture.Box("leader", Math.Min(p.First.X, p.Second.X) - 0.5, Math.Min(p.First.Y, p.Second.Y) + 0.5, Math.Max(p.First.X, p.Second.X) + 0.5, Math.Max(p.First.Y, p.Second.Y) + 0.5, "")))).Select(b => b.ToString())];
	}

	private static JourneyPicture.Box Box(XElement rect) =>
		new("rect", Number(rect, "x"), Number(rect, "y"), Number(rect, "x") + Number(rect, "width"), Number(rect, "y") + Number(rect, "height"), "");

	/// <summary>The box of every rect of a layer, which a badge and a count draw in a group of their own place.</summary>
	private static JourneyPicture.Box Painted(string layer)
	{
		var boxes = XDocument.Parse(layer).Descendants().Where(e => e.Name.LocalName == "rect").Select(rect =>
		{
			var (x, y) = (0d, 0d);
			foreach (var moved in rect.Ancestors().Select(a => (string?)a.Attribute("transform")).OfType<string>().Where(t => t.StartsWith("translate(", StringComparison.Ordinal)))
			{
				var by = moved["translate(".Length..^1].Split(',').Select(Number).ToArray();
				(x, y) = (x + by[0], y + by[1]);
			}

			var box = Box(rect);
			return new JourneyPicture.Box("overlay", box.Left + x, box.Top + y, box.Right + x, box.Bottom + y, "");
		}).ToList();
		return new JourneyPicture.Box("overlay", boxes.Min(b => b.Left), boxes.Min(b => b.Top), boxes.Max(b => b.Right), boxes.Max(b => b.Bottom), "");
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

	private static List<string> Shown(XDocument frame, string? type) =>
		[.. frame.Descendants().Where(e => e.Name.LocalName == "text" && (string?)e.Attribute("class") == type && Opacity(e) > 0)
			.SelectMany(e => e.Elements().Any(s => s.Attribute("y") is not null) ? e.Elements().Select(s => s.Value) : [e.Value])];

	private static int Visible(XDocument frame, string type) =>
		frame.Descendants().Count(e => (string?)e.Attribute("class") == type && Opacity(e) > 0);

	private static double Number(XElement element, string name) => Number((string)element.Attribute(name)!);

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
