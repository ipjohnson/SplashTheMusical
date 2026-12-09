using System.Buffers;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace SplashTheMusical.Conformance;

/// <param name="Fact">The fact's kind and the fields that name what the text belongs to, such as <c>attribute Ledger</c>.</param>
/// <param name="Oracle">mermaid.js's text, or null when mermaid.js has no text that pairs with STM's.</param>
/// <param name="Stm">STM's text, or null when STM has no text that pairs with mermaid.js's.</param>
public sealed record LabelDifference(Level Level, string Fact, string? Oracle, string? Stm);

/// <summary>
/// The labels of each corpus case that read differently in STM's facts and mermaid.js's, taken from the L1 and L2
/// differences of its comparison, with the ledger entry of the level each one fails. CI writes the report for the
/// documentation site's comparison pages, and site/README.md describes the file.
/// </summary>
public static class LabelReport
{
	/// <summary>The environment variable that names the file <see cref="LedgerTests"/> writes the report to.</summary>
	public const string Variable = "STM_LABEL_REPORT";

	// A fact that holds drawn text: its kind, the field of the text and the fields that name what the text belongs to.
	private sealed record TextFact(string Kind, int Text, int[] Identity);

	private static readonly TextFact Label = new("label", 1, []);

	private static readonly TextFact[] Flowchart = [new("node", 2, [1]), new("group", 2, [1]), new("edge", 6, [1, 2]), new("note", 2, [1])];

	// Most types have label facts. These types have none, and their drawn text is a field of these facts.
	private static readonly Dictionary<string, TextFact[]> TextFacts = new(StringComparer.Ordinal)
	{
		["flowchart"] = Flowchart,
		["state"] = Flowchart,
		["swimlanes"] = Flowchart,
		["class"] =
		[
			new("class", 2, [1]),
			new("annotation", 2, [1]),
			new("attribute", 2, [1]),
			new("method", 2, [1]),
			new("note", 2, [1]),
			new("relation", 6, [1, 2]),
		],
		["sequence"] =
		[
			new("actor", 2, [1]),
			new("box", 1, [2]),
			new("message", 5, [1, 2]),
			new("note", 3, [1, 2]),
			new("block", 2, [1]),
			new("divider", 1, []),
		],
	};

	/// <summary>
	/// The label differences of one case. Within a fact and level, a text on both sides is no label difference, because
	/// its line differs in another field. Each remaining text of mermaid.js pairs with STM's that shares the longest
	/// prefix with it, and a text without a partner has null on the other side. A pair without text on either side, such
	/// as an unlabelled edge whose ends differ, is no label difference. A gitGraph text that looks like a
	/// generated commit id is left out, because mermaid.js draws random digits there.
	/// </summary>
	public static IReadOnlyList<LabelDifference> Differences(CaseComparison result)
	{
		var kinds = TextFacts.GetValueOrDefault(result.Type, []);
		var groups = new Dictionary<(Level Level, string Fact), (List<string> Oracle, List<string> Stm)>();
		foreach (var level in new[] { Level.L1, Level.L2 })
		{
			foreach (var difference in result[level].Differences)
			{
				var fields = difference.Line.Split('\t');
				var fact = fields[0] == Label.Kind ? Label : kinds.FirstOrDefault(k => k.Kind == fields[0]);
				if (fact is null)
				{
					continue;
				}

				var text = Field(fields, fact.Text);
				if (result.Type == "git" && GitFacts.LooksGenerated(text))
				{
					continue;
				}

				var name = string.Join(' ', [fact.Kind, .. fact.Identity.Select(i => Field(fields, i))]).TrimEnd();
				if (!groups.TryGetValue((level, name), out var texts))
				{
					groups[(level, name)] = texts = ([], []);
				}

				(difference.Missing ? texts.Oracle : texts.Stm).Add(text);
			}
		}

		return
		[
			.. groups
				.OrderBy(g => g.Key.Level)
				.ThenBy(g => g.Key.Fact, StringComparer.Ordinal)
				.SelectMany(g =>
					Pair(g.Value.Oracle, g.Value.Stm)
						.Where(p => !string.IsNullOrEmpty(p.Oracle) || !string.IsNullOrEmpty(p.Stm))
						.Select(p => new LabelDifference(g.Key.Level, g.Key.Fact, p.Oracle, p.Stm))
				),
		];
	}

	/// <summary>
	/// The report as JSON: an object with a key per case that has a label difference, in order, whose value is the list
	/// of its differences. Each has <c>level</c>, <c>fact</c>, <c>oracle</c> and <c>stm</c>, and <c>ledger</c> with the
	/// <c>category</c>, <c>issue</c> and <c>comment</c> of the ledger entry of its case and level, or null when no ledger
	/// lists it.
	/// </summary>
	public static string Json(IEnumerable<CaseComparison> results, IReadOnlyList<Ledger> ledgers)
	{
		var entries = new Dictionary<(string Type, string Case, Level Level), (Ledger Ledger, LedgerEntry Entry)>();
		foreach (var ledger in ledgers)
		{
			foreach (var entry in ledger.Entries)
			{
				entries[(ledger.Type, entry.Case, entry.Level)] = (ledger, entry);
			}
		}

		var buffer = new ArrayBufferWriter<byte>();
		using (var json = new Utf8JsonWriter(buffer, new JsonWriterOptions { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping }))
		{
			json.WriteStartObject();
			foreach (var result in results.OrderBy(r => r.Name.Replace('\\', '/'), StringComparer.Ordinal))
			{
				var differences = Differences(result);
				if (differences.Count == 0)
				{
					continue;
				}

				var name = result.Name.Replace('\\', '/');
				json.WriteStartArray(name);
				foreach (var difference in differences)
				{
					json.WriteStartObject();
					json.WriteString("level", difference.Level.ToString());
					json.WriteString("fact", difference.Fact);
					json.WriteString("oracle", difference.Oracle);
					json.WriteString("stm", difference.Stm);
					if (entries.TryGetValue((result.Type, name[(result.Type.Length + 1)..], difference.Level), out var listed))
					{
						json.WriteStartObject("ledger");
						json.WriteString("category", Category(listed.Entry.Category));
						json.WriteString("issue", listed.Entry.Issue);
						json.WriteString("comment", Comment(listed.Ledger, listed.Entry));
						json.WriteEndObject();
					}
					else
					{
						json.WriteNull("ledger");
					}

					json.WriteEndObject();
				}

				json.WriteEndArray();
			}

			json.WriteEndObject();
		}

		return Encoding.UTF8.GetString(buffer.WrittenSpan) + "\n";
	}

	/// <summary>Writes the report of the committed ledgers to the file <see cref="Variable"/> names, when it is set.</summary>
	public static void WriteIfRequested(IReadOnlyList<CaseComparison> results)
	{
		if (Environment.GetEnvironmentVariable(Variable) is not { Length: > 0 } path)
		{
			return;
		}

		// LedgerTests reports a ledger's problems, so the report is written with the entries that parse.
		var ledgers = LedgerFolder.Read(LedgerFolder.Root, []);
		_ = Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
		File.WriteAllText(path, Json(results, ledgers));
	}

	private static string Field(string[] fields, int index) => index < fields.Length ? fields[index] : "";

	private static IEnumerable<(string? Oracle, string? Stm)> Pair(List<string> oracle, List<string> stm)
	{
		var left = new List<string>(stm);
		var unmatched = oracle.Where(text => !left.Remove(text)).ToList();
		foreach (var text in unmatched)
		{
			if (left.Count == 0)
			{
				yield return (text, null);
				continue;
			}

			var best = 0;
			for (var i = 1; i < left.Count; i++)
			{
				if (text.AsSpan().CommonPrefixLength(left[i]) > text.AsSpan().CommonPrefixLength(left[best]))
				{
					best = i;
				}
			}

			yield return (text, left[best]);
			left.RemoveAt(best);
		}

		foreach (var text in left)
		{
			yield return (null, text);
		}
	}

	private static string Category(LedgerCategory category) =>
		category switch
		{
			LedgerCategory.Bug => "bug",
			LedgerCategory.ByDesign => "by-design",
			_ => "out-of-scope",
		};

	// The comment lines below the entry's category line, without their #, as one paragraph.
	private static string? Comment(Ledger ledger, LedgerEntry entry) =>
		ledger.Comments.GetValueOrDefault(new LedgerGroup(entry.Category, entry.Issue)) is { Count: > 0 } lines
			? string.Join(' ', lines.Select(l => l.TrimStart('#').Trim()))
			: null;
}
