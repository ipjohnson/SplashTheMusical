using System.Globalization;
using SplashTheMusical.Benchmarks;

namespace SplashTheMusical.Tests.Diagrams.Architecture;

/// <summary>
/// The graphs of Fixtures/Fcose/layouts.txt that are corpus cases: the constraints mermaid's renderer built for each,
/// in its order, fcose's positions after its last run and the number of runs. tools/oracle/fcose-fixture.mjs writes the
/// file. Headless cytoscape has no renderer, so the <c>layoutstop</c> handler throws at <c>sourceEndpoint()</c> when an
/// edge's nodes differ on both axes, and the file then holds only the first run, where the browser runs twice.
/// </summary>
internal sealed record FcoseRecord(string Name, string Source, List<string> Constraints, Dictionary<string, (double X, double Y)> At, bool Failed)
{
	public int Runs { get; set; }

	public static IReadOnlyList<FcoseRecord> CorpusCases { get; } = Read();

	private static List<FcoseRecord> Read()
	{
		var lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Fcose", "layouts.txt"));
		var records = new List<FcoseRecord>();
		FcoseRecord? current = null;
		foreach (var line in lines)
		{
			var fields = line.Split('\t');
			switch (fields[0])
			{
				case "graph":
					var path = Repository.Resolve($"corpus/architecture/{fields[1]}.mmd");
					current = File.Exists(path) ? new FcoseRecord(fields[1], File.ReadAllText(path), [], new(StringComparer.Ordinal), false) : null;
					if (current is not null)
					{
						records.Add(current);
					}

					break;
				case "vertical" or "horizontal" or "relative":
					current?.Constraints.Add(line);
					break;
				case "run" when current is not null:
					current.At.Clear();
					current.Runs++;
					break;
				case "at" when current is not null:
					current.At[fields[1]] = (Number(fields[2]), Number(fields[3]));
					break;
				case "error" when current is not null:
					records[^1] = current with { Failed = true, Runs = current.Runs };
					current = records[^1];
					break;
			}
		}

		return records;
	}

	private static double Number(string text) => double.Parse(text, CultureInfo.InvariantCulture);
}
