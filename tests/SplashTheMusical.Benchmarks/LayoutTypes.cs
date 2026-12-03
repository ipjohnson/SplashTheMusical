using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Benchmarks;

/// <summary>
/// The types the runtime's allocation ticks name while a case of <see cref="LayoutCases"/> is laid out with a reused
/// <see cref="DagreScratch"/>, by the dagre port or by one stage of <see cref="LayeredStages"/>, or with new buffers
/// for the stages <c>dagre-new</c> and <c>layered-new</c>, as
/// <see cref="RenderSplit.Types"/> prints them for a render's stage.
/// </summary>
internal static class LayoutTypes
{
	public static int Print(TextWriter output, string name, string stage)
	{
		var action = Action(name, stage);
		for (var i = 0; i < 3; i++)
		{
			action();
		}

		return RenderSplit.Ticks(output, $"{name} {stage}", action);
	}

	/// <summary>Runs the layout for the seconds given and prints the mean time of a call, for a profiler to sample.</summary>
	public static int Time(TextWriter output, string name, string stage, double seconds)
	{
		var action = Action(name, stage);
		var watch = System.Diagnostics.Stopwatch.StartNew();
		var calls = 0;
		while (watch.Elapsed.TotalSeconds < seconds)
		{
			action();
			calls++;
		}

		output.WriteLine($"{name} {stage}: {watch.Elapsed.TotalNanoseconds / calls:F0} ns per call, {calls} calls");
		return 0;
	}

	private static Action Action(string name, string stage)
	{
		var c = LayoutCases.Get(name);
		Action action;
		if (stage == "dagre")
		{
			var scratch = new DagreScratch();
			action = () => LayoutCases.Dagre(c, scratch);
		}
		else if (stage == "layered")
		{
			var scratch = new DagreScratch();
			action = () => LayoutCases.Layered(c, scratch);
		}
		else if (stage == "dagre-new")
		{
			action = () => LayoutCases.Dagre(c, null);
		}
		else if (stage == "layered-new")
		{
			action = () => LayoutCases.Layered(c, null);
		}
		else
		{
			var graphs = LayeredStages.Prepare(c, stage, reused: true);
			action = () => LayeredStages.Run(stage, c, graphs);
		}

		return action;
	}
}
