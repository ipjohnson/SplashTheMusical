using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Icons;
using SplashTheMusical.Tests.Generation;
using SplashTheMusical.Text;

namespace SplashTheMusical.Tests.Figure;

/// <summary>
/// The <c>table:</c> of a figure with a path: what a read keeps, each problem, and where <see cref="FigureTablePlacer"/>
/// puts it. <see cref="FigureTracksTests"/> has the table of tracks.
/// </summary>
public class FigureTableTests
{
	// Lines 1 to 4. The cases put their lines after it, from line 5 on.
	private const string Start = "figure A lost key\npath:\n  reported: The tenant says so.\n  handed over [end]\n";

	private const string LongCell = "a cell that says much more than the others do, so that it goes on in a second line and then in a third one under the picture";

	private const string Sides = "left:\n  p: P.\n  reported -> p: on\nright:\n  x: X.\n  reported -> x: on\nnotes:\n  One: A note.\n";

	public static IEnumerable<(string Name, string Source, int Columns)> Tables()
	{
		yield return ("garden-plot", FigureCorpusTests.Source("garden-plot"), 3);
		foreach (var (name, head) in new[] { ("down", Start), ("right", Start + "direction: right\n"), ("sides", Start + Sides), ("a wide row", Start + "row: Before\n  r1: 1.\n  r2: 2.\n  r3: 3.\n  r4: 4.\n") })
		{
			yield return (name + ", one column", head + "table:\n  It takes: a day\n", 1);
			yield return (name + ", a long cell", head + $"table: The heading\n  Short: 1 | 2 | 3\n  Long: {LongCell} | b | {LongCell}\n", 3);
			yield return (name + ", a long word", head + "table:\n  Verwaltungsvorschriftenprüfungsamt: Donaudampfschifffahrtsgesellschaft | " + new string('m', 90) + "\n", 2);
			yield return (name + ", seven columns", head + $"table: {LongCell}\n  {LongCell}: 1 | 2 | {LongCell} | 4 | 5 | 6 | 7\n", 7);
		}
	}

	[VerifyTest]
	public void AReadKeepsTheRowsWhereverTheTableStands()
	{
		const string Table = "table: In words\n  Size: **Small** | `a | b`\n  It takes: 1 day | 2|3\n";
		foreach (var source in new[] { Start + Table, "figure A lost key\n" + Table + Start["figure A lost key\n".Length..] })
		{
			var (document, problems) = FigureReaderTests.Parse(source);

			problems.Should().BeEmpty($"{string.Join('\n', problems)}");
			var table = NotNull(NotNull(document).Table);
			table.Heading.Should().Be("In words");
			table.Rows.Select(row => row.Heading).Should().Equal(["Size", "It takes"]);
			table.Rows[0].Cells.Should().Equal(["**Small**", "`a | b`"]);
			table.Rows[1].Cells.Should().Equal(["1 day", "2|3"]);
			RoundTripPropertyTests.AssertRoundTrips(document!);
		}
	}

	[VerifyTest]
	[Row("table:\n  A: 1 | 2 | 3\n  B: 1 | 2", "7:3: error TableCells: The row 'B' has 2 cells, and the first row, on line 6, has 3. Write as many in every row, with ' | ' between them.")]
	[Row("table:\n  A: 1 | 2\n  B: 1\n  C: 1 | 2 | 3", "7:3: error TableCells: The row 'B' has 1 cell, and the first row, on line 6, has 2. Write as many in every row, with ' | ' between them.|8:3: error TableCells: The row 'C' has 3 cells, and the first row, on line 6, has 2. Write as many in every row, with ' | ' between them.")]
	[Row("table:\n  A: 1 |\n  B: 1 | 2", "6:3: error InvalidLine: Cell 2 of the row 'A' is empty. Write what holds there, such as 'none'.")]
	[Row("table:\n  1 | 2", "6:3: error InvalidLine: A row of the table starts with what it compares: 'It takes: 1 day | 2 days'.")]
	[Row("table: In words", "5:1: error InvalidLine: 'table:' has no row. Write each on an indented line, 'Heading: cell | cell', with as many cells in each, or leave the line out.")]
	[Row("table:\n  A: 1\ntable:\n  B: 1", "7:1: error DuplicateLine: A figure has one 'table:', and it is on line 5. Write both as one.")]
	[Row("table:\n  A: 1\nstages:\n  a\ntrack One: 1.\n  a", "7:1: error TwoArrangements: 'stages' and the 'path' of line 2 belong to two arrangements, and a figure has one: 'path:' with 'row:', 'left:' and 'right:', 'questions:' with 'outcomes:' and 'trace', 'stages:' with 'track', 'time' with 'lane', 'strip', 'panels:', 'count' and 'callout', 'map:' with 'route' and 'blocks:', or 'nest' with 'blocks:'. A 'table:' goes with the first and the third. Write two figures.")]
	public void AnErrorSaysWhatToWrite(string lines, string expected)
	{
		var (document, problems) = FigureReaderTests.Parse(Start + lines + "\n");

		document.Should().BeNull();
		string.Join('|', problems.Where(problem => problem.Contains(" error ", StringComparison.Ordinal))).Should().Be(expected);
	}

	/// <summary>The rows of the outcomes are the table of questions, whichever of the lines comes first.</summary>
	[VerifyTest]
	[Row(true, "2:1", 4)]
	[Row(false, "9:1", 2)]
	public void AFigureOfQuestionsHasNoTable(bool first, string at, int line)
	{
		const string Table = "table:\n  A: 1 | 2\n";
		const string Questions = "outcomes:\n  x: X.\n  y: Y.\nquestions:\n  Is it?\n    Yes -> x\n    No -> y\n";

		FigureReaderTests.Parse("figure\n" + (first ? Table + Questions : Questions + Table)).Problems.Should().Equal(
			[$"{at}: error TwoArrangements: 'table:' stands under a 'path:' or under tracks, and the 'outcomes' of line {line} makes this a figure of questions, whose table is the rows of its outcomes. Write 'Heading: text' under each outcome."]);
	}

	[VerifyTest]
	public void ATableAloneIsNoFigure() =>
		Single(FigureReaderTests.Parse("figure\ntable:\n  A: 1 | 2\n").Problems).Should().StartWith("1:1: error NoArrangement: The figure has no 'path:', no 'questions:', no 'stages:', no 'lane', no 'map:' and no 'nest'.");

	[VerifyTest]
	[RowSource(nameof(Tables))]
	public void TheTableStandsUnderThePictureInColumnsOfOneWidth(string name, string source, int columns)
	{
		var layout = Layout(source);
		var (places, table) = (layout.Places, NotNull(layout.Document.Table));
		var problems = FigureLayoutCheck.Problems(layout);
		problems.Should().BeEmpty($"{name}: {string.Join('\n', problems)}");

		var cells = places.Labels.Where(label => label.Text.Kind == FigureTextKind.Cell).ToList();
		cells.Should().HaveCount(columns * table.Rows.Count, name);
		var starts = cells.Select(cell => cell.X).Distinct().Order().ToList();
		starts.Should().HaveCount(columns, name);
		var steps = starts.Zip(starts.Skip(1), (a, b) => b - a).Distinct().ToList();
		steps.Count.Should().BeLessThanOrEqualTo(1, $"{name}: the columns have one width");

		// Each text ends before the next column, and the last one before the picture does.
		for (var i = 0; i < cells.Count; i++)
		{
			var column = i % columns;
			cells[i].X.Should().Be(starts[column], $"{name}: cell {i} stands in its column");
			cells[i].Box.Right.Should().BeLessThanOrEqualTo(column + 1 < columns ? starts[column + 1] - 24 : places.Width, $"{name}: cell {i}");
		}

		places.Labels.Where(label => label.Text.Kind == FigureTextKind.Stage).All(heading => heading.Box.Right <= starts[0] - 24).Should().BeTrue(name);
		places.Rules.Should().HaveCount(table.Rows.Count, name);
		places.Rules[0].Points[0].Y.Should().BeGreaterThan(places.Path.Concat(places.Left).Concat(places.Right).Max(block => block.Box.Bottom), $"{name}: the table is under the picture");
	}

	[VerifyTest]
	public void ALongCellIsWrappedAndTheNextRowStandsUnderIt()
	{
		var places = Layout(Start + $"table:\n  A: {LongCell} | b\n  B: c | d\n").Places;
		var cells = places.Labels.Where(label => label.Text.Kind == FigureTextKind.Cell).ToList();

		cells[0].Text.Lines.Count.Should().BeGreaterThan(1);
		FigureLayoutCheck.Text(cells[0].Text).Should().Be(LongCell);
		cells[1].Y.Should().Be(cells[0].Y);
		places.Rules[1].Points[0].Y.Should().BeGreaterThan(cells[0].Box.Bottom);
		cells[2].Y.Should().BeGreaterThan(places.Rules[1].Points[0].Y);
	}

	/// <summary>A figure is as wide as its table needs, and a path that is narrower stands in the middle over it.</summary>
	[VerifyTest]
	public void ATableWiderThanThePathWidensTheFigure()
	{
		var bare = Layout(Start).Places;
		var places = Layout(Start + $"table:\n  A: {LongCell} | {LongCell} | {LongCell}\n").Places;

		places.Width.Should().BeGreaterThan(bare.Width);
		Math.Abs(places.Path[0].Box.MiddleX - (places.Width / 2)).Should().BeLessThanOrEqualTo(4);
		places.Path[0].Box.Width.Should().Be(bare.Path[0].Box.Width);
		Layout(Start + "table:\n  A: 1\n").Places.Width.Should().Be(bare.Width, "a small table takes no more room than the path");
	}

	/// <summary>The notes that would have room under the shorter side stand under the table.</summary>
	[VerifyTest]
	public void TheNotesStandUnderTheTable()
	{
		var source = FigureCorpusTests.Source("pull-request");
		Layout(source).Panel.HasValue.Should().BeTrue();

		var layout = Layout(source.TrimEnd() + "\ntable:\n  A: last cell\n");
		var cell = Single(layout.Places.Labels, label => label.Text.Kind == FigureTextKind.Cell);

		layout.Panel.HasValue.Should().BeFalse();
		Single(layout.Frame.TextBoxes().Where(text => text.Text.StartsWith("A push to the branch", StringComparison.Ordinal)).ToList()).Y.Should().BeGreaterThan(layout.Top + cell.Box.Bottom);
	}

	private static FigureLayout Layout(string source)
	{
		var document = (FigureDocument)Mermaid.Default.Parse(source);
		return FigureLayoutStep.Run(
			document,
			new DiagramRenderContext(MermaidConfig.Resolve(null, document, document.DiagramType), "mermaid", TextMeasurer.Default, IconRegistry.Default, [], ResourceLimits.Unlimited));
	}
}
