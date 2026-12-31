using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Levels;

/// <summary>
/// What <see cref="LevelModule{TDocument}"/> gives a level type outside <see cref="Mermaid.CoreModules"/> that a host
/// adds and that has only its reader and its levels: the config block of its id, the focus, the pages, the frame,
/// <see cref="Mermaid.Level"/> and the <c>drill</c> steps.
/// </summary>
public class LevelModuleTests
{
	private const string Body = "shelves\nfiction poems plays\nscience maths\n";

	private static readonly Mermaid Host = new(modules: [ShelvesModule.Instance]);

	[VerifyTest]
	public void TheBlockOfTheTypesIdSetsTheFocusAndTheFrame()
	{
		var svg = XDocument.Parse(SvgDocuments.Checked(Host.RenderSvg(Front("    focus: fiction\n    width: 480\n    height: 300\n    rows: 1\n") + Body)));

		Texts(svg, "stm-level-title").Should().Equal(["fiction"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–1 of 2"]);
		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 480 300");
	}

	[VerifyTest]
	public void ADirectiveSetsTheBlockAndAFocusKeepsItsCrumbs()
	{
		var config = Host.ResolveStyles(Host.Parse("%%{init: {\"shelves\": {\"focus\": \"a > b\", \"rows\": 4, \"look\": \"<b>\"}}}%%\n" + Body)).Config.Level;

		config.Focus.Should().Be("a > b");
		config.Rows.Should().Be(4);
	}

	[VerifyTest]
	public void TheSiteConfigSetsTheBlockAndALockedKeyKeepsIt()
	{
		var site = Mapping("shelves", Mapping("focus", MermaidValue.FromString("science")));
		var source = Front("    focus: fiction\n") + Body;

		Title(With(site, null).RenderSvg(Body)).Should().Be("science");
		Title(With(site, null).RenderSvg(source)).Should().Be("fiction");
		Title(With(site, ["shelves"]).RenderSvg(source)).Should().Be("science");
		Title(With(site, ["focus"]).RenderSvg(source)).Should().Be("science");
	}

	[VerifyTest]
	public void AFrameThatCannotBeDrawnWarnsWithTheNameOfTheBlock()
	{
		var warnings = new List<MermaidDiagnostic>();
		Host.RenderSvg(Front("    rows: 0\n") + Body, new RenderOptions { Diagnostics = warnings });

		Single(warnings).Message.Should().StartWith("The frame of the shelves block cannot be drawn, so the frame of 640 by 360 with 8 rows is.");
	}

	[VerifyTest]
	public void TheBlockOfAnotherLevelTypeSetsNothing()
	{
		var config = Host.ResolveStyles(Host.Parse("---\nconfig:\n  data:\n    focus: fiction\n---\n" + Body)).Config.Level;

		ReferenceEquals(config, LevelConfig.Default).Should().BeTrue();
	}

	[VerifyTest]
	public void LevelGivesTheLevelTheBlockAndTheOptionsName()
	{
		var document = Host.Parse(Front("    focus: fiction\n") + Body);

		NotNull(Host.Level(document)).Focus.Should().Be("fiction");
		NotNull(Host.Level(document, new RenderOptions { Focus = "" })).Rows.Select(r => r.Focus).Should().Equal(["fiction", "science"]);
	}

	[VerifyTest]
	public void TheStepsOfAnAnimationDrillThroughItsLevels()
	{
		var animated = NotNull(Host.Render("---\nanimation:\n  steps:\n    - drill: fiction\n    - drill: ''\n---\n" + Body).Animation);

		animated.Animation.Problems.Should().BeEmpty($"{string.Join('\n', animated.Animation.Problems)}");
		animated.Layers.Select(l => l.Id).Should().Equal(["level:", "level:fiction"]);
	}

	[VerifyTest]
	public void ADocumentOfAnotherTypeIsRefused() =>
		Throws<ArgumentException>(() => ShelvesModule.Instance.View(Mermaid.Default.Parse("info\n"), Host.ResolveStyles("shelves").Config, null, null))
			.Message.Should().StartWith("A info document is not one the shelves module reads.");

	private static Mermaid With(MermaidValue site, IReadOnlyList<string>? locked) =>
		new(new MermaidOptions { SiteConfig = site, LockedKeys = locked }, [ShelvesModule.Instance]);

	private static MermaidValue Mapping(string key, MermaidValue value) =>
		MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { [key] = value });

	private static string Front(string block) => "---\nconfig:\n  shelves:\n" + block + "---\n";

	private static string Title(string svg) => Texts(XDocument.Parse(svg), "stm-level-title").Single();

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];

	/// <summary>The keyword <c>shelves</c>, then a line per shelf: its name and the names of its books.</summary>
	private sealed class ShelvesDocument : LevelDocument
	{
		public override string DiagramType => "shelves";

		public required IReadOnlyList<string[]> Shelves { get; init; }
	}

	private sealed class ShelvesModule : LevelModule<ShelvesDocument>
	{
		public static ShelvesModule Instance { get; } = new();

		public override string DiagramType => "shelves";

		public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("shelves", StringComparison.Ordinal);

		protected override ShelvesDocument? AsDocument(MermaidDocument document) => document as ShelvesDocument;

		public override ShelvesDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context) =>
			new() { Shelves = [.. source[context.BodyStart..].ToString().Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1).Select(line => line.Split(' '))] };

		public override void Write(ShelvesDocument document, StringBuilder output)
		{
			output.Append("shelves\n");
			foreach (var shelf in document.Shelves)
			{
				output.AppendJoin(' ', shelf).Append('\n');
			}
		}

		protected override LevelTree Tree(ShelvesDocument document, ResourceLimits limits, Checkpoint checkpoint) =>
			new(new Level { Title = "shelves", Rows = [.. document.Shelves.Select(shelf => new LevelRow { Name = shelf[0], Child = () => Books(shelf) })] });

		private static Level Books(string[] shelf) =>
			new() { Title = shelf[0], Rows = [.. shelf.Skip(1).Select(book => new LevelRow { Name = book })] };
	}
}
