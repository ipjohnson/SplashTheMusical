using System.Globalization;
using SplashTheMusical;
using SplashTheMusical.Benchmarks;
using SplashTheMusical.Benchmarks.Paired;

// Prints one tab-separated line per case/stage: the parameter, the rounds, the calls per round and side, STM's and the
// reference's median ns per call, the median ratio of STM's time to the reference's, and the bytes one call of each
// allocates. The reference is Mermaider's call, except for render-attributes, whose reference is STM's own render,
// render-classic, whose STM side is render and whose reference is STM's render of the same source in the classic look,
// render-dread, whose STM side is the render with layout: dread and whose reference is STM's render with the
// default layout, and render-own, whose STM side is the render of a type of STM's own, such as a mockup, and whose
// reference is Mermaider's render of the source --reference names.
// With --bytes-only the program warms up and skips the rounds, so the rounds, calls and times are 0.
var warmup = TimeSpan.FromMilliseconds(500);
var rounds = 300;
var round = TimeSpan.FromMilliseconds(5);
var bytesOnly = false;
string? reference = null;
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
		case "--bytes-only":
			bytesOnly = true;
			break;
		case "--reference" when i + 1 < args.Length:
			reference = File.ReadAllText(args[++i]);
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

var attributeOutput = new RenderOptions { Output = SvgOutput.Attributes };
foreach (var (parameter, file) in pairs)
{
	var source = File.ReadAllText(file);
	var stage = parameter[(parameter.IndexOf('/', StringComparison.Ordinal) + 1)..];
	Func<object?> stm;
	Func<object?> mermaider;
	switch (stage)
	{
		case "parse":
			stm = () => MermaidLook.Mermaid.Parse(source);
			mermaider = () => LenientMermaider.Parse(source);
			break;
		case "render":
			stm = () => MermaidLook.Mermaid.RenderSvg(source);
			mermaider = () => LenientMermaider.RenderSvg(source);
			break;
		case "render-attributes":
			stm = () => MermaidLook.Mermaid.RenderSvg(source, attributeOutput);
			mermaider = () => MermaidLook.Mermaid.RenderSvg(source);
			break;
		case ClassicLook.Stage:
			stm = () => MermaidLook.Mermaid.RenderSvg(source);
			mermaider = () => ClassicLook.Mermaid.RenderSvg(source);
			break;
		case DreadPair.Stage:
			stm = () => DreadPair.Mermaid.RenderSvg(source);
			mermaider = () => MermaidLook.Mermaid.RenderSvg(source);
			break;
		case OwnTypePair.Stage when reference is not null:
			stm = () => OwnTypePair.Mermaid.RenderSvg(source);
			mermaider = () => LenientMermaider.RenderSvg(reference);
			break;
		case OwnTypePair.Stage:
			Console.Error.WriteLine($"{parameter}: {OwnTypePair.Stage} needs --reference with the source Mermaider renders.");
			return 2;
		default:
			Console.Error.WriteLine($"Unknown stage in {parameter}. Use parse, render, render-attributes, {ClassicLook.Stage}, {DreadPair.Stage} or {OwnTypePair.Stage}.");
			return 2;
	}

	var result = bytesOnly
		? new PairedResult(0, 0, 0, 0, 0) { WarmupNanoseconds = PairedTiming.WarmUp(stm, mermaider, warmup) }
		: PairedTiming.Measure(stm, mermaider, warmup, rounds, round);
	Console.Error.WriteLine(string.Create(CultureInfo.InvariantCulture,
		$"{parameter}: warmup {result.WarmupNanoseconds / 1e6:F0} ms{(bytesOnly ? ", bytes only" : $", {result.CompiledDuringRounds} methods compiled during the rounds")}"));
	var stmBytes = PairedTiming.Bytes(stm);
	var mermaiderBytes = PairedTiming.Bytes(mermaider);
	Console.WriteLine(string.Create(CultureInfo.InvariantCulture,
		$"{parameter}\t{result.Rounds}\t{result.Calls}\t{result.StmNanoseconds:R}\t{result.MermaiderNanoseconds:R}\t{result.Ratio:R}\t{stmBytes}\t{mermaiderBytes}"));
}

return 0;

static int Usage()
{
	Console.Error.WriteLine("""
		usage: SplashTheMusical.Benchmarks.Paired [--warmup-ms 500] [--rounds 300] [--round-ms 5] [--bytes-only] [--reference <file>] <case/stage> <source file> ...
		Times STM and Mermaider on each source in alternating rounds of one process, and counts the bytes one call of each
		allocates. The stage is parse, render, render-attributes, which times STM's attribute output against its render, or
		render-classic, which times STM's render against its render of the same source in the classic look, or
		render-dread, which times STM's render with layout: dread against its render with the default layout, or
		render-own, which times STM's render of a type of its own, such as a mockup, against Mermaider's render of the
		--reference file. With --bytes-only it warms up, counts the bytes and times nothing.
		""");
	return 2;
}
