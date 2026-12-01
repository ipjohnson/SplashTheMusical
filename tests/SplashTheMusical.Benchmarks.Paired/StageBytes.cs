using System.Globalization;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// The <c>stages</c> mode: the bytes each stage of <see cref="LayeredStages"/> allocates alone with a reused scratch,
/// their sum over <see cref="LayeredStages.Added"/>, and the dagre port's whole layout with a reused scratch, on each
/// case of <see cref="LayoutCases"/> with edges. The design's cost table is these sums.
/// </summary>
internal static class StageBytes
{
	/// <summary>Prints one tab-separated line per case: its name, then <c>stage=bytes</c> for each stage that applies, the sum and the dagre port's bytes.</summary>
	public static int Run(string[] args)
	{
		var names = args.Length > 0 ? args : LayoutCases.Names;
		foreach (var name in names)
		{
			var c = LayoutCases.Get(name);
			if (c.Edges == 0)
			{
				continue;
			}

			var line = new List<string> { name };
			long sum = 0;
			foreach (var stage in LayeredStages.Names.Where(s => LayeredStages.Applies(c, s)))
			{
				var graphs = LayeredStages.Prepare(c, stage, reused: true);
				var bytes = Bytes(() => LayeredStages.Run(stage, c, graphs));
				line.Add(string.Create(CultureInfo.InvariantCulture, $"{stage}={bytes}"));
				if (LayeredStages.Added.Contains(stage))
				{
					sum += bytes;
				}
			}

			var scratch = new DagreScratch();
			var dagre = Bytes(() => LayoutCases.Dagre(c, scratch));
			line.Add(string.Create(CultureInfo.InvariantCulture, $"sum={sum}"));
			line.Add(string.Create(CultureInfo.InvariantCulture, $"dagre={dagre}"));
			Console.WriteLine(string.Join('\t', line));
		}

		return 0;
	}

	private static long Bytes(Func<object> call)
	{
		for (var i = 0; i < 3; i++)
		{
			GC.KeepAlive(call());
		}

		var before = GC.GetAllocatedBytesForCurrentThread();
		GC.KeepAlive(call());
		return GC.GetAllocatedBytesForCurrentThread() - before;
	}
}
