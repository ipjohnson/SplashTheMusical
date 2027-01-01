using System.Globalization;
using System.Xml.Linq;
using SplashTheMusical.Levels;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Levels;

/// <summary>The drawing <see cref="LevelOutlineRenderer"/> makes of an outline: its height, its marks, its ids and the room of its texts.</summary>
public class LevelOutlineRendererTests
{
	private const string SvgId = "lv";

	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	private static readonly FontTableTextMeasurer Measurer = new();

	[VerifyTest]
	[Row(0, 72)]
	[Row(1, 72)]
	[Row(7, 240)]
	[Row(12, 380)]
	[Row(13, 408)]
	[Row(500, 408)]
	public void TheDrawingIsAsTallAsItsRowsUpToTheFrame(int count, double height)
	{
		var outline = Outline(Level("root", Leaves(count)));

		LevelOutlineRenderer.Height(outline, LevelFrame.Outline).Should().Be(height);
		var svg = Draw(outline);
		Frame(svg).Should().Be((639, height - 1));
		Ids(svg, "row").Should().HaveCount(Math.Min(count, 12));
		Ids(svg, "crumb").Should().BeEmpty();
		Ids(svg, "page").Should().HaveCount(count > 12 ? 2 : 0);
		Texts(svg, "stm-level-empty").Should().Equal(count == 0 ? ["No rows"] : []);
	}

	[VerifyTest]
	public void ATopBelowTheRootThatPagesFillsTheFrame()
	{
		var outline = Outline(Level("root", Branch("list", 140)), "list");

		LevelOutlineRenderer.Height(outline, LevelFrame.Outline).Should().Be(LevelFrame.Outline.Height);
		var svg = Draw(outline);
		Ids(svg, "crumb").Should().Equal([$"{SvgId}-crumb-0", $"{SvgId}-crumb-1"]);
		Texts(svg, "stm-level-page").Should().Equal(["1–12 of 140"]);
	}

	[VerifyTest]
	public void AHeightThatRowsOfAFractionRoundToStaysInTheFrame()
	{
		foreach (var rows in Enumerable.Range(1, 16))
		{
			var frame = new LevelFrame(640, 436, rows);
			var outline = Outline(Level("root", Branch("list", 140)), "list", limit: rows);

			LevelOutlineRenderer.Height(outline, frame).Should().BeInRange(435.9, 436);
		}
	}

	[VerifyTest]
	public void EachRowHasTheIdOfItsIndexAmongTheRowsShownAndTheMarkOfItsClick()
	{
		var loop = new LevelRow { Name = "loop", Reference = "&a" };
		var tree = new LevelTree(Level("root", new LevelRow { Name = "leaf" }, new LevelRow { Name = "a", Reference = "&a" }, Branch("b", 2), Branch("c", 9)));
		tree.Define("&a", () => Level("a", loop, Branch("deep", 1)));

		var svg = Draw(LevelOutline.Of(LevelTrail.Top(tree), 0, ["a", "c"], 10));

		Ids(svg, "row").Should().Equal(Enumerable.Range(0, 10).Select(i => $"{SvgId}-row-{i}").ToList());
		Rows(svg).Should().Equal(
		[
			"leaf",
			"– a",
			"↑ loop",
			"› deep",
			"› b",
			"– c",
			"0",
			"1",
			"2",
			"› … 6 more",
		]);
		Draw(LevelOutline.Of(LevelTrail.Top(tree), 0, [], 10)).Descendants(Ns + "g").Count(g => ((string?)g.Attribute("class") ?? "").Contains("stm-level-opens")).Should().Be(3);
		Rows(Draw(LevelOutline.Of(LevelTrail.Top(tree), 0, [], 10))).Should().Equal(["leaf", "+ a", "+ b", "+ c"]);
	}

	[VerifyTest]
	public void AnOpenRowShowsTheSizeOfItsLevelAndAClosedOneItsPreview()
	{
		var row = new LevelRow
		{
			Name = "address",
			Preview = "{ city }",
			Child = () => new Level { Title = "address", Count = "1 key", Rows = [new LevelRow { Name = "city", Preview = "\"Lund\"" }] },
		};
		var tree = new LevelTree(Level("root", row));

		Rows(Draw(LevelOutline.Of(LevelTrail.Top(tree), 0, null, 5))).Should().Equal(["– address 1 key", "city \"Lund\""]);
		Rows(Draw(LevelOutline.Of(LevelTrail.Top(tree), 0, [], 5))).Should().Equal(["+ address { city }"]);
	}

	[VerifyTest]
	public void ThePreviewsOfOneLevelStartAtOneX()
	{
		var svg = Draw(Outline(Level(
			"root",
			new LevelRow { Name = "id", Preview = "1" },
			new LevelRow { Name = "currency", Preview = "EUR" },
			new LevelRow { Name = new string('k', 60), Preview = "long" })));

		var starts = svg.Descendants(Ns + "text").Where(t => (string?)t.Attribute("class") == "stm-level-preview").Select(X).ToList();
		starts[1].Should().Be(starts[0]);
		starts[2].Should().BeGreaterThan(starts[0]);
	}

	[VerifyTest]
	[Row(240)]
	[Row(640)]
	public void NoTextCoversAnotherOrLeavesTheFrameAndACutTextEndsInAnEllipsis(double width)
	{
		var name = string.Concat(Enumerable.Repeat("warehouse-", 20));
		var preview = "{ " + string.Join(", ", Enumerable.Repeat("total: 18.5", 30)) + " }";
		var level = new Level
		{
			Title = name,
			Note = preview,
			Rows =
			[
				new LevelRow { Name = "a", Preview = preview },
				new LevelRow { Name = name, Preview = preview },
				new LevelRow { Name = name },
				new LevelRow { Name = name, Preview = preview, Badges = [new LevelMark("&" + name, LevelTone.Teal)] },
				new LevelRow { Name = "b", Preview = "1", Badges = [new LevelMark("*base", LevelTone.Teal)], Child = () => Level("b", new LevelRow { Name = name, Preview = preview }) },
			],
		};

		var svg = Draw(Outline(level), new LevelFrame(width, 436, 12));

		foreach (var line in svg.Descendants(Ns + "text").GroupBy(t => Math.Round(double.Parse(t.Attribute("y")!.Value, CultureInfo.InvariantCulture) / 7)))
		{
			var texts = line.Where(t => (string?)t.Attribute("text-anchor") is null).OrderBy(X).ToList();
			for (var i = 0; i < texts.Count; i++)
			{
				var limit = i + 1 < texts.Count ? X(texts[i + 1]) : width - LevelRenderer.Padding;
				(X(texts[i]) + Width(texts[i])).Should().BeLessThanOrEqualTo(limit, $"'{texts[i].Value}' at {X(texts[i])}");
			}
		}

		var cut = svg.Descendants(Ns + "text").Select(t => t.Value).Where(t => t.Length > 1 && (name.StartsWith(t[..^1], StringComparison.Ordinal) || preview.StartsWith(t[..^1], StringComparison.Ordinal))).ToList();
		cut.Count(t => t.Length > 2).Should().BeGreaterThan(5);
		cut.Where(t => t.Length > 2).All(t => t.EndsWith('…')).Should().BeTrue(string.Join('\n', cut));
	}

	private static Level Level(string title, params LevelRow[] rows) => new() { Title = title, Rows = rows };

	private static LevelRow Branch(string name, int count) => new() { Name = name, LevelRows = count, Child = () => Level(name, Leaves(count)) };

	private static LevelRow[] Leaves(int count) => [.. Enumerable.Range(0, count).Select(i => new LevelRow { Name = i.ToString(CultureInfo.InvariantCulture) })];

	private static LevelOutline Outline(Level root, string? focus = null, int limit = 12) =>
		LevelOutline.Of(LevelTrail.Resolve(new LevelTree(root), focus, null), 0, null, limit);

	private static XDocument Draw(LevelOutline outline) => Draw(outline, LevelFrame.Outline);

	private static XDocument Draw(LevelOutline outline, LevelFrame frame) =>
		XDocument.Parse(SvgDocuments.Write(svg =>
		{
			svg.StartElement("svg");
			svg.WriteAttribute("id", SvgId);
			LevelOutlineRenderer.Render(svg, outline, frame, LevelOutlineRenderer.Height(outline, frame), LevelStyle.Default, Measurer, SvgId);
			svg.EndElement();
		}));

	private static (double Width, double Height) Frame(XDocument svg)
	{
		var frame = svg.Descendants(Ns + "rect").Single(e => (string?)e.Attribute("class") == "stm-level-frame");
		return (double.Parse(frame.Attribute("width")!.Value, CultureInfo.InvariantCulture), double.Parse(frame.Attribute("height")!.Value, CultureInfo.InvariantCulture));
	}

	private static List<string> Rows(XDocument svg) =>
		[.. svg.Descendants(Ns + "g").Where(g => ((string?)g.Attribute("id") ?? "").StartsWith($"{SvgId}-row-", StringComparison.Ordinal)).Select(g => string.Join(' ', g.Descendants(Ns + "text").Select(t => t.Value)))];

	private static List<string> Ids(XDocument svg, string part) =>
		[.. svg.Descendants().Select(e => (string?)e.Attribute("id")).OfType<string>().Where(id => id.StartsWith($"{SvgId}-{part}-", StringComparison.Ordinal))];

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants(Ns + "text").Where(e => (string?)e.Attribute("class") == className).Select(e => e.Value)];

	private static double X(XElement text) => double.Parse(text.Attribute("x")!.Value, CultureInfo.InvariantCulture);

	private static double Width(XElement text) => Measurer.Measure(
		text.Value,
		new FontSpec(text.Attribute("font-family")!.Value, double.Parse(text.Attribute("font-size")!.Value, CultureInfo.InvariantCulture), (int?)text.Attribute("font-weight") ?? 400)).Width;
}
