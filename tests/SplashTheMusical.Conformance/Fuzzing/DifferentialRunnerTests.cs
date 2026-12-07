using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class DifferentialRunnerTests
{
	private const string Seed = "flowchart LR\n    A --> B\n    B --> C\n    C --> D\n    D --> E\n    E --> F\n";

	[Test]
	public void FindsAndMinimizesASourceTheTwoSidesReadDifferently()
	{
		var stm = new StmFactsProvider();
		// An oracle whose rule for thick arrows is broken: it reads ==> as -->.
		var runner = new DifferentialRunner(source => stm.Facts(source.Replace("==>", "-->", StringComparison.Ordinal)), stm.Facts) { MaxFinds = 1 };

		var run = runner.Run("flowchart", [Seed], null, seed: 1, maxSources: 2000, TimeSpan.FromMinutes(5));

		run.Finds.Should().HaveCount(1);
		var find = run.Finds[0];
		find.Minimized.Should().Contain("==>", $"{find.Minimized}");
		find.Minimized.Length.Should().BeLessThan(find.Original.Length);
		SourceTokens.Lines(find.Minimized).Count.Should().BeLessThanOrEqualTo(2);
		find.Disagreement.Signature.Should().Be("L1 edge");
		(runner.Disagree(find.Minimized)?.Shows("L1 edge")).Should().Be(true);
		find.Name.Should().Be(CorpusCheck.SourceHash(find.Minimized));
		DifferentialRunner.Source([Seed], null, 1, find.Index).Should().Be(find.Original);
	}

	[Test]
	public void KeepsNothingWhenTheTwoSidesAgree()
	{
		var stm = new StmFactsProvider();
		var runner = new DifferentialRunner(stm.Facts, stm.Facts);

		var run = runner.Run("flowchart", [Seed], null, seed: 1, maxSources: 100, TimeSpan.FromMinutes(5));

		run.Finds.Should().BeEmpty();
		run.Sources.Should().Be(100);
		run.Compared.Should().Be(100);
	}

	[Test]
	public void SkipsASourceTheOracleGivesNoFactsFor()
	{
		var runner = new DifferentialRunner(_ => null, _ => throw new InvalidOperationException("STM should not run"));

		var run = runner.Run("flowchart", [Seed], null, seed: 1, maxSources: 10, TimeSpan.FromMinutes(1));

		run.Compared.Should().Be(0);
		run.Finds.Should().BeEmpty();
	}

	[Test]
	public void TellsAnAcceptanceDifferenceAndAnExceptionFromAFactDifference()
	{
		var stm = new StmFactsProvider();
		var refusing = new DifferentialRunner(_ => CaseFacts.Refused("Parse error"), stm.Facts);
		var throwing = new DifferentialRunner(stm.Facts, _ => throw new InvalidOperationException("broken"));

		(refusing.Disagree(Seed)?.Signature).Should().Be("L0 STM-accepts");
		refusing.Disagree("flowchart LR\n  A-->").Should().BeNull();
		(throwing.Disagree(Seed)?.Signature).Should().Be("exception InvalidOperationException");
	}

	[Test]
	public void WritesTheFindsAndAReport()
	{
		var folder = Directory.CreateTempSubdirectory("stm-differential-").FullName;
		try
		{
			var disagreement = new Disagreement("L1", new HashSet<string>(["edge"], StringComparer.Ordinal), ["- edge\tA\tB", "+ edge\tA\tC"]);
			var find = new DifferentialFind("flowchart", "0123456789abcdef", 42, "flowchart LR\n  A==>B\n  C\n", "flowchart\nA==>B", disagreement, 17);
			Directory.CreateDirectory(Path.Combine(folder, DifferentialReport.FindsFolder, "stale"));

			DifferentialReport.Write(folder, [new DifferentialRun("flowchart", 3, 100, 90, [find]), new DifferentialRun("state", 2, 50, 50, [])], 9, "12.3.0");

			File.ReadAllText(Path.Combine(folder, "finds", "flowchart", "0123456789abcdef.mmd")).Should().Be("flowchart\nA==>B");
			File.ReadAllText(Path.Combine(folder, "original", "flowchart", "0123456789abcdef.mmd")).Should().Be("flowchart LR\n  A==>B\n  C\n");
			Directory.Exists(Path.Combine(folder, "finds", "stale")).Should().BeFalse();
			var report = File.ReadAllText(Path.Combine(folder, DifferentialReport.ReportFile));
			report.Should().StartWith("Differential fuzzing of STM against mermaid.js 12.3.0 with seed 9: 1 find.\n");
			report.Should().Contain("| `flowchart` | 3 | 100 | 90 | 1 |\n| `state` | 2 | 50 | 50 | 0 |\n", $"{report}");
			report.Should().Contain("## `flowchart/0123456789abcdef`: L1 edge\n\nSource 42 of the run, minimized from 3 lines to 2 in 17 tests.\n\n```text\nflowchart\nA==>B\n```\n", $"{report}");
			report.Should().Contain("```text\n- edge\tA\tB\n+ edge\tA\tC\n```\n", $"{report}");
			DifferentialReport.Markdown([new DifferentialRun("info", 1, 10, 10, [])], 1, "12.3.0").Should().Contain("with seed 1: no finds.", $"{DifferentialReport.Markdown([new DifferentialRun("info", 1, 10, 10, [])], 1, "12.3.0")}");
		}
		finally
		{
			Directory.Delete(folder, recursive: true);
		}
	}

	[Test]
	public void ReadsTheAnswersOfTheOracleProcess()
	{
		var accepted = OracleProcess.Parse(["# mermaid.js facts", "# mermaid 12.3.0", "accept\tyes", "node\tA\tA\trect"]);
		var refused = OracleProcess.Parse(["accept\tno", "# error Parse error on line 3:"]);

		accepted!.Accepted.Should().BeTrue();
		string.Join("|", accepted.Facts).Should().Be("node\tA\tA\trect");
		refused!.Accepted.Should().BeFalse();
		refused.Error.Should().Be("Parse error on line 3:");
		OracleProcess.Parse(["# unknown-type zenuml"]).Should().BeNull();
		OracleProcess.Parse(["# oracle-error Target closed"]).Should().BeNull();
	}
}
