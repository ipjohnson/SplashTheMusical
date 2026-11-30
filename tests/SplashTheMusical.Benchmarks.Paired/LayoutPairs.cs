using System.Globalization;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks.Paired;

/// <summary>
/// The <c>layout</c> mode: times the layered engine against the dagre port on cases of <see cref="LayoutCases"/> in
/// alternating rounds, and counts the bytes one layout of each allocates. A case is laid out with new buffers when its
/// scratch is <c>none</c>, and with a <see cref="DagreScratch"/> per engine that the layouts before it used when it is
/// <c>reused</c>.
/// </summary>
internal static class LayoutPairs
{
	/// <summary>
	/// Prints one tab-separated line per <c>case/scratch</c>: the parameter, the rounds, the calls per round and side, the
	/// engine's and the dagre port's median ns per layout, the median ratio of the engine's time to the port's, and the
	/// bytes one layout of each allocates. With <c>--bytes-only</c> the rounds are 0 and the times are 0.
	/// </summary>
	public static int Run(string[] args)
	{
		var warmup = TimeSpan.FromMilliseconds(500);
		var rounds = 300;
		var round = TimeSpan.FromMilliseconds(5);
		var bytesOnly = false;
		var parameters = new List<string>();
		for (var i = 0; i < args.Length; i++)
		{
			switch (args[i])
			{
				case "--warmup-ms" when i + 1 < args.Length:
					warmup = TimeSpan.FromMilliseconds(int.Parse(args[++i], CultureInfo.InvariantCulture));
					break;
				case "--rounds" when i + 1 < args.Length:
					rounds = int.Parse(args[++i], CultureInfo.InvariantCulture);
					break;
				case "--round-ms" when i + 1 < args.Length:
					round = TimeSpan.FromMilliseconds(double.Parse(args[++i], CultureInfo.InvariantCulture));
					break;
				case "--bytes-only":
					bytesOnly = true;
					break;
				case var parameter when !parameter.StartsWith("--", StringComparison.Ordinal) && parameter.Contains('/', StringComparison.Ordinal):
					parameters.Add(parameter);
					break;
				default:
					return Usage();
			}
		}

		if (parameters.Count == 0)
		{
			return Usage();
		}

		foreach (var parameter in parameters)
		{
			var slash = parameter.IndexOf('/', StringComparison.Ordinal);
			var c = LayoutCases.Get(parameter[..slash]);
			var (engineScratch, dagreScratch) = parameter[(slash + 1)..] switch
			{
				"none" => ((DagreScratch?)null, (DagreScratch?)null),
				"reused" => (new DagreScratch(), new DagreScratch()),
				_ => throw new ArgumentException($"Unknown scratch in {parameter}. Use none or reused."),
			};

			object Engine() => LayoutCases.Layered(c, engineScratch);
			object Dagre() => LayoutCases.Dagre(c, dagreScratch);

			var result = bytesOnly
				? new PairedResult(0, 0, 0, 0, 0)
				: PairedTiming.Measure(Engine, Dagre, warmup, rounds, round);
			var engineBytes = Bytes(Engine);
			var dagreBytes = Bytes(Dagre);
			Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
				$"{parameter}\t{result.Rounds}\t{result.Calls}\t{result.StmNanoseconds:R}\t{result.MermaiderNanoseconds:R}\t{result.Ratio:R}\t{engineBytes}\t{dagreBytes}"));
		}

		return 0;
	}

	/// <summary>The bytes the last of a few calls allocates, once the static constructors have run and a reused scratch has grown.</summary>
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

	private static int Usage()
	{
		Console.Error.WriteLine("""
			usage: SplashTheMusical.Benchmarks.Paired layout [--warmup-ms 500] [--rounds 300] [--round-ms 5] [--bytes-only] <case/scratch> ...
			Times the layered engine against the dagre port on each case in alternating rounds of one process, and counts the
			bytes one layout of each allocates. A case is a name of LayoutCases.Names, and scratch is none or reused.
			""");
		return 2;
	}
}
