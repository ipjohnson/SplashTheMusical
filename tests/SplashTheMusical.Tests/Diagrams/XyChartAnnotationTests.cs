using CsCheck;
using SplashTheMusical.Diagrams.XyChart;

namespace SplashTheMusical.Tests.Diagrams;

/// <summary>The annotations of <c>docs/enhanced-diagrams.md</c> on an XY chart: where each goes, its warnings and the write.</summary>
public class XyChartAnnotationTests
{
	private const string Words = "Its words are @target, @event, @callout, @title, @subtitle, @source, @leftout, @look and @note.";

	/// <summary>A source in the writer's own form, with each word at each of its places.</summary>
	private const string Checkout = """
		%% @subtitle A queue brought the checkout back under its target.
		%% @target 500: Under half a second
		%% @target -2.5: The floor
		%% @event Apr: The fraud check starts
		%% @event "Jul, late": The check moves: to a queue
		%% @note All days are counted.
		xychart-beta horizontal
		  title "Time to check out"
		  %% @note Months of 2027
		  x-axis ["Jan", "Apr", "Jul, late", "max"]
		  %% @note In ms
		  y-axis "ms" 0 --> 900
		  %% @callout max: Every order waited
		  %% @callout last
		  %% @callout "Jul, late"
		  %% @callout "max": The category
		  %% @note Ask @ada first
		  line "Checkout" [420, 610, 840, 380]
		  %% @callout first
		  %% @callout min: The best month
		  bar [1, 2]

		""";

	[VerifyTest]
	[Row("\n")]
	[Row("\r\n")]
	[Row("\r")]
	public void EachAnnotationIsKeptAboveItsStatementThroughAWrite(string newLine)
	{
		var (document, warnings) = Parse(Checkout.ReplaceLineEndings(newLine));

		warnings.Should().BeEmpty();
		document.DiagramAnnotations.Should().HaveCount(6);
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(
			["note=Months of 2027 9:6",
			"note=In ms 11:6",
			"callout=max: Every order waited 13:6|callout=last 14:6|callout=\"Jul, late\" 15:6|callout=\"max\": The category 16:6|note=Ask @ada first 17:6",
			"callout=first 19:6|callout=min: The best month 20:6"]);
		Mermaid.Default.Write(document).Should().Be(Checkout.ReplaceLineEndings("\n"));
	}

	[VerifyTest]
	public void TheWholeChartsWordsBelongToItWhereverTheyStand()
	{
		var (document, warnings) = Parse("""
			---
			title: "%% @target in the front matter"
			---
			%% @event 2: Above the axis and the data
			xychart
			%% @note Above the second keyword line
			xychart
			%% @note Above the title
			title Orders
			%% @target 5: Enough
			%%{init: {"xyChart": {"chartOrientation": "horizontal"}}}%%
			accDescr {
			  two

			  lines
			}
			%% @callout 3
			line [1, 2, 3]
			%% @event 3: Below the data
			""");

		warnings.Should().BeEmpty();
		Text(document.DiagramAnnotations).Should().Be(
			"event=2: Above the axis and the data 4:4|note=Above the second keyword line 6:4|note=Above the title 8:4|target=5: Enough 10:4|event=3: Below the data 19:4");
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(["callout=3 17:4"]);
	}

	[VerifyTest]
	public void TheFirstOfTwoStatementsOnALineTakesTheAnnotation()
	{
		var (document, warnings) = Parse("xychart\n%% @callout max\nline [1, 2] bar [3, 4]; line [5]\n%% @callout min\nbar \"two\nlines\" [1]\n");

		warnings.Should().BeEmpty();
		document.Statements.Select(s => Text(s.Annotations)).Should().Equal(["callout=max 2:4", "", "", "callout=min 4:4"]);
	}

	[VerifyTest]
	[Row("%% @targt 5: x", "3:4: warning: An XY chart has no word '@targt'. Did you mean '@target'? " + Words)]
	[Row("%% @owner Ada", "3:4: warning: An XY chart has no word '@owner'. " + Words)]
	[Row("%% @target", "3:4: warning: '@target' takes a number of the y-axis, a colon and a text, and none is given.")]
	[Row("%% @target fast: Under a second", "3:12: warning: '@target' takes a number of the y-axis, a colon and a text, and 'fast: Under a second' is none.")]
	[Row("%% @target 500 ms: Fast", "3:12: warning: '@target' takes a number of the y-axis, a colon and a text, and '500 ms: Fast' is none.")]
	[Row("%% @target 5e2: Fast", "3:12: warning: '@target' takes a number of the y-axis, a colon and a text, and '5e2: Fast' is none.")]
	[Row("%% @target NaN: Fast", "3:12: warning: '@target' takes a number of the y-axis, a colon and a text, and 'NaN: Fast' is none.")]
	[Row("%% @target 500", "3:12: warning: '@target' takes a number of the y-axis, a colon and a text, and '500' is none.")]
	[Row("%% @target 500:", "3:12: warning: '@target' takes a number of the y-axis, a colon and a text, and '500:' is none.")]
	[Row("%% @event Feb", "3:11: warning: '@event' takes a category or a number of the x-axis, a colon and a text, and 'Feb' is none.")]
	[Row("%% @event : Sale", "3:11: warning: '@event' takes a category or a number of the x-axis, a colon and a text, and ': Sale' is none.")]
	[Row("%% @event \"Feb: Sale", "3:11: warning: '@event' takes a category or a number of the x-axis, a colon and a text, and '\"Feb: Sale' is none.")]
	[Row("%% @event Okt: Sale", "3:11: warning: '@event' names the category 'Okt', which the x-axis does not have. It has Jan, Feb, Week1 and Apr.")]
	[Row("%% @event feb: Sale", "3:11: warning: '@event' names the category 'feb', which the x-axis does not have. It has Jan, Feb, Week1 and Apr.")]
	[Row("%% @event \"Week 1\": Sale", "3:11: warning: '@event' names the category 'Week 1', which the x-axis does not have. It has Jan, Feb, Week1 and Apr.")]
	[Row("%% @event 2: Sale", "3:11: warning: '@event' names the category '2', which the x-axis does not have. It has Jan, Feb, Week1 and Apr.")]
	[Row("%% @callout Okt", "3:13: warning: '@callout' names the category 'Okt', which the x-axis does not have. It has Jan, Feb, Week1 and Apr.")]
	[Row("%% @callout \"max\": Peak", "3:13: warning: '@callout' names the category 'max', which the x-axis does not have. It has Jan, Feb, Week1 and Apr.")]
	[Row("%% @callout Apr: Peak", "3:13: warning: '@callout' names 'Apr', where the line has no value. It has one for each of the first 3 categories.")]
	[Row("%% @callout max:", "3:13: warning: '@callout' takes max, min, first, last, or a category or a number of the x-axis, with a colon and a text or without, and 'max:' is none.")]
	[Row("%% @callout", "3:4: warning: '@callout' takes max, min, first, last, or a category or a number of the x-axis, with a colon and a text or without, and none is given.")]
	public void AProblemIsAWarningAndTheChartDrawsTheSame(string comment, string warning)
	{
		const string Before = "xychart\ny-axis 0 --> 9\n";
		const string After = "\nline [1, 2, 3]\nx-axis [Jan, Feb, Week 1, Apr]\n";

		var (document, warnings) = Parse(Before + comment + After);

		warnings.Should().Equal([warning]);
		document.DiagramAnnotations.Concat(document.Statements.SelectMany(s => s.Annotations)).Count(a => a.Ignored).Should().Be(1);
		Mermaid.Default.RenderSvg(Before + comment + After).Should().Be(Mermaid.Default.RenderSvg(Before + After));
		var written = Mermaid.Default.Write(document);
		written.Should().Contain(comment + "\n");
		Mermaid.Default.Write(Parse(written).Document).Should().Be(written);
	}

	[VerifyTest]
	[Row("%% @callout max\nxychart\nbar [1]\n", "1:4: warning: '@callout' stands above a line or a bar, not above the keyword line.")]
	[Row("xychart\n%% @callout max\ntitle T\nbar [1]\n", "2:4: warning: '@callout' stands above a line or a bar, not above a setting of the diagram.")]
	[Row("xychart\n%% @callout max\nx-axis [a]\nbar [1]\n", "2:4: warning: '@callout' stands above a line or a bar, not above an axis.")]
	[Row("xychart\nbar [1]\n%% @callout max\n", "3:4: warning: '@callout' has no statement under it.")]
	[Row("xychart\nbar [1]\n%% @note Late\n", "3:4: warning: '@note' has no statement under it.")]
	[Row("xychart\n%% @note a %%{ }\nbar [1]\n", "2:10: warning: '@note' holds '%%{', which starts a directive, so a write leaves it out.")]
	public void AMisplacedAnnotationIsAWarning(string source, string warning) => Parse(source).Warnings.Should().Equal([warning]);

	/// <summary>The chart's axis is the one it ends up with, and the values fill it from its first place on.</summary>
	[VerifyTest]
	[Row("line [1, 2, 3]", "1 3", "0 4 Jan")]
	[Row("line [1, 2]\nbar [1, 2, 3, 4]", "1 2.5 4", "4.5")]
	[Row("x-axis \"Day\"\nline [1, 2, 3]", "1 3", "0")]
	[Row("x-axis 2020 --> 2024\nline [1, 2, 3, 4, 5]", "2020 2022.5 2024", "1 2019.9 2025 Jan")]
	[Row("x-axis 10 --> -10\nline [1, 2, 3]", "10 0 -10 +5", "11")]
	[Row("line [1, 2, 3]\nx-axis [Jan, \"Feb: first\", \"10:30\"]", "Jan \"Feb: first\" 10:30", "1 Mar")]
	[Row("x-axis 1 --> 3\nx-axis [Jan, Feb]\nline [1, 2]", "Jan Feb", "1")]
	[Row("x-axis [Jan, Feb]\nx-axis 1 --> 3\nline [1, 2]", "1 2 3", "Jan")]
	[Row("x-axis \"Month\" [Week 1, \"Week 2\"]\nline [1, 2]", "Week1 \"Week1\" \"Week 2\"", "Week2 \"Week 1\"")]
	public void AnEventStandsOnTheAxisTheChartEndsUpWith(string statements, string on, string off)
	{
		foreach (var header in new[] { "xychart", "xychart horizontal" })
		{
			foreach (var place in Places(on))
			{
				Parse($"{header}\n%% @event {place}: Sale\n{statements}\n").Warnings.Should().BeEmpty(place);
			}

			foreach (var place in Places(off))
			{
				Parse($"{header}\n%% @event {place}: Sale\n{statements}\n").Warnings.Should().ContainSingle(place);
			}
		}
	}

	[VerifyTest]
	[Row("", "[1, 2, 3]", "1 2 3 3.0", "1.5", "'@callout' names '1.5', where the line has no value. Its 3 values stand at even steps from 1 to 3.")]
	[Row("bar [1, 2, 3, 4]", "[1, 2]", "1 2", "3", "'@callout' names '3', where the line has no value. Its 2 values stand at even steps from 1 to 2.")]
	[Row("", "[1, 2, 3]", "1", "4", "'@callout' names '4', and the x-axis has the numbers from 1 to 3.")]
	[Row("x-axis 0 --> 1", "[1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11]", "0 0.1 0.3 0.7 1", "0.25", "'@callout' names '0.25', where the line has no value. Its 11 values stand at even steps from 0 to 1.")]
	[Row("x-axis 4 --> 0", "[1, 2, 3]", "4 2 0", "1", "'@callout' names '1', where the line has no value. Its 3 values stand at even steps from 4 to 0.")]
	[Row("x-axis 5 --> 9", "[1]", "5", "7", "'@callout' names '7', where the line has no value. Its one value stands at 5.")]
	[Row("x-axis 5 --> 5", "[1, 2]", "5", "6", "'@callout' names '6', and the x-axis has the numbers from 5 to 5.")]
	[Row("x-axis [a, b]", "[1]", "a", "b", "'@callout' names 'b', where the line has no value. It has one for the first category alone.")]
	[Row("x-axis [a, a, b]", "[1, 2, 3, 4]", "a b", "c", "'@callout' names the category 'c', which the x-axis does not have. It has a, a and b.")]
	public void ACalloutStandsAtAValueOfItsPlot(string other, string values, string on, string off, string warning)
	{
		foreach (var place in Places(on))
		{
			Parse($"xychart\n%% @callout {place}\nline {values}\n{other}\n").Warnings.Should().BeEmpty(place);
		}

		Parse($"xychart\n%% @callout {off}: Why\nline {values}\n{other}\n").Warnings.Should().Equal([$"2:13: warning: {warning}"]);
	}

	[VerifyTest]
	public void APlotKeepsTheEmptyPlacesOfAnEarlierAxis()
	{
		const string Source = "xychart\nx-axis [a, b, c]\n%% @callout {0}\nline [1, 2]\nx-axis 0 --> 10\n";

		Parse(Source.Replace("{0}", "5", StringComparison.Ordinal)).Warnings.Should().BeEmpty();
		Parse(Source.Replace("{0}", "10", StringComparison.Ordinal)).Warnings.Should().Equal(
			["3:13: warning: '@callout' names '10', where the line has no value. Its 2 values stand at even steps from 0 to 5."]);
	}

	[VerifyTest]
	public void AWarningListsTheFirstOfManyCategories()
	{
		var many = string.Join(", ", Enumerable.Range(1, 40).Select(i => $"Week{i}"));
		var longOne = new string('w', 500);

		Parse($"xychart\n%% @event X: y\nx-axis [{many}]\nbar [1]\n").Warnings.Should().Equal(
			["2:11: warning: '@event' names the category 'X', which the x-axis does not have. It has Week1, Week2, Week3, Week4, Week5, Week6, Week7, Week8, Week9, Week10 and 30 more."]);
		Parse($"xychart\n%% @event X: y\nx-axis [{longOne}, b]\nbar [1]\n").Warnings.Should().Equal(
			["2:11: warning: '@event' names the category 'X', which the x-axis does not have. It has 2 of them."]);
		Parse("xychart\n%% @event X: y\n").Warnings.Should().Equal(
			["2:11: warning: '@event' names the category 'X', which the x-axis does not have. It has none."]);
	}

	[VerifyTest]
	public void AValueIsReadIntoItsPlaceAndItsText()
	{
		Read("500: Under: half").Should().Be("500|False|Under: half");
		Read("\"a, b: c\" :  d ").Should().Be("a, b: c|True|d");
		Read("10:30").Should().Be("10:30|False|");
		XyChartAnnotations.Read("Jan", needsText: true).Should().BeNull();
		XyChartAnnotations.Read("\"\": x", needsText: true).Should().BeNull();

		static string Read(string value) => XyChartAnnotations.Read(value, needsText: false) is { } mark ? $"{mark.Place}|{mark.Quoted}|{mark.Text}" : "none";
	}

	[VerifyTest]
	[Row("Callout", "max", "a word with a capital")]
	[Row("callout", "", "an empty value")]
	[Row("callout", " max", "space before the value")]
	[Row("note", "one\ntwo", "a line break")]
	[Row("note", "%%{init: {}}%%", "a directive")]
	[Row("target", "5: Enough", "a word of the whole chart above a plot")]
	public void RefusesAnAnnotationThatReadsAsSomethingElse(string word, string value, string reason)
	{
		var document = new XyChartBuilder().Line(null, 1, 2).Build();
		document.Statements[0].Annotations = [new(word, value)];

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>(reason);
	}

	[VerifyTest]
	[Row("a\n%% comment")]
	[Row("a\n%% @note x\nb")]
	[Row("a %%{init")]
	public void RefusesATitleThatHoldsACommentBesideAnAnnotation(string title)
	{
		var document = new XyChartBuilder().Line(title, 1).Line("}%%", 2).Build();
		document.Statements[1].Annotations = [new("note", "}%%")];

		Action write = () => Mermaid.Default.Write(document);

		write.Should().Throw<ArgumentException>();
	}

	[VerifyTest]
	public void AChartThatDoesNotParseStillReportsItsError()
	{
		Mermaid.Default.TryParse("xychart\n%% @calout max\nline [1]\nbar [\n", out _, out var diagnostics).Should().BeFalse();

		diagnostics.Select(d => d.Severity).Should().Equal([DiagnosticSeverity.Warning, DiagnosticSeverity.Error]);
	}

	[VerifyTest]
	public void CommentsDirectivesAndLineBreaksInAnyOrderKeepEachAnnotationOnItsLineAndReadBack()
	{
		string[] pieces = ["%%", "%%{", "%%{init: {}}%%", "}%%", "%", " @callout max", " @event 2: x", "@note x", " ", ";", "\n", "\n", "\r\n", "\r", "\nbar [1, 2]", " line \"a\nb\" [3]", "\nx-axis [a, b]", "\ny-axis t", "\nxychart", "\naccDescr {\none\n\ntwo }", "\ntitle T\n", "\u2028"];
		var parsed = 0;
		Gen.Int[0, pieces.Length - 1].Select(i => pieces[i]).Array[0, 20].Sample(
			parts =>
			{
				var source = "xychart\n%% @callout first\nline [1, 2]\n" + string.Concat(parts);
				if (!Mermaid.Default.TryParse(source, out var read, out _))
				{
					return;
				}

				_ = Interlocked.Increment(ref parsed);
				var document = (XyChartDocument)read!;
				var lines = source.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n').Split('\n');
				foreach (var annotation in document.DiagramAnnotations.Concat(document.Statements.SelectMany(s => s.Annotations)))
				{
					lines[annotation.Line - 1][(annotation.Column - 1)..].Should().StartWith("@" + annotation.Word, source);
				}

				Values((XyChartDocument)Mermaid.Default.Parse(Mermaid.Default.Write(document))).Should().Equal(Values(document), source);
			},
			iter: 20_000);

		parsed.Should().BeGreaterThan(1_000);
	}

	/// <summary>The annotations of the chart and then of each statement, without their places.</summary>
	private static List<string> Values(XyChartDocument document) =>
		[.. new[] { document.DiagramAnnotations }.Concat(document.Statements.Select(s => s.Annotations)).Select(list => string.Join('|', list.Select(a => $"{a.Word}={a.Value}")))];

	/// <summary>The places of <paramref name="text"/> between its spaces, apart from a space in quotes.</summary>
	private static IEnumerable<string> Places(string text)
	{
		var parts = text.Split('"');
		for (var i = 0; i < parts.Length; i++)
		{
			foreach (var place in i % 2 == 1 ? [$"\"{parts[i]}\""] : parts[i].Split(' ', StringSplitOptions.RemoveEmptyEntries))
			{
				yield return place;
			}
		}
	}

	private static (XyChartDocument Document, List<string> Warnings) Parse(string source)
	{
		if (!Mermaid.Default.TryParse(source, out var document, out var diagnostics))
		{
			Fail(source + string.Join('\n', diagnostics));
		}

		return ((XyChartDocument)document!, diagnostics.Select(d => d.ToString()).ToList());
	}

	private static string Text(IReadOnlyList<MermaidAnnotation> annotations) =>
		string.Join('|', annotations.Select(a => $"{a.Word}={a.Value} {a.Line}:{a.Column}"));
}
