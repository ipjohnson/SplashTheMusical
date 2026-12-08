using System.Globalization;
using System.Text;

namespace SplashTheMusical.Conformance.Fuzzing;

/// <summary>A type's run in one shard: its seed, the sources it ran and the sources it was asked for.</summary>
public sealed record CrashShardRun(string Type, long Seed, long Sources, long Asked);

/// <summary>A find of one shard, as <see cref="CrashReport.WriteRun"/> writes it.</summary>
public sealed record CrashShardFind(string Type, string Signature, long Seed, long Index, string Source, string Problem, long Count);

/// <summary>The finds of every shard with one type and signature: the shortest source, and the sources of all shards that hit it.</summary>
/// <param name="Listed">Whether the issue already lists the signature.</param>
public sealed record MergedCrashFind(string Type, string Signature, long Seed, long Index, string Source, string Problem, long Count, bool Listed)
{
	public string Key => CrashReport.Key(Type, Signature);
}

/// <summary>
/// The finds of the shards of <c>fuzz-crash.yml</c>. Each shard writes its finds to a folder with <see cref="WriteRun"/>.
/// The merge reads every shard's folder, keeps one find per type and signature, and writes the run's summary and the
/// comments of the issue <see cref="IssueTitle"/> with the signatures it does not list yet.
/// </summary>
public static class CrashReport
{
	public const string IssueTitle = "Crash fuzz finds";

	public const string RunsFile = "runs.txt";

	public const string SummaryFile = "summary.md";

	/// <summary>The most characters of one comment. GitHub refuses a comment of more than 65,536.</summary>
	public const int CommentLength = 60_000;

	/// <summary>The most characters of a source a comment shows. The seed and index make the whole source.</summary>
	public const int SourceLength = 20_000;

	/// <summary>The issue lists a signature when its text holds the code span of this key.</summary>
	public static string Key(string type, string signature) => $"{type}: {signature}";

	/// <summary>
	/// Writes each find of a type's run to <c>&lt;type&gt;/&lt;index&gt;.mmd</c> and <c>.txt</c> in a shard's folder, and
	/// adds the run to its <see cref="RunsFile"/>. A shard writes each type as it ends, so a shard that times out keeps the
	/// types it ran.
	/// </summary>
	public static void WriteRun(string folder, long seed, long asked, CrashRun run)
	{
		foreach (var find in run.Finds)
		{
			var path = Path.Combine(folder, run.Type, find.Index.ToString(CultureInfo.InvariantCulture) + ".mmd");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.WriteAllText(path, find.Source);
			File.WriteAllText(Path.ChangeExtension(path, ".txt"), string.Create(CultureInfo.InvariantCulture, $"signature: {find.Signature}\nseed: {seed}\nindex: {find.Index}\ncount: {find.Count}\n\n{find.Problem}\n"));
		}

		Directory.CreateDirectory(folder);
		File.AppendAllText(Path.Combine(folder, RunsFile), string.Create(CultureInfo.InvariantCulture, $"{run.Type}\t{seed}\t{run.Sources}\t{asked}\n"));
	}

	/// <summary>The runs and finds of every shard folder under <paramref name="root"/>, which is a folder that holds a <see cref="RunsFile"/>.</summary>
	public static (IReadOnlyList<CrashShardRun> Runs, IReadOnlyList<CrashShardFind> Finds) Read(string root)
	{
		var runs = new List<CrashShardRun>();
		var finds = new List<CrashShardFind>();
		foreach (var file in Directory.EnumerateFiles(root, RunsFile, SearchOption.AllDirectories).Order(StringComparer.Ordinal))
		{
			var folder = Path.GetDirectoryName(file)!;
			foreach (var line in File.ReadAllLines(file))
			{
				var fields = line.Split('\t');
				if (fields.Length != 4)
				{
					continue;
				}

				var run = new CrashShardRun(fields[0], Number(fields[1]), Number(fields[2]), Number(fields[3]));
				runs.Add(run);
				var typeFolder = Path.Combine(folder, run.Type);
				if (!Directory.Exists(typeFolder))
				{
					continue;
				}

				foreach (var text in Directory.EnumerateFiles(typeFolder, "*.txt").Order(StringComparer.Ordinal))
				{
					var content = File.ReadAllText(text);
					var body = content.IndexOf("\n\n", StringComparison.Ordinal);
					var header = content[..body].Split('\n').Select(l => l.Split(": ", 2)).ToDictionary(p => p[0], p => p[1], StringComparer.Ordinal);
					if (Number(header["seed"]) != run.Seed)
					{
						continue;
					}

					finds.Add(new CrashShardFind(run.Type, header["signature"], run.Seed, Number(header["index"]), File.ReadAllText(Path.ChangeExtension(text, ".mmd")), content[(body + 2)..].TrimEnd('\n'), Number(header["count"])));
				}
			}
		}

		return (runs, finds);
	}

	/// <summary>
	/// One find per type and signature, in that order: the shortest source of all shards, with the lowest seed and index
	/// of equal lengths, and the sum of their counts.
	/// </summary>
	/// <param name="listed">The text of the issue and its comments.</param>
	public static IReadOnlyList<MergedCrashFind> Merge(IEnumerable<CrashShardFind> finds, string listed) =>
		[.. finds
			.GroupBy(f => Key(f.Type, f.Signature), StringComparer.Ordinal)
			.Select(g =>
			{
				var kept = g.OrderBy(f => f.Source.Length).ThenBy(f => f.Seed).ThenBy(f => f.Index).First();
				return new MergedCrashFind(kept.Type, kept.Signature, kept.Seed, kept.Index, kept.Source, kept.Problem, g.Sum(f => f.Count), listed.Contains(CodeSpan(g.Key), StringComparison.Ordinal));
			})
			.OrderBy(f => f.Type, StringComparer.Ordinal)
			.ThenBy(f => f.Signature, StringComparer.Ordinal)];

	/// <summary>The run's summary: the sources of each type and every signature, with whether the issue lists it.</summary>
	/// <param name="run">The run, such as a link to it and its commit.</param>
	public static string Summary(IReadOnlyList<CrashShardRun> runs, IReadOnlyList<MergedCrashFind> finds, string run)
	{
		var text = new StringBuilder();
		var fresh = finds.Count(f => !f.Listed);
		text.Append(CultureInfo.InvariantCulture, $"Crash fuzzing of {run}: {Count(finds.Count, "signature")}, {fresh} not listed in the issue {IssueTitle} before.\n\n");
		text.Append("| Type | Shards | Sources | Asked |\n|---|--:|--:|--:|\n");
		foreach (var type in runs.GroupBy(r => r.Type, StringComparer.Ordinal).OrderBy(g => g.Key, StringComparer.Ordinal))
		{
			text.Append(CultureInfo.InvariantCulture, $"| `{type.Key}` | {type.Count()} | {type.Sum(r => r.Sources)} | {type.Sum(r => r.Asked)} |\n");
		}

		if (finds.Count > 0)
		{
			text.Append("\n| Type | Signature | Sources | Seed | Index | |\n|---|---|--:|--:|--:|---|\n");
			foreach (var find in finds)
			{
				text.Append(CultureInfo.InvariantCulture, $"| `{find.Type}` | {CodeSpan(find.Signature).Replace("|", "\\|", StringComparison.Ordinal)} | {find.Count} | {find.Seed} | {find.Index} | {(find.Listed ? "listed" : "new")} |\n");
			}
		}

		var stopped = runs.Where(r => r.Sources < r.Asked).ToList();
		if (stopped.Count > 0)
		{
			text.Append(CultureInfo.InvariantCulture, $"\nThese runs stopped early, at the cap of {CrashFuzzer.MaxSignatures} signatures or on a source that did not return:\n\n");
			foreach (var r in stopped)
			{
				text.Append(CultureInfo.InvariantCulture, $"- `{r.Type}` with seed {r.Seed}: {r.Sources} of {r.Asked} sources\n");
			}
		}

		return text.ToString();
	}

	/// <summary>The comments that list the finds the issue does not list yet, each under <see cref="CommentLength"/>, or none.</summary>
	public static IReadOnlyList<string> Comments(IReadOnlyList<MergedCrashFind> finds, string run)
	{
		var fresh = finds.Where(f => !f.Listed).ToList();
		var comments = new List<string>();
		if (fresh.Count == 0)
		{
			return comments;
		}

		var comment = new StringBuilder();
		comment.Append(CultureInfo.InvariantCulture, $"Crash fuzzing of {run} found {Count(fresh.Count, "new signature")}.\n");
		foreach (var find in fresh)
		{
			var entry = Entry(find);
			if (comment.Length + entry.Length > CommentLength)
			{
				comments.Add(comment.ToString());
				comment.Clear();
				comment.Append(CultureInfo.InvariantCulture, $"Crash fuzzing of {run}, continued.\n");
			}

			comment.Append(entry);
		}

		comments.Add(comment.ToString());
		return comments;
	}

	/// <summary>A code span of <paramref name="text"/>, with a delimiter longer than any run of backticks in it.</summary>
	public static string CodeSpan(string text)
	{
		var longest = LongestBacktickRun(text);
		if (longest == 0)
		{
			return $"`{text}`";
		}

		var delimiter = new string('`', longest + 1);
		return $"{delimiter} {text} {delimiter}";
	}

	private static string Entry(MergedCrashFind find)
	{
		var text = new StringBuilder();
		var lines = find.Problem.Split('\n');
		text.Append(CultureInfo.InvariantCulture, $"\n#### {CodeSpan(find.Key)}\n\n");
		text.Append(CultureInfo.InvariantCulture, $"- Type: `{find.Type}`\n");
		text.Append(CultureInfo.InvariantCulture, $"- {(find.Signature == CrashFuzzer.Deadline ? "Deadline" : "Exception")}: {CodeSpan(lines[0])}\n");
		if (CrashFuzzer.FirstFrame(string.Join('\n', lines.Skip(1))) is { } frame)
		{
			text.Append(CultureInfo.InvariantCulture, $"- First frame: {CodeSpan(frame)}\n");
		}

		text.Append(CultureInfo.InvariantCulture, $"- Sources: {find.Count}\n");
		text.Append(CultureInfo.InvariantCulture, $"- Seed {find.Seed}, index {find.Index}: `STM_FUZZ_TYPES={find.Type} mise run fuzz-crash {find.Index + 1} {find.Seed}`\n\n");
		if (find.Source.Length > SourceLength)
		{
			text.Append(CultureInfo.InvariantCulture, $"The first {SourceLength} of its {find.Source.Length} characters:\n\n");
			text.Append(Fence(find.Source[..SourceLength]));
		}
		else
		{
			text.Append(Fence(find.Source));
		}

		return text.ToString();
	}

	private static string Fence(string text)
	{
		var fence = new string('`', Math.Max(3, LongestBacktickRun(text) + 1));
		return $"{fence}text\n{text.TrimEnd('\n')}\n{fence}\n";
	}

	private static int LongestBacktickRun(string text)
	{
		var longest = 0;
		var run = 0;
		foreach (var c in text)
		{
			run = c == '`' ? run + 1 : 0;
			longest = Math.Max(longest, run);
		}

		return longest;
	}

	private static string Count(int count, string noun) => count == 1 ? $"1 {noun}" : $"{count} {noun}s";

	private static long Number(string text) => long.Parse(text, CultureInfo.InvariantCulture);
}
