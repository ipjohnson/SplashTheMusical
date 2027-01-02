using System.Globalization;
using CsCheck;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Diagrams.Sankey;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// The enhanced layout of a sankey. Every sankey is drawn in both outputs, and <see cref="SankeyPicture.Problems"/> and
/// <see cref="SankeyPicture.SourceProblems"/> find no fault in either. The corpus runs in the conformance project.
/// </summary>
public class SankeyEnhancedTests
{
	private const string Bakery = "sankey\nFlour,Bread,60\nFlour,Cakes,25\n";

	private static readonly Mermaid Host = HostOf(EnhancedSankeyLook.Instance);

	private static Mermaid HostOf(IDiagramLook look) =>
		new(new MermaidOptions { Look = look.Name, Limits = ResourceLimits.Unlimited }, looks: [look]);

	/// <summary>Draws the sankey in both outputs, which have the same names, and gives the one in the stylesheet output.</summary>
	private static SankeyPicture Draw(string source, Mermaid? host = null, string background = "#ffffff", bool showValues = true) =>
		Draw((SankeyDocument)(host ?? Host).Parse(source)!, source, host ?? Host, background, showValues);

	private static SankeyPicture Draw(SankeyDocument document, string source, Mermaid host, string background, bool showValues)
	{
		var pictures = new List<SankeyPicture>();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var picture = new SankeyPicture(host.RenderSvg(document, new RenderOptions { Output = output }), background);
			var problems = picture.Problems().Concat(picture.SourceProblems(document, showValues)).ToList();
			problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{source}");
			pictures.Add(picture);
		}

		pictures[1].Names.Select(n => n.Words).Should().Equal(pictures[0].Names.Select(n => n.Words));
		return pictures[0];
	}

	private static string With(string config, string source) => $"---\nconfig:\n  sankey:\n    {config}\n---\n{source}";

	private static string Links(IEnumerable<(string From, string To, double Value)> links) =>
		"sankey\n" + string.Concat(links.Select(l => $"{l.From},{l.To},{l.Value.ToString(CultureInfo.InvariantCulture)}\n"));

	/// <summary>The pairs of flows that cross between two columns they both go through.</summary>
	private static int Crossings(SankeyPicture picture)
	{
		var count = 0;
		var columns = picture.Columns;
		for (var i = 1; i < columns.Count; i++)
		{
			var ends = new List<(double From, double To)>();
			foreach (var flow in picture.Flows)
			{
				var to = flow.Points.FindIndex(p => Math.Abs(p.X - columns[i]) < 0.05);
				if (to > 0)
				{
					ends.Add((flow.Points[to - 1].Y, flow.Points[to].Y));
				}
			}

			count += ends.SelectMany((a, k) => ends.Skip(k + 1).Select(b => (a.From - b.From) * (a.To - b.To))).Count(p => p < -0.05);
		}

		return count;
	}

	[VerifyTest]
	public void TheEnhancedLayoutIsOffUntilALookTurnsItOn()
	{
		foreach (var look in StmLook.All)
		{
			look.Options.Enhances("sankey").Should().BeFalse();
		}

		var mermaid = Mermaid.Default.RenderSvg(Bakery, new RenderOptions { Look = "mermaid" });
		Mermaid.Default.RenderSvg(Bakery).Should().Be(mermaid);
		mermaid.Should().NotContain("stm-sankey");
	}

	[VerifyTest]
	public void TwoFlowsStaySmall()
	{
		var picture = Draw(Bakery);

		picture.Names.Select(n => n.Words).Should().Equal(["Flour 85", "Bread 60", "Cakes 25"]);
		picture.Width.Should().BeLessThan(450);
		picture.Height.Should().BeLessThan(200);
		picture.NameOf("Flour").Box.Right.Should().BeLessThan(picture.BarOf("Flour").Box.Left);
		picture.NameOf("Cakes").Box.Left.Should().BeGreaterThan(picture.BarOf("Cakes").Box.Right);
	}

	[VerifyTest]
	public void OneFlowIsLevel()
	{
		var picture = Draw("sankey\nFlour,Bread,60\n");

		picture.Flows[0].Points[0].Y.Should().Be(picture.Flows[0].Points[1].Y);
		picture.Height.Should().BeLessThan(150);
	}

	[VerifyTest]
	public void ALargeSankeyShowsEveryNameAndValue()
	{
		var source = File.ReadAllText(Path.Combine(Repository.Root(), "corpus", "sankey", "docs-sankey-001.mmd")).Replace("showValues: false", "showValues: true", StringComparison.Ordinal);
		var picture = Draw(source);

		picture.Names.Should().HaveCount(48);
		picture.Flows.Should().HaveCount(68);
		picture.NameOf("Thermal generation").Words.Should().Be("Thermal generation 1,392");
		picture.Width.Should().BeLessThan(1400);

		// A source stands beside what it feeds, and a last node in the last column.
		picture.ColumnOf("Nuclear").Should().Be(picture.ColumnOf("Thermal generation") - 1);
		picture.ColumnOf("Losses").Should().Be(picture.Columns.Count - 1);
	}

	[VerifyTest]
	public void AChainIsLevelWithANameOverEachMiddleBar()
	{
		var picture = Draw("sankey\nVisit,Basket,40\nBasket,Checkout,40\nCheckout,Paid,40\n");

		picture.Bars.Select(b => b.Box.Top).Distinct().Should().HaveCount(1);
		picture.Bars.Select(b => picture.ColumnOf(b.Id)).Should().Equal([0, 1, 2, 3]);
		picture.NameOf("Basket").Box.Bottom.Should().BeLessThan(picture.BarOf("Basket").Box.Top);
	}

	[VerifyTest]
	public void ManySourcesIntoOneNodeKeepTheirOrderAndCrossNowhere()
	{
		var picture = Draw(Links(Enumerable.Range(1, 30).Select(i => ($"Branch library {i}", "Main library", (i * 7 % 23) + 1.0))));

		var tops = picture.Bars.Where(b => b.Id != "Main library").Select(b => b.Box.Top).ToList();
		tops.Should().HaveCount(30);
		tops.Should().Equal(tops.Order());
		Crossings(picture).Should().Be(0);
	}

	[VerifyTest]
	public void ANodeOfAThinFlowHasItsNameAmongWideOnes()
	{
		var picture = Draw("sankey\nNorth meadow,Hay store,800\nSouth meadow,Hay store,750\nRoadside strip,Seed trays,2\nSeed trays,Flower shop,2\nHay store,Cow barn,900\nHay store,Sheep barn,650\nHay store,Seed trays,1\n");

		picture.BarOf("Seed trays").Box.Height.Should().BeApproximately(2, 0.01);
		picture.NameOf("Seed trays").Words.Should().Be("Seed trays 3");
	}

	[VerifyTest]
	public void ALongNameWrapsAndIsNotCut()
	{
		const string Long = "People who came to the first evening in the old school hall";
		var picture = Draw($"sankey\nVolunteers who signed up at the spring market,{Long},420\n{Long},{new string('m', 60)},160\n{Long},Members of the walking group and its winter programme,260\n");

		picture.Names.Select(n => n.Lines.Count).Min().Should().BeGreaterThan(1);
		picture.Width.Should().BeLessThan(1020);
	}

	[VerifyTest]
	public void AWordThatFitsBetweenTwoColumnsIsNotBroken()
	{
		var picture = Draw(Links(Enumerable.Range(1, 9).Select(i => ($"ORDER2505010000{i}", $"ORDER2505010000{i + 1}", 5.0))));

		picture.Names.TrueForAll(n => n.Lines[0].StartsWith("ORDER", StringComparison.Ordinal) && n.Lines[0].Length >= 15).Should().BeTrue();
	}

	[VerifyTest]
	public void ValuesOfEverySizeKeepABarAndAFlow()
	{
		var picture = Draw("sankey\nA,B,0.004\nA,C,1000000\nB,D,0.004\nC,D,12\nC,E,999988\nA,E,0\n");

		picture.NameOf("B").Words.Should().Be("B 0.004");
		picture.NameOf("C").Words.Should().Be("C 1,000,000");
		picture.Flows[0].Width.Should().BeApproximately(1, 0.01);
		picture.Flows[5].Width.Should().BeApproximately(1, 0.01);
		Draw("sankey\nA,B,0\nB,C,0\n").Bars.TrueForAll(b => Math.Abs(b.Box.Height - 2) < 0.01).Should().BeTrue();
	}

	[VerifyTest]
	[Row(0, "0")]
	[Row(0.0042, "0.0042")]
	[Row(0.129, "0.13")]
	[Row(-2.5, "-2.5")]
	[Row(26.862, "26.86")]
	[Row(204.453, "204.5")]
	[Row(1391.932, "1,392")]
	[Row(1234567, "1,234,567")]
	[Row(1e21, "1e+21")]
	public void AValueHasFourDigitsThatCount(double value, string text) => SankeyEnhancedLayoutStep.ValueText(value).Should().Be(text);

	[VerifyTest]
	public void AFlowGoesAroundTheBarsBetweenItsEnds()
	{
		// Draw holds that no flow is behind a bar. The long flow has a lane in each of the three columns between.
		var picture = Draw("sankey\nA,B,20\nB,C,20\nC,D,20\nD,E,20\nA,E,15\n");

		picture.Flows[4].Points.Should().HaveCount(8);
	}

	[VerifyTest]
	public void FlowsThatNeedNotCrossDoNot()
	{
		var links = new List<(string, string, double)>();
		foreach (var chain in new[] { 3, 0, 4, 1, 2 })
		{
			links.Add(($"a{chain}", $"b{chain}", 10));
		}

		foreach (var chain in new[] { 1, 4, 2, 0, 3 })
		{
			links.Add(($"b{chain}", $"c{chain}", 7));
			links.Add(($"b{chain}", $"d{chain}", 3));
		}

		Crossings(Draw(Links(links))).Should().Be(0);
	}

	[VerifyTest]
	public void ACycleIsRefusedAsInTheLookMermaid()
	{
		foreach (var source in new[] { "sankey\na,b,1\nb,a,1\n", "sankey\na,a,1\n", "sankey\nx,a,1\na,b,1\nb,c,1\nc,a,1\nc,d,1\n" })
		{
			var refused = Throws<MermaidParseException>(() => Host.RenderSvg(source));
			refused.Message.Should().Be(Throws<MermaidParseException>(() => Mermaid.Default.RenderSvg(source)).Message);
			refused.Diagnostics[0].Message.Should().Be("circular link");
		}
	}

	[VerifyTest]
	public void TheConfigSaysWhatStandsAroundAValue()
	{
		Draw(With("prefix: $\n    suffix: B", Bakery)).Names.Select(n => n.Words).Should().Equal(["Flour $85B", "Bread $60B", "Cakes $25B"]);
		Draw(With("showValues: false", Bakery), showValues: false).Names.Select(n => n.Words).Should().Equal(["Flour", "Bread", "Cakes"]);
	}

	[VerifyTest]
	[Row("", 0, 2, 4, 4)]
	[Row("justify", 0, 0, 4, 4)]
	[Row("left", 0, 0, 1, 4)]
	[Row("right", 0, 2, 4, 4)]
	[Row("center", 0, 2, 1, 4)]
	public void TheAlignmentOfTheSourceCountsWhenItIsSet(string alignment, int first, int late, int early, int last)
	{
		const string Source = "sankey\na,b,8\nb,c,8\nc,d,8\nd,e,8\nlate,d,4\na,early,4\n";
		var picture = Draw(alignment.Length == 0 ? Source : With($"nodeAlignment: {alignment}", Source));

		new[] { "a", "late", "early", "e" }.Select(picture.ColumnOf).Should().Equal([first, late, early, last]);
	}

	[VerifyTest]
	public void WidthAndHeightAreTheLeastSize()
	{
		var wide = Draw(With("width: 900\n    height: 500", Bakery));
		wide.Width.Should().BeApproximately(900, 1);
		wide.Height.Should().BeApproximately(500, 1);
		wide.BarOf("Flour").Box.Height.Should().BeGreaterThan(400);

		var plain = Draw(Bakery);
		var small = Draw(With("width: 100\n    height: 20", Bakery));
		(small.Width, small.Height).Should().Be((plain.Width, plain.Height));
		Draw(With("height: 300", "sankey\na,b,0\n")).Height.Should().BeApproximately(300, 1);
	}

	[VerifyTest]
	public void TheWidthOfABarIsTheSources()
	{
		var bar = Draw(With("nodeWidth: 24", Bakery)).BarOf("Flour").Box;

		(bar.Right - bar.Left).Should().BeApproximately(24, 0.01);
	}

	[VerifyTest]
	public void EachNodeHasTheColourItHasInTheLookMermaid()
	{
		Draw("sankey\na,b,10\nb,c,20\n").Bars.Select(b => b.Fill).Should().Equal(["#4e79a7", "#f28e2c", "#e15759"]);
		Draw(With("nodeColors:\n      a: '#ff0000'\n      b: 'url(https://example.com/x)'", "sankey\na,b,10\nb,c,20\n")).Bars.Select(b => b.Fill).Should().Equal(["#ff0000", "#4e79a7", "#f28e2c"]);
	}

	[VerifyTest]
	public void TheFrameStandsAroundTheSankey()
	{
		var picture = Draw("---\ntitle: Where the flour goes\n---\n%% @subtitle In kilograms\n%% @source The bakery's book\n" + Bakery);

		picture.FrameTexts.Select(t => t.Words).Should().Equal(["Where the flour goes", "In kilograms", "Source: The bakery's book"]);
	}

	[VerifyTest]
	public void EveryLookDrawsReadableNames()
	{
		foreach (var look in StmLook.All)
		{
			Draw("sankey\nA,B,5\nB,C,3\nB,D,2\nE,B,9\nA,D,4\n", HostOf(new EnhancedSankeyLook("enhanced-" + look.Name, look)), look.Background);
		}
	}

	[VerifyTest]
	public void PastTheMostLanesAFlowGoesStraight()
	{
		// 300 nodes in a chain, and a flow from the first to each: 44,551 lanes. Only the bars it meets then are not free.
		var links = Enumerable.Range(0, 299).Select(i => ($"c{i}", $"c{i + 1}", 1.0)).Concat(Enumerable.Range(2, 298).Select(i => ("c0", $"c{i}", 1.0)));
		var document = (SankeyDocument)Host.Parse(Links(links))!;
		var picture = new SankeyPicture(Host.RenderSvg(document));

		picture.SourceProblems(document).Should().BeEmpty();
		picture.Flows.Exists(f => f.Points.Count == 2 && f.Points[1].X - f.Points[0].X > 1000).Should().BeTrue();
	}

	[VerifyTest]
	public void NoRandomSankeyHasAFaultAndEachRunGivesTheSamePlaces()
	{
		var other = HostOf(EnhancedSankeyLook.Instance);
		var words = new[] { "Go", "Hay store", "Heating and cooling in the old houses", "settlement_of_orders_of_the_year", "Long-distance-bus-and-coach-services", "W" };
		Gen.Select(Gen.Int[2, 24], Gen.Select(Gen.Int[0, 999], Gen.Int[0, 999], Gen.Int[0, 5], Gen.Int[0, 1000]).Array[1, 60]).Sample(
			(count, links) =>
			{
				var source = Links(links.Select(l =>
				{
					var from = l.Item1 % (count - 1);
					var to = from + 1 + (l.Item2 % (count - 1 - from));
					return ($"{words[from % words.Length]} {from}", $"{words[to % words.Length]} {to}", l.Item4 * Math.Pow(10, l.Item3 - 3));
				}));
				Draw(source);
				other.RenderSvg(source).Should().Be(Host.RenderSvg(source));
			},
			iter: 300);
	}

	[VerifyTest]
	public void NoRandomDocumentHasAFault() =>
		SankeyGenerator.Document.Sample(document => Draw(document, Host.Write(document), Host, "#ffffff", true), iter: 300);
}
