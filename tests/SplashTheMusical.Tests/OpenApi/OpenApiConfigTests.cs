using System.Xml.Linq;
using SplashTheMusical.Config;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.OpenApi;

/// <summary>The config's <c>openapi</c> block, <see cref="LevelConfig"/>: the level a spec draws and its frame.</summary>
public class OpenApiConfigTests
{
	private const string Schema = "/plans/{id}/steps > POST > 201 > Step";

	[VerifyTest]
	public void TheFrontMatterNamesTheLevelWithItsCrumbs()
	{
		var source = Front($"    focus: '{Schema}'\n") + Spec();

		Titles(Mermaid.Default.RenderSvg(source)).Should().Equal(["Step"]);
		Mermaid.Default.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(Spec(), new RenderOptions { Focus = Schema }));
	}

	[VerifyTest]
	public void TheFocusOfTheRenderReplacesTheBlocks()
	{
		var source = Front($"    focus: '{Schema}'\n") + Spec();

		Titles(Mermaid.Default.RenderSvg(source, new RenderOptions { Focus = "/plans" })).Should().Equal(["/plans"]);
	}

	[VerifyTest]
	public void ADirectiveSetsTheBlockToo()
	{
		var source = "%%{init: {\"openapi\": {\"focus\": \"/plans > POST\", \"rows\": 4}}}%%\n" + Spec();
		var config = Mermaid.Default.ResolveStyles(Mermaid.Default.Parse(source)).Config.OpenApi;

		config.Focus.Should().Be("/plans > POST");
		config.Rows.Should().Be(4);
	}

	[VerifyTest]
	public void TheBlockSetsTheFrameAndARowsPage()
	{
		var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(Front("    width: 800\n    height: 300\n    rows: 4\n") + LongLists())));

		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 800 300");
		Texts(svg, "stm-level-page").Should().Equal(["1–4 of 19"]);
	}

	[VerifyTest]
	[Row("    width: 100\n", "The frame of the openapi block cannot be drawn, so the frame of 640 by 360 with 8 rows is. A frame of 100 by 360 with 8 rows is too small: it needs a width of 240 and rows of 20 under 100 of breadcrumbs, title and pager.")]
	[Row("    rows: 2.5\n", "The frame of the openapi block cannot be drawn, so the frame of 640 by 360 with 8 rows is. Its rows are 2.5, and a page holds a whole number of rows from 1.")]
	[Row("    rows: 0\n", "The frame of the openapi block cannot be drawn, so the frame of 640 by 360 with 8 rows is. Its rows are 0, and a page holds a whole number of rows from 1.")]
	public void AFrameThatCannotBeDrawnWarnsAndTheDefaultIsDrawn(string block, string message)
	{
		var warnings = new List<MermaidDiagnostic>();
		var svg = XDocument.Parse(Mermaid.Default.RenderSvg(Front(block) + Spec(), new RenderOptions { Diagnostics = warnings }));

		Single(warnings).Message.Should().Be(message);
		svg.Root!.Attribute("viewBox")!.Value.Should().Be("0 0 640 360");
	}

	[VerifyTest]
	public void ValuesOfAnotherTypeReadAsNull()
	{
		var config = Mermaid.Default.ResolveStyles(Mermaid.Default.Parse(Front("    focus: 3\n    width: wide\n") + Spec())).Config.OpenApi;

		config.Focus.Should().BeNull();
		config.Width.Should().BeNull();
		config.SetsFrame.Should().BeFalse();
	}

	[VerifyTest]
	public void TheSiteConfigSetsTheBlockAndALockedKeyKeepsIt()
	{
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
		{
			["openapi"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["focus"] = MermaidValue.FromString("/plans") }),
		});
		var source = Front($"    focus: '{Schema}'\n") + Spec();

		Titles(new Mermaid(new MermaidOptions { SiteConfig = site }).RenderSvg(Spec())).Should().Equal(["/plans"]);
		Titles(new Mermaid(new MermaidOptions { SiteConfig = site }).RenderSvg(source)).Should().Equal(["Step"]);
		Titles(new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["openapi"] }).RenderSvg(source)).Should().Equal(["/plans"]);
		Titles(new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["focus"] }).RenderSvg(source)).Should().Equal(["/plans"]);
	}

	[VerifyTest]
	public void TheBlockKeepsItsFocusAndNumbersAndNothingElse()
	{
		var block = LevelConfig.Sanitize(MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
		{
			["focus"] = MermaidValue.FromString("a > b"),
			["rows"] = MermaidValue.FromNumber(3),
			["look"] = MermaidValue.FromString("<b>"),
			["width"] = MermaidValue.FromString("wide"),
		}));

		block.Entries.Select(e => e.Key).Should().Equal(["focus", "rows"]);
		block["focus"]!.String.Should().Be("a > b");
	}

	private static string Front(string block) => "---\nconfig:\n  openapi:\n" + block + "---\n";

	private static string Spec() => OpenApiCorpus.Source("plans.yaml");

	private static string LongLists() => OpenApiCorpus.Source("long-lists.yaml");

	private static List<string> Titles(string svg) => Texts(XDocument.Parse(svg), "stm-level-title");

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}
