using SplashTheMusical.Benchmarks;
using SplashTheMusical.Benchmarks.Paired;

namespace SplashTheMusical.Tests;

public class BudgetTests
{
	private static readonly HashSet<string> Flowchart = new(StringComparer.Ordinal) { "flowchart" };

	private static readonly ResultRow[] Baseline =
	[
		new("AOT", "flowchart-small", "parse", 33, 1000, 2000),
		new("AOT", "flowchart-small", "render", 33, 5000, 8000),
		new("AOT", "pie-small", "parse", 40, 10, 10),
		new("AOT", "pie-small", "render", 40, 10, 10),
	];

	private const string RenderKey = "AOT flowchart-small render";

	/// <summary>STM's rows within the budget: parse, render and the attribute output.</summary>
	private static ResultRow[] Within(double renderNanoseconds = 4000, long renderBytes = 7000, double attributesNanoseconds = 8000, long attributesBytes = 6000) =>
	[
		new("AOT", "flowchart-small", "parse", 33, 900, 2000),
		new("AOT", "flowchart-small", "render", 33, renderNanoseconds, renderBytes),
		new("AOT", "flowchart-small", "render-attributes", 33, attributesNanoseconds, attributesBytes),
	];

	[VerifyTest]
	public void ExitsZeroWhenEveryRowIsWithinItsBudget()
	{
		var (exit, lines) = Run(Within());

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines[^1].Should().StartWith("3 rows within the budget");
	}

	[VerifyTest]
	public void TheFilesFailARenderOrParseRowOneByteOverAndLeaveTimeToThePairedMeasurement()
	{
		var (exit, lines) = Run([new("AOT", "flowchart-small", "parse", 33, 5000, 2001), .. Within(renderNanoseconds: 50000, renderBytes: 8001)[1..]]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: time judged by the paired measurement alone, 50000.0 ns to Mermaider's 5000.0 ns in the files");
		lines.Should().Contain("AOT flowchart-small render: allocation 8001 B is over Mermaider's 8000 B");
		lines.Should().Contain("AOT flowchart-small parse: allocation 2001 B is over Mermaider's 2000 B");
		lines[^1].Should().StartWith("2 rows over");
	}

	[VerifyTest]
	public void ExitsNonZeroWhenTheRunLacksARowOfAMeasuredType()
	{
		var (exit, lines) = Run([]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small parse: missing from the run");
		lines.Should().Contain("AOT flowchart-small render: missing from the run");
		lines.Should().Contain("AOT flowchart-small render-attributes: missing from the run, or its render row is");
	}

	[VerifyTest]
	public void TheFilesHoldTheAttributeOutputToRendersBytesAndLeaveItsTimeToThePairedMeasurement()
	{
		var (exit, lines) = Run(Within(renderNanoseconds: 4000, attributesNanoseconds: 4000 * Budget.AttributeTimeFactor * 2, attributesBytes: 7001));

		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render-attributes: time judged by the paired measurement alone", StringComparison.Ordinal)).Should().BeTrue();
		lines.Should().Contain("AOT flowchart-small render-attributes: allocation 7001 B is over render's 7000 B");
		Run(Within(renderNanoseconds: 4000, attributesNanoseconds: 4000 * Budget.AttributeTimeFactor * 2, attributesBytes: 7000)).Exit.Should().Be(0);
	}

	[VerifyTest]
	public void TheFilesLeaveAListedTimeRowToThePairedMeasurement()
	{
		ListedRow[] list = [new(RenderKey, "time", 1.5, "#158", "why")];

		var (exit, lines) = Run(Within(renderNanoseconds: 9000), list);

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Any(l => l.StartsWith("AOT flowchart-small render: time judged by the paired measurement alone", StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void PairedTimingJudgesARowThatTheFilesHaveOverMermaidersTime()
	{
		IReadOnlyList<ResultRow>? asked = null;
		var (exit, lines) = Run(Within(renderNanoseconds: 9000), [], rows =>
		{
			asked = rows;
			return Paired(render: 0.95);
		});

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked!.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-small parse", RenderKey, "AOT flowchart-small render-attributes" });
		lines[0].Should().Be("Timing 3 rows in alternating rounds.");
		lines.Should().Contain("AOT flowchart-small render: within Mermaider's time, 0.950 of it, the median of 300 rounds (950.0 ns to 1000.0 ns)");
	}

	[VerifyTest]
	public void PairedTimingFailsARenderRowOverMermaidersTimeAndPassesOneExactlyAtIt()
	{
		var (exit, lines) = Run(Within(), [], _ => Paired(render: 1.01));

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: time is over Mermaider's, 1.010 of it, the median of 300 rounds (1010.0 ns to 1000.0 ns)");
		Run(Within(), [], _ => Paired(render: 1.0)).Exit.Should().Be(0);
	}

	[VerifyTest]
	public void PairedBytesFailOneByteOverWhateverTheTimingGives()
	{
		var (exit, lines) = Run(Within(), [], _ => Paired(render: 0.5, renderBytes: 8001));

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: allocation 8001 B is over Mermaider's 8000 B");
	}

	[VerifyTest]
	public void PairedTimingHoldsTheAttributeOutputToRender()
	{
		Run(Within(), [], _ => Paired(attributes: Budget.AttributeTimeFactor)).Exit.Should().Be(0);
		var (exit, lines) = Run(Within(), [], _ => Paired(attributes: 9.26, attributesBytes: 7001));

		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render-attributes: 9.260 of render's time, over the factor 9.25", StringComparison.Ordinal)).Should().BeTrue();
		lines.Should().Contain("AOT flowchart-small render-attributes: allocation 7001 B is over render's 7000 B");
	}

	[VerifyTest]
	public void HoldsAListedTimeRowToItsRatioAndTheNoise()
	{
		ListedRow[] list = [new(RenderKey, "time", 1.5, "#158", "why")];

		Run(Within(), list, _ => Paired(render: 1.5 * (1 + Budget.Noise))).Exit.Should().Be(0);
		Run(Within(), list, _ => Paired(render: 0.92)).Exit.Should().Be(0);
		var (exit, lines) = Run(Within(), list, _ => Paired(render: 1.66));
		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-small render: time is over its listed ratio 1.500 and the noise of 10%, 1.660 of it", StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void PassesAListedTimeRowThatComesUnderTheBudgetAndSaysToRemoveIt()
	{
		ListedRow[] list = [new(RenderKey, "time", 1.5, "#158", "why")];

		var (exit, lines) = Run(Within(), list, _ => Paired(render: 0.9));

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Any(l => l.StartsWith("AOT flowchart-small render: within Mermaider's time by more than the noise", StringComparison.Ordinal)
			&& l.EndsWith("so remove its time row from docs/benchmarks/over-budget.txt and say so on #158", StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void HoldsAListedBytesRowToItsLimitAndPassesItWithinMermaidersSayingToRemoveIt()
	{
		ListedRow[] list = [new(RenderKey, "bytes", 9000, "#158", "why")];

		Run(Within(), list, _ => Paired(renderBytes: 9000)).Exit.Should().Be(0);
		var (exit, lines) = Run(Within(), list, _ => Paired(renderBytes: 9001));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: allocation 9001 B is over its listed 9000 B");

		(exit, lines) = Run(Within(), list, _ => Paired(renderBytes: 8000));
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Should().Contain("AOT flowchart-small render: allocation 8000 B is within Mermaider's 8000 B, so remove its bytes row from docs/benchmarks/over-budget.txt and say so on #158");

		(exit, lines) = Run(Within(renderBytes: 8000), list);
		exit.Should().Be(0, "the files judge a listed bytes row by the same rule");
		lines.Should().Contain("AOT flowchart-small render: allocation 8000 B is within Mermaider's 8000 B, so remove its bytes row from docs/benchmarks/over-budget.txt and say so on #158");
		Run(Within(renderBytes: 9001), list).Exit.Should().Be(1);
	}

	[VerifyTest]
	public void FailsAListedRowTheBudgetDoesNotHold()
	{
		var (exit, lines) = Run(Within(), [new("AOT pie-small render", "time", 1.5, "#158", "why")]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT pie-small render: listed in docs/benchmarks/over-budget.txt, but the budget holds no such row. Remove its line.");
	}

	[VerifyTest]
	public void FailsARowThePairedTimingLeavesOut()
	{
		var (exit, lines) = Run(Within(), [], _ => Paired()[1..]);

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small parse: the paired measurement gave no row");
	}

	[VerifyTest]
	public void WithoutARunFileMeasuresEveryHeldRowOfTheBaseline()
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], Baseline);
			IReadOnlyList<ResultRow>? asked = null;
			var output = new StringWriter();
			var exit = Budget.Run(baseline, null, Flowchart, ["flowchart-small"], [], output, rows =>
			{
				asked = rows;
				return Paired();
			});

			exit.Should().Be(0, $"{output}");
			asked!.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-small parse", RenderKey, "AOT flowchart-small render-attributes" });
			Throws<ArgumentException>(() => Budget.Run(baseline, null, Flowchart, [], [], output));

			// A run of the JIT job alone holds none of the baseline's AOT rows, and leaves their listed rows alone.
			asked = null;
			exit = Budget.Run(baseline, null, Flowchart, ["flowchart-small"], [new(RenderKey, "time", 1.5, "#158", "why")], output, rows =>
			{
				asked = rows;
				return [];
			}, ["JIT"]);
			exit.Should().Be(0, $"{output}");
			asked!.Should().BeEmpty();
		}
		finally
		{
			File.Delete(baseline);
		}
	}

	[VerifyTest]
	public void ReadsTheLinesOfThePairedProgram()
	{
		PairedRuns.Parse("JIT", "state-medium/render\t300\t1291\t1848.1\t1936.9\t0.95\t53664\t106915")
			.Should().Be(new PairedRow("JIT state-medium render", 300, 1848.1, 1936.9, 0.95, 53664, 106915));
		Throws<FormatException>(() => PairedRuns.Parse("JIT", "state-medium/parse\t300\t1291\t1848.1\t1936.9\t0.95"));
	}

	[VerifyTest]
	public void ReadsTheListAndRefusesALineWithoutAnIssueOrAReason()
	{
		var list = Budget.ReadList(["# comment", "", "JIT\tstate-large\trender\ttime\t1.08\t#158\tLayout is 70% of it."]);
		list.Single().Should().Be(new ListedRow("JIT state-large render", "time", 1.08, "#158", "Layout is 70% of it."));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\t1.08\t#158\t "]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\t1.08\t158\twhy"]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\t1.08\t#\twhy"]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\tspeed\t1.08\t#158\twhy"]));
		Throws<FormatException>(() => Budget.ReadList(["JIT\tstate-large\trender\ttime\tmore\t#158\twhy"]));
		_ = Budget.ReadList();
	}

	[VerifyTest]
	public void TheParameterListLimitsARunToTheParametersItNames()
	{
		BenchmarkSet.Measures(null, "flowchart-small/parse").Should().BeTrue();
		BenchmarkSet.Measures("", "flowchart-small/parse").Should().BeTrue();
		BenchmarkSet.Measures("state-medium/parse,flowchart-small/parse", "flowchart-small/parse").Should().BeTrue();
		BenchmarkSet.Measures("state-medium/parse,flowchart-small/parse", "flowchart-small/render").Should().BeFalse();
		BenchmarkSet.Measures("flowchart-small/parse", "flowchart-small").Should().BeFalse();
	}

	[VerifyTest]
	public void TheCommittedNumbersAreWithinTheMermaiderBaseline()
	{
		var output = new StringWriter();
		var cases = BenchmarkSet.Load().Where(c => StmBenchmarks.Measured.Contains(c.Type)).Select(c => c.Id).ToList();
		var exit = Budget.Run(
			Repository.Resolve("docs/benchmarks/mermaider-baseline.md"),
			Repository.Resolve("docs/benchmarks/stm.md"),
			StmBenchmarks.Measured,
			cases,
			Budget.ReadList(),
			output,
			own: Budget.ReadOwnBudget());

		exit.Should().Be(0, output.ToString());
	}

	[VerifyTest]
	public void TheCommittedOwnBudgetHoldsTheHandDrawnCasesAndTheDreadRowsUnderBothJobs()
	{
		var own = Budget.ReadOwnBudget();
		var keys = own.Lines.Select(l => $"{l.Key} {l.Kind}").ToHashSet();
		var rows = own.Unlike.Keys.Select(id => (Id: id, Stage: "render"))
			.Concat(own.Dread.Select(id => (Id: id, Stage: Budget.DreadStage)))
			.Concat(own.OwnTypes.Select(id => (Id: id, Stage: Budget.OwnTypeStage)));

		VerifyEquivalent(own.Unlike.Keys.ToHashSet(), new HashSet<string> { "class-large", "requirement-small", "state-medium", "swimlanes-medium", "venn-large" });
		VerifyEquivalent(own.Dread.ToHashSet(), new HashSet<string> { "flowchart-small", "flowchart-medium", "flowchart-large" });
		VerifyEquivalent(own.OwnTypes.ToHashSet(), new HashSet<string> { "mockup-small", "mockup-large", "figure-small", "figure-large" });
		VerifyEquivalent(keys, (
			from job in Runs.AllJobs
			from row in rows
			from kind in keys.Contains($"{job} {row.Id} {row.Stage} {Budget.OpenKind}") ? new[] { Budget.OpenKind } : new[] { "bytes", "time" }
			select $"{job} {row.Id} {row.Stage} {kind}").ToHashSet());
	}

	[VerifyTest]
	public void HoldsTheRenderWithLayoutDreadToItsOwnLinesAgainstTheDefaultLayout()
	{
		var (exit, lines, asked) = RunOwn(DreadLines());

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-medium parse", "AOT flowchart-medium render", "AOT flowchart-medium render-attributes", "AOT flowchart-medium render-dread" });
		lines.Should().Contain("AOT flowchart-medium render-dread: allocation 9000 B, its line's 9000 B in docs/benchmarks/own-budget.txt, to 5000 B with the default layout");
		lines.Any(l => l.StartsWith("AOT flowchart-medium render-dread: within its line's ratio 2.000 in docs/benchmarks/own-budget.txt, 2.000 of STM's render with the default layout", StringComparison.Ordinal)).Should().BeTrue();

		(exit, lines, _) = RunOwn(DreadLines(), bytes: 9001, ratio: 2.21);
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-medium render-dread: allocation 9001 B is over its line's 9000 B in docs/benchmarks/own-budget.txt");
		lines.Any(l => l.StartsWith("AOT flowchart-medium render-dread: time is over its line's ratio 2.000 in docs/benchmarks/own-budget.txt and the noise of 10%, 2.210 of STM's render with the default layout", StringComparison.Ordinal)).Should().BeTrue();

		(exit, lines, _) = RunOwn(DreadLines(), bytes: 8999);
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Should().Contain("AOT flowchart-medium render-dread: allocation 8999 B is under its line's 9000 B in docs/benchmarks/own-budget.txt, to 5000 B with the default layout, so the line to set is 8999. CI commits it to main after the merge.");
	}

	[VerifyTest]
	public void FailsARenderWithLayoutDreadWithoutItsLinesAndALineOfACaseTheRuleDoesNotCover()
	{
		var (exit, lines, asked) = RunOwn(DreadLines(bytes: false));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-medium render-dread: the render with layout: dread is held to its own lines, and docs/benchmarks/own-budget.txt has no bytes line for it. Add one with the measured value.");
		asked.Select(r => r.Stage).Should().NotContain(Budget.DreadStage);

		(exit, lines, _) = RunOwn(Dread(new OwnRow("AOT flowchart-medium render-dread", Budget.OpenKind, 0, "why", "#824"), new OwnRow("AOT flowchart-small render-dread", Budget.OpenKind, 0, "why", "#824")));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render-dread: has an open line in docs/benchmarks/own-budget.txt, but it is not the render with layout: dread of a benchmark case of flowchart. Remove its line.");
		lines[^1].Should().StartWith("1 rows over");
	}

	[VerifyTest]
	public void MeasuresAndPrintsARenderWithLayoutDreadWithAnOpenLineWithoutHoldingIt()
	{
		var (exit, lines, asked) = RunOwn(Dread(new OwnRow("AOT flowchart-medium render-dread", Budget.OpenKind, 0, "why", "#824")), ratio: 30, bytes: 5_700_000);

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Contain("AOT flowchart-medium render-dread");
		lines.Any(l => l.StartsWith("AOT flowchart-medium render-dread: open under #824 in docs/benchmarks/own-budget.txt, so not held: allocation 5700000 B to 5000 B with the default layout, 30.000 of STM's render with the default layout", StringComparison.Ordinal)).Should().BeTrue();

		(exit, _, asked) = RunOwn(Dread(new OwnRow("AOT flowchart-medium render-dread", Budget.OpenKind, 0, "why", "#824")), measures: p => p != "flowchart-medium/" + Budget.DreadStage);
		exit.Should().Be(0);
		asked.Select(r => r.Stage).Should().NotContain(Budget.DreadStage);
	}

	[VerifyTest]
	public void HoldsTheRenderOfATypeOfStmsOwnToItsOwnLinesAgainstMermaidersRenderOfTheReference()
	{
		var (exit, lines, asked) = RunOwn(OwnType(new OwnRow(OwnTypeKey, "bytes", 9000, "why"), new OwnRow(OwnTypeKey, "time", 2.0, "why")));

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Contain(OwnTypeKey);
		lines.Should().Contain("AOT mockup-large render-own: allocation 9000 B, its line's 9000 B in docs/benchmarks/own-budget.txt, to 5000 B of Mermaider's render of flowchart-large");
		lines.Any(l => l.StartsWith("AOT mockup-large render-own: within its line's ratio 2.000 in docs/benchmarks/own-budget.txt, 2.000 of Mermaider's render of flowchart-large,", StringComparison.Ordinal)).Should().BeTrue();

		(exit, lines, _) = RunOwn(OwnType(new OwnRow(OwnTypeKey, "bytes", 9000, "why"), new OwnRow(OwnTypeKey, "time", 2.0, "why")), bytes: 9001, ratio: 2.21);
		exit.Should().Be(1);
		lines.Should().Contain("AOT mockup-large render-own: allocation 9001 B is over its line's 9000 B in docs/benchmarks/own-budget.txt");
		lines.Any(l => l.StartsWith("AOT mockup-large render-own: time is over its line's ratio 2.000 in docs/benchmarks/own-budget.txt and the noise of 10%, 2.210 of Mermaider's render of flowchart-large,", StringComparison.Ordinal)).Should().BeTrue();
		Budget.PairedStage(Budget.OwnTypeStage).Should().Be(OwnTypePair.Stage);
	}

	[VerifyTest]
	public void FailsARenderOfATypeOfStmsOwnWithoutItsLinesAndMeasuresOneWithAnOpenLine()
	{
		var (exit, lines, asked) = RunOwn(OwnType(new OwnRow(OwnTypeKey, "time", 2.0, "why")));
		exit.Should().Be(1);
		lines.Should().Contain("AOT mockup-large render-own: the render of a type of STM's own, which Mermaider does not draw, is held to its own lines, and docs/benchmarks/own-budget.txt has no bytes line for it. Add one with the measured value.");
		asked.Select(r => r.Stage).Should().NotContain(Budget.OwnTypeStage);

		(exit, lines, asked) = RunOwn(OwnType(new OwnRow(OwnTypeKey, Budget.OpenKind, 0, "why", "#847")), ratio: 0.8, bytes: 5_000_000);
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Contain(OwnTypeKey);
		lines.Any(l => l.StartsWith("AOT mockup-large render-own: open under #847 in docs/benchmarks/own-budget.txt, so not held: allocation 5000000 B to 5000 B of Mermaider's render of flowchart-large, 0.800 of Mermaider's render of flowchart-large,", StringComparison.Ordinal)).Should().BeTrue();

		(exit, lines, _) = RunOwn(OwnType(new OwnRow(OwnTypeKey, Budget.OpenKind, 0, "why", "#847"), new OwnRow("AOT flowchart-medium render-own", Budget.OpenKind, 0, "why", "#847")));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-medium render-own: has an open line in docs/benchmarks/own-budget.txt, but it is not the render of a benchmark case of a type of STM's own. Remove its line.");
		Budget.ReadOwn(["AOT\tmockup-large\trender-own\topen\t#847\twhy"]).Single().Key.Should().Be(OwnTypeKey);
	}

	[VerifyTest]
	public void MeasuresAndPrintsARowWithAnOpenLineWithoutHoldingIt()
	{
		var open = Own([new OwnRow(OwnKey, Budget.OpenKind, 0, "why", "#623")]);
		var (exit, lines, asked) = RunOwn(open, ratio: 30, bytes: 5_700_000);

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Contain("AOT flowchart-medium render-classic");
		lines.Any(l => l.StartsWith("AOT flowchart-medium render: open under #623 in docs/benchmarks/own-budget.txt, so not held: allocation 5700000 B to 5000 B in the classic look, 30.000 of STM's render in the classic look", StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void TheFilesSayARowWithAnOpenLineIsNotHeld()
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		var run = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], OwnBaseline);
			ResultFile.Write(run, "Run", "", [],
			[
				new("AOT", "flowchart-medium", "parse", 50, 900, 2000),
				new("AOT", "flowchart-medium", "render", 50, 90000, 90000),
				new("AOT", "flowchart-medium", "render-attributes", 50, 90000, 80000),
			]);
			var output = new StringWriter();
			var exit = Budget.Run(baseline, run, Flowchart, ["flowchart-medium"], [], output, own: Own([new OwnRow(OwnKey, Budget.OpenKind, 0, "why", "#623")]));

			exit.Should().Be(0, $"{output}");
			output.ToString().Should().Contain("AOT flowchart-medium render: open under #623 in docs/benchmarks/own-budget.txt, so not held");
		}
		finally
		{
			File.Delete(baseline);
			File.Delete(run);
		}
	}

	[VerifyTest]
	public void FailsAnOpenLineOfARowTheRuleDoesNotCover()
	{
		var (exit, lines, _) = RunOwn(OwnLinesWith(new OwnRow("AOT flowchart-small render", Budget.OpenKind, 0, "why", "#623")));

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: has an open line in docs/benchmarks/own-budget.txt, but it is not the render of a benchmark case Mermaider draws unlike STM, so Mermaider's row holds it. Remove its line.");
	}

	[VerifyTest]
	public void HoldsTheRenderOfACaseMermaiderDrawsUnlikeToItsOwnLinesAndNotToMermaiders()
	{
		var (exit, lines, asked) = RunOwn(OwnLines());

		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-medium parse", "AOT flowchart-medium render-attributes", "AOT flowchart-medium render-classic" });
		lines.Should().Contain("AOT flowchart-medium render: allocation 9000 B, its line's 9000 B in docs/benchmarks/own-budget.txt, to 5000 B in the classic look");
		lines.Any(l => l.StartsWith("AOT flowchart-medium render: within its line's ratio 2.000 in docs/benchmarks/own-budget.txt, 2.000 of STM's render in the classic look", StringComparison.Ordinal)).Should().BeTrue();
		lines[^1].Should().StartWith("3 rows within the budget");
	}

	[VerifyTest]
	public void FailsAnOwnBytesLineOneByteOverAndPassesOneByteUnderWithTheLineToSet()
	{
		var (exit, lines, _) = RunOwn(OwnLines(), bytes: 9001);
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-medium render: allocation 9001 B is over its line's 9000 B in docs/benchmarks/own-budget.txt");
		lines[^1].Should().StartWith("1 rows over");

		(exit, lines, _) = RunOwn(OwnLines(), bytes: 8999);
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Should().Contain("AOT flowchart-medium render: allocation 8999 B is under its line's 9000 B in docs/benchmarks/own-budget.txt, to 5000 B in the classic look, so the line to set is 8999. CI commits it to main after the merge.");
		lines[^1].Should().StartWith("3 rows within the budget");
	}

	[VerifyTest]
	public void HoldsAnOwnTimeLineToItsRatioAndTheNoiseAndPassesOneUnderWithTheLineToSet()
	{
		RunOwn(OwnLines(), ratio: 2.0 * (1 + Budget.Noise)).Exit.Should().Be(0);
		RunOwn(OwnLines(), ratio: 1.82).Exit.Should().Be(0);

		var (exit, lines, _) = RunOwn(OwnLines(), ratio: 2.21);
		exit.Should().Be(1);
		lines.Any(l => l.StartsWith("AOT flowchart-medium render: time is over its line's ratio 2.000 in docs/benchmarks/own-budget.txt and the noise of 10%, 2.210 of", StringComparison.Ordinal)).Should().BeTrue();

		(exit, lines, _) = RunOwn(OwnLines(), ratio: 1.8);
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		lines.Any(l => l.StartsWith("AOT flowchart-medium render: time is under its line's ratio 2.000 in docs/benchmarks/own-budget.txt by more than the noise, 1.800 of", StringComparison.Ordinal)
			&& l.EndsWith("so the line to set is 1.800", StringComparison.Ordinal)).Should().BeTrue();
	}

	[VerifyTest]
	public void TheWriterSetsOnlyTheBytesLinesOfItsJobsToTheMeasuredBytes()
	{
		string[] file =
		[
			"# header",
			"",
			"JIT\tstate-medium\trender\tbytes\t137048\tlook handDrawn.",
			"JIT\tstate-medium\trender\ttime\t10.629\tlook handDrawn.",
			"JIT\tswimlanes-medium\trender\topen\t#623\tlook handDrawn.",
			"AOT\tstate-medium\trender\tbytes\t137200\tlook handDrawn.",
			"AOT\tstate-medium\trender\ttime\t11.885\tlook handDrawn.",
		];
		IReadOnlyList<ResultRow> asked = [];
		var output = new StringWriter();

		var written = Budget.WriteOwnBytes(file, ["JIT"], rows =>
		{
			asked = rows;
			return [.. rows.Select(r => new PairedRow(r.Key, 0, 0, 0, 0, 136000, 52200))];
		}, output);

		asked.Should().Equal(new[] { new ResultRow("JIT", "state-medium", Budget.OwnStage, 0, 0, 0) });
		SequenceAssert.Equal(written, [.. file[..2], "JIT\tstate-medium\trender\tbytes\t136000\tlook handDrawn.", .. file[3..]]);

		string[] dread = ["JIT\tflowchart-small\trender-dread\tbytes\t95000\tlayout: dread", "JIT\tflowchart-small\trender-dread\ttime\t1.02\tlayout: dread"];
		written = Budget.WriteOwnBytes(dread, ["JIT"], rows =>
		{
			asked = rows;
			return [.. rows.Select(r => new PairedRow(r.Key, 0, 0, 0, 0, 94888, 94968))];
		}, TextWriter.Null);
		asked.Should().Equal(new[] { new ResultRow("JIT", "flowchart-small", Budget.DreadStage, 0, 0, 0) });
		SequenceAssert.Equal(written, ["JIT\tflowchart-small\trender-dread\tbytes\t94888\tlayout: dread", dread[1]]);
		output.ToString().Should().Contain("JIT state-medium render: bytes line 137048 B, measured 136000 B");

		written = Budget.WriteOwnBytes(file, ["JIT", "AOT"], rows => [.. rows.Select(r => new PairedRow(r.Key, 0, 0, 0, 0, r.Job == "AOT" ? 137100 : 137048, 0))], TextWriter.Null);
		SequenceAssert.Equal(written, [.. file[..5], "AOT\tstate-medium\trender\tbytes\t137100\tlook handDrawn.", file[6]]);
	}

	[VerifyTest]
	public void CiCommitsTheWritersLinesToMain()
	{
		var ci = File.ReadAllText(Repository.Resolve(".github/workflows/ci.yml"));

		ci.Should().Contain("cp .artifacts/own-budget/own-budget.txt \"$file\"");
		ci.Should().Contain("git push origin HEAD:refs/heads/main");
		ci.Should().Contain("budget --bytes-only --write-own --jobs JIT,AOT");
	}

	[VerifyTest]
	public void TheWriterRefusesABudgetItCannotReadAndARowTheMeasurementLeavesOut()
	{
		Throws<FormatException>(() => Budget.WriteOwnBytes(["JIT\tstate-medium\trender\tbytes\tmany\twhy"], ["JIT"], rows => [], TextWriter.Null));
		Throws<InvalidOperationException>(() => Budget.WriteOwnBytes(["JIT\tstate-medium\trender\tbytes\t9000\twhy"], ["JIT"], rows => [], TextWriter.Null));
	}

	[VerifyTest]
	public void TheWriterKeepsTheCommittedBudgetAsItIsWhenEveryRowAllocatesItsLine()
	{
		var file = File.ReadAllLines(Repository.Resolve(Budget.OwnPath));
		var bytes = Budget.ReadOwn(file).Where(l => l.Kind == "bytes").ToDictionary(l => l.Key, l => (long)l.Limit, StringComparer.Ordinal);

		var written = Budget.WriteOwnBytes(file, Runs.AllJobs, rows =>
			[.. rows.Select(r => new PairedRow(r.Key, 0, 0, 0, 0, bytes[(r with { Stage = r.Stage == Budget.OwnStage ? "render" : r.Stage }).Key], 0))], TextWriter.Null);

		SequenceAssert.Equal(written, file);
	}

	[VerifyTest]
	public void FailsACaseMermaiderDrawsUnlikeWithoutItsLines()
	{
		var (exit, lines, asked) = RunOwn(OwnLines(time: false));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-medium render: Mermaider draws it unlike STM (look handDrawn), and docs/benchmarks/own-budget.txt has no time line for it. Add one with the measured value.");
		asked.Select(r => r.Stage).Should().NotContain(Budget.OwnStage);

		(exit, lines, _) = RunOwn(OwnLines(bytes: false, time: false));
		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-medium render: Mermaider draws it unlike STM (look handDrawn), and docs/benchmarks/own-budget.txt has no bytes line for it. Add one with the measured value.");
		lines[^1].Should().StartWith("2 rows over");
	}

	[VerifyTest]
	public void FailsAnOwnLineOfARowTheRuleDoesNotCover()
	{
		var (exit, lines, _) = RunOwn(OwnLinesWith(new OwnRow("AOT flowchart-small render", "bytes", 7000, "why"), new OwnRow("ARM flowchart-medium render", "time", 2, "why")));

		exit.Should().Be(1);
		lines.Should().Contain("AOT flowchart-small render: has a bytes line in docs/benchmarks/own-budget.txt, but it is not the render of a benchmark case Mermaider draws unlike STM, so Mermaider's row holds it. Remove its line.");
		lines.Should().Contain("ARM flowchart-medium render: has a time line in docs/benchmarks/own-budget.txt, but it is not the render of a benchmark case Mermaider draws unlike STM, so Mermaider's row holds it. Remove its line.");
	}

	[VerifyTest]
	public void AJobOrParameterTheRunLeavesOutLeavesItsOwnLinesAlone()
	{
		var (exit, lines, asked) = RunOwn(OwnLines(bytes: false), bytes: 1, jobs: ["JIT"]);
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Should().BeEmpty();

		(exit, lines, asked) = RunOwn(OwnLines(), bytes: 1, measures: p => p != "flowchart-medium/render");
		exit.Should().Be(0, $"{string.Join('\n', lines)}");
		asked.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-medium parse", "AOT flowchart-medium render-attributes" });

		(exit, _, asked) = RunOwn(OwnLines(), measures: p => p == "flowchart-medium/render");
		exit.Should().Be(0);
		asked.Select(r => r.Key).Should().Equal(new[] { "AOT flowchart-medium render-classic" });
	}

	[VerifyTest]
	public void TheFilesLeaveOwnLinesToThePairedMeasurementButStillNeedThem()
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		var run = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], OwnBaseline);
			ResultFile.Write(run, "Run", "", [],
			[
				new("AOT", "flowchart-medium", "parse", 50, 900, 2000),
				new("AOT", "flowchart-medium", "render", 50, 90000, 90000),
				new("AOT", "flowchart-medium", "render-attributes", 50, 90000, 80000),
			]);
			var output = new StringWriter();
			var exit = Budget.Run(baseline, run, Flowchart, ["flowchart-medium"], [], output, own: OwnLines());

			exit.Should().Be(0, $"{output}");
			output.ToString().Should().Contain("AOT flowchart-medium render: look handDrawn, so judged by the paired measurement alone against its lines of docs/benchmarks/own-budget.txt, 9000 B and 2.000 of the classic look's time");

			output = new StringWriter();
			Budget.Run(baseline, run, Flowchart, ["flowchart-medium"], [], output, own: OwnLines(bytes: false)).Should().Be(1);
		}
		finally
		{
			File.Delete(baseline);
			File.Delete(run);
		}
	}

	[VerifyTest]
	[Row("class-large")]
	[Row("requirement-small")]
	[Row("state-medium")]
	[Row("swimlanes-medium")]
	[Row("venn-large")]
	public void TheClassicLookReferenceDrawsTheSourceAsItsClassicLookTextWould(string id)
	{
		var source = BenchmarkSet.Find(id).Source;
		var classicText = source.Replace("look: handDrawn", "look: classic", StringComparison.Ordinal);
		NotNull(Mermaid.Default.TryParse(source, out var document, out _) ? document : null);

		Mermaid.Default.ResolveStyles(document!).Config.Look.Should().Be("handDrawn");
		ClassicLook.Mermaid.ResolveStyles(document!).Config.Look.Should().Be("classic");
		ClassicLook.Mermaid.ResolveStyles(document!).Config.SecurityLevel.Should().Be(Mermaid.Default.ResolveStyles(document!).Config.SecurityLevel);
		classicText.Should().NotBe(source);
		ClassicLook.Mermaid.RenderSvg(source).Should().Be(Mermaid.Default.RenderSvg(classicText));
		ClassicLook.Stage.Should().Be(Budget.OwnStage);
	}

	[VerifyTest]
	public void ReadsTheOwnBudgetAndRefusesALineItCannotHold()
	{
		var own = Budget.ReadOwn(["# comment", "", "JIT\tstate-medium\trender\tbytes\t53648\tlook handDrawn.", "JIT\tstate-medium\trender\ttime\t1.02\tlook handDrawn."]);
		own.Should().Equal(new[]
		{
			new OwnRow("JIT state-medium render", "bytes", 53648, "look handDrawn."),
			new OwnRow("JIT state-medium render", "time", 1.02, "look handDrawn."),
		});
		Budget.ReadOwn(["JIT\tflowchart-small\trender-dread\ttime\t1.02\tlayout: dread", "JIT\tflowchart-medium\trender-dread\topen\t#824\tlayout: dread"]).Should().Equal(new[]
		{
			new OwnRow("JIT flowchart-small render-dread", "time", 1.02, "layout: dread"),
			new OwnRow("JIT flowchart-medium render-dread", Budget.OpenKind, 0, "layout: dread", "#824"),
		});
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tstate-medium\tparse\tbytes\t2928\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tflowchart-small\trender-sugiyama\ttime\t1.02\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tstate-medium\trender\tbytes\t53648.5\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tstate-medium\trender\ttime\t0\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tstate-medium\trender\ttime\t1.02\t "]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tstate-medium\trender\ttime\t1.02\t#614\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tstate-medium\trender\ttime\t1.02\twhy", "JIT\tstate-medium\trender\ttime\t1.1\twhy"]));
		_ = Budget.ReadOwn();
	}

	[VerifyTest]
	public void ReadsAnOpenLineAndRefusesOneWithoutAnIssueOrBesideAnotherLine()
	{
		Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t#623\tlook handDrawn."]).Should().Equal(new[]
		{
			new OwnRow("JIT swimlanes-medium render", Budget.OpenKind, 0, "look handDrawn.", "#623"),
		});
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t623\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t#\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t#623\t "]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\tparse\topen\t#623\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t#623\twhy", "JIT\tswimlanes-medium\trender\tbytes\t9000\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\ttime\t2\twhy", "JIT\tswimlanes-medium\trender\topen\t#623\twhy"]));
		Throws<FormatException>(() => Budget.ReadOwn(["JIT\tswimlanes-medium\trender\topen\t#623\twhy", "JIT\tswimlanes-medium\trender\topen\t#624\twhy"]));
	}

	private const string OwnKey = "AOT flowchart-medium render";

	/// <summary>A baseline with a Mermaider render row of the unlike case that STM's render is far over, which must not be held.</summary>
	private static readonly ResultRow[] OwnBaseline =
	[
		new("AOT", "flowchart-medium", "parse", 50, 1000, 2000),
		new("AOT", "flowchart-medium", "render", 50, 10, 10),
	];

	/// <summary>flowchart-medium as a case Mermaider draws unlike STM, with a bytes line of 9,000 B and a time line of 2.</summary>
	private static OwnBudget OwnLines(bool bytes = true, bool time = true) => Own(
		[.. bytes ? new[] { new OwnRow(OwnKey, "bytes", 9000, "why") } : [], .. time ? new[] { new OwnRow(OwnKey, "time", 2.0, "why") } : []]);

	/// <summary><see cref="OwnLines(bool, bool)"/> with more lines.</summary>
	private static OwnBudget OwnLinesWith(params OwnRow[] lines) => Own([.. OwnLines().Lines, .. lines]);

	/// <summary>flowchart-medium as a case whose render with layout: dread is held, with a bytes line of 9,000 B and a time line of 2.</summary>
	private static OwnBudget DreadLines(bool bytes = true, bool time = true) => Dread(
		[.. bytes ? new[] { new OwnRow("AOT flowchart-medium render-dread", "bytes", 9000, "why") } : [], .. time ? new[] { new OwnRow("AOT flowchart-medium render-dread", "time", 2.0, "why") } : []]);

	private static OwnBudget Dread(params OwnRow[] lines) =>
		new(lines, new Dictionary<string, string>(StringComparer.Ordinal)) { Dread = ["flowchart-medium"] };

	private const string OwnTypeKey = "AOT mockup-large render-own";

	/// <summary>mockup-large as a case of a type of STM's own, with <paramref name="lines"/>.</summary>
	private static OwnBudget OwnType(params OwnRow[] lines) =>
		new(lines, new Dictionary<string, string>(StringComparer.Ordinal)) { OwnTypes = ["mockup-large"] };

	private static OwnBudget Own(OwnRow[] lines) =>
		new(lines, new Dictionary<string, string>(StringComparer.Ordinal) { ["flowchart-medium"] = "look handDrawn" });

	/// <summary>
	/// Runs the budget on <see cref="OwnBaseline"/> without a run file. The paired measurement gives the render-classic and
	/// render-dread rows the ratio and bytes, against 5,000 B in the classic look, and every other row half Mermaider's time within its bytes.
	/// </summary>
	private static (int Exit, string[] Lines, IReadOnlyList<ResultRow> Asked) RunOwn(OwnBudget own, double ratio = 2.0, long bytes = 9000, IReadOnlyCollection<string>? jobs = null, Func<string, bool>? measures = null)
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], OwnBaseline);
			IReadOnlyList<ResultRow> asked = [];
			var output = new StringWriter();
			var exit = Budget.Run(baseline, null, Flowchart, ["flowchart-medium"], [], output, rows =>
			{
				asked = rows;
				return [.. rows.Select(r => r.Stage is Budget.OwnStage or Budget.DreadStage or Budget.OwnTypeStage
					? new PairedRow(r.Key, 300, ratio * 1000, 1000, ratio, bytes, 5000)
					: new PairedRow(r.Key, 300, 500, 1000, 0.5, 1000, 2000))];
			}, jobs, own, measures);
			return (exit, output.ToString().Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries), asked);
		}
		finally
		{
			File.Delete(baseline);
		}
	}

	/// <summary>The paired program's rows of the three held rows, with Mermaider at 1,000 ns and the baseline's bytes.</summary>
	private static PairedRow[] Paired(double parse = 0.5, double render = 0.5, long renderBytes = 7000, double attributes = 2, long attributesBytes = 6000) =>
	[
		new("AOT flowchart-small parse", 300, parse * 1000, 1000, parse, 2000, 2000),
		new(RenderKey, 300, render * 1000, 1000, render, renderBytes, 8000),
		new("AOT flowchart-small render-attributes", 300, attributes * 1000, 1000, attributes, attributesBytes, 7000),
	];

	private static (int Exit, string[] Lines) Run(ResultRow[] stm, IReadOnlyList<ListedRow>? list = null, Pair? pair = null)
	{
		var baseline = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".md");
		var run = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"), "the run");
		try
		{
			ResultFile.Write(baseline, "Baseline", "", [], Baseline);
			ResultFile.Write(run, "Run", "", [], stm);
			var output = new StringWriter();
			var exit = Budget.Run(baseline, run, Flowchart, ["flowchart-small"], list ?? [], output, pair);
			return (exit, output.ToString().Replace(run, "the run", StringComparison.Ordinal).Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
		}
		finally
		{
			File.Delete(baseline);
			Directory.Delete(Path.GetDirectoryName(run)!, true);
		}
	}
}
