using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class CrashFuzzerTests
{
	private static readonly string[] Seeds = ["flowchart LR\n  A((a)) --> B[b]\n", "stateDiagram-v2\n  [*] --> S\n"];

	[VerifyTest]
	public void KeepsTheShortestSourceAndTheCountOfEachSignature()
	{
		static bool Broken(string source) => source.Contains("((", StringComparison.Ordinal) && source.Contains("[b]", StringComparison.Ordinal);
		static bool Unsupported(string source) => source.StartsWith("state", StringComparison.Ordinal) && source.Contains("-->", StringComparison.Ordinal);
		var run = CrashFuzzer.Run("test", Seeds, 2000, 3, () => source =>
		{
			if (Broken(source))
			{
				throw new InvalidOperationException("broken");
			}

			if (Unsupported(source))
			{
				throw new NotSupportedException("unsupported");
			}

			throw new MermaidParseException(new MermaidDiagnostic(DiagnosticSeverity.Error, "refused", 1, 1));
		}, TimeSpan.FromSeconds(5), threads: 4);

		var sources = Enumerable.Range(0, 2000).Select(i => (Index: (long)i, Source: CrashFuzzer.Source(Seeds, 3, i))).ToList();
		var broken = sources.Where(s => Broken(s.Source)).OrderBy(s => s.Source.Length).ThenBy(s => s.Index).ToList();
		var unsupported = sources.Where(s => Unsupported(s.Source)).OrderBy(s => s.Source.Length).ThenBy(s => s.Index).ToList();
		broken.Should().NotBeEmpty();
		unsupported.Should().NotBeEmpty();
		VerifyEquivalent(
			run.Finds.Select(f => (f.Signature, f.Index, f.Count)).ToHashSet(),
			new[] { ("System.InvalidOperationException", broken[0].Index, (long)broken.Count), ("System.NotSupportedException", unsupported[0].Index, (long)unsupported.Count) }.ToHashSet());
		foreach (var find in run.Finds)
		{
			find.Problem.Should().StartWith(find.Signature + ": ");
			find.Source.Should().Be(CrashFuzzer.Source(Seeds, 3, find.Index));
		}

		run.Sources.Should().Be(2000);
	}

	[VerifyTest]
	public void StopsAtTheCapOfSignaturesRatherThanAtACountOfFinds()
	{
		var run = CrashFuzzer.Run("test", Seeds, 1_000_000, 3, () => source => throw (source.Length % 3) switch
		{
			0 => new InvalidOperationException("a"),
			1 => new ArgumentException("b"),
			_ => new NotSupportedException("c"),
		}, TimeSpan.FromSeconds(5), threads: 4, maxSignatures: 2);

		run.Finds.Count.Should().BeGreaterThanOrEqualTo(2);
		run.Sources.Should().BeLessThan(1_000_000);

		var many = CrashFuzzer.Run("test", Seeds, 500, 3, () => _ => throw new InvalidOperationException("one cause"), TimeSpan.FromSeconds(5), threads: 4);
		many.Finds.Should().HaveCount(1);
		many.Finds[0].Count.Should().Be(500);
		many.Sources.Should().Be(500);
	}

	[VerifyTest]
	public void SignsAnExceptionWithItsTypeAndTheMethodOfItsFirstFrameInStm()
	{
		const string trace = """
			   at System.Collections.Generic.Dictionary`2.get_Item(TKey key)
			   at SplashTheMusical.Diagrams.UseCase.UseCaseDb.<AddBoundary>b__12_0(String name) in /home/runner/work/src/UseCaseDb.cs:line 120
			   at SplashTheMusical.Diagrams.UseCase.UseCaseParser.Parse(ReadOnlySpan`1 source) in /home/runner/work/src/UseCaseParser.cs:line 40
			   at SplashTheMusical.Conformance.Fuzzing.CrashFuzzer.<>c__DisplayClass6_0.<Run>b__0()
			""";
		var moved = trace.Replace("line 120", "line 131", StringComparison.Ordinal).Replace("b__12_0", "b__14_1", StringComparison.Ordinal);
		const string signature = "System.Collections.Generic.KeyNotFoundException at SplashTheMusical.Diagrams.UseCase.UseCaseDb.<AddBoundary>b";

		CrashFuzzer.Signature("System.Collections.Generic.KeyNotFoundException", trace).Should().Be(signature);
		CrashFuzzer.Signature("System.Collections.Generic.KeyNotFoundException", moved).Should().Be(signature);
		CrashFuzzer.FirstFrame(trace).Should().Be("at SplashTheMusical.Diagrams.UseCase.UseCaseDb.<AddBoundary>b__12_0(String name) in /home/runner/work/src/UseCaseDb.cs:line 120");
		CrashFuzzer.Signature("System.InvalidOperationException", "   at SplashTheMusical.Layout.Dagre.Order.Run(Graph g) in /x/Order.cs:line 9").Should().Be("System.InvalidOperationException at SplashTheMusical.Layout.Dagre.Order.Run");
		CrashFuzzer.Signature("System.InvalidOperationException", "   at SplashTheMusical.Conformance.CrashFuzzerTests.Throw()").Should().Be("System.InvalidOperationException");
		CrashFuzzer.Signature("System.InvalidOperationException", null).Should().Be("System.InvalidOperationException");
	}

	[VerifyTest]
	public void KeepsASourceThatTakesLongerThanTheDeadlineTwice()
	{
		// One slow source whose renders each stop 750 ms short of the watchdog's twice the deadline, so a loaded runner does not end the run.
		string? slow = null;
		var run = CrashFuzzer.Run("test", Seeds, 200, 3, () => source =>
		{
			if (source.StartsWith("state", StringComparison.Ordinal) && source.Contains("-->", StringComparison.Ordinal)
				&& (Interlocked.CompareExchange(ref slow, source, null) ?? source) == source)
			{
				Thread.Sleep(1250);
			}
		}, TimeSpan.FromSeconds(1), threads: 2);

		run.Finds.Should().HaveCount(1);
		run.Finds[0].Signature.Should().Be(CrashFuzzer.Deadline);
		run.Finds[0].Problem.Should().Contain("past the 1 s deadline", $"{run.Finds[0].Problem}");
		run.Finds[0].Source.Should().Be(slow);
		run.Finds[0].Count.Should().BeGreaterThan(0);
		run.Sources.Should().Be(200);
	}

	[VerifyTest]
	public void DropsASourcePastTheDeadlineWhoseSecondRenderIsInsideIt()
	{
		// One slow render, 750 ms short of the watchdog's twice the deadline, so a loaded runner does not end the run.
		var slept = 0;
		var run = CrashFuzzer.Run("test", Seeds, 200, 3, () => source =>
		{
			if (source.StartsWith("state", StringComparison.Ordinal) && source.Contains("-->", StringComparison.Ordinal) && Interlocked.Exchange(ref slept, 1) == 0)
			{
				Thread.Sleep(1250);
			}
		}, TimeSpan.FromSeconds(1), threads: 2);

		slept.Should().Be(1);
		run.Finds.Should().BeEmpty();
		run.Sources.Should().Be(200);
	}

	[VerifyTest]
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

		run.Finds.Should().HaveCount(1);
		run.Finds[0].Signature.Should().Be(CrashFuzzer.Deadline);
		run.Finds[0].Problem.Should().Be("did not return within 0.2 s");
		run.Sources.Should().BeLessThan(1_000_000);
	}

	[VerifyTest]
	public void DropsASourceThatDidNotReturnWhenItReturnsInTimeOnASecondRender()
	{
		using var release = new ManualResetEventSlim();
		var stalled = 0;
		var run = CrashFuzzer.Run("test", Seeds, 1_000_000, 3, () => source =>
		{
			if (source.Contains("((", StringComparison.Ordinal) && Interlocked.Exchange(ref stalled, 1) == 0)
			{
				release.Wait();
			}
		}, TimeSpan.FromMilliseconds(100), threads: 2);
		release.Set();

		stalled.Should().Be(1);
		run.Finds.Should().BeEmpty();
		run.Sources.Should().BeLessThan(1_000_000);
	}

	/// <summary>
	/// A render past <see cref="ResourceLimits.Default"/>'s deadline is a find, so the test is in the <c>Deadline</c>
	/// category. The time is measured on the wall clock, as the deadline is, so the test runs alone. Its seeds leave out
	/// the third-party cases: the Debug build draws the largest of them, the 559-line mindmap gh-drenlia-inc-agila-1, in
	/// 4 to 5 s unmutated, where the Release build of the nightly fuzz-crash workflow, which mutates every case, takes 2 s.
	/// </summary>
	[VerifyTest]
	[ScheduleGroup("Alone", Exclusive = true, MaxParallel = 1)]
	[Trait("Category", "Deadline")]
	public void RunsMutatedCorpusCasesOfEveryFuzzedTypeThroughStmWithoutACrash()
	{
		var corpus = CorpusCheck.CorpusRoot;
		var folders = FuzzTypes.Folders(corpus);

		// FuzzTypes.Folders finds a new type's folder by itself, so the check only holds that no type fuzzed here drops out.
		string[] fuzzed = ["architecture", "block", "c4", "class", "er", "flowchart", "gantt", "git", "info", "mindmap", "packet", "pie", "quadrant-chart", "radar", "requirement", "sankey", "sequence", "state", "swimlanes", "treemap", "venn", "xychart", "zenuml"];
		fuzzed.All(folders.Contains).Should().BeTrue($"{string.Join(",", folders)}");
		foreach (var folder in folders)
		{
			var run = CrashFuzzer.Run(folder, FuzzTypes.Sources(corpus, folder, thirdParty: false), 300, 1, CrashFuzzer.Stm, ResourceLimits.Default.RenderDeadline!.Value, Environment.ProcessorCount);

			run.Finds.Select(f => $"{f.Index}: {f.Problem}\n{Mutator.Escape(f.Source)}").Should().BeEmpty($"{(string.Join("\n", run.Finds.Select(f => $"{f.Index}: {f.Problem}\n{Mutator.Escape(f.Source)}")))}");
			run.Sources.Should().Be(300);
		}
	}
}
