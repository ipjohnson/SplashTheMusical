using System.Globalization;
using System.Text.Json;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Tests.Site;

/// <summary>
/// The sources the site draws live with <c>&lt;stm-diagram&gt;</c>: the animation guide's examples in
/// <c>site/public/animation</c> and the home page's and the looks guide's in <c>site/.vitepress/theme/diagrams</c>.
/// </summary>
public class SiteDiagramTests
{
	private const string Animation = "site/public/animation";
	private const string Diagrams = "site/.vitepress/theme/diagrams";
	private const string Looks = "site/.vitepress/theme/looks.js";
	private const string SiteLooks = "site/.vitepress/theme/site-looks.json";

	public static IEnumerable<string> Files() =>
		new[] { Animation, Diagrams }
			.SelectMany(folder => Directory.EnumerateFiles(Path.Combine(SiteSamples.Repository(), folder))
				.Where(f => Path.GetExtension(f) is ".mmd" or ".mockup" or ".yaml")
				.Select(f => $"{folder}/{Path.GetFileName(f)}"))
			.Order(StringComparer.Ordinal);

	[VerifyTest]
	[RowSource(nameof(Files))]
	public void TheSourceDrawsWithoutAProblem(string file)
	{
		var problems = PlaygroundExampleTests.Problems(File.ReadAllText(Path.Combine(SiteSamples.Repository(), file)));

		problems.Should().BeEmpty($"{file}:\n{string.Join('\n', problems)}");
	}

	public static IEnumerable<string> HtmlTwins() =>
		Directory.EnumerateFiles(Path.Combine(SiteSamples.Repository(), Diagrams), "*-html.mockup")
			.Select(f => Path.GetFileName(f))
			.Order(StringComparer.Ordinal);

	/// <summary>
	/// The home page's YAML and HTML switch shows <c>name-html.mockup</c> beside <c>name.mockup</c>, of the diagrams or of
	/// the playground's examples, so the twin draws the same SVG in each state.
	/// </summary>
	[VerifyTest]
	[RowSource(nameof(HtmlTwins))]
	public void TheHtmlTwinDrawsItsYamlMockup(string file)
	{
		var repository = SiteSamples.Repository();
		var name = file[..^"-html.mockup".Length] + ".mockup";
		var yamlFile = new[] { Diagrams, "site/.vitepress/theme/examples" }
			.Select(folder => Path.Combine(repository, folder, name))
			.FirstOrDefault(File.Exists);
		NotNull(yamlFile);
		var html = PlaygroundExampleTests.Stm.Parse(File.ReadAllText(Path.Combine(repository, Diagrams, file)));
		var yaml = PlaygroundExampleTests.Stm.Parse(File.ReadAllText(yamlFile));
		var states = new List<string?> { null };
		states.AddRange(PlaygroundExampleTests.Stm.Render(yaml).States);

		foreach (var state in states)
		{
			var options = new RenderOptions { State = state };
			PlaygroundExampleTests.Stm.RenderSvg(html, options).Should().Be(PlaygroundExampleTests.Stm.RenderSvg(yaml, options), $"state {state ?? "(none)"}");
		}
	}

	[VerifyTest]
	public void EachAnimatedDiagramOfAPageIsAFileAndEachFileIsShown()
	{
		var site = Path.Combine(SiteSamples.Repository(), "site");
		var named = Directory.EnumerateFiles(site, "*.*", SearchOption.AllDirectories)
			.Where(f => Path.GetExtension(f) is ".md" or ".vue" && !f.Contains("node_modules", StringComparison.Ordinal))
			.SelectMany(f => Named(File.ReadAllText(f)))
			.ToHashSet();
		var files = Directory.EnumerateFiles(Path.Combine(SiteSamples.Repository(), Animation), "*.mmd")
			.Select(f => Path.GetFileNameWithoutExtension(f))
			.ToHashSet();

		VerifyEquivalent(named, files);
	}

	[VerifyTest]
	public void TheLooksListHoldsEachLookWithItsBackground()
	{
		var listed = Listed(File.ReadAllText(Path.Combine(SiteSamples.Repository(), Looks)));
		var expected = StmLook.All.Select(look => (look.Name, look.Background)).ToList();

		VerifyEquivalent(listed, expected);
	}

	public static IEnumerable<string> SiteLookNames() =>
		JsonDocument.Parse(File.ReadAllText(Path.Combine(SiteSamples.Repository(), SiteLooks))).RootElement.EnumerateArray()
			.Select(look => look.GetProperty("name").GetString()!)
			.ToList();

	[VerifyTest]
	[RowSource(nameof(SiteLookNames))]
	public void TheSiteLookDrawsThePipeline(string name)
	{
		var look = SiteLook(name).ToLook();
		var source = File.ReadAllText(Path.Combine(SiteSamples.Repository(), Diagrams, "release-pipeline.mmd"));
		var warnings = new List<MermaidDiagnostic>();

		var svg = Mermaid.Default.RenderSvg(source, new RenderOptions { DiagramLook = look, Diagnostics = warnings });

		warnings.Should().BeEmpty($"{string.Join('\n', warnings)}");
		svg.Should().Contain(look.Design.Palette.Line);
	}

	[VerifyTest]
	[RowSource(nameof(SiteLookNames))]
	public void EachTextOfTheSiteLookHasAContrastOfAtLeastFourAndAHalf(string name)
	{
		var p = SiteLook(name).Palette;
		var pairs = new (string Text, string Fill, string What)[]
		{
			(p.Text, p.Background, "text on background"),
			(p.NodeText, p.Node.Fill, "nodeText on node"),
			(p.NodeText, p.Idle.Fill, "nodeText on idle"),
			(p.NodeText, p.Active.Fill, "nodeText on active"),
			(p.NodeText, p.Done.Fill, "nodeText on done"),
			(p.NodeText, p.Blocked.Fill, "nodeText on blocked"),
			(p.GroupTitle, p.Group.Fill, "groupTitle on group"),
			(p.NoteText, p.Note.Fill, "noteText on note"),
		};

		var low = pairs.Where(t => Contrast(t.Text, t.Fill) < 4.5).Select(t => $"{t.What}: {Contrast(t.Text, t.Fill):F2}").ToList();

		low.Should().BeEmpty($"{string.Join('\n', low)}");
	}

	[VerifyTest]
	public void ContrastIsTheWcagRatio()
	{
		Math.Round(Contrast("#000000", "#ffffff"), 2).Should().Be(21);
		Math.Round(Contrast("#777777", "#ffffff"), 2).Should().Be(4.48);
	}

	[VerifyTest]
	public void NamedReadsTheNameOfEachAnimatedDiagram()
	{
		const string Page = "Text\n\n<AnimatedDiagram name=\"walk\" />\n\n<AnimatedDiagram name=\"build\" :autoplay=\"false\" />\n";

		VerifyEquivalent(Named(Page), new List<string> { "walk", "build" });
	}

	/// <summary>The look <c>site/.vitepress/theme/stm-worker.js</c> makes of the entry of <c>site-looks.json</c> named <paramref name="name"/>.</summary>
	private static LookDesign SiteLook(string name)
	{
		var entry = JsonDocument.Parse(File.ReadAllText(Path.Combine(SiteSamples.Repository(), SiteLooks))).RootElement.EnumerateArray()
			.Single(look => look.GetProperty("name").GetString() == name);
		var colors = entry.GetProperty("palette");
		string Color(string key) => colors.GetProperty(key).GetString()!;
		LookPaint Paint(string key) => new(colors.GetProperty(key)[0].GetString()!, colors.GetProperty(key)[1].GetString()!);
		var palette = new LookPalette
		{
			Background = Color("background"),
			Node = Paint("node"),
			NodeText = Color("nodeText"),
			Text = Color("text"),
			Line = Color("line"),
			Group = Paint("group"),
			GroupTitle = Color("groupTitle"),
			Note = Paint("note"),
			NoteText = Color("noteText"),
			Lifeline = Color("lifeline"),
			Activation = Color("activation"),
			RowEven = Color("rowEven"),
			Idle = Paint("idle"),
			Active = Paint("active"),
			Done = Paint("done"),
			Blocked = Paint("blocked"),
		};
		var from = entry.GetProperty("from").GetString()!;
		var design = StmLook.All.Single(look => look.Name == from).Design with
		{
			Name = name,
			Palette = palette,
			Dark = entry.GetProperty("dark").GetBoolean(),
			Shadow = null,
			Sheen = null,
		};
		if (entry.GetProperty("shadow") is { ValueKind: JsonValueKind.Object } s)
		{
			design = design with
			{
				Shadow = new LookShadow(s.GetProperty("offsetX").GetDouble(), s.GetProperty("offsetY").GetDouble(), s.GetProperty("blur").GetDouble(), s.GetProperty("color").GetString()!, s.GetProperty("opacity").GetDouble())
				{
					ActiveColor = s.GetProperty("activeColor").GetString(),
					ActiveOpacity = s.GetProperty("activeOpacity").GetDouble(),
					ActiveBlur = s.GetProperty("activeBlur").GetDouble(),
				},
			};
		}

		if (entry.GetProperty("sheen") is { ValueKind: JsonValueKind.Object } h)
		{
			design = design with
			{
				Sheen = new LookSheen(h.GetProperty("top").GetDouble(), h.GetProperty("bottom").GetDouble())
				{
					Color = h.GetProperty("color").GetString()!,
					BottomColor = h.GetProperty("bottomColor").GetString(),
				},
			};
		}

		return design;
	}

	/// <summary>The WCAG contrast ratio of two colours written as <c>#rrggbb</c>.</summary>
	private static double Contrast(string a, string b)
	{
		static double Luminance(string hex)
		{
			static double Channel(string hex, int at)
			{
				var c = int.Parse(hex.AsSpan(at, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
				return c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
			}

			return (0.2126 * Channel(hex, 1)) + (0.7152 * Channel(hex, 3)) + (0.0722 * Channel(hex, 5));
		}

		var (la, lb) = (Luminance(a), Luminance(b));
		return (Math.Max(la, lb) + 0.05) / (Math.Min(la, lb) + 0.05);
	}

	/// <summary>The name of each <c>&lt;AnimatedDiagram name="..."</c> of <paramref name="text"/>.</summary>
	private static List<string> Named(string text)
	{
		const string Tag = "<AnimatedDiagram name=\"";
		var names = new List<string>();
		for (var at = text.IndexOf(Tag, StringComparison.Ordinal); at >= 0; at = text.IndexOf(Tag, at + 1, StringComparison.Ordinal))
		{
			var start = at + Tag.Length;
			names.Add(text[start..text.IndexOf('"', start)]);
		}

		return names;
	}

	/// <summary>The name and background of each <c>{ name: '...', background: '...' }</c> of <paramref name="script"/>.</summary>
	private static List<(string Name, string Background)> Listed(string script)
	{
		const string Name = "{ name: '";
		const string Background = "background: '";
		var listed = new List<(string, string)>();
		for (var at = script.IndexOf(Name, StringComparison.Ordinal); at >= 0; at = script.IndexOf(Name, at + 1, StringComparison.Ordinal))
		{
			var name = at + Name.Length;
			var background = script.IndexOf(Background, name, StringComparison.Ordinal) + Background.Length;
			listed.Add((script[name..script.IndexOf('\'', name)], script[background..script.IndexOf('\'', background)]));
		}

		return listed;
	}
}
