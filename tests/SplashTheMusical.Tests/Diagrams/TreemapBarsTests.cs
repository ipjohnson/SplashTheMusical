using System.Globalization;
using CsCheck;
using SplashTheMusical.Diagrams.Treemap;
using SplashTheMusical.Looks;
using SplashTheMusical.Tests.Generation;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>
/// A treemap with <c>%% @view bars</c>. Each is drawn in both outputs, and <see cref="TreemapBarsPicture.Problems"/> finds no
/// fault in either. The corpus runs in the conformance project.
/// </summary>
public class TreemapBarsTests
{
	private const string Disk = """
		treemap-beta
		title What fills the disk, in GB
		"Music"
		    "Albums": 61
		    "Podcasts": 22.5
		"Videos"
		    "Films": 212
		    "Holidays"
		        "Alps": 48
		        "Lake": 31
		"Documents": 9.5
		"System"
		    "Updates": 18
		    "Caches": 27
		    "Logs": 0.1
		""";

	private const string View = "%% @view bars\n";

	private static readonly Mermaid Host = new(new MermaidOptions { Limits = ResourceLimits.Unlimited });

	/// <summary>Draws the treemap in both outputs, which have the same texts, and gives the one in the stylesheet output.</summary>
	private static TreemapBarsPicture Draw(string source, string look = "stm", string background = "#ffffff") =>
		Draw((TreemapDocument)Host.Parse(source)!, source, look, background);

	private static TreemapBarsPicture Draw(TreemapDocument document, string source, string look = "stm", string background = "#ffffff")
	{
		var pictures = new List<TreemapBarsPicture>();
		foreach (var output in new[] { SvgOutput.Stylesheet, SvgOutput.Attributes })
		{
			var picture = new TreemapBarsPicture(Host.RenderSvg(document, new RenderOptions { Look = look, Output = output }), background);
			var problems = picture.Problems(document);
			problems.Should().BeEmpty($"{string.Join('\n', problems)}\n{source}");
			pictures.Add(picture);
		}

		pictures[1].Rows.Select(r => r.Name + r.ValueText + r.ShareText).Should().Equal(pictures[0].Rows.Select(r => r.Name + r.ValueText + r.ShareText));
		return pictures[0];
	}

	private static string Values(int count) => string.Concat(Enumerable.Range(1, count).Select(i => $"  \"Box {i}\": {100 - i}\n"));

	[VerifyTest]
	public void TheLargestPartComesFirstWithWhatItHoldsUnderIt()
	{
		var picture = Draw(View + Disk);

		picture.Rows.Select(r => r.Name).Should().Equal(["Videos", "Films", "Holidays", "Alps", "Lake", "Music", "Albums", "Podcasts", "System", "Caches", "Updates", "Logs", "Documents"]);
		picture.Rows.Where(r => r.IsGroup).Select(r => r.Name).Should().Equal(["Videos", "Holidays", "Music", "System"]);
		picture["Videos"].ValueText.Should().Be("291");
		picture["Videos"].ShareText.Should().Be("67.8%");
		picture["Logs"].ShareText.Should().Be("<0.1%");
		picture["Films"].Texts[0].Left.Should().Be(picture["Holidays"].Texts[0].Left);
		picture["Alps"].Texts[0].Left.Should().BeGreaterThan(picture["Films"].Texts[0].Left);
		picture.FrameTexts.Select(t => t.Lines[0]).Should().Equal(["What fills the disk, in GB"]);
	}

	[VerifyTest]
	[Row("")]
	[Row("---\nanimation: build\n---\n")]
	public void TheViewIsNeverTheDefaultAndTheLookMermaidDrawsTheTreemap(string before)
	{
		var treemap = Mermaid.Default.RenderSvg(before + Disk);
		treemap.Should().Contain("treemapContainer");
		treemap.Should().Be(Mermaid.Default.RenderSvg(before + Disk, new RenderOptions { Look = "mermaid" }));

		var bars = Mermaid.Default.RenderSvg(before + View + Disk);
		bars.Should().Contain("stm-treemap-row");
		bars.Should().NotContain("treemapContainer");
		Mermaid.Default.RenderSvg(before + View + Disk, new RenderOptions { Look = "mermaid" }).Should().Be(treemap);
		Mermaid.Default.RenderSvg($"{before}%% @view bars @look mermaid\n{Disk}").Should().Be(treemap);
	}

	[VerifyTest]
	[Row("%% @view matrix\n", "1:10: warning: '@view' takes bars, and 'matrix' is none.")]
	[Row("%% @view\n", "1:4: warning: '@view' takes bars, and none is given.")]
	[Row("%% @view bars\n%% @view Bars\n", "1:4: warning: '@view' is given again on line 2, and the last one counts.|2:10: warning: '@view' takes bars, and 'Bars' is none.")]
	public void AnotherViewIsAWarningAndDrawsTheTreemap(string before, string warnings)
	{
		Host.TryParse(before + Disk, out var document, out var diagnostics).Should().BeTrue();

		diagnostics.Select(d => d.ToString()).Should().Equal(warnings.Split('|'));
		Host.RenderSvg(NotNull(document)).Should().Be(Host.RenderSvg(Disk));
		Host.Write(document!).Should().StartWith(before.Replace("\n%%", "", StringComparison.Ordinal));
	}

	[VerifyTest]
	public void TheViewIsReadAnywhereAndWrittenOverTheKeyword()
	{
		var source = Disk.Replace("\"Videos\"", "%% @view bars @look calm\n\"Videos\"", StringComparison.Ordinal);
		var written = Host.Write(Host.Parse(source));

		written.Should().StartWith("%% @view bars @look calm\ntreemap-beta\n");
		Draw(source, "calm").Rows.Should().HaveCount(13);
		Host.Write(Host.Parse(written)).Should().Be(written);
	}

	[VerifyTest]
	[Row(8, 8, null)]
	[Row(9, 9, null)]
	[Row(10, 9, "2 more")]
	[Row(40, 9, "32 more")]
	public void TheValuesPastTheEighthJoinIntoOneBarThatSaysHowMany(int count, int bars, string? joined)
	{
		foreach (var (source, over) in new[] { ($"treemap\n\"Shelf\"\n{Values(count)}", 1), ($"treemap\n{Values(count)}", 0) })
		{
			var picture = Draw(View + source);

			picture.Rows.Should().HaveCount(bars + over);
			picture.Rows.Where(r => r.IsStriped).Select(r => r.Name).Should().Equal(joined is null ? [] : [joined]);
			if (joined is not null)
			{
				picture.Rows[^1].ValueText.Should().Be(Enumerable.Range(9, count - 8).Sum(i => 100 - i).ToString("#,0", CultureInfo.InvariantCulture));
				picture.Rows[^1].Bar.Id.Should().BeNull();
			}
		}
	}

	[VerifyTest]
	public void AGroupPastTheEighthKeepsItsBar()
	{
		var picture = Draw(View + "treemap\n" + string.Concat(Enumerable.Range(1, 12).Select(i => $"\"Shelf {i}\"\n  \"Box {i}\": {i}\n")));

		picture.Rows.Count(r => r.IsGroup).Should().Be(12);
		picture.Rows.Should().HaveCount(24);
	}

	[VerifyTest]
	public void AnAnimatedTreemapJoinsNoValue() =>
		Draw($"---\nanimation:\n  steps:\n    - highlight: Box 14\n---\n{View}treemap\n\"Shelf\"\n{Values(14)}").Rows.Should().HaveCount(15);

	[VerifyTest]
	[Row("\"$0,0\"", "$1,000", "$750")]
	[Row("\".2f\"", "1000.00", "750.00")]
	[Row("\".1%\"", "100000.0%", "75000.0%")]
	public void AValueHasTheFormatOfTheSource(string format, string whole, string part)
	{
		var picture = Draw($"---\nconfig:\n  treemap:\n    valueFormat: {format}\n---\n{View}treemap\n\"All\"\n  \"Some\": 750\n  \"Rest\": 250\n");

		picture["All"].ValueText.Should().Be(whole);
		picture["Some"].ValueText.Should().Be(part);
		picture.Rows.Select(r => r.ShareText).Should().Equal(["100%", "75%", "25%"]);
	}

	[VerifyTest]
	public void HiddenValuesLeaveTheShares()
	{
		var picture = Draw($"---\nconfig:\n  treemap:\n    showValues: false\n---\n{View}{Disk}");

		picture.Rows.Where(r => r.ValueText is not null).Should().BeEmpty();
		picture["Films"].ShareText.Should().Be("49.4%");
	}

	[VerifyTest]
	[Row("treemap\n", 0)]
	[Row("treemap\n\"Empty\"\n", 1)]
	[Row("treemap\n\"Shelf\"\n  \"Nothing\": 0\n  \"No number\": .\n", 3)]
	[Row("treemap\n\"\": 5\n\"  \"\n  \"One\": 1\n", 3)]
	[Row("treemap\ntitle Only a title\n", 0)]
	public void ATreemapWithAlmostNothingDraws(string source, int bars) => Draw(View + source).Rows.Should().HaveCount(bars);

	[VerifyTest]
	public void ValuesTooLargeToAddDraw()
	{
		var large = "1" + new string('0', 308);
		var svg = Host.RenderSvg($"{View}treemap\n\"A\": {large}\n\"B\": {large}\n\"C\": {large}0\n");

		svg.Should().NotContain("NaN");
		new TreemapBarsPicture(svg).Rows.Select(r => r.ShareText).Should().Equal([null, null, null]);
	}

	[VerifyTest]
	public void LongNamesWrapAndDeepGroupsKeepRoomForThem()
	{
		var deep = string.Concat(Enumerable.Range(0, 14).Select(i => $"{new string(' ', i)}\"A group at the level {i} with a name of many words\"\n")) + new string(' ', 14) + "\"Donaudampfschifffahrtselektrizitätenhauptbetriebswerkbauunterbeamtengesellschaft\": 5\n";
		var picture = Draw(View + "treemap\n" + deep);

		picture.Rows.Should().HaveCount(15);
		picture.Rows[^1].Texts[0].Lines.Count.Should().BeGreaterThan(2);
	}

	[VerifyTest]
	public void AClassPaintsTheBarAndNotItsTexts()
	{
		const string Source = View + "treemap\n\"Shelf\":::team\n  \"Hot\": 5:::hot\n  \"Cold\": 3\nclassDef hot fill:#f96,color:#fff\nclassDef team stroke:#123456\n";
		var plain = Draw(Source.Replace(":::hot", "", StringComparison.Ordinal));
		var picture = Draw(Source);
		var svg = Host.RenderSvg(Source, new RenderOptions { Output = SvgOutput.Attributes });

		new TreemapBarsPicture(svg)["Hot"].Bar.Fill.Should().Be("#ff9966");
		svg.Should().Contain("stroke=\"#123456\"");
		picture["Hot"].Texts.Select(t => t.Color).Should().Equal(plain["Hot"].Texts.Select(t => t.Color));
	}

	[VerifyTest]
	public void TheFrameHasTheWordsOfTheWholeDiagram()
	{
		var picture = Draw($"{View}%% @subtitle The films take half.\n%% @source The report\n%% @leftout The swap file\n%% @note Sizes: in GB\n{Disk}");

		string.Join('|', picture.FrameTexts.SelectMany(t => t.Lines)).Should().Be("What fills the disk, in GB|The films take half.|Sizes|in GB|Source: The report|Left out: The swap file");
	}

	[VerifyTest]
	public void EveryLookDrawsTheBars()
	{
		foreach (var look in StmLook.All)
		{
			Draw(View + Disk, look.Name, look.Background).Rows.Should().HaveCount(13);
		}
	}

	[VerifyTest]
	public void RandomTreemapsDrawWithoutAFault() =>
		TreemapGenerator.Document.Sample(
			document =>
			{
				document.DiagramAnnotations = [new MermaidAnnotation("view", "bars")];
				_ = Draw(document, string.Join('\n', DocumentDump.Lines(document)));
			},
			iter: 1_000);
}
