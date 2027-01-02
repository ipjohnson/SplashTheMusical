using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Architecture;
using SplashTheMusical.Diagrams.C4;
using SplashTheMusical.Diagrams.Cynefin;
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
				var source = CorpusComparison.Source(CorpusCheck.CorpusRoot, name);
				if (!host.TryParse(source, out var parsed, out _) || SharedAnnotations.WordsOf(NotNull(parsed).DiagramType) is null || host.Plays(parsed!, null))
				{
					continue;
				}

				var document = parsed!;
				document.DiagramAnnotations = words;
				GiveTitle(document);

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
		VerifyEquivalent(framed, Mermaid.CoreModules.Select(m => m.DiagramType).Where(t => SharedAnnotations.WordsOf(t) is not null && t != "flowchart-elk").ToHashSet());
	}

	/// <summary>Gives the document the title of its front matter and of its <c>title</c> statement.</summary>
	private static void GiveTitle(MermaidDocument document)
	{
		document.Title = OwnTitle;
		switch (document)
		{
			case ArchitectureDocument d: d.DiagramTitle = OwnTitle; break;
			case C4Document d: d.DiagramTitle = OwnTitle; break;
			case CynefinDocument d: d.DiagramTitle = OwnTitle; break;
			case InfoDocument d: d.DiagramTitle = OwnTitle; break;
			case PacketDocument d: d.DiagramTitle = OwnTitle; break;
			case PieDocument d: d.DiagramTitle = OwnTitle; break;
			case QuadrantDocument d: d.DiagramTitle = OwnTitle; break;
			case RadarDocument d: d.DiagramTitle = OwnTitle; break;
			case RailroadDocument d: d.DiagramTitle = OwnTitle; break;
			case TimelineDocument d: d.DiagramTitle = OwnTitle; break;
			case TreeViewDocument d: d.DiagramTitle = OwnTitle; break;
			case TreemapDocument d: d.DiagramTitle = OwnTitle; break;
			case VennDocument d: d.DiagramTitle = OwnTitle; break;
			case WardleyDocument d: d.DiagramTitle = OwnTitle; break;
			case ZenUmlDocument d: d.DiagramTitle = OwnTitle; break;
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
