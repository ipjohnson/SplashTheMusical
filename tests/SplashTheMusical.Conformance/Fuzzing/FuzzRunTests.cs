using System.Globalization;
using SplashTheMusical.Conformance.Fuzzing;

namespace SplashTheMusical.Conformance;

/// <summary>
/// The fuzz runs of <c>mise run fuzz-crash</c> and <c>mise run fuzz-diff</c>, which set the environment variables these
/// read. Without them each test does nothing.
/// </summary>
public class FuzzRunTests
{
	/// <summary>The sources per type of a crash fuzz run.</summary>
	public const string CrashSourcesVariable = "STM_FUZZ_CRASH_SOURCES";

	/// <summary>
	/// <c>false</c> lets a crash fuzz run pass with finds, as the shards of <c>fuzz-crash.yml</c> do, since its merge job
	/// judges them against the issue.
	/// </summary>
	public const string CrashFindsFailVariable = "STM_FUZZ_CRASH_FINDS_FAIL";

	/// <summary>The folder that holds the crash folders of the shards of a run, which <see cref="MergesCrashFindsWhenAsked"/> merges.</summary>
	public const string CrashMergeVariable = "STM_FUZZ_CRASH_MERGE";

	/// <summary>A file with the text of the issue <see cref="CrashReport.IssueTitle"/> and its comments.</summary>
	public const string CrashListedVariable = "STM_FUZZ_CRASH_LISTED";

	private const string CrashFolder = "crash";

	/// <summary>The seconds per type of a differential run.</summary>
	public const string DifferentialSecondsVariable = "STM_FUZZ_DIFF_SECONDS";

	/// <summary>The most finds per type of a differential run, 5 when it is not set.</summary>
	public const string MaxFindsVariable = "STM_FUZZ_MAX_FINDS";

	/// <summary>The seed of a run, 1 when it is not set.</summary>
	public const string SeedVariable = "STM_FUZZ_SEED";

	/// <summary>A comma-separated list of corpus folders, every one of <see cref="FuzzTypes.Folders"/> when it is not set.</summary>
	public const string TypesVariable = "STM_FUZZ_TYPES";

	/// <summary>The folder a run writes its finds and report to, <c>.artifacts/fuzz</c> when it is not set.</summary>
	public const string FolderVariable = "STM_FUZZ_DIR";

	/// <summary>A checkout of mermaid-js/mermaid at the pinned tag, whose grammars a differential run takes sentences from.</summary>
	public const string MermaidVariable = "STM_FUZZ_MERMAID";

	[VerifyTest]
	public void CrashFuzzesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(CrashSourcesVariable) is not { Length: > 0 } sources)
		{
			return;
		}

		var count = long.Parse(sources, CultureInfo.InvariantCulture);
		var seed = Seed();
		var corpus = CorpusCheck.CorpusRoot;
		var folder = Path.Combine(Folder(), CrashFolder);
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		var problems = new List<string>();
		foreach (var type in Types(corpus))
		{
			var started = DateTime.UtcNow;
			var run = CrashFuzzer.Run(type, FuzzTypes.Sources(corpus, type), count, seed, CrashFuzzer.Stm, ResourceLimits.Default.RenderDeadline!.Value, Environment.ProcessorCount);
			CrashReport.WriteRun(folder, seed, count, run);
			Console.WriteLine($"{type}: {run.Sources} sources with seed {seed} in {(DateTime.UtcNow - started).TotalSeconds:0} s, {run.Finds.Count} signatures");
			foreach (var find in run.Finds)
			{
				var lines = find.Problem.Split('\n');
				var frame = CrashFuzzer.FirstFrame(find.Problem) is { } f ? "\n  " + f : "";
				problems.Add($"{type}: {find.Signature}, {find.Count} sources, the shortest source {find.Index} of seed {seed} in {Path.Combine(folder, type)}: {lines[0]}{frame}\n  {Mutator.Escape(find.Source)}");
			}

			if (run.Sources < count && run.Finds.Count == 0)
			{
				problems.Add($"{type}: ran {run.Sources} of {count} sources");
			}
		}

		Console.WriteLine(string.Join("\n", problems));
		if (Environment.GetEnvironmentVariable(CrashFindsFailVariable) != "false")
		{
			problems.Should().BeEmpty($"{string.Join("\n", problems)}");
		}
	}

	/// <summary>
	/// The merge job of <c>fuzz-crash.yml</c>: reads the shard folders under <see cref="CrashMergeVariable"/>, and writes
	/// the summary and the comments of the signatures the issue does not list yet to <c>crash-report</c> in the run's folder.
	/// </summary>
	[VerifyTest]
	public void MergesCrashFindsWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(CrashMergeVariable) is not { Length: > 0 } shards)
		{
			return;
		}

		var listed = Environment.GetEnvironmentVariable(CrashListedVariable) is { Length: > 0 } file && File.Exists(file) ? File.ReadAllText(file) : "";
		var (runs, finds) = CrashReport.Read(shards);
		var merged = CrashReport.Merge(finds, listed);
		var run = Environment.GetEnvironmentVariable("GITHUB_RUN_ID") is { Length: > 0 } id
			? $"[run {id}]({Environment.GetEnvironmentVariable("GITHUB_SERVER_URL")}/{Environment.GetEnvironmentVariable("GITHUB_REPOSITORY")}/actions/runs/{id}) at {Environment.GetEnvironmentVariable("GITHUB_SHA")}"
			: "a local run";
		var folder = Path.Combine(Folder(), "crash-report");
		if (Directory.Exists(folder))
		{
			Directory.Delete(folder, recursive: true);
		}

		Directory.CreateDirectory(folder);
		var summary = CrashReport.Summary(runs, merged, run);
		File.WriteAllText(Path.Combine(folder, CrashReport.SummaryFile), summary);
		var comments = CrashReport.Comments(merged, run);
		for (var i = 0; i < comments.Count; i++)
		{
			File.WriteAllText(Path.Combine(folder, $"comment-{i + 1}.md"), comments[i]);
		}

		Console.WriteLine(summary);
		Console.WriteLine($"Wrote {comments.Count} comments to {folder}");
		runs.Should().NotBeEmpty();
	}

	[VerifyTest]
	public void DifferentialFuzzesWhenAsked()
	{
		if (Environment.GetEnvironmentVariable(DifferentialSecondsVariable) is not { Length: > 0 } seconds)
		{
			return;
		}

		var budget = TimeSpan.FromSeconds(double.Parse(seconds, CultureInfo.InvariantCulture));
		var seed = Seed();
		var root = CorpusCheck.RepositoryRoot;
		var corpus = CorpusCheck.CorpusRoot;
		var checkout = Environment.GetEnvironmentVariable(MermaidVariable) is { Length: > 0 } m ? m : null;
		var stmProvider = new StmFactsProvider(new Mermaid(new MermaidOptions { Look = StmFactsProvider.OracleLook, DagreForElk = true, SiteConfig = StmFactsProvider.OracleSite, Limits = ResourceLimits.Default }));
		using var oracle = new OracleProcess(root, TimeSpan.FromSeconds(30));
		var maxFinds = Environment.GetEnvironmentVariable(MaxFindsVariable) is { Length: > 0 } finds ? int.Parse(finds, CultureInfo.InvariantCulture) : 5;
		var runner = new DifferentialRunner(DifferentialRunner.SupportedTypes(oracle), stmProvider.Facts) { MaxFinds = maxFinds };
		var runs = new List<DifferentialRun>();
		foreach (var type in Types(corpus))
		{
			var seeds = DifferentialRunner.AgreeingSeeds(corpus, type, stmProvider.Facts);
			// A shard's list of types comes from the corpus folders, which can hold a type STM parses no case of.
			if (seeds.Count == 0)
			{
				Console.WriteLine($"{type}: no case on which STM agrees with mermaid.js, so the type is skipped");
				continue;
			}

			var grammar = checkout is not null && FuzzTypes.GrammarPath(root, type) is { } path ? FuzzTypes.ReadGrammar(checkout, path) : null;
			var run = runner.Run(type, seeds, grammar, seed, int.MaxValue, budget);
			Console.WriteLine($"{type}: {run.Sources} sources from {seeds.Count} seed cases{(grammar is null ? "" : " and its grammar")}, {run.Compared} compared, {run.Finds.Count} finds");
			runs.Add(run);
		}

		var folder = Folder();
		Directory.CreateDirectory(folder);
		DifferentialReport.Write(folder, runs, seed, CorpusCheck.PinnedMermaid());
		Console.WriteLine($"Wrote {Path.Combine(folder, DifferentialReport.ReportFile)}");

		runs.All(r => r.Compared > 0).Should().BeTrue();
	}

	private static long Seed() =>
		Environment.GetEnvironmentVariable(SeedVariable) is { Length: > 0 } seed ? long.Parse(seed, CultureInfo.InvariantCulture) : 1;

	private static string Folder() =>
		Environment.GetEnvironmentVariable(FolderVariable) is { Length: > 0 } folder ? folder : Path.Combine(CorpusCheck.RepositoryRoot, ".artifacts", "fuzz");

	private static IReadOnlyList<string> Types(string corpus) =>
		Environment.GetEnvironmentVariable(TypesVariable) is { Length: > 0 } types
			? types.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
			: FuzzTypes.Folders(corpus);
}
