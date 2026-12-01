using System.Globalization;
using Mermaider;
using SplashTheMusical;
using SplashTheMusical.Benchmarks.Paired;

if (args is ["layout", .. var layout])
{
	return LayoutPairs.Run(layout);
}

if (args is ["stages", .. var stageCases])
{
	return StageBytes.Run(stageCases);
}

if (args is ["dump", .. var dumpFile])
{
	return LayoutDump.Run(dumpFile);
}

// Prints one tab-separated line per case/stage: the parameter, the rounds, the calls per round and side, STM's and
// Mermaider's median ns per call, and the median ratio of STM's time to Mermaider's.
var warmup = TimeSpan.FromMilliseconds(500);
var rounds = 300;
var round = TimeSpan.FromMilliseconds(5);
var pairs = new List<(string Parameter, string File)>();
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
		case var parameter when i + 1 < args.Length && !parameter.StartsWith("--", StringComparison.Ordinal):
			pairs.Add((parameter, args[++i]));
			break;
		default:
			return Usage();
	}
}

if (pairs.Count == 0)
{
	return Usage();
}

foreach (var (parameter, file) in pairs)
{
	var source = File.ReadAllText(file);
	var stage = parameter[(parameter.IndexOf('/', StringComparison.Ordinal) + 1)..];
	Func<object?> stm;
	Func<object?> mermaider;
	switch (stage)
	{
		case "parse":
			stm = () => Mermaid.Default.Parse(source);
			mermaider = () => MermaidRenderer.Parse(source);
			break;
		case "render":
			stm = () => Mermaid.Default.RenderSvg(source);
			mermaider = () => MermaidRenderer.RenderSvg(source);
			break;
		default:
			Console.Error.WriteLine($"Unknown stage in {parameter}. Use parse or render.");
			return 2;
	}

	var result = PairedTiming.Measure(stm, mermaider, warmup, rounds, round);
	Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
		$"{parameter}\t{result.Rounds}\t{result.Calls}\t{result.StmNanoseconds:R}\t{result.MermaiderNanoseconds:R}\t{result.Ratio:R}"));
}

return 0;

static int Usage()
{
	Console.Error.WriteLine("""
		usage: SplashTheMusical.Benchmarks.Paired [--warmup-ms 500] [--rounds 300] [--round-ms 5] <case/stage> <source file> ...
		Times STM and Mermaider on each source in alternating rounds of one process.
		""");
	return 2;
}
