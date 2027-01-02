using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Diagrams.C4;
using SplashTheMusical.Diagrams.Cynefin;
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Diagrams.Info;
using SplashTheMusical.Diagrams.Packet;
using SplashTheMusical.Diagrams.Pie;
using SplashTheMusical.Diagrams.Quadrant;
using SplashTheMusical.Diagrams.Radar;
using SplashTheMusical.Diagrams.Railroad;
using SplashTheMusical.Diagrams.Timeline;
using SplashTheMusical.Diagrams.TreeView;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Diagrams.Venn;
using SplashTheMusical.Diagrams.Wardley;
using SplashTheMusical.Diagrams.ZenUml;
using SplashTheMusical.Looks;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The title, the subtitle, the note, the source and what was left out of a source's comments stand around the picture of
/// each type without an enhanced layout, in every look but <c>mermaid</c> and in both outputs.
/// </summary>
public class FramedDiagramTests
{
	/// <summary>The cases of each corpus folder that are drawn, spread over the folder.</summary>
	private const int CasesPerFolder = 5;

	/// <summary>A case of the one type whose cases share a folder with others and are in none of the places above.</summary>
	private const string PegCase = "railroad/mermaider-railroad-peg-list";

	// The words of every case, which the corpus has in no text of its own.
	private const string Title = "The frame has this title";
	private const string OwnTitle = "The type has this title";

	private const string Words = $"""
		%% @title {Title}
		%% @subtitle A subtitle that says in one sentence what there is to see in the picture under it.
		%% @note Heading: A note about the whole picture that is long enough for two lines of its column.
		%% @source A page of the handbook
		%% @leftout A part that is not drawn
		pie
		"a" : 1

		""";

	// The parts of the frame by their class, each with its whole text.
	private static readonly (string Class, string Text)[] Parts =
	[
		("stm-frame-title", Title),
		("stm-frame-subtitle", "A subtitle that says in one sentence what there is to see in the picture under it."),
		("stm-frame-note-heading", "Heading"),
		("stm-frame-note", "A note about the whole picture that is long enough for two lines of its column."),
		("stm-frame-source", "Source: A page of the handbook"),
		("stm-frame-left-out", "Left out: A part that is not drawn"),
	];

	/// <summary>Whether the type has no enhanced layout. The parsers of the types named here read their words themselves.</summary>
	private static bool IsFramed(string type) => SharedAnnotations.WordsOf(type) is not null || type is "classDiagram" or "flowchart-v2" or "flowchart-elk" or "swimlane" or "stateDiagram" or "requirement" or "treemap";

	/// <summary>The source without the notes on its parts, whose texts stand under the picture too.</summary>
	private static string WithoutAnnotations(string source) =>
		string.Join('\n', source.Split('\n').Where(line => !line.TrimStart().StartsWith("%% @", StringComparison.Ordinal)));

	[VerifyTest]
	public void EveryTypeWithoutAnEnhancedLayoutHasTheFrameInEveryLook()
	{
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var words = host.Parse(Words).DiagramAnnotations;
		var looks = StmLook.All.Select(l => (l.Name, l.Background)).Prepend((StmDefaultLook.Instance.Name, "#ffffff")).ToList();
		var schemes = ColorSchemeLook.BuiltIn.Select(l => (l.Name, l.Colors.Background)).ToList();
		var problems = new List<string>();
		var framed = new HashSet<string>();
		var pictures = 0;
		foreach (var folder in CorpusCheck.Cases(CorpusCheck.CorpusRoot).GroupBy(name => name[..(name.IndexOf('/') + 1)]))
		{
			var cases = folder.ToArray();
			foreach (var name in cases.Where((c, i) => i % Math.Max(1, cases.Length / CasesPerFolder) == 0 || c == PegCase))
			{
				var source = WithoutAnnotations(CorpusComparison.Source(CorpusCheck.CorpusRoot, name));
				if (!host.TryParse(source, out var parsed, out _) || !IsFramed(NotNull(parsed).DiagramType))
				{
					continue;
				}

				var document = parsed!;
				document.DiagramAnnotations = words;
				GiveTitle(document, OwnTitle);

				// A theme that the source names takes the place of the look's own, with its background.
				var themed = source.Contains("theme", StringComparison.OrdinalIgnoreCase);

				// The colour schemes draw alike but for their colours, so one case of each type is drawn in them.
				foreach (var (look, background) in framed.Contains(document.DiagramType) ? looks : [.. looks, .. schemes])
				{
					foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
					{
						try
						{
							var svg = host.RenderSvg(document, new RenderOptions { Look = look, Output = output });
							problems.AddRange(Problems(svg, themed ? null : background).Select(p => $"{name} in {look}, {(output.PresentationAttributes ? "attributes" : "stylesheet")}: {p}"));
							framed.Add(document.DiagramType);
							pictures += svg.Contains("stm-framed-picture\"", StringComparison.Ordinal) ? 1 : 0;
						}
						catch (Exception e) when (e is MermaidParseException or DiagramNotDrawnException)
						{
							// mermaid.js refuses the case too, or STM does not draw it.
						}
					}
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Take(60))}");

		pictures.Should().BeGreaterThan(0);

		// No case of the corpus is a flowchart-elk.
		VerifyEquivalent(framed, Mermaid.CoreModules.Select(m => m.DiagramType).Where(t => IsFramed(t) && t != "flowchart-elk").ToHashSet());
	}

	/// <summary>
	/// Sources of the types whose picture starts lower when the frame has the title, each with a text in the room the type's
	/// own title leaves.
	/// </summary>
	private static readonly (string Name, string Source)[] HighTexts =
	[
		("a pie with its percentages on its edge", "---\nconfig:\n  pie:\n    textPosition: 1\n---\npie\n\"Small\" : 4\n\"Big\" : 92\n\"Last\" : 4\n"),
		("a radar with its legend over its rings", "---\nconfig:\n  radar:\n    width: 200\n  themeVariables:\n    radar:\n      legendFontSize: 30\n---\nradar-beta\naxis a, b, c\ncurve x[\"Beds\"]{1, 2, 3}\n"),
		("a Wardley map with a label moved up", "wardley-beta\ncomponent Tea [0.99, 0.70] label [-20, -35]\n"),
		("a Wardley map with a note at its top", "wardley-beta\ncomponent Tea [0.5, 0.7]\nnote \"Dry beds\" [1.0, 0.3]\n"),
		("a Wardley map with a steep link's label at its top", "wardley-beta\ncomponent Tea [1.0, 0.5]\ncomponent Cup [0.99, 0.51]\nTea -> Cup; a label as long as this one is\n"),
		("a low Cynefin diagram", "---\nconfig:\n  cynefin:\n    height: 80\n---\ncynefin-beta\ncomplex\n\"Beds\"\n"),
		("a Cynefin diagram with an arrow over its domains", "---\nconfig:\n  cynefin:\n    height: 200\n---\ncynefin-beta\ncomplicated --> complex : \"Water\"\n"),
		("a gantt chart with a section of many lines", "---\nconfig:\n  gantt:\n    topPadding: 30\n---\ngantt\ndateFormat YYYY-MM-DD\nsection a<br>b<br>c<br>d<br>e\nDig : 2024-01-01, 1d\n"),
	];

	[VerifyTest]
	public void TheFramesTitleCutsNoTextOfThePicture()
	{
		var host = new Mermaid(new MermaidOptions { Limits = ResourceLimits.Unlimited });
		var words = host.Parse(Words).DiagramAnnotations;
		var untitled = host.Parse(Words.Replace($"%% @title {Title}", "", StringComparison.Ordinal)).DiagramAnnotations;
		var problems = new List<string>();
		var texts = 0;
		foreach (var (name, source) in HighTexts)
		{
			Compare(name, host.Parse(source)).Should().BeTrue($"{name} is drawn");
		}

		foreach (var folder in CorpusCheck.Cases(CorpusCheck.CorpusRoot).GroupBy(name => name[..(name.IndexOf('/') + 1)]))
		{
			// These types start their picture at a place of their own when the frame has the title, and the others at their first mark.
			var all = folder.Key is "pie/" or "radar/" or "wardley/" or "cynefin/" or "gantt/";
			var cases = folder.ToArray();
			foreach (var name in cases.Where((_, i) => all || i % Math.Max(1, cases.Length / CasesPerFolder) == 0))
			{
				if (host.TryParse(CorpusComparison.Source(CorpusCheck.CorpusRoot, name), out var parsed, out _) && (all || IsFramed(NotNull(parsed).DiagramType)))
				{
					Compare(name, parsed!);
				}
			}
		}

		problems.Should().BeEmpty($"{problems.Count} problems\n{string.Join('\n', problems.Take(60))}");
		texts.Should().BeGreaterThan(0);

		bool Compare(string name, MermaidDocument document)
		{
			try
			{
				var options = new RenderOptions { DiagramLook = NoneOfThese.Instance, Output = SvgOutput.Attributes };
				GiveTitle(document, "");
				document.DiagramAnnotations = untitled;
				var without = PictureTexts(XDocument.Parse(host.RenderSvg(document, options)).Root!);
				document.DiagramAnnotations = words;
				var with = PictureTexts(XDocument.Parse(host.RenderSvg(document, options)).Root!);
				if (!with.Select(t => t.Text).SequenceEqual(without.Select(t => t.Text)))
				{
					problems.Add($"{name} draws other texts");
					return true;
				}

				for (var i = 0; i < with.Count; i++)
				{
					texts++;

					// Coordinates are written with two decimals.
					if (with[i].Cut > without[i].Cut + 0.05)
					{
						problems.Add($"{name}: '{with[i].Text}' is cut by {with[i].Cut}, and by {without[i].Cut} without the title");
					}
				}

				return true;
			}
			catch (Exception e) when (e is MermaidParseException or DiagramNotDrawnException)
			{
				// mermaid.js refuses the case too, or STM does not draw it.
				return false;
			}
		}
	}

	/// <summary>The texts of the picture, each with how much of its height is outside the canvas of the picture.</summary>
	private static List<(string Text, double Cut)> PictureTexts(XElement root)
	{
		var found = new List<(string Text, double Cut)>();
		if (root.Elements().SingleOrDefault(e => (string?)e.Attribute("class") == "stm-framed-picture") is { } picture)
		{
			var canvas = Canvas(root)!.Value;
			Add(picture, Affine.Identity, canvas);
		}

		return found;

		void Add(XElement element, Affine parent, Rect canvas)
		{
			var toRoot = (string?)element.Attribute("transform") is { } transform ? parent.Then(Affine.Parse(transform)!.Value) : parent;
			if (element.Name.LocalName != "text")
			{
				foreach (var child in element.Elements().Where(e => e.Name.LocalName is not ("defs" or "clipPath")))
				{
					Add(child, toRoot, canvas);
				}

				return;
			}

			if (string.IsNullOrWhiteSpace(element.Value))
			{
				return;
			}

			// The attribute output writes each text at its alphabetic baseline and gives it its font.
			var font = new FontSpec((string?)element.Attribute("font-family") ?? "sans-serif", Inherited(element, "font-size", 16), (int)Inherited(element, "font-weight", 400));
			var metrics = TextMeasurer.Default.Measure(element.Value, font);
			var x = (string?)element.Attribute("x") is { } at ? Parse(at) : 0;
			var left = (string?)element.AncestorsAndSelf().Select(e => e.Attribute("text-anchor")).FirstOrDefault(a => a is not null) switch
			{
				"middle" => x - (metrics.Width / 2),
				"end" => x - metrics.Width,
				_ => x,
			};
			var lines = element.DescendantNodes().OfType<XText>().Where(t => !string.IsNullOrWhiteSpace(t.Value))
				.Select(t => (string?)t.Ancestors().Select(e => e.Attribute("y")).FirstOrDefault(a => a is not null) is { } y ? Parse(y) : 0).ToList();
			double[] corners =
			[
				toRoot.Apply(left, lines.Min() - metrics.Ascent).Y,
				toRoot.Apply(left + metrics.Width, lines.Min() - metrics.Ascent).Y,
				toRoot.Apply(left, lines.Max() + metrics.Descent).Y,
				toRoot.Apply(left + metrics.Width, lines.Max() + metrics.Descent).Y,
			];
			found.Add((element.Value, Math.Max(0, canvas.Y - corners.Min()) + Math.Max(0, corners.Max() - canvas.Bottom)));
		}
	}

	private static double Inherited(XElement element, string name, double missing) =>
		(string?)element.AncestorsAndSelf().Select(e => e.Attribute(name)).FirstOrDefault(a => a is not null) switch
		{
			null or "normal" => missing,
			"bold" or "bolder" => 700,
			var value => Parse(value.EndsWith("px", StringComparison.Ordinal) ? value[..^2] : value),
		};

	/// <summary>A look with the frame that gives no type of these an enhanced layout, so a gantt chart is mermaid.js's too.</summary>
	private sealed class NoneOfThese : IDiagramLook
	{
		public static NoneOfThese Instance { get; } = new();

		public string Name => "none-of-these";

		public MermaidValue? ConfigDefaults => null;

		public LookOptions Options { get; } = new() { EnhancedTypes = ["figure"] };
	}

	/// <summary>Gives the document the title of its front matter and of its <c>title</c> statement.</summary>
	private static void GiveTitle(MermaidDocument document, string title)
	{
		document.Title = title;
		switch (document)
		{
			case ArchitectureDocument d: d.DiagramTitle = title; break;
			case C4Document d: d.DiagramTitle = title; break;
			case CynefinDocument d: d.DiagramTitle = title; break;
			case GanttDocument d: d.DiagramTitle = title; break;
			case InfoDocument d: d.DiagramTitle = title; break;
			case PacketDocument d: d.DiagramTitle = title; break;
			case PieDocument d: d.DiagramTitle = title; break;
			case QuadrantDocument d: d.DiagramTitle = title; break;
			case RadarDocument d: d.DiagramTitle = title; break;
			case RailroadDocument d: d.DiagramTitle = title; break;
			case TimelineDocument d: d.DiagramTitle = title; break;
			case TreeViewDocument d: d.DiagramTitle = title; break;
			case TreemapDocument d: d.DiagramTitle = title; break;
			case VennDocument d: d.DiagramTitle = title; break;
			case WardleyDocument d: d.DiagramTitle = title; break;
			case ZenUmlDocument d: d.DiagramTitle = title; break;
			default: break;
		}
	}

	/// <summary>
	/// One line for each word that is missing or drawn twice, for the type's own title, and for each text of the frame that is
	/// cut, over another one or over the picture, or that has too little contrast with <paramref name="background"/>.
	/// </summary>
	private static IEnumerable<string> Problems(string svg, string? background)
	{
		var result = SvgSanitizer.SanitizeRendererOutput(svg);
		if (result.HasViolations || !ReferenceEquals(result.Svg, svg))
		{
			yield return $"the sanitizer changes it: {string.Join(", ", result.Violations)}";
		}

		if (svg.Contains(OwnTitle, StringComparison.Ordinal))
		{
			yield return "the type draws its own title";
		}

		var root = XDocument.Parse(svg).Root!;
		var canvas = Canvas(root);
		var view = ((string)root.Attribute("viewBox")!).Split(' ');
		var (width, height) = (Parse(view[2]), Parse(view[3]));
		var texts = root.Descendants().Where(e => e.Name.LocalName == "text" && ((string?)e.Attribute("class"))?.StartsWith("stm-frame-", StringComparison.Ordinal) == true).ToList();
		foreach (var (part, text) in Parts)
		{
			var drawn = string.Join(' ', texts.Where(t => (string?)t.Attribute("class") == part).Select(t => t.Value));
			if (drawn != text)
			{
				yield return $"{part} says '{drawn}'";
			}
		}

		var boxes = texts.ConvertAll(Box);
		for (var i = 0; i < boxes.Count; i++)
		{
			var box = boxes[i];
			if (box.X < 0 || box.Y < 0 || box.Right > width || box.Bottom > height)
			{
				yield return $"'{texts[i].Value}' is cut";
			}

			if (canvas is { } picture && Meets(box, picture))
			{
				yield return $"'{texts[i].Value}' is over the picture";
			}

			if (boxes.Take(i).Any(b => Meets(b, box)))
			{
				yield return $"'{texts[i].Value}' is over another text";
			}

			if (background is not null && SchemeColor.Contrast(SchemeColor.FromKhroma((string)texts[i].Attribute("fill")!), SchemeColor.FromKhroma(background)) < 4.5)
			{
				yield return $"'{texts[i].Value}' in {(string?)texts[i].Attribute("fill")} has too little contrast";
			}
		}
	}

	/// <summary>
	/// The canvas of the picture, which draws nothing outside its clip, or <c>null</c> for a picture that draws nothing, whose
	/// group a look with compact output leaves out.
	/// </summary>
	private static Rect? Canvas(XElement root)
	{
		if (root.Elements().SingleOrDefault(e => (string?)e.Attribute("class") == "stm-framed-picture") is not { } picture)
		{
			return null;
		}

		var clip = root.Descendants().Single(e => e.Name.LocalName == "clipPath" && $"url(#{(string?)e.Attribute("id")})" == (string?)picture.Attribute("clip-path")).Elements().Single();
		var move = ((string)picture.Attribute("transform")!)["translate(".Length..^1].Split(',');
		return new Rect(Number(clip, "x") + Parse(move[0]), Number(clip, "y") + Parse(move[1]), Number(clip, "width"), Number(clip, "height"));
	}

	private static Rect Box(XElement text)
	{
		var font = new FontSpec((string)text.Attribute("font-family")!, Number(text, "font-size"), text.Attribute("font-weight") is null ? 400 : (int)Number(text, "font-weight"));
		var metrics = TextMeasurer.Default.Measure(text.Value, font);
		return new Rect(Number(text, "x"), Number(text, "y") - metrics.Ascent, metrics.Width, metrics.Ascent + metrics.Descent);
	}

	// Coordinates are written with two decimals, and two lines may share the room between them.
	private static bool Meets(Rect a, Rect b) => a.X < b.Right - 1 && b.X < a.Right - 1 && a.Y < b.Bottom - 1 && b.Y < a.Bottom - 1;

	private static double Number(XElement element, string name) => Parse((string)element.Attribute(name)!);

	private static double Parse(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
