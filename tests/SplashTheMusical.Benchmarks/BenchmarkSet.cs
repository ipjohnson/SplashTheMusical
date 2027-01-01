using System.Security.Cryptography;
using System.Text;

namespace SplashTheMusical.Benchmarks;

/// <summary>One source of the benchmark set.</summary>
/// <param name="Type">The corpus folder of the diagram type.</param>
/// <param name="Size"><c>small</c>, <c>medium</c> or <c>large</c>.</param>
/// <param name="CorpusCase">The corpus path of the case, without its extension.</param>
/// <param name="Source">The text of the case.</param>
public sealed record BenchmarkCase(string Type, string Size, string CorpusCase, string Source)
{
	/// <summary>The name a result row carries, such as <c>pie-small</c>.</summary>
	public string Id => Type + "-" + Size;

	/// <summary>The extension of the case's file: <c>.mmd</c>, or the type's own, such as <c>.mockup</c> or <c>.figure</c>, for a case of <see cref="StmBenchmarks.Own"/>.</summary>
	public string Extension { get; init; } = ".mmd";

	/// <summary>The case's file, relative to the repository root.</summary>
	public string File => "corpus/" + CorpusCase + Extension;
}

/// <summary>
/// The fixed benchmark set: a small, a medium and a large case of each diagram type, named in <c>corpus/benchmarks/cases.txt</c>.
/// The cases stay in their corpus folders, because the oracle and the harness treat every .mmd under <c>corpus</c> as a case.
/// </summary>
public static class BenchmarkSet
{
	/// <summary>The manifest, relative to the repository root.</summary>
	public const string Manifest = "corpus/benchmarks/cases.txt";

	/// <summary>The sizes, in the order the manifest lists them.</summary>
	public static readonly string[] Sizes = ["small", "medium", "large"];

	/// <summary>Reads the manifest and the cases it names, and fails when a case's text no longer matches its recorded hash.</summary>
	public static IReadOnlyList<BenchmarkCase> Load()
	{
		var corpus = Repository.Resolve("corpus");
		var cases = new List<BenchmarkCase>();
		foreach (var line in File.ReadLines(Repository.Resolve(Manifest)))
		{
			if (line.Length == 0 || line[0] == '#')
			{
				continue;
			}

			var cells = line.Split('\t');
			if (cells.Length != 4)
			{
				throw new FormatException($"{Manifest}: expected type, size, case and hash in '{line}'");
			}

			var source = Read(corpus, cells[2]);
			if (Hash(source) != cells[3])
			{
				throw new InvalidOperationException($"{Manifest}: {cells[2]} hashes to {Hash(source)}, not {cells[3]}. Run mise run bench-select.");
			}

			cases.Add(new BenchmarkCase(cells[0], cells[1], cells[2], source));
		}

		return cases;
	}

	/// <summary>The environment variable that limits a run to the cases whose id contains it, such as <c>pie</c> or <c>-small</c>.</summary>
	public const string FilterVariable = "STM_BENCH_CASES";

	/// <summary>The cases a run measures: the set, or the part of it <see cref="FilterVariable"/> names.</summary>
	public static IEnumerable<BenchmarkCase> Selected() =>
		Environment.GetEnvironmentVariable(FilterVariable) is { Length: > 0 } filter
			? Load().Where(c => c.Id.Contains(filter, StringComparison.Ordinal))
			: Load();

	/// <summary>
	/// The environment variable that limits a run to the <c>case/stage</c> parameters it lists, separated by commas, such as
	/// <c>flowchart-small/parse,state-medium/parse</c>, so that one row can be measured on its own.
	/// </summary>
	public const string ParameterVariable = "STM_BENCH_PARAMETERS";

	/// <summary>Whether a run measures a <c>case/stage</c> parameter, which it does unless <see cref="ParameterVariable"/> leaves it out.</summary>
	public static bool Measures(string parameter) => Measures(Environment.GetEnvironmentVariable(ParameterVariable), parameter);

	/// <summary>Whether a list of <c>case/stage</c> parameters, as <see cref="ParameterVariable"/> holds it, keeps a parameter.</summary>
	/// <param name="list">The comma-separated list, or null or empty for every parameter.</param>
	/// <param name="parameter">A parameter such as <c>flowchart-small/parse</c>.</param>
	public static bool Measures(string? list, string parameter) =>
		string.IsNullOrEmpty(list) || list.Split(',').Contains(parameter, StringComparer.Ordinal);

	/// <summary>The case with an id such as <c>pie-small</c>, of the manifest or of <see cref="StmBenchmarks.Own"/>.</summary>
	public static BenchmarkCase Find(string id) =>
		Load().Concat(StmBenchmarks.Own).FirstOrDefault(c => c.Id == id) ?? throw new ArgumentException($"{Manifest} has no case {id}, and neither has StmBenchmarks.Own", nameof(id));

	/// <summary>
	/// The cases of <see cref="StmBenchmarks.Own"/> a run measures: all of them, or those whose id contains
	/// <see cref="FilterVariable"/>.
	/// </summary>
	public static IEnumerable<BenchmarkCase> SelectedOwn() =>
		Environment.GetEnvironmentVariable(FilterVariable) is { Length: > 0 } filter
			? StmBenchmarks.Own.Where(c => c.Id.Contains(filter, StringComparison.Ordinal))
			: StmBenchmarks.Own;

	/// <summary>The text of a corpus case, decoded as the oracle reads it.</summary>
	public static string Read(string corpus, string name) =>
		Encoding.UTF8.GetString(File.ReadAllBytes(Path.Combine(corpus, name.Replace('/', Path.DirectorySeparatorChar) + ".mmd")));

	/// <summary>The first 16 hex digits of the SHA-256 of the text with CRLF folded to LF, as the oracle's facts files record it.</summary>
	public static string Hash(string source) =>
		Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(source.Replace("\r\n", "\n", StringComparison.Ordinal))))[..16];

	/// <summary>The header of the manifest, which says how <see cref="Select"/> picks the cases.</summary>
	public static readonly string[] Header =
	[
		"# The benchmark set: a small, a medium and a large case of each diagram type, by corpus path.",
		"# Rewrite with: mise run bench-select. The hash is the one the case's facts file records.",
		"# A case is one mermaid.js accepts, and where a case of the type passes, one Mermaider draws: Mermaider renders it without",
		"# an exception, and for a type STM measures, the text elements of Mermaider's SVG hold every word of the labels STM's document",
		"# model has for the diagram's nodes, edges, messages and entities. A word is a run of letters and digits, compared without case.",
		"# MermaiderDrawing holds the rule. A case already listed stays while it passes, and the others are the 10th, 50th and 95th",
		"# percentile by length of the cases that pass.",
		"# type\tsize\tcase\thash",
	];

	/// <summary>
	/// Picks the set from the corpus and rewrites the manifest. For each type it takes the cases mermaid.js accepts and prefers the
	/// ones <paramref name="baseline"/> draws. A case the manifest lists for a size stays while it is one of those. The other sizes
	/// get the 10th, 50th and 95th percentile by length, or the nearest case to it that the type does not list yet.
	/// </summary>
	/// <returns>The number of cases written.</returns>
	public static int Select(Func<string, bool> baseline)
	{
		var corpus = Repository.Resolve("corpus");
		var manifest = Repository.Resolve(Manifest);
		var listed = new Dictionary<(string Type, string Size), string>();
		if (File.Exists(manifest))
		{
			foreach (var cells in File.ReadLines(manifest).Where(l => l.Length > 0 && l[0] != '#').Select(l => l.Split('\t')).Where(c => c.Length == 4))
			{
				listed[(cells[0], cells[1])] = cells[2];
			}
		}

		var lines = new List<string>(Header);

		foreach (var folder in Directory.EnumerateDirectories(corpus).Order(StringComparer.Ordinal))
		{
			var type = Path.GetFileName(folder);
			var accepted = Directory.EnumerateFiles(folder, "*.mmd")
				.Select(f => type + "/" + Path.GetFileNameWithoutExtension(f))
				.Where(name => Accepted(corpus, name))
				.Select(name => (Name: name, Source: Read(corpus, name)))
				.OrderBy(c => c.Source.Length)
				.ThenBy(c => c.Name, StringComparer.Ordinal)
				.ToList();
			if (accepted.Count == 0)
			{
				continue;
			}

			var drawn = accepted.Where(c => baseline(c.Source)).ToList();
			var pool = drawn.Count > 0 ? drawn : accepted;
			var picks = new (string Name, string Source)?[Sizes.Length];
			for (var i = 0; i < Sizes.Length; i++)
			{
				if (listed.TryGetValue((type, Sizes[i]), out var name) && pool.FindIndex(c => c.Name == name) is >= 0 and var kept && !picks.Any(p => p?.Name == name))
				{
					picks[i] = pool[kept];
				}
			}

			int[] percentiles = [10, 50, 95];
			for (var i = 0; i < Sizes.Length; i++)
			{
				if (picks[i] is null)
				{
					var target = Math.Min(pool.Count - 1, pool.Count * percentiles[i] / 100);
					var free = Enumerable.Range(0, pool.Count).Where(j => !picks.Any(p => p?.Name == pool[j].Name)).ToList();
					picks[i] = pool[free.Count == 0 ? target : free.MinBy(j => Math.Abs(j - target))];
				}

				lines.Add($"{type}\t{Sizes[i]}\t{picks[i]!.Value.Name}\t{Hash(picks[i]!.Value.Source)}");
			}
		}

		Directory.CreateDirectory(Path.GetDirectoryName(manifest)!);
		File.WriteAllText(manifest, string.Join('\n', lines) + "\n");
		return lines.Count - Header.Length;
	}

	private static bool Accepted(string corpus, string name)
	{
		var facts = Path.Combine(corpus, name.Replace('/', Path.DirectorySeparatorChar) + ".facts.txt");
		return File.Exists(facts) && File.ReadLines(facts).Any(line => line == "accept\tyes");
	}
}
