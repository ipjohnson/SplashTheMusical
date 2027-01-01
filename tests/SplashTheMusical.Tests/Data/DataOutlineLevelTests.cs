using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.OpenApi;
using SplashTheMusical.Tests.Rendering;

namespace SplashTheMusical.Tests.Data;

/// <summary><see cref="DiagramLevel.Outline"/> of a data document, held to the SVG a render with the same options draws.</summary>
public class DataOutlineLevelTests
{
	private const string Shop = "json\n{\"name\": \"Harbour\", \"address\": {\"street\": \"12 Harbour Rd\", \"city\": \"Lund\"}, \"tags\": [\"books\", \"coffee\"]}\n";

	private const string Branch = "yaml\nbranch:\n  name: Harbour\n  desk:\n    clerk: Ada\n    phone: 12\n";

	private static readonly AnimationOptions Still = new() { Enabled = false };

	/// <summary>The corpus cases drawn as an outline.</summary>
	public static IEnumerable<string> Cases() => DataCorpusTests.Cases().Where(name => !DataCorpusTests.Source(name).Contains("view: levels", StringComparison.Ordinal));

	[VerifyTest]
	[RowSource(nameof(Cases))]
	public void EachRowOfACorpusCaseIsWhereItsPartIsDrawn(string name)
	{
		var document = Mermaid.Default.Parse(DataCorpusTests.Source(name));
		var root = Outline(document, new RenderOptions { Focus = "", Animation = Still });
		var focuses = root.Rows.Select(r => r.Focus ?? (r.Mark == DiagramOutlineMark.None ? null : r.Trail)).OfType<string>().Append("").ToHashSet();

		foreach (var focus in focuses)
		{
			foreach (var open in new[] { null, Array.Empty<string>() })
			{
				foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
				{
					HoldsToItsDrawing(document, new RenderOptions { Focus = focus, OpenRows = open, Output = output, SvgId = "d1", Animation = Still });
				}
			}
		}
	}

	[VerifyTest]
	[Row(5)]
	[Row(7)]
	[Row(13)]
	public void ARowOfAFractionOfAPixelIsWhereItsPartIsDrawn(int rows)
	{
		var items = string.Join(", ", Enumerable.Range(0, 30));
		var document = Mermaid.Default.Parse($"---\nconfig:\n  data:\n    width: 500.5\n    height: 405\n    rows: {rows}\n---\njson\n{{\"list\": [{items}], \"tags\": [1]}}\n");

		var root = HoldsToItsDrawing(document, new RenderOptions());
		var list = HoldsToItsDrawing(document, new RenderOptions { Focus = "list", LevelPage = 1 });

		root.Rows.Should().HaveCount(rows);
		list.Height.Should().Be(405);
	}

	[VerifyTest]
	public void EachRowHasItsTrailItsIndentItsMarkAndTheFocusOfItsClick()
	{
		var outline = Outline(Mermaid.Default.Parse(Shop), new RenderOptions { OpenRows = ["address"] });

		Lines(outline).Should().Equal(
		[
			"0 None name [name] ->",
			"0 Close address [address] ->",
			"1 None street [address > street] ->",
			"1 None city [address > city] ->",
			"0 Open tags [tags] ->",
		]);
	}

	[VerifyTest]
	public void ACutBranchAndARowWithNoRowsLeftMakeTheirLevelTheTop()
	{
		var items = string.Join(", ", Enumerable.Range(0, 140));
		var outline = Outline(Mermaid.Default.Parse($"json\n{{\"shop\": {{\"orders\": [{items}], \"tags\": [\"books\"]}}}}\n"));

		outline.Rows.Should().HaveCount(12);
		var lines = Lines(outline);
		lines[1].Should().Be("1 Close orders [shop > orders] ->");
		lines[10].Should().Be("2 More … [shop > orders] -> shop > orders");
		lines[11].Should().Be("1 Top tags [shop > tags] -> shop > tags");
	}

	/// <summary>A tree and not a document, because a YAML alias inside the node of its own anchor is an error.</summary>
	[VerifyTest]
	public void ARowThatRefersToALevelOnItsWayDownGivesThatLevelsFocusAndOneOfTheTopNone()
	{
		var desk = new Level { Title = "desk", Rows = [new LevelRow { Name = "at", Reference = "&branch" }] };
		var tree = new LevelTree(new Level { Title = "root", Rows = [new LevelRow { Name = "branch", Reference = "&branch" }] });
		tree.Define("&branch", () => new Level { Title = "branch", Rows = [new LevelRow { Name = "desk", Child = () => desk }] });

		DiagramLevel At(string focus) => LevelView.Resolve(tree, LevelFrame.Outline, true, null, focus, null, null, default).Describe("d1");

		Lines(At("").Outline!).Should().Equal(["0 Close branch [branch] ->", "1 Close desk [branch > desk] ->", "2 Up at [branch > desk > at] -> branch"]);
		Lines(At("branch > desk").Outline!).Should().Equal(["0 Up at [branch > desk > at] -> branch"]);
		Lines(At("branch").Outline!).Should().Equal(["0 Close desk [branch > desk] ->", "1 None at [branch > desk > at] ->"]);
	}

	[VerifyTest]
	public void ARowKeepsItsTrailWhenARowAboveItOpensAndTheTopMoves()
	{
		var document = Mermaid.Default.Parse(Branch);

		var closed = Outline(document, new RenderOptions { Focus = "branch", OpenRows = [] });
		var opened = Outline(document, new RenderOptions { Focus = "branch", OpenRows = ["branch > desk"] });
		var root = Outline(document);

		closed.Rows.Select(r => r.Trail).Should().Equal(["branch > name", "branch > desk"]);
		opened.Rows.Select(r => r.Trail).Should().Equal(["branch > name", "branch > desk", "branch > desk > clerk", "branch > desk > phone"]);
		root.Rows.Select(r => r.Trail).Should().Equal(["branch", "branch > name", "branch > desk", "branch > desk > clerk", "branch > desk > phone"]);
	}

	[VerifyTest]
	public void TheOpenRowsAreThoseOfTheDrawingAndDrawItAgain()
	{
		var document = Mermaid.Default.Parse(Shop);
		var configured = Mermaid.Default.Parse("---\nconfig:\n  data:\n    open: [tags]\n---\n" + Shop);
		var given = new List<string> { "address > city", "nowhere", "tags" };

		var standard = Outline(document);
		var named = Outline(document, new RenderOptions { OpenRows = given });
		given.Clear();

		standard.OpenRows.Should().Equal(["address", "tags"]);
		Mermaid.Default.RenderSvg(document, new RenderOptions { OpenRows = standard.OpenRows }).Should().Be(Mermaid.Default.RenderSvg(document));
		named.OpenRows.Should().Equal(["address > city", "nowhere", "tags"]);
		Outline(configured).OpenRows.Should().Equal(["tags"]);
		Outline(configured, new RenderOptions { OpenRows = [] }).OpenRows.Should().BeEmpty();
	}

	[VerifyTest]
	public void TheHeadAndTheHeightFollowTheCrumbsAndTheRowsAndTheFramesHeightStays()
	{
		var document = Mermaid.Default.Parse(Shop);

		var root = NotNull(Mermaid.Default.Level(document, new RenderOptions { OpenRows = [] }));
		var below = NotNull(Mermaid.Default.Level(document, new RenderOptions { Focus = "address" }));

		NotNull(root.Outline).Head.Should().Be(new DiagramBox(0, 0, 640, 44));
		(root.Outline!.Height, root.Height).Should().Be((128.0, 436.0));
		NotNull(below.Outline).Head.Should().Be(new DiagramBox(0, 28, 640, 44));
		(below.Outline!.Height, below.Height).Should().Be((128.0, 436.0));
		below.Outline.Rows[0].Box.Should().Be(new DiagramBox(0, 72, 640, 28));
	}

	[VerifyTest]
	public void ATopWithNoRowsHasAHeadAndNoRow()
	{
		var outline = HoldsToItsDrawing(Mermaid.Default.Parse("json\n{}\n"), new RenderOptions());

		outline.Rows.Should().BeEmpty();
		outline.OpenRows.Should().BeEmpty();
		outline.Height.Should().Be(72);
	}

	[VerifyTest]
	public void ALevelDrawnAloneHasNoOutline()
	{
		var levels = NotNull(Mermaid.Default.Level(Mermaid.Default.Parse("---\nconfig:\n  data:\n    view: levels\n---\n" + Shop)));

		levels.Outline.Should().BeNull();
		levels.Rows.Select(r => $"{r.Name} -> {r.Focus}").Should().Equal(["name -> ", "address -> address", "tags -> tags"]);
		levels.Height.Should().Be(360);
		NotNull(Mermaid.Default.Level(Mermaid.Default.Parse(OpenApiCorpus.Source("plans.yaml")))).Outline.Should().BeNull();
	}

	/// <summary>Checks the outline against the SVG of a render with <paramref name="options"/>, and gives it.</summary>
	private static DiagramOutline HoldsToItsDrawing(MermaidDocument document, RenderOptions options)
	{
		var level = NotNull(Mermaid.Default.Level(document, options));
		var outline = NotNull(level.Outline);
		var svg = XDocument.Parse(SvgDocuments.Checked(Mermaid.Default.RenderSvg(document, options)));
		var id = level.SvgId;

		var parts = svg.Descendants().Where(e => ((string?)e.Attribute("id") ?? "").StartsWith(id + "-row-", StringComparison.Ordinal)).ToList();
		outline.Rows.Select(r => r.Id).Should().Equal(parts.Select(p => (string)p.Attribute("id")!).ToList());
		outline.Rows.Select(r => (r.Name, r.Focus is null)).Should().Equal(level.Rows.Select((r, i) => (r.Name, r.Focus is null || outline.Rows[i].Mark is DiagramOutlineMark.Open or DiagramOutlineMark.Close)).ToList());

		var bottom = outline.Head.Y + outline.Head.Height;
		for (var i = 0; i < parts.Count; i++)
		{
			var row = outline.Rows[i];
			var ground = parts[i].Elements().First(e => e.Name.LocalName == "rect");
			Number(ground, "x").Should().Be(row.Box.X + 1);
			Number(ground, "width").Should().Be(Math.Round(row.Box.Width - 2, 2));
			Number(ground, "y").Should().BeApproximately(row.Box.Y + 0.5, 0.006);
			Number(ground, "height").Should().BeApproximately(row.Box.Height - 1, 0.006);
			row.Box.Y.Should().BeApproximately(bottom, 0.0001);
			bottom = row.Box.Y + row.Box.Height;

			TextOf(parts[i], "stm-level-mark").Should().Be(row.Mark switch
			{
				DiagramOutlineMark.Open => "+",
				DiagramOutlineMark.Close => "–",
				DiagramOutlineMark.Top or DiagramOutlineMark.More => "›",
				DiagramOutlineMark.Up => "↑",
				_ => "",
			});
			var name = Part(parts[i], "stm-level-name")!;
			Number(name, "x").Should().Be(32 + (20 * row.Indent));
			(row.Mark == DiagramOutlineMark.More).Should().Be(name.Value == "…");
		}

		var title = Part(svg.Root!, "stm-level-title")!;
		Number(title, "y").Should().BeInRange(outline.Head.Y, outline.Head.Y + outline.Head.Height);
		svg.Descendants().Where(e => HasClass(e, "stm-level-divider")).Select(e => Number(e, "y1")).Should().Contain(outline.Head.Y + outline.Head.Height);
		((string?)svg.Root!.Attribute("viewBox")).Should().Be(string.Create(CultureInfo.InvariantCulture, $"0 0 {level.Width} {outline.Height}"));
		outline.Height.Should().BeLessThanOrEqualTo(level.Height);
		return outline;
	}

	private static DiagramOutline Outline(MermaidDocument document, RenderOptions? options = null) => NotNull(NotNull(Mermaid.Default.Level(document, options)).Outline);

	private static List<string> Lines(DiagramOutline outline) =>
		[.. outline.Rows.Select(r => $"{r.Indent} {r.Mark} {r.Name} [{r.Trail}] -> {r.Focus}".TrimEnd())];

	private static bool HasClass(XElement element, string className) => ((string?)element.Attribute("class") ?? "").Split(' ').Contains(className);

	private static XElement? Part(XElement within, string className) => within.Descendants().FirstOrDefault(e => HasClass(e, className));

	private static string TextOf(XElement within, string className) => Part(within, className)?.Value ?? "";

	private static double Number(XElement element, string attribute) => double.Parse(element.Attribute(attribute)!.Value, CultureInfo.InvariantCulture);
}
