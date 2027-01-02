using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The title, the subtitle, the notes, the sources and what was left out of a source's comments, which stand around the
/// picture of a type that has no enhanced layout.
/// </summary>
public class FramedDiagramTests
{
	private const string Words = """
		%% @title What the garden gave
		%% @subtitle Tomatoes lead.
		%% @note Weights: Each basket was weighed.
		%% @source The garden book
		%% @leftout Herbs

		""";

	private const string OwnTitle = "Own title";

	private static readonly SvgOutput[] Outputs = [SvgOutput.Stylesheet, SvgOutput.Attributes];

	private static readonly string[] AllWords = ["What the garden gave", "Tomatoes lead.", "Weights", "Each basket was weighed.", "Source: The garden book", "Left out: Herbs"];

	/// <summary>A source of each type that draws a title of its own, with its own title.</summary>
	public static IEnumerable<string> Titled() =>
	[
		"pie\ntitle Own title\n\"Tomatoes\" : 42\n\"Beans\" : 18\n",
		"radar-beta\ntitle Own title\naxis a[\"Taste\"], b[\"Yield\"], c[\"Care\"]\ncurve x[\"Tomato\"]{80,90,40}\n",
		"quadrantChart\ntitle Own title\nx-axis Low --> High\nPoint: [0.3, 0.6]\n",
		"timeline\ntitle Own title\n2024 : Beds dug\n",
		"packet\ntitle Own title\n0-15: \"Source\"\n",
		"venn-beta\ntitle Own title\nset A\nset B\n",
		"treemap-beta\ntitle Own title\n\"Garden\"\n  \"Beds\": 10\n",
		"cynefin-beta\ntitle Own title\ncomplex\n\"Weather\"\n",
		"wardley-beta\ntitle Own title\ncomponent Tea [0.60, 0.70]\n",
		"zenuml\ntitle Own title\nA->B: hello\n",
		"C4Context\ntitle Own title\nPerson(a, \"Gardener\")\n",
		"---\ntitle: Own title\n---\nflowchart LR\nA --> B\n",
		"---\ntitle: Own title\n---\nstateDiagram-v2\nA --> B\n",
		"---\ntitle: Own title\n---\nclassDiagram\nclass Plant\n",
		"---\ntitle: Own title\n---\nrequirementDiagram\nelement bed {\ntype: soil\n}\n",
		"---\ntitle: Own title\n---\nusecase-beta\nactor Gardener\n",
		"---\ntitle: Own title\nconfig:\n  look: handDrawn\n---\nerDiagram\nBED ||--o{ PLANT : holds\n",
	];

	/// <summary>The types that a look of a host may leave without their enhanced layout.</summary>
	public static IEnumerable<string> Left() =>
	[
		"gantt\ntitle Own title\ndateFormat YYYY-MM-DD\nDig :a, 2027-01-04, 3d\n",
		"sequenceDiagram\ntitle Own title\nA->>B: hello\n",
		"journey\ntitle Own title\nsection Spring\nDig: 3: Ada\n",
		"xychart-beta\ntitle \"Own title\"\nx-axis [a, b]\nline [1, 2]\n",
		"---\ntitle: Own title\n---\ngitGraph\ncommit\n",
	];

	/// <summary>The source with comments above its keyword line, after its front matter.</summary>
	private static string With(string words, string source)
	{
		var at = source.StartsWith("---", StringComparison.Ordinal) ? source.IndexOf("\n---\n", StringComparison.Ordinal) + 5 : 0;
		return source.Insert(at, words);
	}

	[VerifyTest]
	[RowSource(nameof(Titled))]
	public void TheFramesTitleTakesThePlaceOfTheTypesOwn(string source)
	{
		foreach (var output in Outputs)
		{
			CheckTitles(Mermaid.Default, source, new RenderOptions { Output = output });
		}
	}

	[VerifyTest]
	[RowSource(nameof(Left))]
	public void ATypeThatALookDoesNotEnhanceHasTheFrame(string source)
	{
		var host = new Mermaid(looks: [PieAlone.Instance]);
		foreach (var output in Outputs)
		{
			CheckTitles(host, source, new RenderOptions { Output = output, Look = PieAlone.Instance.Name });
		}
	}

	private static void CheckTitles(Mermaid host, string source, RenderOptions options)
	{
		var plain = host.RenderSvg(source, options);
		var framed = SvgDocuments.Checked(host.RenderSvg(With(Words, source), options));
		var untitled = SvgDocuments.Checked(host.RenderSvg(With("%% @subtitle Tomatoes lead.\n", source), options));

		Texts(plain).Should().Contain(OwnTitle);
		Texts(framed).Should().NotContain(OwnTitle);
		foreach (var word in AllWords)
		{
			Texts(framed).Count(t => t == word).Should().Be(1, word);
		}

		Texts(untitled).Count(t => t == OwnTitle).Should().Be(1);
		Texts(untitled).Should().Contain("Tomatoes lead.");
		Texts(untitled).Should().NotContain("What the garden gave");

		// The picture under the frame's title is lower by the room of its own, or its chart fills that room of a canvas of fixed size.
		var own = Box(plain);
		var picture = Picture(framed);
		if (source.StartsWith("quadrantChart", StringComparison.Ordinal) || source.StartsWith("venn", StringComparison.Ordinal) || source.StartsWith("xychart", StringComparison.Ordinal))
		{
			picture.Height.Should().Be(own.Height);
		}
		else
		{
			picture.Height.Should().BeLessThan(own.Height);
		}

		picture.Width.Should().BeLessThanOrEqualTo(own.Width + 0.01);
		Picture(untitled).Should().Be(own);
	}

	[VerifyTest]
	[Row("info\n")]
	[Row("mindmap\n  root((Garden))\n    Beds\n")]
	[Row("block-beta\na b\n")]
	[Row("sankey-beta\nBeds,Kitchen,10\n")]
	[Row("architecture-beta\nservice db(database)[Database]\n")]
	[Row("kanban\n  Todo\n    Dig\n")]
	[Row("treeView-beta\n\"garden\"\n    \"beds\"\n")]
	[Row("ishikawa-beta\n    Dry beds\n    Water\n")]
	[Row("swimlane-beta TB\nsubgraph one[One]\nA\nend\n")]
	public void ATypeWithoutATitleHasTheWholeFrame(string source)
	{
		foreach (var output in Outputs)
		{
			var options = new RenderOptions { Output = output };
			var framed = SvgDocuments.Checked(Mermaid.Default.RenderSvg(Words + source, options));

			foreach (var word in AllWords)
			{
				Texts(framed).Count(t => t == word).Should().Be(1, word);
			}
		}
	}

	[VerifyTest]
	public void TheWordsStandAboveAndUnderThePicture()
	{
		var root = XDocument.Parse(Mermaid.Default.RenderSvg(Words + "pie\n\"a\" : 1\n\"b\" : 2\n")).Root!;
		var (top, bottom) = Edges(root);
		double Y(string text) => Number(root.Descendants().Single(e => e.Name.LocalName == "text" && e.Value == text), "y");

		Y("What the garden gave").Should().BeLessThan(Y("Tomatoes lead."));
		Y("Tomatoes lead.").Should().BeLessThan(top);
		Y("Weights").Should().BeGreaterThan(bottom);
		Y("Each basket was weighed.").Should().BeGreaterThan(Y("Weights"));
		Y("Source: The garden book").Should().BeGreaterThan(Y("Each basket was weighed."));
		Y("Left out: Herbs").Should().BeGreaterThan(Y("Source: The garden book"));
		Math.Round(Number(root, "width"), 2).Should().Be(Box(root.ToString()).Width);
	}

	[VerifyTest]
	[Row("pie\n\"a\" : 1\n")]
	[Row("---\ntitle: Own title\n---\nflowchart LR\nA --> B\n")]
	[Row("erDiagram\nBED ||--o{ PLANT : holds\n")]
	public void TheLookMermaidDrawsNoFrame(string source)
	{
		foreach (var output in Outputs)
		{
			var mermaid = new RenderOptions { Output = output, Look = "mermaid" };
			var plain = Mermaid.Default.RenderSvg(source, mermaid);

			Mermaid.Default.RenderSvg(With(Words, source), mermaid).Should().Be(plain);
			Mermaid.Default.RenderSvg(With(Words + "%% @look mermaid\n", source), new RenderOptions { Output = output }).Should().Be(plain);
		}
	}

	[VerifyTest]
	[Row("%% @title\n")]
	[Row("%% @look stm\n")]
	[Row("%% @owner Ada\n")]
	[Row("%% A plain comment\n")]
	public void ASourceWithNoWordOfTheFrameDrawsAsBefore(string comment)
	{
		const string Source = "pie\ntitle Own title\n\"a\" : 1\n";
		foreach (var output in Outputs)
		{
			var options = new RenderOptions { Output = output };
			Mermaid.Default.RenderSvg(comment + Source, options).Should().Be(Mermaid.Default.RenderSvg(Source, options));
		}
	}

	[VerifyTest]
	public void TheAccessibleTitleAndDescriptionStay()
	{
		const string Source = "pie\naccTitle: Spoken title\naccDescr: Spoken text\n\"a\" : 1\n";
		var root = XDocument.Parse(Mermaid.Default.RenderSvg(Words + Source)).Root!;

		root.Elements().Single(e => e.Name.LocalName == "title").Value.Should().Be("Spoken title");
		root.Elements().Single(e => e.Name.LocalName == "desc").Value.Should().Be("Spoken text");
		XDocument.Parse(Mermaid.Default.RenderSvg(Words + "pie\n\"a\" : 1\n")).Root!.Elements().Any(e => e.Name.LocalName == "title").Should().BeFalse();
	}

	[VerifyTest]
	public void StrictStylingKeepsTheWords()
	{
		foreach (var source in new[] { "flowchart LR\nA --> B\nstyle A fill:#f00\n", "C4Context\ntitle Own title\nPerson(a, \"Gardener\")\nUpdateElementStyle(a, $bgColor=\"red\")\n" })
		{
			var texts = Texts(Mermaid.Default.RenderSvg(Words + source, new RenderOptions { StrictStyling = new StrictStyling() }));

			VerifyEquivalent(AllWords.Where(w => !texts.Contains(w)).ToList(), new List<string>());
			texts.Should().NotContain(OwnTitle);
		}
	}

	[VerifyTest]
	[Row("---\ntitle: Own title\nanimation: auto\n---\nflowchart LR\nA --> B\n")]
	[Row("---\ntitle: Own title\n---\nflowchart LR\nA e1@--> B\ne1@{ animate: true }\n")]
	public void ADiagramThatPlaysDrawsWithoutTheFrameAndWithItsOwnTitle(string source)
	{
		foreach (var output in Outputs)
		{
			var options = new RenderOptions { Output = output };
			var plain = Mermaid.Default.Render(source, options);
			var worded = Mermaid.Default.Render(With(Words, source), options);

			worded.Svg.Should().Be(plain.Svg);
			worded.Animation!.Base.Should().Be(plain.Animation!.Base);
			Mermaid.Default.RenderSvg(With(Words, source), options).Should().Be(Mermaid.Default.RenderSvg(source, options));

			var still = Texts(Mermaid.Default.RenderSvg(With(Words, source), options with { Animation = new AnimationOptions { Enabled = false } }));
			still.Should().Contain("What the garden gave");
			still.Should().NotContain(OwnTitle);
		}
	}

	[VerifyTest]
	public void WhatAPictureDrawsPastItsCanvasIsCutOff()
	{
		// A pie chart with no slice has a canvas narrower than its circle.
		var root = XDocument.Parse(Mermaid.Default.RenderSvg(Words + "pie showData\n")).Root!;
		var group = root.Elements().Single(e => (string?)e.Attribute("class") == "stm-framed-picture");
		var clip = root.Descendants().Single(e => e.Name.LocalName == "clipPath" && $"url(#{e.Attribute("id")!.Value})" == (string?)group.Attribute("clip-path"));

		Number(clip.Elements().Single(), "width").Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void ThePictureOfAPieStartsOverTheLineAroundIt()
	{
		var root = XDocument.Parse(Mermaid.Default.RenderSvg("%% @title The hall\npie\n\"Seats\" : 3\n\"Aisles\" : 1\n", new RenderOptions { Look = "stm" })).Root!;
		var circle = root.Descendants().Single(e => (string?)e.Attribute("class") == "pieOuterCircle");
		var center = Parse(((string)circle.Parent!.Parent!.Attribute("transform")!).Split(',', ')')[1]);

		// The line is two wide.
		Number(Clip(root), "y").Should().Be(center - Number(circle, "r") - 1);
	}

	[VerifyTest]
	[Row("---\nconfig:\n  pie:\n    textPosition: 1\n---\npie\n\"Small\" : 4\n\"Big\" : 92\n\"Last\" : 4\n", "4%")]
	[Row("wardley-beta\ncomponent Tea [0.99, 0.70] label [-20, -35]\n", "Tea")]
	[Row("wardley-beta\ncomponent Tea [0.5, 0.7]\nnote \"Dry beds\" [1.0, 0.3]\n", "Dry beds")]
	[Row("---\nconfig:\n  cynefin:\n    height: 80\n---\ncynefin-beta\ncomplex\n\"Beds\"\n", "Complex")]
	[Row("---\nconfig:\n  gantt:\n    topPadding: 30\n---\ngantt\ndateFormat YYYY-MM-DD\nsection a<br>b<br>c<br>d<br>e\nDig : 2024-01-01, 1d\n", "abcde")]
	public void ATextWhereTheTypesOwnTitleStoodIsNotCut(string source, string text)
	{
		// This look gives a gantt chart no enhanced layout.
		var host = new Mermaid(looks: [PieAlone.Instance]);
		var options = new RenderOptions { Output = SvgOutput.Attributes, Look = PieAlone.Instance.Name };
		var root = XDocument.Parse(SvgDocuments.Checked(host.RenderSvg(With("%% @title What the garden gave\n", source), options))).Root!;
		var clip = Number(Clip(root), "y");
		var found = root.Descendants().Where(e => e.Name.LocalName == "text" && e.Value == text).ToList();
		found.Should().NotBeEmpty();
		foreach (var element in found)
		{
			var y = Parse((string)(element.Elements().FirstOrDefault()?.Attribute("y") ?? element.Attribute("y"))!);
			foreach (var moved in element.AncestorsAndSelf().TakeWhile(e => (string?)e.Attribute("class") != "stm-framed-picture"))
			{
				y += (string?)moved.Attribute("transform") is { } transform ? Affine.Parse(transform)!.Value.F : 0;
			}

			(y - (0.7 * Parse((string)element.Attribute("font-size")!))).Should().BeGreaterThan(clip, text);
		}
	}

	[VerifyTest]
	[Row("circle")]
	[Row("polygon")]
	public void ARadarWhoseValuesAreAllZeroHasItsPicture(string graticule)
	{
		var root = XDocument.Parse(Mermaid.Default.RenderSvg($"%% @title The hall\nradar-beta\naxis a, b, c\ncurve x{{0, 0, 0}}\ngraticule {graticule}\n", new RenderOptions { Look = "stm" })).Root!;

		// The chart starts at the label over its rings.
		Number(Clip(root), "y").Should().BeGreaterThan(0);
	}

	[VerifyTest]
	public void TheLayersOfACollapseDrawTheFramedStill()
	{
		var options = new RenderOptions { Output = SvgOutput.Attributes };
		const string Source = Words + "flowchart LR\nA --> B\nsubgraph S [Group]\nB --> C\nend\n";

		var layered = CollapseLayers.Render(Mermaid.Default, Source, options)!;

		layered.FrameAt(layered.Animation.Duration).Should().Be(Mermaid.Default.RenderSvg(Source, options));
		layered.Layers.Count(l => l.Box is not null).Should().Be(4);

		// The layers of a source that plays an animation have no frame, as its drawing has none.
		const string Animated = "---\nanimation: auto\n---\n" + Source;
		var playing = CollapseLayers.Render(Mermaid.Default, Animated, options)!;
		playing.Still.Should().NotContain("stm-frame");
		CollapseLayers.Render(Mermaid.Default, Animated, options with { Animation = new AnimationOptions { Enabled = false } })!.Still.Should().Contain("stm-frame");
	}

	private static List<string> Texts(string svg) =>
		[.. XDocument.Parse(svg).Descendants().Where(e => e.Name.LocalName is "text" or "p" && e.Value.Length > 0).Select(e => e.Value.Trim())];

	private static (double Width, double Height) Box(string svg)
	{
		var view = ((string)XDocument.Parse(svg).Root!.Attribute("viewBox")!).Split(' ');
		return (Math.Round(Parse(view[2]), 2), Math.Round(Parse(view[3]), 2));
	}

	/// <summary>The size of the canvas the picture has in its frame.</summary>
	private static (double Width, double Height) Picture(string svg)
	{
		var clip = Clip(XDocument.Parse(svg).Root!);
		return (Math.Round(Number(clip, "width"), 2), Math.Round(Number(clip, "height"), 2));
	}

	private static (double Top, double Bottom) Edges(XElement root)
	{
		var clip = Clip(root);
		var move = ((string)root.Elements().Single(e => (string?)e.Attribute("class") == "stm-framed-picture").Attribute("transform")!).Split(',', ')')[1];
		var top = Number(clip, "y") + Parse(move);
		return (top, top + Number(clip, "height"));
	}

	private static XElement Clip(XElement root) =>
		root.Descendants().Single(e => e.Name.LocalName == "clipPath" && ((string)e.Attribute("id")!).EndsWith("-framed-picture", StringComparison.Ordinal)).Elements().Single();

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);

	/// <summary>A host's look that enhances the pie chart alone, which has no enhanced layout.</summary>
	private sealed class PieAlone : IDiagramLook
	{
		public static PieAlone Instance { get; } = new();

		public string Name => "pie-alone";

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options { get; } = new() { EnhancedTypes = ["pie"] };
	}
}
