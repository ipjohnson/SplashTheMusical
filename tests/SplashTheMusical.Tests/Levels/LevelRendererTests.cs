using System.Globalization;
using System.Text;
using System.Xml.Linq;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Levels;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Levels;

public class LevelRendererTests
{
	private const string SvgId = "lv";

	private static readonly XNamespace Ns = "http://www.w3.org/2000/svg";

	private static readonly FontTableTextMeasurer Measurer = new();

	[VerifyTest]
	[Row(0)]
	[Row(3)]
	[Row(8)]
	[Row(9)]
	[Row(500)]
	public void TheFrameKeepsItsSizeWhateverTheLevelHolds(int count)
	{
		var level = new Level { Title = "Paths", Note = "A note", Rows = Numbered(count) };
		var svg = Draw(level);
		CheckFrame(svg, LevelFrame.Default);
		Ids(svg, "row").Should().HaveCount(Math.Min(count, 8));
	}

	[VerifyTest]
	public void AFrameTheCallerGivesKeepsItsSize()
	{
		var frame = new LevelFrame(800, 500, 12);
		var svg = Draw(new Level { Title = "Paths", Rows = Numbered(30) }, frame);
		CheckFrame(svg, frame);
		Ids(svg, "row").Should().Equal(Enumerable.Range(0, 12).Select(i => $"{SvgId}-row-{i}").ToList());
	}

	[VerifyTest]
	[Row(200, 360, 8)]
	[Row(640, 200, 8)]
	[Row(640, 360, 0)]
	[Row(double.NaN, 360, 8)]
	public void AFrameTooSmallIsRefused(double width, double height, int rows)
	{
		var trail = LevelTrail.Top(new LevelTree(new Level { Title = "Paths" }));
		Throws<ArgumentOutOfRangeException>(() => SvgDocuments.Write(svg => LevelRenderer.Render(svg, trail, new LevelFrame(width, height, rows), LevelStyle.Default, Measurer, SvgId)));
	}

	[VerifyTest]
	public void ALongListPages()
	{
		var level = new Level { Title = "Paths", Rows = Numbered(16) };
		var first = Draw(level, page: 0);
		Ids(first, "row").Should().Equal(Enumerable.Range(0, 8).Select(i => $"{SvgId}-row-{i}").ToList());
		Texts(first, "stm-level-page").Should().Equal(["1–8 of 16"]);
		Class(first, $"{SvgId}-page-previous").Should().Contain("stm-level-pager-off");
		Class(first, $"{SvgId}-page-next").Should().NotContain("stm-level-pager-off");

		var second = Draw(level, page: 1);
		Ids(second, "row").Should().Equal(Enumerable.Range(8, 8).Select(i => $"{SvgId}-row-{i}").ToList());
		Texts(second, "stm-level-page").Should().Equal(["9–16 of 16"]);
		Class(second, $"{SvgId}-page-previous").Should().NotContain("stm-level-pager-off");
		Class(second, $"{SvgId}-page-next").Should().Contain("stm-level-pager-off");
		CheckFrame(second, LevelFrame.Default);
	}

	[VerifyTest]
	[Row(-3, "1–8 of 20")]
	[Row(2, "17–20 of 20")]
	[Row(9, "17–20 of 20")]
	public void APagePastEitherEndDrawsTheFirstOrTheLast(int page, string label)
	{
		var svg = Draw(new Level { Title = "Paths", Rows = Numbered(20) }, page: page);
		Texts(svg, "stm-level-page").Should().Equal([label]);
	}

	[VerifyTest]
	[Row(0)]
	[Row(8)]
	public void AListOfOnePageHasNoPager(int count)
	{
		var svg = Draw(new Level { Title = "Paths", Rows = Numbered(count) });
		ById(svg, $"{SvgId}-page-previous").Should().BeNull();
		ById(svg, $"{SvgId}-page-next").Should().BeNull();
		Texts(svg, "stm-level-empty").Should().Equal(count == 0 ? ["No rows"] : []);
	}

	[VerifyTest]
	public void TheSwitchShowsItsFiltersAndARowKeepsItsIdUnderEach()
	{
		var level = new Level
		{
			Title = "Step",
			Rows =
			[
				new LevelRow { Name = "id", Type = "string", Flags = LevelRowFlags.Required },
				new LevelRow { Name = "note", Type = "string" },
				new LevelRow { Name = "plan", Type = "Plan", Flags = LevelRowFlags.Required },
			],
			Filters = [new LevelFilter("Required", row => (row.Flags & LevelRowFlags.Required) != 0), new LevelFilter("All", _ => true)],
			DefaultFilter = 1,
		};
		var all = Draw(level);
		Ids(all, "filter").Should().Equal([$"{SvgId}-filter-0", $"{SvgId}-filter-1"]);
		Class(all, $"{SvgId}-filter-1").Should().Contain("stm-level-filter-on");
		Class(all, $"{SvgId}-filter-0").Should().NotContain("stm-level-filter-on");
		Ids(all, "row").Should().Equal([$"{SvgId}-row-0", $"{SvgId}-row-1", $"{SvgId}-row-2"]);

		var required = Draw(level, filter: 0);
		Class(required, $"{SvgId}-filter-0").Should().Contain("stm-level-filter-on");
		Ids(required, "row").Should().Equal([$"{SvgId}-row-0", $"{SvgId}-row-2"]);
	}

	[VerifyTest]
	[Row(-1)]
	[Row(2)]
	public void AFilterOutsideTheSwitchIsRefused(int filter)
	{
		var level = new Level { Title = "Step", Rows = Numbered(2), Filters = [new LevelFilter("Required", _ => true), new LevelFilter("All", _ => true)] };
		Throws<ArgumentOutOfRangeException>(() => Draw(level, filter: filter));
	}

	[VerifyTest]
	public void TheCrumbsRunFromTheTopToTheLevelShown()
	{
		var tree = Tree();
		var trail = LevelTrail.Resolve(tree, "/plans/{id}", null);
		var svg = Draw(trail);
		Ids(svg, "crumb").Should().Equal([$"{SvgId}-crumb-0", $"{SvgId}-crumb-1", $"{SvgId}-crumb-2"]);
		ById(svg, $"{SvgId}-crumb-0")!.Value.Should().Be("Paths");
		ById(svg, $"{SvgId}-crumb-2")!.Value.Should().Be("{id}");
		Class(svg, $"{SvgId}-crumb-2").Should().Contain("stm-level-crumb-here");
		Texts(svg, "stm-level-title").Should().Equal(["{id}"]);
	}

	[VerifyTest]
	public void ATrailTooLongForTheBarDropsTheCrumbsAfterTheFirst()
	{
		var level = new Level { Title = "Last level of all" };
		for (var depth = 11; depth >= 0; depth--)
		{
			var child = level;
			level = new Level { Title = $"A rather long level name {depth}", Rows = [new LevelRow { Name = $"r{depth}", Child = () => child }] };
		}

		var tree = new LevelTree(level);
		var trail = LevelTrail.Resolve(tree, string.Join(" > ", Enumerable.Range(0, 12).Select(i => $"r{i}")), null);
		trail.Depth.Should().Be(12);
		var svg = Draw(trail);
		var crumbs = Ids(svg, "crumb");
		crumbs[0].Should().Be($"{SvgId}-crumb-0");
		crumbs[^1].Should().Be($"{SvgId}-crumb-12");
		crumbs.Count.Should().BeLessThan(13);
		Texts(svg, "stm-level-separator").Should().Contain("…");
		CheckFrame(svg, LevelFrame.Default);
	}

	[VerifyTest]
	public void MethodChipsAndStatusBadgesTakeTheirTones()
	{
		LevelTones.OfMethod("GET").Should().Be(LevelTone.Blue);
		LevelTones.OfMethod("post").Should().Be(LevelTone.Green);
		LevelTones.OfMethod("PUT").Should().Be(LevelTone.Orange);
		LevelTones.OfMethod("PATCH").Should().Be(LevelTone.Teal);
		LevelTones.OfMethod("DELETE").Should().Be(LevelTone.Red);
		LevelTones.OfMethod("HEAD").Should().Be(LevelTone.Neutral);
		LevelTones.OfStatus("201").Should().Be(LevelTone.Green);
		LevelTones.OfStatus("304").Should().Be(LevelTone.Grey);
		LevelTones.OfStatus("4XX").Should().Be(LevelTone.Amber);
		LevelTones.OfStatus("503").Should().Be(LevelTone.Red);
		LevelTones.OfStatus("default").Should().Be(LevelTone.Neutral);

		string[] methods = ["GET", "POST", "PUT", "PATCH", "DELETE"];
		var row = new LevelRow { Name = "/plans", Chips = [.. methods.Select(m => new LevelMark(m, LevelTones.OfMethod(m)))], Preview = "5 operations" };
		var svg = Draw(new Level { Title = "Paths", Rows = [row] });
		var chips = Marks(svg, "stm-level-chip");
		chips.Select(c => c.Text).Should().Equal(methods);
		chips.Select(c => c.Fill).Should().Equal(methods.Select(m => LevelStyle.Default.Tone(LevelTones.OfMethod(m)).Fill).ToList());
		chips.Select(c => c.Fill).Distinct().Should().HaveCount(5);

		string[] statuses = ["201", "304", "404", "500"];
		var badges = Marks(Draw(new Level { Title = "POST", Rows = [new LevelRow { Name = "Responses", Badges = [.. statuses.Select(s => new LevelMark(s, LevelTones.OfStatus(s)))] }] }), "stm-level-badge");
		badges.Select(b => b.Text).Should().Equal(statuses);
		badges.Select(b => b.Fill).Distinct().Should().HaveCount(4);
	}

	[VerifyTest]
	public void AMarkNamedAsItsRowLeadsInPlaceOfTheName()
	{
		var level = new Level
		{
			Title = "/steps",
			Rows =
			[
				new LevelRow { Name = "POST", Chips = [new LevelMark("POST", LevelTone.Green)], Badges = [new LevelMark("201", LevelTone.Green)], Type = "Step", Preview = "Add a step", Child = () => new Level { Title = "POST" } },
				new LevelRow { Name = "422", Badges = [new LevelMark("422", LevelTone.Amber)], Type = "Problem" },
			],
		};
		var svg = Draw(level);
		Texts(svg, "stm-level-name").Should().BeEmpty();
		var post = ById(svg, $"{SvgId}-row-0")!;
		RowTexts(post).Should().Equal(["POST", "Add a step", "201", "Step", "›"]);
		var problem = ById(svg, $"{SvgId}-row-1")!;
		RowTexts(problem).Should().Equal(["422", "Problem"]);
		Classes(problem).Should().NotContain("stm-level-opens");
	}

	[VerifyTest]
	public void AParamIsADarkPillInsideTheName()
	{
		var row = new LevelRow { Name = "/teams/{id}/members", Pills = ["{id}", "{extra}"], Child = () => new Level { Title = "members" } };
		var svg = Draw(new Level { Title = "Paths", Rows = [row] });
		RowTexts(ById(svg, $"{SvgId}-row-0")!).Should().Equal(["/teams/", "{id}", "/members", "{extra}", "›"]);
		var pills = Marks(svg, "stm-level-pill");
		pills.Select(p => p.Text).Should().Equal(["{id}", "{extra}"]);
		pills[0].Fill.Should().Be(LevelStyle.Default.Pill.Fill);
		Contrast(LevelStyle.Default.Pill.Text, LevelStyle.Default.Pill.Fill).Should().BeGreaterThanOrEqualTo(4.5);
	}

	[VerifyTest]
	[Row(3, "a b c")]
	[Row(10, "a b c d e f g h i j")]
	[Row(14, "a b c d e f g h i j +4")]
	public void EnumChipsShowUpToTenThenACount(int count, string shown)
	{
		var values = Enumerable.Range(0, count).Select(i => ((char)('a' + i)).ToString()).ToList();
		var row = new LevelRow { Name = "status", Type = "string", Chips = [.. values.Select(v => new LevelMark(v))] };
		var svg = Draw(new Level { Title = "Step", Rows = [row] });
		string.Join(' ', Marks(svg, "stm-level-chip").Select(c => c.Text)).Should().Be(shown);
	}

	[VerifyTest]
	public void ChipsThatDoNotFitAreCounted()
	{
		var values = Enumerable.Range(0, 10).Select(i => $"a-rather-long-value-{i}").ToList();
		var row = new LevelRow { Name = "status", Type = "string", Chips = [.. values.Select(v => new LevelMark(v))] };
		var svg = Draw(new Level { Title = "Step", Rows = [row] });
		var chips = Marks(svg, "stm-level-chip").Select(c => c.Text).ToList();
		chips.Count.Should().BeLessThan(10);
		chips[^1].Should().Be($"+{10 - chips.Count + 1}");
		CheckFrame(svg, LevelFrame.Default);
	}

	[VerifyTest]
	public void AFieldShowsItsFlags()
	{
		var level = new Level
		{
			Title = "Step",
			Rows =
			[
				new LevelRow { Name = "owner", Type = "User", Flags = LevelRowFlags.Required | LevelRowFlags.Nullable | LevelRowFlags.ReadOnly, Reference = "User" },
				new LevelRow { Name = "secret", Type = "string", Flags = LevelRowFlags.WriteOnly | LevelRowFlags.Deprecated },
			],
		};
		var svg = Draw(level);
		var owner = ById(svg, $"{SvgId}-row-0")!;
		RowTexts(owner).Should().Equal(["owner", "*", "User", "null", "R", "›"]);
		owner.Descendants(Ns + "line").Where(l => (string?)l.Attribute("class") == "stm-level-null-bar").Should().HaveCount(1);
		Classes(owner).Should().Contain("stm-level-opens");
		var secret = ById(svg, $"{SvgId}-row-1")!;
		RowTexts(secret).Should().Equal(["secret", "string", "W"]);
		secret.Descendants(Ns + "line").Where(l => (string?)l.Attribute("class") == "stm-level-null-bar").Should().BeEmpty();
		var name = secret.Descendants(Ns + "text").Single(t => (string?)t.Attribute("class") == "stm-level-name");
		((string?)name.Attribute("text-decoration")).Should().Be("line-through");
		((string?)owner.Descendants(Ns + "text").Single(t => (string?)t.Attribute("class") == "stm-level-name").Attribute("text-decoration")).Should().BeNull();
		Texts(svg, "stm-level-required").Should().Equal(["*"]);
	}

	[VerifyTest]
	public void NumbersEndAtOnePlaceAndTheNamesStartAtOneOnEveryPage()
	{
		var level = new Level
		{
			Title = "Order",
			Rows = [.. Enumerable.Range(0, 9).Select(i => new LevelRow { Name = $"f{i}", Number = i == 8 ? "536870911" : i == 3 ? null : $"{i}" })],
		};

		var first = Draw(level);
		var second = Draw(level, page: 1);

		Texts(first, "stm-level-number").Should().Equal(["0", "1", "2", "4", "5", "6", "7"]);
		Texts(second, "stm-level-number").Should().Equal(["536870911"]);
		var numbers = Places(first, "stm-level-number").Concat(Places(second, "stm-level-number")).Distinct().ToList();
		var names = Places(first, "stm-level-name").Concat(Places(second, "stm-level-name")).Distinct().ToList();
		numbers.Should().HaveCount(1);
		names.Should().Equal([numbers[0] + 10]);
		(numbers[0] - Measurer.Measure("536870911", new FontSpec(LevelStyle.DefaultFontFamily, 13)).Width).Should().BeApproximately(LevelRenderer.Padding, 0.01);
	}

	[VerifyTest]
	public void ALineRunsAlongTheRowsOfAChoice()
	{
		var level = new Level { Title = "Order", Rows = [new LevelRow { Name = "pay" }, new LevelRow { Name = "card", Nesting = 1 }, new LevelRow { Name = "cash", Nesting = 1 }, new LevelRow { Name = "id" }] };

		var svg = Draw(level);

		var height = LevelRenderer.RowHeight(LevelFrame.Default);
		svg.Descendants(Ns + "line").Where(l => (string?)l.Attribute("class") == "stm-level-nesting").Select(l => ((double)l.Attribute("y1")!, (double)l.Attribute("y2")!)).Should().Equal([
			(LevelRenderer.RowsTop + height, LevelRenderer.RowsTop + (2 * height)),
			(LevelRenderer.RowsTop + (2 * height), LevelRenderer.RowsTop + (3 * height))]);
		Places(svg, "stm-level-name").Should().Equal([12, 26, 26, 12]);
	}

	[VerifyTest]
	public void ARowUnderTwoRowsHasALineForEach()
	{
		var level = new Level { Title = "Order", Rows = [new LevelRow { Name = "base", Number = "1" }, new LevelRow { Name = "pay", Nesting = 1 }, new LevelRow { Name = "card", Nesting = 2 }] };

		var svg = Draw(level);

		var names = Places(svg, "stm-level-name");
		(Math.Round(names[1] - names[0], 2), Math.Round(names[2] - names[0], 2)).Should().Be((14, 28));
		svg.Descendants(Ns + "line").Where(l => (string?)l.Attribute("class") == "stm-level-nesting").Select(l => Math.Round((double)l.Attribute("x1")! - names[0], 2)).Should().Equal([3, 3, 17]);
	}

	private static List<double> Places(XDocument svg, string className) =>
		[.. svg.Descendants(Ns + "text").Where(t => (string?)t.Attribute("class") == className).Select(t => (double)t.Attribute("x")!)];

	[VerifyTest]
	public void ALongTextIsCutToTheFrame()
	{
		var row = new LevelRow { Name = new string('n', 200), Type = new string('T', 200), Preview = new string('p', 200), Child = () => new Level { Title = "x" } };
		var svg = Draw(new Level { Title = new string('t', 300), Note = new string('o', 300), Rows = [row] });
		Texts(svg, "stm-level-name").Single().Should().EndWith("…");
		Texts(svg, "stm-level-type").Single().Should().EndWith("…");
		Texts(svg, "stm-level-title").Single().Should().EndWith("…");
		Texts(svg, "stm-level-note").Single().Should().EndWith("…");
		CheckFrame(svg, LevelFrame.Default);
	}

	[VerifyTest]
	public void TheAttributeOutputDrawsTheSameIdsWithoutAStylesheet()
	{
		var level = new Level
		{
			Title = "Paths",
			Rows = [.. Numbered(12), new LevelRow { Name = "/teams/{id}", Pills = ["{id}"], Chips = [new LevelMark("GET", LevelTone.Blue)], Child = () => new Level { Title = "x" } }],
			Filters = [new LevelFilter("All", _ => true)],
		};
		var trail = LevelTrail.Top(new LevelTree(level));
		var stylesheet = Draw(trail, page: 1);
		var attributes = Draw(trail, page: 1, attributes: true);
		attributes.Descendants(Ns + "style").Should().BeEmpty();
		AllIds(attributes).Should().Equal(AllIds(stylesheet));
		CheckFrame(attributes, LevelFrame.Default);
	}

	[VerifyTest]
	public void EveryLookDrawsTheFrameInBothOutputs()
	{
		var problems = new List<string>();
		var mermaid = new Mermaid(modules: [new LevelModule()]);
		foreach (var look in Mermaid.CoreLooks.Concat(ColorSchemeLook.BuiltIn))
		{
			foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
			{
				var svg = SvgDocuments.Checked(mermaid.RenderSvg("levels", new RenderOptions { Look = look.Name, Output = output, SvgId = "lk" }));
				var document = XDocument.Parse(svg);
				var root = document.Root!;
				if ((string?)root.Attribute("viewBox") != "0 0 640 360")
				{
					problems.Add($"{look.Name}: the viewBox is {(string?)root.Attribute("viewBox")}");
				}

				var frame = document.Descendants(Ns + "rect").Single(r => (string?)r.Attribute("class") == "stm-level-frame");
				if ((string?)frame.Attribute("width") != "639" || (string?)frame.Attribute("height") != "359")
				{
					problems.Add($"{look.Name}: the frame is {(string?)frame.Attribute("width")} by {(string?)frame.Attribute("height")}");
				}

				if (AllIds(document).Count(id => id.StartsWith("lk-row-", StringComparison.Ordinal)) != 8)
				{
					problems.Add($"{look.Name}: it does not draw 8 rows");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryLooksTextReads()
	{
		var problems = new List<string>();
		var mermaid = new Mermaid(modules: [new LevelModule()]);
		var document = mermaid.Parse("levels");
		foreach (var look in Mermaid.CoreLooks.Concat(ColorSchemeLook.BuiltIn))
		{
			var themes = look is MermaidJsLook ? ["default", "dark", "forest", "neutral", "base"] : new[] { (string?)null };
			foreach (var theme in themes)
			{
				var config = theme is null ? null : MermaidValue.FromEntries(new OrderedDictionary<string, MermaidValue>(StringComparer.Ordinal) { ["theme"] = MermaidValue.FromString(theme) });
				var themed = new Mermaid(new MermaidOptions { Look = look.Name, SiteConfig = config }, modules: [new LevelModule()]);
				var style = LevelStyle.From(themed.ResolveStyles(document).Config, null);
				var name = theme is null ? look.Name : $"{look.Name} {theme}";
				Check(name, "text", style.Text, style.Background);
				Check(name, "text on the bar", style.Text, style.Surface);
				Check(name, "muted text", style.Muted, style.Background);
				Check(name, "muted text on the bar", style.Muted, style.Surface);
				Check(name, "required", style.Required, style.Background);
				Check(name, "pill", style.Pill.Text, style.Pill.Fill);
				foreach (var tone in Enum.GetValues<LevelTone>())
				{
					Check(name, tone.ToString(), style.Tone(tone).Text, style.Tone(tone).Fill);
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");

		void Check(string look, string what, string text, string fill)
		{
			var contrast = Contrast(text, fill);
			if (contrast < 4.5)
			{
				problems.Add($"{look}: {what} {text} on {fill} is {contrast:0.00}");
			}
		}
	}

	private static LevelRow[] Numbered(int count) =>
		[.. Enumerable.Range(0, count).Select(i => new LevelRow { Name = $"row {i}", Type = "string", Preview = $"value {i}" })];

	private static LevelTree Tree() => new(new Level
	{
		Title = "Paths",
		Rows =
		[
			new LevelRow
			{
				Name = "/plans",
				Continues = true,
				Chips = [new LevelMark("GET", LevelTone.Blue)],
				Child = () => new Level
				{
					Title = "/plans",
					Rows = [new LevelRow { Name = "{id}", Key = "/{id}", Pills = ["{id}"], Continues = true, Child = () => new Level { Title = "{id}" } }],
				},
			},
		],
	});

	private static XDocument Draw(Level level, LevelFrame? frame = null, int page = 0, int? filter = null) =>
		Draw(LevelTrail.Top(new LevelTree(level)), frame, page, filter);

	private static XDocument Draw(LevelTrail trail, LevelFrame? frame = null, int page = 0, int? filter = null, bool attributes = false)
	{
		var size = frame ?? LevelFrame.Default;
		void Write(SvgWriter svg)
		{
			svg.StartElement("svg");
			svg.WriteAttribute("id", SvgId);
			svg.WriteAttribute("width", size.Width);
			svg.WriteAttribute("height", size.Height);
			svg.WriteAttribute("viewBox", string.Create(CultureInfo.InvariantCulture, $"0 0 {size.Width} {size.Height}"));
			LevelRenderer.Render(svg, trail, size, LevelStyle.Default, Measurer, SvgId, page, filter);
			svg.EndElement();
		}

		return XDocument.Parse(attributes ? SvgDocuments.WriteAttributes(Write) : SvgDocuments.Write(Write));
	}

	/// <summary>Fails unless the frame is the size given and every rect, line and left-anchored text starts inside it.</summary>
	private static void CheckFrame(XDocument svg, LevelFrame frame)
	{
		var outline = svg.Descendants(Ns + "rect").Single(r => (string?)r.Attribute("class") == "stm-level-frame");
		Number(outline, "width").Should().Be(frame.Width - 1);
		Number(outline, "height").Should().Be(frame.Height - 1);
		var problems = new List<string>();
		foreach (var rect in svg.Descendants(Ns + "rect"))
		{
			var (x, y, w, h) = (Number(rect, "x"), Number(rect, "y"), Number(rect, "width"), Number(rect, "height"));
			if (x < 0 || y < 0 || x + w > frame.Width || y + h > frame.Height)
			{
				problems.Add($"rect {x} {y} {w} {h}");
			}
		}

		// The attribute output's empty texts, which carry no place, are left out.
		foreach (var text in svg.Descendants(Ns + "text").Where(t => t.Attribute("x") is not null))
		{
			var (x, y) = (Number(text, "x"), Number(text, "y"));
			if (x < 0 || x > frame.Width || y < 0 || y > frame.Height)
			{
				problems.Add($"text '{text.Value}' at {x} {y}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	private static double Number(XElement element, string attribute) => double.Parse((string)element.Attribute(attribute)!, CultureInfo.InvariantCulture);

	private static List<string> Ids(XDocument svg, string kind) =>
		[.. AllIds(svg).Where(id => id.StartsWith($"{SvgId}-{kind}-", StringComparison.Ordinal))];

	private static List<string> AllIds(XDocument svg) =>
		[.. svg.Descendants().Select(e => (string?)e.Attribute("id")).OfType<string>().Where(id => id != SvgId && id != "lk")];

	private static XElement? ById(XDocument svg, string id) => svg.Descendants().SingleOrDefault(e => (string?)e.Attribute("id") == id);

	private static string Class(XDocument svg, string id) => (string?)ById(svg, id)?.Attribute("class") ?? "";

	private static string[] Classes(XElement element) => ((string?)element.Attribute("class") ?? "").Split(' ');

	private static List<string> Texts(XDocument svg, string className) =>
		[.. svg.Descendants(Ns + "text").Where(t => (string?)t.Attribute("class") == className).Select(t => t.Value)];

	// A row's texts in the order they are written, from left to right.
	private static List<string> RowTexts(XElement row) => [.. row.Descendants(Ns + "text").Select(t => t.Value)];

	private static List<(string Text, string Fill)> Marks(XDocument svg, string className) =>
		[.. svg.Descendants(Ns + "g").Where(g => (string?)g.Attribute("class") == className)
			.Select(g => (g.Element(Ns + "text")!.Value, (string)g.Element(Ns + "rect")!.Attribute("fill")!))];

	private static double Contrast(string a, string b) => SchemeColor.Contrast(SchemeColor.Parse(a, "a"), SchemeColor.Parse(b, "b"));

	private sealed class LevelDocument : MermaidDocument
	{
		public override string DiagramType => "levels";
	}

	/// <summary>A host's diagram that draws one level of a tree built in code, in the render's look.</summary>
	private sealed class LevelModule : DiagramModule<LevelDocument, DiagramLayout>
	{
		public override string DiagramType => "levels";

		public override bool Detect(ReadOnlySpan<char> text) => text.StartsWith("levels", StringComparison.Ordinal);

		protected override LevelDocument? AsDocument(MermaidDocument document) => document as LevelDocument;

		protected override DiagramLayout? AsLayout(DiagramLayout layout) => layout;

		public override LevelDocument Parse(ReadOnlySpan<char> source, DiagramParseContext context) => new();

		public override void Write(LevelDocument document, StringBuilder output) => output.Append("levels\n");

		public override DiagramLayout Layout(LevelDocument document, DiagramRenderContext context) =>
			new(LevelFrame.Default.Width, LevelFrame.Default.Height) { ViewBox = new SvgViewBox(0, 0, LevelFrame.Default.Width, LevelFrame.Default.Height) };

		public override void Render(LevelDocument document, DiagramLayout layout, SvgWriter svg, DiagramRenderContext context)
		{
			var level = new Level
			{
				Title = "Step",
				Note = "One step of a plan",
				Rows =
				[
					new LevelRow { Name = "POST", Chips = [new LevelMark("POST", LevelTone.Green)], Badges = [new LevelMark("201", LevelTone.Green)], Type = "Step", Preview = "Add a step", Child = () => new Level { Title = "POST" } },
					new LevelRow { Name = "/teams/{id}", Pills = ["{id}"], Chips = [new LevelMark("GET", LevelTone.Blue), new LevelMark("DELETE", LevelTone.Red)], Preview = "2 operations", Child = () => new Level { Title = "x" } },
					new LevelRow { Name = "owner", Type = "User", Flags = LevelRowFlags.Required | LevelRowFlags.Nullable | LevelRowFlags.ReadOnly, Reference = "User" },
					new LevelRow { Name = "secret", Type = "string", Flags = LevelRowFlags.WriteOnly | LevelRowFlags.Deprecated },
					new LevelRow { Name = "status", Type = "string", Chips = [.. Enumerable.Range(0, 12).Select(i => new LevelMark($"s{i}"))] },
					new LevelRow { Name = "4xx", Badges = [new LevelMark("4xx", LevelTone.Amber)], Preview = "400 404 422, one schema" },
					new LevelRow { Name = "500", Badges = [new LevelMark("500", LevelTone.Red)], Type = "Problem" },
					new LevelRow { Name = "302", Badges = [new LevelMark("302", LevelTone.Grey)] },
					.. Numbered(8),
				],
				Filters = [new LevelFilter("Required", r => (r.Flags & LevelRowFlags.Required) != 0), new LevelFilter("All", _ => true)],
				DefaultFilter = 1,
			};
			var trail = LevelTrail.Top(new LevelTree(level));
			LevelRenderer.Render(svg, trail, LevelFrame.Default, LevelStyle.From(context), context.TextMeasurer, context.SvgId);
		}
	}
}
