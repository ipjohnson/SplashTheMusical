using System.Globalization;
using SplashTheMusical.Conformance;
using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The bytes each group of dagre phases allocates on the recorded layouts of <c>.dagre.txt</c> files: building the
/// layout graph, <see cref="DagreLayout.RunRankPhases"/>, <see cref="DagreLayout.RunOrderPhases"/> and
/// <see cref="DagreLayout.RunPositionPhases"/>. Each layout runs a few times first, so the count leaves out the JIT. A
/// layout is measured with new buffers, as a caller without a <see cref="DagreScratch"/> runs it, and with a scratch
/// that earlier layouts of the same graph used, as a render with a pooled scratch runs it.
/// </summary>
internal static class DagrePhases
{
	private const int Warmup = 20;

	public static int Print(IEnumerable<string> files, TextWriter output)
	{
		output.WriteLine("| File | Layout | Nodes | Edges | Scratch | Build | Rank | Order | Position | Total |");
		output.WriteLine("|---|---:|---:|---:|---|---:|---:|---:|---:|---:|");
		foreach (var file in files)
		{
			foreach (var record in DagreRecords.Read(Repository.Resolve(file)))
			{
				var scratch = new DagreScratch();
				foreach (var reused in new[] { false, true })
				{
					for (var i = 0; i < Warmup; i++)
					{
						_ = Measure(record.Input, reused ? scratch : null);
					}

					var (build, rank, order, position) = Measure(record.Input, reused ? scratch : null);
					output.WriteLine(string.Create(
						CultureInfo.InvariantCulture,
						$"| {Path.GetFileName(file)} | {record.Number} | {record.Input.Nodes.Count} | {record.Input.Edges.Count} | {(reused ? "reused" : "none")} | {build} | {rank} | {order} | {position} | {build + rank + order + position} |"));
				}
			}
		}

		return 0;
	}

	private static (long Build, long Rank, long Order, long Position) Measure(DagreInput input, DagreScratch? scratch)
	{
		var start = GC.GetAllocatedBytesForCurrentThread();
		var g = DagreLayout.BuildLayoutGraph(input, scratch: scratch);
		var built = GC.GetAllocatedBytesForCurrentThread();
		DagreLayout.RunRankPhases(g);
		var ranked = GC.GetAllocatedBytesForCurrentThread();
		DagreLayout.RunOrderPhases(g);
		var ordered = GC.GetAllocatedBytesForCurrentThread();
		DagreLayout.RunPositionPhases(g);
		var positioned = GC.GetAllocatedBytesForCurrentThread();
		return (built - start, ranked - built, ordered - ranked, positioned - ordered);
	}
}
