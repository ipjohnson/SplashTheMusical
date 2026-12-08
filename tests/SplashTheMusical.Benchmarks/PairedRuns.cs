using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// Runs <c>tests/SplashTheMusical.Benchmarks.Paired</c>, which times STM and Mermaider in alternating rounds of one process,
/// once per job: framework-dependent for <c>JIT</c> and published with native AOT for <c>AOT</c>.
/// </summary>
public static class PairedRuns
{
	/// <summary>The paired program's project, relative to the repository root.</summary>
	public const string Project = "tests/SplashTheMusical.Benchmarks.Paired/SplashTheMusical.Benchmarks.Paired.csproj";

	/// <summary>The rounds of each row. With rounds of 5 ms a row takes 1.5 s after its warmup.</summary>
	public const int Rounds = 300;

	/// <summary>The length of a round, both sides together, in milliseconds.</summary>
	public const int RoundMilliseconds = 5;

	/// <summary>
	/// The shortest warmup of each row under JIT. The paired program warms up on until the JIT has compiled nothing for a
	/// second, because on a busy runner the code of a row can take several times this to reach tier 1.
	/// </summary>
	public const int JitWarmupMilliseconds = 3000;

	/// <summary>The warmup of each row under AOT.</summary>
	public const int AotWarmupMilliseconds = 500;

	/// <summary>
	/// The environment of a JIT process that times a row of <c>docs/benchmarks/own-budget.txt</c>, whose bytes line is
	/// exact. With dynamic PGO the JIT's tier-1 code depends on what the process sampled, and 7 of 25 processes allocated
	/// 56 B more than the rest on state-medium's render, on both sides. Without it 25 of 25 allocated the same.
	/// </summary>
	public static readonly IReadOnlyDictionary<string, string> WithoutDynamicPgo = new Dictionary<string, string>(StringComparer.Ordinal)
	{
		["DOTNET_TieredPGO"] = "0",
	};

	/// <summary>
	/// Measures the layered engine against the dagre port with the paired program's <c>layout</c> mode under one job:
	/// one process per row when it times them, as <see cref="Measure"/> does, and one process for all when it counts only
	/// bytes, which do not depend on what ran before.
	/// </summary>
	public static IReadOnlyList<LayoutPairRow> MeasureLayouts(string job, IReadOnlyList<string> parameters, bool bytesOnly)
	{
		var (program, prefix, warmup) = job switch
		{
			"JIT" => ("dotnet", new[] { Publish("jit", []) }, JitWarmupMilliseconds),
			"AOT" => (Publish("aot", ["-r", RuntimeInformation.RuntimeIdentifier]), Array.Empty<string>(), AotWarmupMilliseconds),
			_ => throw new ArgumentException($"Unknown job {job}. Use JIT or AOT.", nameof(job)),
		};

		IEnumerable<string[]> batches = bytesOnly ? [[.. parameters]] : parameters.Select(p => new[] { p });
		var results = new List<LayoutPairRow>();
		foreach (var batch in batches)
		{
			string[] arguments =
			[
				.. prefix,
				"layout",
				"--warmup-ms", warmup.ToString(CultureInfo.InvariantCulture),
				"--rounds", Rounds.ToString(CultureInfo.InvariantCulture),
				"--round-ms", RoundMilliseconds.ToString(CultureInfo.InvariantCulture),
				.. bytesOnly ? new[] { "--bytes-only" } : [],
				.. batch,
			];
			results.AddRange(Execute(program, arguments).Select(line => LayeredBudget.Parse(job, line)));
		}

		return results;
	}

	/// <summary>Measures the rows' cases and stages under the jobs they name.</summary>
	public static IReadOnlyList<PairedRow> Measure(IReadOnlyList<ResultRow> rows) => Measure(rows, false);

	/// <summary>
	/// Counts the bytes of the rows' cases and stages under the jobs they name, with the paired program's
	/// <c>--bytes-only</c>: each row warms up as <see cref="Measure(IReadOnlyList{ResultRow})"/>'s does and is not timed,
	/// so its rounds and times are 0.
	/// </summary>
	public static IReadOnlyList<PairedRow> MeasureBytes(IReadOnlyList<ResultRow> rows) => Measure(rows, true);

	private static List<PairedRow> Measure(IReadOnlyList<ResultRow> rows, bool bytesOnly)
	{
		var results = new List<PairedRow>();
		foreach (var job in rows.Select(r => r.Job).Distinct().Order(StringComparer.Ordinal))
		{
			var (program, prefix, warmup) = job switch
			{
				"JIT" => ("dotnet", new[] { Publish("jit", []) }, JitWarmupMilliseconds),
				"AOT" => (Publish("aot", ["-r", RuntimeInformation.RuntimeIdentifier]), Array.Empty<string>(), AotWarmupMilliseconds),
				_ => throw new ArgumentException($"Unknown job {job}. Use JIT or AOT.", nameof(rows)),
			};

			// One process per row, as BenchmarkDotNet runs each case, because JIT code that earlier cases trained can be slower
			// on a later one: a JIT process that timed the flowchart cases first had the state-medium parse over 1.
			foreach (var row in rows.Where(r => r.Job == job))
			{
				string[] arguments =
				[
					.. prefix,
					"--warmup-ms", warmup.ToString(CultureInfo.InvariantCulture),
					"--rounds", Rounds.ToString(CultureInfo.InvariantCulture),
					"--round-ms", RoundMilliseconds.ToString(CultureInfo.InvariantCulture),
					.. bytesOnly ? new[] { "--bytes-only" } : [],
					row.Case + "/" + row.Stage,
					Repository.Resolve("corpus/" + BenchmarkSet.Find(row.Case).CorpusCase + ".mmd"),
				];
				var environment = job == "JIT" && row.Stage == Budget.OwnStage ? WithoutDynamicPgo : null;
				results.AddRange(Execute(program, arguments, environment).Select(line => Parse(job, line)));
			}
		}

		return results;
	}

	/// <summary>A line of the paired program, with the job it ran under.</summary>
	public static PairedRow Parse(string job, string line)
	{
		var cells = line.Split('\t');
		if (cells.Length != 8)
		{
			throw new FormatException($"Expected 8 tab-separated cells in '{line}'");
		}

		var slash = cells[0].IndexOf('/', StringComparison.Ordinal);
		return new PairedRow(
			$"{job} {cells[0][..slash]} {cells[0][(slash + 1)..]}",
			int.Parse(cells[1], CultureInfo.InvariantCulture),
			double.Parse(cells[3], CultureInfo.InvariantCulture),
			double.Parse(cells[4], CultureInfo.InvariantCulture),
			double.Parse(cells[5], CultureInfo.InvariantCulture),
			long.Parse(cells[6], CultureInfo.InvariantCulture),
			long.Parse(cells[7], CultureInfo.InvariantCulture));
	}

	/// <summary>Publishes the paired program to <c>.artifacts/bench/paired-&lt;name&gt;</c> and returns the file to run.</summary>
	private static string Publish(string name, string[] options)
	{
		var folder = Repository.Resolve(".artifacts/bench/paired-" + name);
		var native = options.Length > 0;
		_ = Execute("dotnet", ["publish", Repository.Resolve(Project), "-c", "Release", "-o", folder, $"-p:PublishAot={native}", .. options]);
		var file = Path.Combine(folder, "SplashTheMusical.Benchmarks.Paired");
		return native ? file + (OperatingSystem.IsWindows() ? ".exe" : "") : file + ".dll";
	}

	/// <summary>Runs a program and returns the lines it writes, with its error output passed through.</summary>
	private static List<string> Execute(string program, IEnumerable<string> arguments, IReadOnlyDictionary<string, string>? environment = null)
	{
		var start = new ProcessStartInfo(program) { RedirectStandardOutput = true, UseShellExecute = false };
		foreach (var argument in arguments)
		{
			start.ArgumentList.Add(argument);
		}

		foreach (var (name, value) in environment ?? new Dictionary<string, string>())
		{
			start.Environment[name] = value;
		}

		using var process = Process.Start(start) ?? throw new InvalidOperationException($"Could not start {program}");
		var lines = new List<string>();
		while (process.StandardOutput.ReadLine() is { } line)
		{
			Console.WriteLine(line);
			lines.Add(line);
		}

		process.WaitForExit();
		if (process.ExitCode != 0)
		{
			throw new InvalidOperationException($"{program} {string.Join(' ', start.ArgumentList)} exited with {process.ExitCode}");
		}

		return lines;
	}
}
