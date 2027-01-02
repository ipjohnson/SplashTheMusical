using System.Globalization;
using CsCheck;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Icons;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Tests.Looks;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Rendering;

public class PartColorsTests
{
	private static readonly PartStrength[] Strengths = Enum.GetValues<PartStrength>();

	private static readonly string[] PieNames = [.. Enumerable.Range(1, 12).Select(i => $"pie{i}")];

	private static readonly PartColors OnWhite = new(SchemeColor.White, SchemeColor.Black);

	[VerifyTest]
	public void NeighboursAreToldApartInEveryLookAlsoWithoutTheirHue()
	{
		var problems = new List<string>();
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			var context = Context("pie\n\"a\": 1\n", options);
			var colors = PartColors.Of(context);
			var background = DiagramTones.BackgroundOf(context.Config.ThemeVariables);
			foreach (var count in new[] { 2, 3, 9, 10, 11, 12, 20, 21, 31 })
			{
				var touching = PartColors.Ring(count);
				var assigned = colors.Assign(new string?[count], touching);
				foreach (var (first, second) in touching)
				{
					var lightness = SchemeColor.Contrast(Color(assigned[first]), Color(assigned[second]));
					if (lightness < 1.25)
					{
						problems.Add($"{look}: parts {first} and {second} of {count}, {assigned[first]} and {assigned[second]}, are as light as each other, {lightness:0.00}");
					}

					foreach (var strength in Strengths)
					{
						var (a, b) = (colors.Paint(assigned[first], strength), colors.Paint(assigned[second], strength));
						if (a.Fill == b.Fill)
						{
							problems.Add($"{look} {strength}: parts {first} and {second} of {count} are both {a.Fill}");
						}

						// Between the two stand an outline, the gap and the other outline.
						if (Math.Min(SchemeColor.Contrast(Color(a.Outline), background), SchemeColor.Contrast(Color(b.Outline), background)) < 3)
						{
							problems.Add($"{look} {strength}: the gap between {first} and {second} of {count} is lost in {a.Outline} or {b.Outline}");
						}
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void APartInFocusStandsOutFromEveryOtherPartInEveryLook()
	{
		var problems = new List<string>();
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			var context = Context("pie\n\"a\": 1\n", options);
			var background = DiagramTones.BackgroundOf(context.Config.ThemeVariables);
			var colors = PartColors.Of(context);
			var parts = colors.Assign(new string?[10], PartColors.Ring(10));
			CheckFocus(look, colors, background, parts, problems);
			foreach (var color in parts)
			{
				var beside = colors.Paint(color, PartStrength.Beside).Fill;
				if (SchemeColor.Contrast(Color(beside), background) >= SchemeColor.Contrast(Color(color), background))
				{
					problems.Add($"{look}: {beside} beside a part in focus is no lighter than the plain {color}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void AnyColourOfAnAuthorInFocusStandsOutOnAnyBackground()
	{
		var color = Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, (r, g, b) => new SchemeColor(r, g, b).Hex);
		Gen.Select(color, color, color).Sample(
			(background, first, second) =>
			{
				var problems = new List<string>();
				CheckFocus("any", new PartColors(Color(background), SchemeColor.Black), Color(background), [first, second], problems);
				problems.Should().BeEmpty($"on {background}: {string.Join('\n', problems)}");
			},
			iter: 10_000);
	}

	[VerifyTest]
	public void ATextOnAPartIsReadableInEveryLookAndStrength()
	{
		var problems = new List<string>();
		foreach (var (look, options) in DiagramTonesTests.Looks)
		{
			var colors = PartColors.Of(Context("pie\n\"a\": 1\n", options));
			foreach (var color in colors.Assign(new string?[10], PartColors.Ring(10)))
			{
				foreach (var strength in Strengths)
				{
					var paint = colors.Paint(color, strength);
					var contrast = SchemeColor.Contrast(Color(paint.Text), Color(paint.Fill));
					if (contrast < 4.5)
					{
						problems.Add($"{look} {strength}: {paint.Text} on {paint.Fill} is {contrast:0.00}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void OnALightBackgroundTheColoursAreASankeysInTheirOrder()
	{
		var assigned = OnWhite.Assign(new string?[20], PartColors.Row(20));

		assigned.Take(10).Should().Equal(PartColors.Palette);
		assigned.Skip(10).Should().Equal(PartColors.Palette);
		OnWhite.Paint(assigned[0], PartStrength.Plain).Fill.Should().Be(assigned[0]);
		var svg = Mermaid.Default.RenderSvg("sankey-beta\nA,B,3\nB,C,2\n");
		assigned.Take(3).Where(c => !svg.Contains($"fill=\"{c}\"", StringComparison.Ordinal)).Should().BeEmpty();
	}

	[VerifyTest]
	public void OnADarkBackgroundEveryColourHasTheContrastOfALine()
	{
		var background = new SchemeColor(0x33, 0x33, 0x33);
		var assigned = new PartColors(background, SchemeColor.White).Assign(new string?[10], PartColors.Ring(10));

		assigned.Where(c => SchemeColor.Contrast(Color(c), background) < 3).Should().BeEmpty();
		assigned[0].Should().NotBe(PartColors.Palette[0]);
		assigned[1].Should().Be(PartColors.Palette[1]);
	}

	/// <summary>
	/// Why an area does not take the colours of an XY chart's series: two of those that follow each other are about as
	/// light as each other, and nothing but the hue tells their areas apart.
	/// </summary>
	[VerifyTest]
	public void TheSeriesOfAnXyChartAreNotApartInLightness()
	{
		Closest(PartColors.Palette).Should().BeGreaterThan(1.35);
		Closest(DiagramTones.SeriesOf(SchemeColor.White, Color("#4f46e5"))).Should().BeLessThan(1.15);
		Closest(DiagramTones.SeriesOf(new SchemeColor(0x0f, 0x17, 0x2a), Color("#818cf8"))).Should().BeLessThan(1.15);

		static double Closest(IReadOnlyList<string> colors) =>
			Enumerable.Range(1, colors.Count - 1).Min(i => SchemeColor.Contrast(Color(colors[i - 1]), Color(colors[i])));
	}

	[VerifyTest]
	public void PartsThatTouchOverTheEndOfTheTenTakeAnother()
	{
		var ring = OnWhite.Assign(new string?[11], PartColors.Ring(11));
		ring[10].Should().NotBe(ring[0]).And.NotBe(ring[9]);
		OnWhite.Assign(new string?[11], PartColors.Row(11))[10].Should().Be(PartColors.Palette[0]);

		// The first and the eleventh node of a sankey stand over each other in one column.
		var column = OnWhite.Assign(new string?[11], [(0, 10)]);
		column[10].Should().NotBe(column[0]);

		PartColors.Ring(1).Should().BeEmpty();
		PartColors.Ring(2).Should().Equal([(0, 1)]);
		OnWhite.Assign([], PartColors.Ring(0)).Should().BeEmpty();
	}

	[VerifyTest]
	public void APartBetweenManyColoursStillGetsOne()
	{
		// A hub that touches all ten of the palette has none left that is apart.
		var touching = Enumerable.Range(0, 10).Select(i => (i, 10)).ToList();
		var assigned = OnWhite.Assign(new string?[11], touching);

		PartColors.Palette.Should().Contain(assigned[10]);
	}

	[VerifyTest]
	public void AnAuthorsColoursWinAndThePartsBesideThemKeepApart()
	{
		var assigned = OnWhite.Assign([null, "#4e79a7", "rgb(1, 2, 3)", "no colour", "#00000080", "#808080"], PartColors.Row(6));

		assigned[0].Should().NotBe("#4e79a7");
		assigned[1].Should().Be("#4e79a7");
		assigned[2].Should().Be("#010203");
		PartColors.Palette.Should().Contain(assigned[3]);
		assigned[4].Should().Be("#7f7f7f");
		assigned[5].Should().Be("#808080");
	}

	[VerifyTest]
	public void OnlyTheColoursTheAuthorOrTheHostSetsAreGiven()
	{
		const string Pie = "pie\n\"a\": 1\n\"b\": 2\n";
		const string FrontMatter = "---\nconfig:\n  themeVariables:\n    pie2: \"#123456\"\n---\n";
		Given(Pie).Should().Equal([null, null, null]);
		Given("---\nconfig:\n  theme: dark\n---\n" + Pie).Should().Equal([null, null, null]);
		Given("---\nconfig:\n  theme: base\n  themeVariables:\n    primaryColor: \"#123456\"\n---\n" + Pie).Should().Equal([null, null, null]);
		Given(FrontMatter + Pie).Should().Equal([null, "#123456", null]);
		Given("%%{init: {\"themeVariables\": {\"pie1\": \"#654321\"}}}%%\n" + Pie).Should().Equal(["#654321", null, null]);

		var site = TestLook.Mapping(("themeVariables", TestLook.Mapping(("pie2", MermaidValue.FromString("#abcdef")))));
		Given(Pie, new RenderOptions { SiteConfig = site }).Should().Equal([null, "#abcdef", null]);
		Given(FrontMatter + Pie, new RenderOptions { SiteConfig = site }).Should().Equal([null, "#123456", null]);
		foreach (var look in new[] { "calm", "midnight", "mermaid" })
		{
			Given(Pie, new RenderOptions { Look = look }).Should().Equal([null, null, null], look);
			Given(FrontMatter + Pie, new RenderOptions { Look = look }).Should().Equal([null, "#123456", null], look);
		}

		static string?[] Given(string source, RenderOptions? options = null) => PartColors.Given(Context(source, options ?? new()), PieNames, 3);
	}

	[VerifyTest]
	public void APartPastTheAuthorsNamesHasNoColourOfTheirs() =>
		PartColors.Given(Context("---\nconfig:\n  themeVariables:\n    pie1: \"#123456\"\n---\npie\n\"a\": 1\n", new()), PieNames, 13)
			.Should().Equal(["#123456", .. new string?[12]]);

	[VerifyTest]
	public void AVariableTheHostLocksIsNotTheAuthors()
	{
		var host = new Mermaid(new MermaidOptions { LockedKeys = ["themeVariables"] });
		var source = "---\nconfig:\n  themeVariables:\n    pie1: \"#123456\"\n---\npie\n\"a\": 1\n";

		PartColors.Given(Context(source, new(), host), PieNames, 1).Should().Equal([null]);
	}

	[VerifyTest]
	public void EveryPartInFocusHasTheSameStrength()
	{
		bool[] focused = [true, false, true];
		focused.Select(f => PartColors.StrengthOf(f, anyFocused: true)).Should().Equal([PartStrength.Focus, PartStrength.Beside, PartStrength.Focus]);
		PartColors.StrengthOf(focused: false, anyFocused: false).Should().Be(PartStrength.Plain);
	}

	private static void CheckFocus(string look, PartColors colors, SchemeColor background, IReadOnlyList<string> parts, List<string> problems)
	{
		double Strength(SchemeColor color) => SchemeColor.Contrast(color, background);
		SchemeColor Flow(PartPaint paint) => SchemeColor.Mix(Color(paint.Flow), background, paint.FlowOpacity);

		foreach (var color in parts)
		{
			var focus = colors.Paint(color, PartStrength.Focus);
			var plain = colors.Paint(color, PartStrength.Plain);
			Check(Strength(Color(focus.Outline)) >= 4.5 && focus.OutlineWidth >= 2 * plain.OutlineWidth, $"the outline {focus.Outline} of {color} is weak");
			Check(Strength(Color(focus.Fill)) >= Strength(Color(plain.Fill)), $"{focus.Fill} is weaker than the plain {plain.Fill}");
			foreach (var other in parts)
			{
				var beside = colors.Paint(other, PartStrength.Beside);

				Check(Strength(Color(focus.Fill)) >= 1.4 * Strength(Color(beside.Fill)), $"{focus.Fill} does not stand out from {beside.Fill}");
				Check(Strength(Flow(focus)) >= 1.15 * Strength(Flow(beside)), $"a flow in {focus.Flow} does not stand out from one in {beside.Flow}");
			}
		}

		void Check(bool holds, string problem)
		{
			if (!holds)
			{
				problems.Add(string.Create(CultureInfo.InvariantCulture, $"{look}: {problem}"));
			}
		}
	}

	private static DiagramRenderContext Context(string source, RenderOptions options, Mermaid? host = null)
	{
		host ??= DiagramTonesTests.Host;
		var styles = host.ResolveStyles(host.Parse(source), options);
		return new DiagramRenderContext(styles, "s", TextMeasurer.Default, NoIcons.Instance, [], ResourceLimits.Default, false, null, Checkpoint.Start(ResourceLimits.Default, default));
	}

	private static SchemeColor Color(string color) => SchemeColor.FromKhroma(color);
}
