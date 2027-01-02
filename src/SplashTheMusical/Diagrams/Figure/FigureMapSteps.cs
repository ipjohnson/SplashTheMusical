namespace SplashTheMusical.Diagrams.Figure;

/// <summary>A step of a route with its number, which its mark under the map has and its mark on the line gets.</summary>
internal sealed class FigureNumberedStep(FigureMapStep step, int number, string? text)
{
	public FigureMapStep Step { get; } = step;

	/// <summary>The number, from 1 through every route of the figure. Two routes that share a step have one for it.</summary>
	public int Number { get; } = number;

	/// <summary>What happens: the step's own text, or else the first that a step of its number has, or <c>null</c>.</summary>
	public string? Text { get; } = text;
}

/// <summary>Numbers the steps of a map's routes.</summary>
internal static class FigureMapSteps
{
	/// <summary>
	/// The steps of each route in their order. A step has the number of an earlier route's when both go through the same
	/// parts in the same order. A route that takes one way twice has two numbers for it, because its numbers are its order,
	/// and the second time in one route is the second time in another.
	/// </summary>
	public static List<List<FigureNumberedStep>> Of(FigureDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);

		// A step may use either name of a part that has two.
		var firstNames = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (var block in document.Map?.Blocks() ?? [])
		{
			foreach (var name in block.Names)
			{
				_ = firstNames.TryAdd(name.Text, block.Names[0].Text);
			}
		}

		var numbers = new Dictionary<string, int>(StringComparer.Ordinal);
		var texts = new List<string?>();
		var found = new List<List<int>>();
		foreach (var route in document.Routes)
		{
			var times = new Dictionary<string, int>(StringComparer.Ordinal);
			var inRoute = new List<int>();
			foreach (var step in route.Steps)
			{
				// No name holds a line break.
				var way = string.Join("\n", step.Stops.ConvertAll(stop => firstNames.GetValueOrDefault(stop.Names[0], stop.Names[0])));
				times[way] = times.GetValueOrDefault(way) + 1;
				var key = $"{times[way]}\n{way}";
				if (!numbers.TryGetValue(key, out var number))
				{
					texts.Add(null);
					number = texts.Count;
					numbers.Add(key, number);
				}

				if (texts[number - 1] is null)
				{
					texts[number - 1] = step.Text;
				}

				inRoute.Add(number);
			}

			found.Add(inRoute);
		}

		var routes = new List<List<FigureNumberedStep>>();
		for (var i = 0; i < found.Count; i++)
		{
			var steps = new List<FigureNumberedStep>();
			for (var j = 0; j < found[i].Count; j++)
			{
				var step = document.Routes[i].Steps[j];
				steps.Add(new FigureNumberedStep(step, found[i][j], step.Text ?? texts[found[i][j] - 1]));
			}

			routes.Add(steps);
		}

		return routes;
	}
}

/// <summary>
/// The stroke of a route, in the sample beside its name and in its lines. The first route has the strongest, and each
/// later one is thinner and dashed, so two routes are told apart without a colour.
/// </summary>
internal sealed class FigureRouteStroke(double width, string? dash)
{
	private const double Strongest = 3;
	private const double Later = 2;

	private static readonly FigureRouteStroke First = new(Strongest, null);

	// The dashes of the routes after the first.
	private static readonly string[] Dashes = BuildDashes();

	public double Width { get; } = width;

	/// <summary>The dashes and the gaps between them, or <c>null</c> for an unbroken line.</summary>
	public string? Dash { get; } = dash;

	/// <param name="route">The place of the route in the source, from 0. The dashes start again after the sixth.</param>
	public static FigureRouteStroke Of(int route) => route == 0 ? First : new FigureRouteStroke(Later, Dashes[(route - 1) % Dashes.Length]);

	private static string[] BuildDashes() => ["8 5", "2 4", "12 4 2 4", "12 4 2 4 2 4", "18 4"];
}
