using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Tests.Diagrams;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// The animations of a sequence diagram in the enhanced layout, where a message travels on its own line, a participant is
/// its card and its lifeline, and the texts beside a message fade with it, in the stylesheet, the layers and the manifest.
/// </summary>
public class SequenceEnhancedAnimationTests
{
	private const string Sale = """
		sequenceDiagram
		    actor W as Web page
		    participant S as Shop
		    %% @about Another company's service.
		    participant B as Bank
		    %% @phase Place the order
		    %% @took 24 ms
		    W->>S: Order the basket
		    S->>S: Check the stock
		    %% @phase Charge the card
		    S->>+B: Charge the first card
		    %% @fail
		    %% @took 310 ms
		    %% @note One decline in nine is saved by the second card.
		    B-->>-S: Declined
		    Note over S,B: The bank is not flooded
		    %% @wait 2 s, so the bank rests
		    %% @retry
		    S-xB: Charge the second card
		    S->>+W: The order is placed
		    W<<->>B: Receipt
		""";

	private static readonly RenderOptions Attributes = new()
	{
		Output = SvgOutput.Attributes,
		Animation = AnimationOptions.Default with { OnProblem = AnimationProblemMode.Refuse },
	};

	/// <summary>The diagram at rest, which says where each line, card and text stands.</summary>
	private static readonly SequencePicture Still = new(Mermaid.Default.RenderSvg(Sale, Attributes));

	[VerifyTest]
	public void EachDotTravelsOnTheLineOfItsOwnMessage()
	{
		Still.Lines.Should().HaveCount(7);
		for (var i = 0; i < Still.Lines.Count; i++)
		{
			var what = $"msg:{i + 1}, {Still.Lines[i].From} to {Still.Lines[i].To}";
			var block = $"animation:\n  steps:\n    - travel: msg:{i + 1}";
			var animated = Animate(block);
			foreach (var at in new[] { 0.1, 0.35, 0.5, 0.8 })
			{
				var frame = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(TimeSpan.FromSeconds(at))));
				var dot = Dots(frame).Single();
				Distance(Still.Lines[i], dot.X, dot.Y).Should().BeLessThan(2, $"{what} at {at} s");
			}

			// The stylesheet's dot follows the line that is drawn, and so does the manifest's.
			var line = LineOf(i);
			var svg = SvgDocuments.Checked(Mermaid.Default.RenderSvg($"---\n{block}\n---\n{Sale}", Attributes with { Output = SvgOutput.Stylesheet }));
			svg.Should().Contain($"offset-path:path(\"{line}\")", what);
			animated.Manifest!.Should().Contain($"\"{line}\"", what);
		}
	}

	[VerifyTest]
	public void AReplyOnALineRunsBackFromItsReceiver()
	{
		const string Source = "---\nanimation:\n  steps:\n    - travel: B -> A\n---\nsequenceDiagram\n  A->>B: Hello\n";
		var line = new SequencePicture(Mermaid.Default.RenderSvg(Source, Attributes)).Lines.Single();
		var animated = NotNull(Mermaid.Default.Render(Source, Attributes).Animation);

		double At(double seconds) => Dots(XDocument.Parse(animated.FrameAt(TimeSpan.FromSeconds(seconds)))).Single().X;
		At(0.1).Should().BeInRange((line.Points[0].X + line.Points[^1].X) / 2, line.Points[^1].X);
		At(0.9).Should().BeInRange(line.Points[0].X, (line.Points[0].X + line.Points[^1].X) / 2);
	}

	[VerifyTest]
	public void TheWalkDrawsEachMessageOnItsOwnLine()
	{
		var animated = Animate("animation: walk");
		animated.Animation!.Steps.Should().HaveCount(Still.Lines.Count);

		for (var i = 0; i < Still.Lines.Count; i++)
		{
			var drawn = XDocument.Parse(animated.Layers.Single(l => l.Id == $"msg:{i + 1}~draw-0").Svg).Descendants().Single(e => e.Name.LocalName == "path");
			((string)drawn.Attribute("d")!).Should().Be(LineOf(i), $"step {i}");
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
		var source = $"---\nanimation: {preset}\n---\n{Sale}";
		var animated = NotNull(Mermaid.Default.Render(source, Attributes).Animation);

		SvgDocuments.Checked(animated.FrameAt(animated.Animation!.Duration / 2));
		var problems = ManifestRules.Problems(animated.Manifest!, bundle: false);
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
		SvgDocuments.Checked(Mermaid.Default.RenderSvg(source));
	}

	[VerifyTest]
	public void TheLayersOfABuildStackToTheStill()
	{
		const string Source = $"---\nanimation: build\n---\n{Sale}";
		var animated = NotNull(Mermaid.Default.Render(Source, Attributes).Animation);

		// A group of the still that holds only layers is in the base with nothing in it.
		static IEnumerable<string> Shapes(string svg) => AnimatedSvgTests.ElementsInOrder(svg).Where(e => !e.StartsWith("g", StringComparison.Ordinal) && !e.StartsWith("<g", StringComparison.Ordinal));
		var stacked = new[] { animated.Base }.Concat(animated.Layers.Select(l => l.Svg)).SelectMany(Shapes).ToList();
		var still = Mermaid.Default.RenderSvg(Source, Attributes);
		stacked.Should().Equal(Shapes(still).ToList());
		animated.FrameAt(animated.Animation!.Duration).Should().Be(still);
	}

	[VerifyTest]
	public void WhatStandsBesideAMessageShowsWithIt()
	{
		var animated = Animate("animation:\n  steps:\n    - show: [msg:1]\n    - show: [msg:4]\n    - show: [msg:5, msg:6]");

		var first = Frame(animated, 0);
		Shown(first, "stm-seq-time").Should().Equal(["24 ms"]);
		Shown(first, "stm-seq-remark").Should().BeEmpty();
		Shown(first, "stm-seq-wait-text").Should().BeEmpty();

		var second = Frame(animated, 1);
		Shown(second, "stm-seq-time").Should().Equal(["24 ms", "310 ms"]);
		Shown(second, "stm-seq-remark").Should().NotBeEmpty();
		Shown(second, "stm-seq-wait-text").Should().BeEmpty();
		VisibleShapes(second, "stm-seq-wait").Should().Be(0);

		// The activation that msg:6 starts never ends, so no target names it and it comes with its message.
		var bars = Still.Root.Descendants().Count(e => (string?)e.Attribute("class") == "stm-seq-activation");
		VisibleShapes(second, "stm-seq-activation").Should().Be(bars - 1);
		var third = Frame(animated, 2);
		Shown(third, "stm-seq-wait-text").Should().NotBeEmpty();
		VisibleShapes(third, "stm-seq-wait").Should().Be(1);
		VisibleShapes(third, "stm-seq-activation").Should().Be(bars);
	}

	[VerifyTest]
	[Row("W", "ok")]
	[Row("B", "fail")]
	public void AMarkRingsTheCardOfItsParticipant(string id, string role)
	{
		var card = Still.Cards.First(c => c.Id == id);
		var animated = Animate($"animation:\n  steps:\n    - highlight: S\n    - mark: {{ {id}: {role} }}");

		var ring = XDocument.Parse(animated.Layers.First(l => l.Id == id + "~mark-0").Svg).Descendants().First(e => e.Name.LocalName == "rect");
		var (left, top) = (Number(ring, "x"), Number(ring, "y"));
		left.Should().BeInRange(card.Left - 8, card.Left);
		top.Should().BeInRange(card.Top - 8, card.Top);
		(left + Number(ring, "width")).Should().BeInRange(card.Right, card.Right + 8);
		(top + Number(ring, "height")).Should().BeInRange(card.Bottom, card.Bottom + 8);
	}

	[VerifyTest]
	[Row("B", "fill", "stm-seq-card", 2)]
	[Row("note:1", "fill", "stm-seq-note", 0)]
	[Row("msg:3", "stroke", "stm-seq-line", 2)]
	public void APaintTrackPaintsOnlyItsElement(string target, string property, string type, int index)
	{
		var block = $"animation:\n  duration: 1s\n  tracks:\n    - target: {target}\n      {property}:\n        - {{ at: 0s, value: \"#00ff00\" }}\n        - {{ at: 1s, value: \"#00ff00\" }}";
		var frame = Frame(Animate(block), 0);

		var painted = frame.Descendants().Where(e => (string?)e.Attribute("class") == type).Select((e, i) => (Value: (string?)e.Attribute(property), i)).Where(p => p.Value == "#00ff00").Select(p => p.i);
		painted.ToList().Should().Equal([index]);
		frame.Descendants().Where(e => (string?)e.Attribute("class") != type && (string?)e.Attribute("fill") == "#00ff00" && e.Name.LocalName is "rect" or "text").Should().BeEmpty();
	}

	[VerifyTest]
	public void AParticipantScalesAsItsCardAndItsLifelineOnlyFades()
	{
		const string Source = $"---\nanimation:\n  steps:\n    - show: [S]\n      highlight: S\n---\n{Sale}";
		var root = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Source, Attributes with { Output = SvgOutput.Stylesheet }))).Root!;
		List<string> Groups(XElement element) =>
			[.. element.Ancestors().Select(a => (string?)a.Attribute("class")).OfType<string>().Where(c => c.StartsWith("stm-anim ", StringComparison.Ordinal))];

		Groups(root.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == "Shop")).Should().Equal(["stm-anim stm-anim-0"]);
		var lifelines = root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-seq-lifeline").SelectMany(Groups).Distinct().ToList();
		lifelines.Should().Equal(["stm-anim stm-anim-0-fade"]);
	}

	[VerifyTest]
	public void CalloutsGroupsReasonsAndNotesStandClearOfTheDiagram()
	{
		var animated = Animate("animation:\n  steps:\n    - callout: { at: msg:2, text: in the warehouse }\n      group: { nodes: [S, B], label: Money, as: info }\n    - because: { route: B -> S, text: the limit is reached }\n      note: { span: msg:3..msg:4, text: 341 ms }\n      badge: { at: B, text: closed, as: fail }");

		var first = Frame(animated, 0);
		var leader = Overlay(first, "stm-attention-callout");
		leader.Should().NotBeEmpty();
		Overlay(first, "stm-attention-group").Should().NotBeEmpty();
		var second = Frame(animated, 1);
		Overlay(second, "stm-attention-because").Should().NotBeEmpty();
		second.Descendants().Where(e => e.Name.LocalName == "text" && e.Value == "341 ms" && Opacity(e) > 0).Should().HaveCount(1);
		second.Descendants().Where(e => e.Name.LocalName == "text" && e.Value == "closed" && Opacity(e) > 0).Should().HaveCount(1);

		// The leader leaves the message to itself after its text and ends at the callout, and no text of an action is over a text
		// of the diagram.
		var ends = ((string)leader.SelectMany(e => e.Descendants()).First(e => e.Name.LocalName == "path").Attribute("d")!).TrimStart('M').Split('L').Select(p => p.Split(',').Select(Number).ToArray()).ToArray();
		var (from, to) = (ends[0], ends[1]);
		to[0].Should().BeGreaterThan(from[0]);
		foreach (var text in Still.Texts)
		{
			(text.Right > from[0] && text.Left < to[0] && text.Top < from[1] && text.Bottom > from[1]).Should().BeFalse($"{text}");
		}

		foreach (var (frame, words) in new[] { (first, "in the warehouse"), (second, "341 ms"), (second, "the limit is reached") })
		{
			var element = frame.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == words);
			var (x, y) = (Number((string)element.Attribute("x")!), Number((string)element.Attribute("y")!));
			var half = 4d * words.Length;
			Still.Texts.Where(t => t.Right > x - half && t.Left < x + half && t.Top < y && t.Bottom > y - 10).Should().BeEmpty(words);
		}

		static List<XElement> Overlay(XDocument frame, string type) =>
			[.. frame.Descendants().Where(e => ((string?)e.Attribute("class"))?.Contains(type, StringComparison.Ordinal) == true && Opacity(e) > 0)];
	}

	[VerifyTest]
	public void ACloseFocusOnAMessageMovesTheViewInOnItsLineAndCards()
	{
		var animated = Animate("animation:\n  steps:\n    - focus: { at: msg:1, close: true }\n    - focus: all");
		var view = ((string)Frame(animated, 0).Root!.Attribute("viewBox")!).Split(' ').Select(Number).ToArray();

		view[2].Should().BeLessThan(Still.Width);
		var line = Still.Lines[0].Points;
		line[0].X.Should().BeInRange(view[0], view[0] + view[2]);
		line[^1].X.Should().BeInRange(view[0], view[0] + view[2]);
		line[0].Y.Should().BeInRange(view[1], view[1] + view[3]);
	}

	[VerifyTest]
	public void TheLookMermaidAnimatesItsOwnDrawingWithNoFollower()
	{
		var animated = NotNull(Mermaid.Default.Render($"---\nanimation: build\n---\n{Sale}", Attributes with { Look = "mermaid" }).Animation);

		animated.Layers.Where(l => l.Id.Contains("~texts", StringComparison.Ordinal)).Should().BeEmpty();
		string.Concat(animated.Layers.Select(l => l.Svg)).Should().NotContain("stm-seq-");
	}

	/// <summary>The path of the line that the still draws for a message.</summary>
	private static string LineOf(int message) =>
		(string)Still.Root.Descendants().Where(e => (string?)e.Attribute("class") == "stm-seq-line").ElementAt(message).Attribute("d")!;

	private static AnimatedSvg Animate(string block) => NotNull(Mermaid.Default.Render($"---\n{block}\n---\n{Sale}", Attributes).Animation);

	private static XDocument Frame(AnimatedSvg animated, int step) => XDocument.Parse(SvgDocuments.Checked(animated.FrameAtStep(step)));

	/// <summary>The travel dots a frame shows: the circles without a class, other than the sign of an outcome.</summary>
	private static List<(double X, double Y)> Dots(XDocument frame) =>
		[.. frame.Descendants()
			.Where(e => e.Name.LocalName == "circle" && e.Attribute("class") is null && e.Ancestors().All(a => (string?)a.Attribute("class") != "stm-tone-sign") && Opacity(e) > 0)
			.Select(e => (Number(e, "cx"), Number(e, "cy")))];

	/// <summary>How far a point is from a line.</summary>
	private static double Distance(SequencePicture.Line line, double x, double y)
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

	private static double Number(XElement element, string name) => Number((string)element.Attribute(name)!);

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
