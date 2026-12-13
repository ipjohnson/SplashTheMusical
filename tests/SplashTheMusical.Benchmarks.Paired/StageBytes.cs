using System.Globalization;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// The <c>stages</c> mode: the bytes and nanoseconds of each stage of <see cref="LayeredStages"/> in a layout with a
/// reused scratch, the sum of the bytes, and the dagre port's whole layout with a reused scratch, on each case of
/// <see cref="LayoutCases"/>.
/// </summary>
internal static class StageBytes
{
	private const int Layouts = 200;

	/// <summary>Prints one tab-separated line per case: its name, then <c>stage=bytes/ns</c> for each stage the case reaches, the sum and the dagre port's bytes.</summary>
	public static int Run(string[] args)
	{
		var names = args.Length > 0 ? args : LayoutCases.Names;
		foreach (var name in names)
		{
			var c = LayoutCases.Get(name);
			var (bytes, nanoseconds) = LayeredStages.Measure(c, Layouts);
			var line = new List<string> { name };
			long sum = 0;
			for (var s = 0; s < LayeredStages.Names.Count; s++)
			{
				if (bytes[s] == 0 && nanoseconds[s] == 0)
				{
					continue;
				}

				line.Add(string.Create(CultureInfo.InvariantCulture, $"{LayeredStages.Names[s]}={bytes[s]}/{nanoseconds[s]:F0}"));
				sum += bytes[s];
			}

			var scratch = new DagreScratch();
			var dagre = PairedTiming.Bytes(() => LayoutCases.Dagre(c, scratch));
			line.Add(string.Create(CultureInfo.InvariantCulture, $"sum={sum}"));
			line.Add(string.Create(CultureInfo.InvariantCulture, $"dagre={dagre}"));
			Console.WriteLine(string.Join('\t', line));
		}

		return 0;
	}
}
