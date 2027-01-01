using System.Globalization;
using System.Text;
using BenchmarkDotNet.Attributes;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// STM's stages on a generated JSON document of <see cref="Lines"/> lines, drawn as the diagram type <c>data</c>.
/// mermaid.js and Mermaider have no such type, and no budget holds these rows.
/// </summary>
public class DataBenchmarks
{
	/// <summary>The lines of <see cref="Document"/>, without its keyword line.</summary>
	public const int Lines = 10_000;

	/// <summary>The case of the result file's rows.</summary>
	public const string CaseId = "data-10000-lines";

	/// <summary>The lines of one record of the list <c>orders</c>.</summary>
	private const int RecordLines = 8;

	private static readonly string[] Customers = ["Ada", "Ben", "Chloe", "Dev", "Edith"];

	private static readonly string[] Items = ["espresso", "scone", "tea", "beans", "filter", "mug"];

	private static readonly string[] Cities = ["Lund", "Bergen", "Turku"];

	private static readonly RenderOptions OrdersFocus = new() { Focus = "orders" };

	private static readonly RenderOptions RecordFocus = new() { Focus = "orders > 600" };

	/// <summary>
	/// The stages. <c>parse</c> reads the document, and each render starts from the source: <c>render</c> draws the root,
	/// <c>render-list</c> the first page of the list of records, and <c>render-record</c> one record.
	/// </summary>
	private static readonly (string Name, Func<string, object> Run)[] StageList =
	[
		("parse", source => Mermaid.Default.Parse(source)),
		("render", source => Mermaid.Default.RenderSvg(source)),
		("render-list", source => Mermaid.Default.RenderSvg(source, OrdersFocus)),
		("render-record", source => Mermaid.Default.RenderSvg(source, RecordFocus)),
	];

	private string _source = "";
	private Func<string, object> _run = null!;

	public static IEnumerable<string> Stages() => StageList.Select(s => s.Name);

	[ParamsSource(nameof(Stages))]
	public string Stage { get; set; } = "";

	[GlobalSetup]
	public void Setup()
	{
		_source = Document();
		_run = StageList.Single(s => s.Name == Stage).Run;
	}

	[Benchmark(Description = "stage")]
	public object Run() => _run(_source);

	/// <summary>
	/// A made-up shop's data: a root of a few keys, one a list of more than a thousand orders and one a map that nests
	/// four levels.
	/// </summary>
	public static string Document()
	{
		const string Head = """
			{
			  "name": "Harbour Books",
			  "currency": "EUR",
			  "open": true,
			  "address": {
			    "street": "12 Harbour Rd",
			    "city": "Lund"
			  },
			  "branches": {
			    "central": {
			      "floors": {
			        "ground": { "shelves": 40, "sections": ["maps", "travel"] },
			        "first": { "shelves": 32, "sections": ["poetry", "drama"] }
			      },
			      "hours": { "weekdays": "9-20", "saturday": "10-17" }
			    }
			  },
			  "orders": [

			""";
		const string Tail = "  ],\n  \"tags\": [\"books\", \"coffee\"]\n}\n";
		var text = new StringBuilder("json\n").Append(Head.ReplaceLineEndings("\n"));
		var left = Lines - Count(Head) - Count(Tail);
		// The lines a record does not fill are the last record's notes.
		var records = left / RecordLines;
		var notes = left % RecordLines;
		for (var i = 0; i < records; i++)
		{
			text.Append(CultureInfo.InvariantCulture, $"    {{\n      \"id\": {1041 + i},\n      \"customer\": \"{Customers[i % Customers.Length]}\",\n      \"total\": {(i % 97) + 0.25},\n");
			text.Append(CultureInfo.InvariantCulture, $"      \"paid\": {(i % 3 == 0 ? "false" : "true")},\n      \"items\": [\"{Items[i % Items.Length]}\", \"{Items[(i + 2) % Items.Length]}\"],\n");
			for (var n = 0; i == records - 1 && n < notes; n++)
			{
				text.Append(CultureInfo.InvariantCulture, $"      \"note{n}\": \"Leave at the door\",\n");
			}

			text.Append(CultureInfo.InvariantCulture, $"      \"delivery\": {{ \"street\": \"{(i % 80) + 1} Mill Lane\", \"city\": \"{Cities[i % Cities.Length]}\" }}\n    }}{(i < records - 1 ? "," : "")}\n");
		}

		return text.Append(Tail).ToString();
	}

	private static int Count(string text) => text.Count(c => c == '\n');

	/// <summary>Runs the benchmarks and writes the result file.</summary>
	public static void Write(string path, IReadOnlyList<string> jobs)
	{
		var summary = Runs.Execute<DataBenchmarks>(jobs);
		var chars = Document().Length;
		var rows = Runs.Results(summary)
			.Select(r => new ResultRow(r.Benchmark.Job.Id, CaseId, (string)r.Benchmark.Parameters["Stage"], chars, r.Nanoseconds, r.Bytes));
		ResultFile.Write(
			path,
			"A large data document",
			$"STM's stages on a generated JSON document of {Lines} lines. Written by `dotnet run --project tests/SplashTheMusical.Benchmarks -c Release -- data`. No budget holds these rows.",
			Runs.Properties(summary, jobs),
			rows);
	}
}
