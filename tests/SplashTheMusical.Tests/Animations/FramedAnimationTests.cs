using System.Globalization;
using System.Text.Json;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Animations;

/// <summary>
/// A diagram that plays an animation inside the title, the notes and the sources of its comments: each output moves the
/// picture as a whole and draws in it what it draws without them, and the frame stands still.
/// </summary>
public class FramedAnimationTests
{
	// Without a title in the frame a type keeps its own, so its picture is the one it has without the frame.
	private const string Around = """
		%% @subtitle Every basket is weighed at the gate.
		%% @note Weights: Each basket was weighed.
		%% @source The garden book

		""";

	private const string Title = "%% @title What the garden gave\n";

	private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

	private static readonly RenderOptions Attributes = new() { Output = SvgOutput.Attributes };

	private static readonly (string Type, string Source)[] Diagrams =
	[
		("flowchart", "flowchart LR\n  A[Beds] e1@--> B[Gate]\n  B e2@-->|weighed| C[Kitchen]\n  subgraph S [Store]\n    C e3@--> D[Shelf]\n  end\n"),
		("class", "classDiagram\n  class Bed {\n    +int width\n    +dig()\n  }\n  Bed --> Plant : holds\n  Plant <|-- Bean\n"),
		("pie", "pie\n  title Own title\n  \"Tomatoes\" : 42\n  \"Beans\" : 18\n  \"Herbs\" : 9\n"),
		("timeline", "timeline\n  title Own title\n  section Spring\n  March : Beds dug : Seeds bought\n  April : Beans sown\n  section Summer\n  June : First basket\n"),
	];

	private static readonly string[] Presets = ["auto", "build", "walk", "flow", "point", "tour"];

	private const string Steps = """
		animation:
		  steps:
		    - travel: A -> B
		      callout: { at: B, text: Every basket is weighed here before it goes to the kitchen }
		      badge: { at: A, text: dug, as: ok }
		    - focus: { at: C, close: true }
		      mark: { C: ok }
		    - group: { nodes: [A, B], label: Outside, as: info }
		      because: { route: D -> A, text: the shelf is empty }
		    - focus: all
		""";

	/// <summary>Each of the four types with each preset.</summary>
	public static IEnumerable<(string Diagram, string Preset)> Played() => Diagrams.SelectMany(_ => Presets, (d, preset) => (d.Type, preset));

	[VerifyTest]
	[RowSource(nameof(Played))]
	public void EachPresetPlaysInTheFrameAsItPlaysWithoutOne(string diagram, string preset)
	{
		Compare($"animation: {preset}", Source(diagram));
	}

	[VerifyTest]
	public void TheStepsOfAFlowchartPlayInTheFrameAsTheyPlayWithoutOne() => Compare(Steps, Source("flowchart")).Should().BeTrue();

	[VerifyTest]
	public void TheEdgeAnimationsOfMermaidsOwnSyntaxPlayInTheFrame()
	{
		const string Source = "flowchart LR\n  A e1@--> B\n  e1@{ animate: true }\n";

		Compare(null, Source).Should().BeTrue();
	}

	// Whether the source animates. Every preset of the four types but those with nothing to play on a type does.
	private static bool Compare(string? animation, string source)
	{
		var head = animation is null ? "" : $"---\n{animation}\n---\n";
		var plain = Mermaid.Default.Render(head + source, Attributes);
		var framed = Mermaid.Default.Render(head + Around + source, Attributes);
		(framed.Animation is null).Should().Be(plain.Animation is null);
		var still = XDocument.Parse(SvgDocuments.Checked(framed.Svg)).Root!;
		Inside(still).Should().Be(Inside(XDocument.Parse(plain.Svg).Root!));
		if (framed.Animation is not { } animated || plain.Animation is not { } alone)
		{
			return false;
		}

		// The still of the layers, at the end of the cycle and at each step, holds the same picture and the same frame.
		var frame = Frame(still);
		var times = animated.Animation.Steps.SelectMany(s => new[] { s.Begin + ((s.End - s.Begin) / 3), s.End }).Append(animated.Animation.Duration);
		foreach (var time in times)
		{
			var root = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(time))).Root!;
			Frame(root).Should().Be(frame, $"the frame stands still at {time}");
			if (animated.StateAt(time).View is null)
			{
				Inside(root).Should().Be(Inside(XDocument.Parse(alone.FrameAt(time)).Root!), $"at {time}");
			}
		}

		var problems = ManifestRules.Problems(animated.Manifest, bundle: false).Concat(ManifestRules.Problems(animated.WriteBundle(), bundle: true)).ToList();
		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		// The places of the manifest are the root's, so each is moved with the picture.
		var (x, y) = Move(still);
		for (var i = 0; i < alone.Layers.Count; i++)
		{
			var (own, moved) = (alone.Layers[i], animated.Layers[i]);
			moved.Id.Should().Be(own.Id);
			(moved.Shape is null).Should().Be(own.Shape is null);
			if (own.Shape is { } shape && moved.Shape is { } there)
			{
				there.Outline.Should().Be(shape.Outline);
				Math.Round(there.ToRoot.E - shape.ToRoot.E, 6).Should().Be(x);
				Math.Round(there.ToRoot.F - shape.ToRoot.F, 6).Should().Be(y);
			}

			if (own.Box is { } box && moved.Box is { } at)
			{
				Math.Round(at.X - box.X, 6).Should().Be(x);
				Math.Round(at.Y - box.Y, 6).Should().Be(y);
			}
		}

		// The stylesheet output plays the same rules on the same elements, in the picture's own coordinates.
		var sheet = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(head + Around + source))).Root!;
		var plainSheet = XDocument.Parse(Mermaid.Default.RenderSvg(head + source)).Root!;
		Inside(sheet).Should().Be(Inside(plainSheet));
		sheet.Element(Svg + "style")!.Value.Should().Be(plainSheet.Element(Svg + "style")!.Value);
		sheet.Element(Svg + "metadata")?.Value.Should().Be(plainSheet.Element(Svg + "metadata")?.Value);
		Frame(sheet).Should().NotContain("stm-anim");

		// The picture in the frame has all the room that the animation's overlays need.
		Picture(sheet).Should().Be(Box(plainSheet));
		Picture(still).Should().Be(Box(XDocument.Parse(plain.Svg).Root!));
		return true;
	}

	[VerifyTest]
	public void EveryPresetPlaysOnSomeOfTheTypes()
	{
		foreach (var preset in Presets)
		{
			Diagrams.Count(d => Mermaid.Default.Render($"---\nanimation: {preset}\n---\n{Around}{d.Source}", Attributes).Animation is not null)
				.Should().BeGreaterThan(0, preset);
		}
	}

	[VerifyTest]
	[RowSource(nameof(Played))]
	public void TheFramesTitleTakesThePlaceOfTheTypesOwnAllTheWay(string diagram, string preset)
	{
		var source = $"---\nanimation: {preset}\n---\n{Title}{Around}{Source(diagram)}";
		var rendered = Mermaid.Default.Render(source, Attributes);
		var frames = rendered.Animation is { } animated
			? animated.Animation.Steps.Select(s => animated.FrameAt(s.Begin + ((s.End - s.Begin) / 2))).Append(animated.FrameAt(TimeSpan.Zero)).Append(animated.FrameAt(animated.Animation.Duration)).ToList()
			: [];
		foreach (var svg in frames.Append(rendered.Svg).Append(Mermaid.Default.RenderSvg(source)))
		{
			var root = XDocument.Parse(SvgDocuments.Checked(svg)).Root!;
			var texts = root.Descendants(Svg + "text").Select(t => t.Value).ToList();
			texts.Count(t => t == "What the garden gave").Should().Be(1);
			texts.Should().NotContain("Own title");
			Frame(root).Should().Contain("What the garden gave");
		}
	}

	[VerifyTest]
	public void ACloseFocusMovesThePictureInItsBoxAndLeavesTheFrame()
	{
		var animated = Mermaid.Default.Render($"---\n{Steps}\n---\n{Title}{Around}{Source("flowchart")}", Attributes).Animation!;
		var still = XDocument.Parse(animated.Still).Root!;
		var (moveX, moveY) = Move(still);
		var (width, height) = Picture(still);

		// Only the last layer is fixed, and it holds the frame and nothing of the picture.
		animated.Layers.Count(l => l.Fixed).Should().Be(1);
		animated.Layers[^1].Fixed.Should().BeTrue();
		XDocument.Parse(animated.Layers[^1].Svg).Descendants().Any(e => (string?)e.Attribute("class") == "stm-frame").Should().BeTrue();
		animated.Layers.SkipLast(1).Select(l => l.Svg).Append(animated.Base).Count(s => s.Contains("stm-frame\"", StringComparison.Ordinal)).Should().Be(0);

		var closed = animated.Animation.Steps[1].End;
		var view = NotNull(animated.StateAt(closed).View);
		view.Scale.Should().BeGreaterThan(1);
		var box = NotNull(view.Box);
		Math.Round(box.Width, 2).Should().Be(width);
		Math.Round(box.Height, 2).Should().Be(height);

		// The moved picture covers its box, so no edge of it shows.
		(view.X + (view.Scale * box.X)).Should().BeLessThanOrEqualTo(box.X + 0.01);
		(view.Y + (view.Scale * box.Y)).Should().BeLessThanOrEqualTo(box.Y + 0.01);
		(view.X + (view.Scale * (box.X + box.Width))).Should().BeGreaterThanOrEqualTo(box.X + box.Width - 0.01);
		(view.Y + (view.Scale * (box.Y + box.Height))).Should().BeGreaterThanOrEqualTo(box.Y + box.Height - 0.01);

		// The frame's still draws the same place of the root at the same point.
		var root = XDocument.Parse(SvgDocuments.Checked(animated.FrameAt(closed))).Root!;
		((string)root.Attribute("viewBox")!).Should().Be((string)still.Attribute("viewBox")!);
		var moved = Affine.Parse((string)PictureOf(root).Elements().Single().Attribute("transform")!)!.Value;
		var (px, py) = moved.Apply(10, 20);
		(px + moveX).Should().BeApproximately(view.X + (view.Scale * (10 + moveX)), 1e-3);
		(py + moveY).Should().BeApproximately(view.Y + (view.Scale * (20 + moveY)), 1e-3);

		using var manifest = JsonDocument.Parse(animated.Manifest);
		manifest.RootElement.GetProperty("view").GetProperty("box").EnumerateArray().Select(v => Math.Round(v.GetDouble(), 2)).ToList()
			.Should().Equal([Math.Round(box.X, 2), Math.Round(box.Y, 2), width, height]);
		manifest.RootElement.GetProperty("layers").EnumerateArray().Count(l => l.TryGetProperty("fixed", out var isFixed) && isFixed.GetBoolean()).Should().Be(1);

		// The stylesheet output moves a group inside the clipped one.
		var sheet = XDocument.Parse(Mermaid.Default.RenderSvg($"---\n{Steps}\n---\n{Title}{Around}{Source("flowchart")}")).Root!;
		((string)PictureOf(sheet).Elements().Single().Attribute("class")!).Should().Be("stm-anim stm-anim-view");
	}

	[VerifyTest]
	public void WithoutAFrameTheWholeDiagramMovesAndNoLayerIsFixed()
	{
		var animated = Mermaid.Default.Render($"---\n{Steps}\n---\n{Source("flowchart")}", Attributes).Animation!;

		animated.Layers.Any(l => l.Fixed).Should().BeFalse();
		NotNull(animated.StateAt(animated.Animation.Steps[1].End).View).Box.Should().BeNull();
		animated.Manifest.Should().NotContain("\"fixed\"");
		animated.Manifest.Should().NotContain("\"box\"");
	}

	[VerifyTest]
	public void EachLayerCutsThePictureOffAsTheStillDoes()
	{
		var animated = Mermaid.Default.Render($"---\nanimation: build\n---\n{Title}{Around}{Source("flowchart")}", Attributes).Animation!;
		foreach (var svg in animated.Layers.Select(l => l.Svg).Append(animated.Base))
		{
			var root = XDocument.Parse(svg).Root!;
			if (root.Elements().Any(e => (string?)e.Attribute("class") == FramedPicture.PictureClass))
			{
				var clip = (string)PictureOf(root).Attribute("clip-path")!;
				root.Descendants(Svg + "clipPath").Count(c => $"url(#{(string)c.Attribute("id")!})" == clip).Should().Be(1);
			}
		}
	}

	[VerifyTest]
	public void TheDotRunsOnItsOwnEdge()
	{
		var animated = Mermaid.Default.Render($"---\nanimation:\n  steps:\n    - travel: A -> B\n---\n{Title}{Around}{Source("flowchart")}", Attributes).Animation!;
		var step = animated.Animation.Steps[0];
		var root = XDocument.Parse(animated.FrameAt(step.Begin + ((step.End - step.Begin) / 2))).Root!;
		var still = XDocument.Parse(animated.Still).Root!;
		var dot = root.Descendants(Svg + "circle").Single(c => still.Descendants(Svg + "circle").All(s => s.ToString() != c.ToString()));
		var (x, y) = ToRoot(dot).Apply(Number(dot, "cx"), Number(dot, "cy"));

		var index = animated.Layers.ToList().FindIndex(l => l.Id == "e1" && l.Shape is not null);
		var nodes = new[] { "A", "B" }.Select(id => still.Descendants().Single(e => ((string?)e.Attribute("id"))?.Contains($"flowchart-{id}-", StringComparison.Ordinal) == true)).Select(n => ToRoot(n).Apply(0, 0)).ToList();
		index.Should().BeGreaterThanOrEqualTo(0);
		x.Should().BeGreaterThan(nodes[0].X);
		x.Should().BeLessThan(nodes[1].X);
		y.Should().BeApproximately(nodes[0].Y, 0.5);
	}

	private static string Source(string type) => Diagrams.Single(d => d.Type == type).Source;

	// What the module and the overlays draw, as markup: the content of the picture's group, or of the root but for what
	// Mermaid writes before it.
	private static string Inside(XElement root)
	{
		var framed = root.Elements().Any(e => (string?)e.Attribute("class") == FramedPicture.PictureClass);
		var elements = framed ? PictureOf(root).Elements() : root.Elements().SkipWhile(e => e.Name.LocalName is "title" or "desc" or "style" or "metadata").Skip(1);

		// The attribute output ends a clipped group with an empty text, for flutter_svg to draw the last text inside it.
		var drawn = elements.ToList();
		if (framed && drawn[^1] is { Name.LocalName: "text", IsEmpty: false, Value: "", HasAttributes: false })
		{
			drawn.RemoveAt(drawn.Count - 1);
		}

		return string.Concat(drawn.Select(e => e.ToString(SaveOptions.DisableFormatting)));
	}

	private static string Frame(XElement root) => root.Elements().Single(e => (string?)e.Attribute("class") == "stm-frame").ToString(SaveOptions.DisableFormatting);

	private static XElement PictureOf(XElement root) => root.Elements().Single(e => (string?)e.Attribute("class") == FramedPicture.PictureClass);

	private static (double X, double Y) Move(XElement root)
	{
		var move = Affine.Parse((string)PictureOf(root).Attribute("transform")!)!.Value;
		return (move.E, move.F);
	}

	private static Affine ToRoot(XElement element)
	{
		var all = Affine.Identity;
		foreach (var ancestor in element.AncestorsAndSelf().Reverse())
		{
			all = (string?)ancestor.Attribute("transform") is { } transform ? all.Then(Affine.Parse(transform)!.Value) : all;
		}

		return all;
	}

	private static (double Width, double Height) Picture(XElement root)
	{
		var clip = root.Elements(Svg + "clipPath").Single(e => ((string)e.Attribute("id")!).EndsWith("-framed-picture", StringComparison.Ordinal)).Elements().Single();
		return (Math.Round(Number(clip, "width"), 2), Math.Round(Number(clip, "height"), 2));
	}

	private static (double Width, double Height) Box(XElement root)
	{
		var box = ((string)root.Attribute("viewBox")!).Split(' ');
		return (Math.Round(double.Parse(box[2], CultureInfo.InvariantCulture), 2), Math.Round(double.Parse(box[3], CultureInfo.InvariantCulture), 2));
	}

	private static double Number(XElement element, string name) => double.Parse((string)element.Attribute(name)!, CultureInfo.InvariantCulture);
}
