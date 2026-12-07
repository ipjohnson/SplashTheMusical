using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class CrashFuzzerTests
{
	private static readonly string[] Seeds = ["flowchart LR\n  A((a)) --> B[b]\n", "stateDiagram-v2\n  [*] --> S\n"];

	[Test]
	public void KeepsEachSourceTheTargetThrowsOnWithAnExceptionOtherThanAParseException()
	{
		var run = CrashFuzzer.Run("test", Seeds, 2000, 3, () => source =>
		{
			if (source.Contains("((", StringComparison.Ordinal) && source.Contains("[b]", StringComparison.Ordinal))
			{
				throw new InvalidOperationException("broken");
			}

			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "refused", 1, 1));
		}, TimeSpan.FromSeconds(5), threads: 4);

		run.Finds.Should().HaveCount(CrashFuzzer.MaxFinds);
		foreach (var find in run.Finds)
		{
			find.Problem.Should().StartWith("System.InvalidOperationException: broken");
			find.Source.Should().Be(CrashFuzzer.Source(Seeds, 3, find.Index));
		}
	}

	[Test]
	public void KeepsASourceThatTakesLongerThanTheDeadline()
	{
		var run = CrashFuzzer.Run("test", Seeds, 200, 3, () => source =>
		{
			if (source.StartsWith("state", StringComparison.Ordinal) && source.Contains("-->", StringComparison.Ordinal))
			{
				Thread.Sleep(250);
			}
		}, TimeSpan.FromMilliseconds(200), threads: 2);

		run.Finds.Count.Should().BeGreaterThan(0);
		run.Finds[0].Problem.Should().Contain("past the 0.2 s deadline", $"{run.Finds[0].Problem}");
	}

	[Test]
	public void EndsTheRunOnASourceThatDoesNotReturn()
	{
		using var release = new ManualResetEventSlim();
		var run = CrashFuzzer.Run("test", Seeds, 1_000_000, 3, () => source =>
		{
			if (source.Contains("((", StringComparison.Ordinal))
			{
				release.Wait();
			}
		}, TimeSpan.FromMilliseconds(100), threads: 2);
		release.Set();

		run.Finds.Count.Should().BeGreaterThan(0);
		run.Finds[^1].Problem.Should().Be("did not return within 0.2 s");
		run.Sources.Should().BeLessThan(1_000_000);
	}

	/// <summary>A render past <see cref="ResourceLimits.Default"/>'s deadline is a find, so the test is in the <c>Deadline</c> category.</summary>
	[Test]
	[Category("Deadline")]
	public void RunsMutatedCorpusCasesOfEveryFuzzedTypeThroughStmWithoutACrash()
	{
		var corpus = CorpusCheck.CorpusRoot;
		var folders = FuzzTypes.Folders(corpus);

		// FuzzTypes.Folders finds a new type's folder by itself, so the check only holds that no type fuzzed here drops out.
		string[] fuzzed = ["architecture", "block", "c4", "class", "er", "flowchart", "gantt", "git", "info", "mindmap", "packet", "pie", "quadrant-chart", "radar", "requirement", "sankey", "sequence", "state", "swimlanes", "treemap", "venn", "xychart", "zenuml"];
		fuzzed.All(folders.Contains).Should().BeTrue($"{string.Join(",", folders)}");
		foreach (var folder in folders)
		{
			var run = CrashFuzzer.Run(folder, FuzzTypes.Sources(corpus, folder), 300, 1, CrashFuzzer.Stm, ResourceLimits.Default.RenderDeadline!.Value, Environment.ProcessorCount);

			run.Finds.Select(f => $"{f.Index}: {f.Problem}\n{Mutator.Escape(f.Source)}").Should().BeEmpty($"{(string.Join("\n", run.Finds.Select(f => $"{f.Index}: {f.Problem}\n{Mutator.Escape(f.Source)}")))}");
			run.Sources.Should().Be(300);
		}
	}
}
