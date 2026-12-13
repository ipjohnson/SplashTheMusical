using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

public class CrashReportTests
{
	private const string Boundary = "System.InvalidOperationException at SplashTheMusical.Diagrams.UseCase.UseCaseDb.AddBoundary";

	private const string BoundaryProblem = "System.InvalidOperationException: A use case boundary is a group, not a node\n   at SplashTheMusical.Diagrams.UseCase.UseCaseDb.AddBoundary(String name) in /src/UseCaseDb.cs:line 12";

	[VerifyTest]
	public void MergesTheShardsByTypeAndSignatureAndKeepsTheShortestSource()
	{
		var root = Directory.CreateTempSubdirectory("stm-crash-report-").FullName;
		try
		{
			CrashReport.WriteRun(Path.Combine(root, "shard-0"), 80, 1000, new CrashRun("usecase", 1000, [
				new CrashFind("usecase", Boundary, 17, "usecase\n  boundary A\n  A --> B\n", BoundaryProblem, 3),
				new CrashFind("usecase", CrashFuzzer.Deadline, 40, "usecase\n  slow\n", "took 6.000 s and 5.500 s, past the 5 s deadline", 1),
			]));
			CrashReport.WriteRun(Path.Combine(root, "shard-0"), 80, 1000, new CrashRun("pie", 1000, []));
			CrashReport.WriteRun(Path.Combine(root, "shard-1"), 81, 1000, new CrashRun("usecase", 420, [
				new CrashFind("usecase", Boundary, 9, "usecase\n  boundary A\n", BoundaryProblem, 4),
			]));
			CrashReport.WriteRun(Path.Combine(root, "shard-1"), 81, 1000, new CrashRun("pie", 1000, []));

			var (runs, finds) = CrashReport.Read(root);
			runs.Should().HaveCount(4);
			finds.Should().HaveCount(3);

			var merged = CrashReport.Merge(finds, "");
			merged.Select(f => (f.Type, f.Signature, f.Seed, f.Index, f.Count, f.Listed)).ToList().Should().Equal([
				("usecase", Boundary, 81L, 9L, 7L, false),
				("usecase", CrashFuzzer.Deadline, 80L, 40L, 1L, false)]);
			merged[0].Source.Should().Be("usecase\n  boundary A\n");
			merged[0].Problem.Should().Be(BoundaryProblem);

			var summary = CrashReport.Summary(runs, merged, "a local run");
			summary.Should().Contain("| `usecase` | 2 | 1420 | 2000 |");
			summary.Should().Contain("| `pie` | 2 | 2000 | 2000 |");
			summary.Should().Contain($"| `usecase` | `{Boundary}` | 7 | 81 | 9 | new |");
			summary.Should().Contain("- `usecase` with seed 81: 420 of 1000 sources");
		}
		finally
		{
			Directory.Delete(root, recursive: true);
		}
	}

	[VerifyTest]
	public void CommentsOnlyTheSignaturesTheIssueDoesNotListWithWhatReproducesThem()
	{
		var finds = new[]
		{
			new CrashShardFind("usecase", Boundary, 81, 9, "usecase\n  boundary A\n", BoundaryProblem, 4),
			new CrashShardFind("usecase", CrashFuzzer.Deadline, 80, 40, "usecase\n  slow\n", "took 6.000 s and 5.500 s, past the 5 s deadline", 1),
			new CrashShardFind("pie", CrashFuzzer.Deadline, 82, 5, "pie\n  ```\n", "did not return within 10 s", 1),
		};
		var issue = $"Earlier run.\n\n#### {CrashReport.CodeSpan(CrashReport.Key("usecase", CrashFuzzer.Deadline))}\n";

		var merged = CrashReport.Merge(finds, issue);
		merged.Select(f => (f.Key, f.Listed)).ToList().Should().Equal([
			("pie: deadline", false),
			($"usecase: {Boundary}", false),
			("usecase: deadline", true)]);

		var comments = CrashReport.Comments(merged, "run 7");
		comments.Should().HaveCount(1);
		var comment = comments[0];
		comment.Should().StartWith("Crash fuzzing of run 7 found 2 new signatures.\n");
		comment.Should().Contain($"#### `usecase: {Boundary}`\n\n- Type: `usecase`\n- Exception: `System.InvalidOperationException: A use case boundary is a group, not a node`\n- First frame: `at SplashTheMusical.Diagrams.UseCase.UseCaseDb.AddBoundary(String name) in /src/UseCaseDb.cs:line 12`\n- Sources: 4\n- Seed 81, index 9: `STM_FUZZ_TYPES=usecase mise run fuzz-crash 10 81`\n\n```text\nusecase\n  boundary A\n```\n");
		comment.Should().Contain("#### `pie: deadline`\n\n- Type: `pie`\n- Deadline: `did not return within 10 s`\n- Sources: 1\n");
		comment.Should().Contain("````text\npie\n  ```\n````\n");
		comment.Should().NotContain("usecase: deadline");

		var again = CrashReport.Merge(finds, issue + comment);
		again.All(f => f.Listed).Should().BeTrue();
		CrashReport.Comments(again, "run 8").Should().BeEmpty();
	}

	[VerifyTest]
	public void SplitsTheCommentsUnderGitHubsLengthAndCutsALongSource()
	{
		var finds = Enumerable.Range(0, 12)
			.Select(i => new CrashShardFind("flowchart", $"System.Exception{i} at SplashTheMusical.X.Y", 1, i, "flowchart\n" + new string('a', 30_000), $"System.Exception{i}: x", 1))
			.ToList();

		var comments = CrashReport.Comments(CrashReport.Merge(finds, ""), "run 9");

		comments.Count.Should().BeGreaterThan(1);
		comments.All(c => c.Length <= CrashReport.CommentLength).Should().BeTrue($"{string.Join(", ", comments.Select(c => c.Length))}");
		string.Concat(comments).Should().Contain($"The first {CrashReport.SourceLength} of its 30010 characters:");
		Enumerable.Range(0, 12).All(i => comments.Any(c => c.Contains($"System.Exception{i} at", StringComparison.Ordinal))).Should().BeTrue();
	}

	[VerifyTest]
	public void QuotesASignatureWithABacktickInALongerCodeSpan()
	{
		CrashReport.CodeSpan("a.B").Should().Be("`a.B`");
		CrashReport.CodeSpan("System.Exception at SplashTheMusical.List`1.Add").Should().Be("`` System.Exception at SplashTheMusical.List`1.Add ``");
	}
}
