using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Config;
using SplashTheMusical.Tests.OpenApi;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Data;

/// <summary>A data document drawn as an outline: what it opens, <see cref="RenderOptions.OpenRows"/> and the <c>view</c> and <c>open</c> of its config block.</summary>
public class DataOutlineTests
{
	private const string Shop = "json\n{\"name\": \"Harbour\", \"address\": {\"street\": \"12 Harbour Rd\", \"city\": \"Lund\"}, \"tags\": [\"books\", \"coffee\"]}\n";

	private static readonly string[] Closed = ["name \"Harbour\"", "+ address { street: \"12 Harbour Rd\", city: \"Lund\" }", "+ tags [ \"books\", \"coffee\" ]"];

	[VerifyTest]
	public void ADocumentOfNineValuesInTwoBranchesDrawsWholeInAFrameAsTallAsItsRows()
	{
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var svg = Draw("json\n{\"address\": {\"street\": \"12 Harbour Rd\", \"city\": \"Lund\", \"zip\": \"22100\", \"floor\": 2}, \"till\": {\"open\": true, \"float\": 200, \"drawer\": null, \"clerk\": \"Ada\", \"shift\": 1}}\n", new RenderOptions { Output = output });

			Rows(svg).Should().Equal(
			[
				"– address 4 keys", "street \"12 Harbour Rd\"", "city \"Lund\"", "zip \"22100\"", "floor 2",
				"– till 5 keys", "open true", "float 200", "drawer null", "clerk \"Ada\"", "shift 1",
			]);
			ViewBox(svg).Should().Be("0 0 640 352");
			Texts(svg, "stm-level-title").Should().Equal(["root"]);
			Texts(svg, "stm-level-note").Should().Equal(["JSON · object · 2 keys"]);
			Texts(svg, "stm-level-type").Should().BeEmpty();
			Texts(svg, "stm-level-crumb").Should().BeEmpty();
		}
	}

	[VerifyTest]
	public void AListOfMoreItemsThanFitIsCutAndItsFocusDrawsItWithCrumbsAndAPager()
	{
		var source = $"json\n{{\"name\": \"shop\", \"orders\": [{string.Join(", ", Enumerable.Range(0, 140))}], \"tags\": [\"books\"]}}\n";

		var root = Draw(source);
		var orders = Draw(source, new RenderOptions { Focus = "orders" });

		var rows = Rows(root);
		rows.Should().HaveCount(12);
		rows[9].Should().Be("7 7");
		rows[10].Should().Be("› … 132 more");
		rows[11].Should().Be("› tags [ \"books\" ]");
		Texts(orders, "stm-level-crumb").Should().Equal(["root", "orders"]);
		Texts(orders, "stm-level-note").Should().Equal(["array · 140 items"]);
		Texts(orders, "stm-level-page").Should().Equal(["1–12 of 140"]);
		ViewBox(orders).Should().Be("0 0 640 436");
	}

	[VerifyTest]
	public void TheOptionsListOfOpenRowsComesBeforeTheConfigs()
	{
		var source = Front("    open: [tags]\n") + Shop;

		Rows(Draw(source)).Should().Equal([Closed[0], Closed[1], "– tags 2 items", "0 \"books\"", "1 \"coffee\""]);
		Rows(Draw(source, new RenderOptions { OpenRows = ["address"] })).Should().Equal([Closed[0], "– address 2 keys", "street \"12 Harbour Rd\"", "city \"Lund\"", Closed[2]]);
		Rows(Draw(source, new RenderOptions { OpenRows = [] })).Should().Equal(Closed);
		Rows(Draw(Front("    open: []\n") + Shop)).Should().Equal(Closed);
	}

	[VerifyTest]
	public void AnOpenRowThatNamesNoRowIsAWarningAndALeafAndAClosedRowsRowAreNone()
	{
		var warnings = new List<MermaidDiagnostic>();

		var svg = Draw(Shop, new RenderOptions { OpenRows = ["address > zip", "name", "address > city", "nowhere", "name > first", ""], Diagnostics = warnings });

		Rows(svg).Should().Equal(Closed);
		warnings.Select(w => w.Message).Should().Equal(
		[
			"The open row 'address > zip' names no row, so it opens none. address has no row 'zip'.",
			"The open row 'nowhere' names no row, so it opens none. root has no row 'nowhere'.",
			"The open row 'name > first' names no row, so it opens none. The row 'name' of root opens no level.",
			"The open row '' names no row, so it opens none. It has an empty segment.",
		]);
		warnings.All(w => w.Severity == DiagnosticSeverity.Warning).Should().BeTrue();
	}

	[VerifyTest]
	public void TheItemsOfOpenMayBeNumbersAndADirectiveKeepsTheirWayDown()
	{
		const string List = "json\n[{\"a\": {\"b\": 1}}, {\"c\": 2}]\n";

		Rows(Draw(Front("    open: [1]\n") + List)).Should().Equal(["+ 0 { a: { b: 1 } }", "– 1 1 key", "c 2"]);
		Rows(Draw("%%{init: {\"data\": {\"open\": [\"0 > a\", 0, {\"x\": 1}]}}}%%\n" + List)).Should().Equal(["– 0 1 key", "– a 1 key", "b 1", "+ 1 { c: 2 }"]);
	}

	[VerifyTest]
	public void TheListOfADiagramReplacesTheSitesAndALockedKeyKeepsIt()
	{
		var site = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>
		{
			["data"] = MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue> { ["open"] = MermaidValue.FromItems([MermaidValue.FromString("tags")]), ["view"] = MermaidValue.FromString("outline") }),
		});
		var source = Front("    open: []\n    view: levels\n") + Shop;

		Rows(XDocument.Parse(new Mermaid(new MermaidOptions { SiteConfig = site }).RenderSvg(Shop))).Should().HaveCount(5);
		Rows(XDocument.Parse(new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["view"] }).RenderSvg(source))).Should().Equal(Closed);
		Rows(XDocument.Parse(new Mermaid(new MermaidOptions { SiteConfig = site, LockedKeys = ["view", "open"] }).RenderSvg(source))).Should().HaveCount(5);
	}

	[VerifyTest]
	public void TheViewLevelsDrawsOneLevelAloneWithItsTypes()
	{
		var warnings = new List<MermaidDiagnostic>();

		var svg = Draw(Front("    view: levels\n    open: [nowhere]\n") + Shop, new RenderOptions { Diagnostics = warnings });

		warnings.Should().BeEmpty();
		ViewBox(svg).Should().Be("0 0 640 360");
		Texts(svg, "stm-level-crumb").Should().Equal(["root"]);
		Texts(svg, "stm-level-note").Should().Equal(["JSON · object · { 3 keys }"]);
		Texts(svg, "stm-level-type").Should().Equal(["string", "object", "array"]);
		Texts(svg, "stm-level-preview").Should().Contain("Harbour");
	}

	[VerifyTest]
	[Row("tree", "The view 'tree' of the data block is not 'outline' or 'levels', so the outline is drawn.")]
	[Row("3", "The view '3' of the data block is not 'outline' or 'levels', so the outline is drawn.")]
	[Row("outline", null)]
	public void AnotherViewIsAWarningAndTheOutlineIsDrawn(string view, string? message)
	{
		var warnings = new List<MermaidDiagnostic>();

		var svg = Draw(Front($"    view: {view}\n    open: []\n") + Shop, new RenderOptions { Diagnostics = warnings });

		Rows(svg).Should().Equal(Closed);
		warnings.Select(w => w.Message).Should().Equal(message is null ? [] : [message]);
	}

	[VerifyTest]
	public void ATypeWithoutAnOutlineIgnoresTheViewAndTheOpenRows()
	{
		var spec = OpenApiCorpus.Source("plans.yaml");
		var warnings = new List<MermaidDiagnostic>();

		var svg = Mermaid.Default.RenderSvg("---\nconfig:\n  openapi:\n    view: tree\n    open: [nowhere]\n---\n" + spec, new RenderOptions { OpenRows = ["nowhere"], Diagnostics = warnings });

		warnings.Should().BeEmpty();
		svg.Should().Be(Mermaid.Default.RenderSvg(spec));
	}

	[VerifyTest]
	public void LevelGivesEachRowShownAtTheIndexOfItsIdWithTheFocusThatMakesItTheTop()
	{
		var level = NotNull(Mermaid.Default.Level(Mermaid.Default.Parse(Shop), new RenderOptions { OpenRows = ["address"] }));

		level.Rows.Select(r => $"{r.Name} -> {r.Focus}").Should().Equal(["name -> ", "address -> address", "street -> ", "city -> ", "tags -> tags"]);
		var cut = NotNull(Mermaid.Default.Level(Mermaid.Default.Parse("json\n{\"list\": [1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12]}\n")));
		(cut.Rows[^1].Name, cut.Rows[^1].Focus).Should().Be(("…", "list"));
	}

	[VerifyTest]
	public void EachLevelAnAnimationShowsIsAnOutlineWithoutTheListInAFrameOfTheMostHeight()
	{
		var source = "---\nconfig:\n  data:\n    open: []\nanimation:\n  steps:\n    - drill: address\n---\n" + Shop;

		var played = Draw(source);

		ViewBox(played).Should().Be("0 0 640 436");
		var frames = played.Descendants().Where(e => (string?)e.Attribute("class") == "stm-level-frame").Select(e => (string?)e.Attribute("height")).ToList();
		frames.Should().Equal(["435", "435"]);
		Texts(played, "stm-level-name").Should().Equal(["name", "address", "street", "city", "tags", "0", "1", "street", "city"]);
	}

	private static string Front(string block) => "---\nconfig:\n  data:\n" + block + "---\n";

	private static XDocument Draw(string source, RenderOptions? options = null) => XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(source, options)));

	private static string? ViewBox(XDocument svg) => (string?)svg.Root!.Attribute("viewBox");

	/// <summary>The texts of each row in the order of its indexes: its mark, its name, its badges and its preview. The attribute output starts some groups with an empty text.</summary>
	private static List<string> Rows(XDocument svg)
	{
		var rows = svg.Descendants().Where(e => ((string?)e.Attribute("id") ?? "").StartsWith("mermaid-row-", StringComparison.Ordinal)).ToList();
		rows.Select(r => (string?)r.Attribute("id")).Should().Equal(Enumerable.Range(0, rows.Count).Select(i => "mermaid-row-" + i.ToString(CultureInfo.InvariantCulture)).ToList());
		return [.. rows.Select(r => string.Join(' ', r.Descendants().Where(e => e.Name.LocalName == "text" && e.Value.Length > 0).Select(e => e.Value)))];
	}

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants().Where(e => ((string?)e.Attribute("class") ?? "").Split(' ').Contains(className)).Select(e => e.Value)];
}
