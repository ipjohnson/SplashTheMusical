using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Places the steps of a map's routes under the map: a column for each route, with a sample of its stroke, its name and
/// what it shows at the top, and then each step with its number. As many columns stand side by side as the map has room
/// for, and the others go on under them.
/// </summary>
internal sealed class FigureStepsPlacer(FigureDocument document, FigurePlaces places, FigureTexts texts, string fontFamily, ITextMeasurer measurer, Checkpoint checkpoint)
{
	private const double Grid = 4;
	private const double LeastWidth = 240;

	/// <summary>The widest that a column has to be for a long word, which breaks after that.</summary>
	private const double MostWordWidth = 360;
	private const double ColumnGap = 32;

	/// <summary>The gap between the map and the columns, and between two rows of columns.</summary>
	private const double RowGap = 24;
	private const double SampleWidth = 36;

	/// <summary>The gap between the sample or a number and the text after it.</summary>
	private const double TextGap = 8;

	/// <summary>The gap between two steps, and between the heading and the first one.</summary>
	private const double StepGap = 8;

	/// <summary>Adds the columns to <paramref name="map"/> and makes the picture as large as they need.</summary>
	public void Place(FigureMapPlaces map)
	{
		ArgumentNullException.ThrowIfNull(map);
		if (document.Routes.Count == 0)
		{
			return;
		}

		var numbered = FigureMapSteps.Of(document);
		var headings = document.Routes.ConvertAll(Heading);
		var sentences = numbered.ConvertAll(route => route.ConvertAll(Words));
		var (last, widest) = (1, 0.0);
		for (var i = 0; i < numbered.Count; i++)
		{
			checkpoint.Check();
			numbered[i].ForEach(step => last = Math.Max(last, step.Number));
			widest = Math.Max(widest, SampleWidth + texts.WidestWord(FigureTextKind.Route, headings[i]));
		}

		// The sentences of every column start at one distance from its left.
		var number = NumberedMark.Width(last, fontFamily, measurer);
		foreach (var route in sentences)
		{
			foreach (var sentence in route)
			{
				checkpoint.Check();
				widest = Math.Max(widest, number + texts.WidestWord(FigureTextKind.Step, sentence));
			}
		}

		var least = Math.Clamp(Math.Ceiling(widest) + TextGap, LeastWidth, MostWordWidth);
		places.Width = Math.Max(places.Width, Math.Max(least, FrameLayout.LeastWidth));
		var columns = Math.Clamp((int)Math.Floor((places.Width + ColumnGap) / (least + ColumnGap)), 1, numbered.Count);
		var width = Math.Floor((places.Width - ((columns - 1) * ColumnGap)) / columns / Grid) * Grid;
		var (top, bottom) = (0.0, places.Height);
		for (var i = 0; i < numbered.Count; i++)
		{
			if (i % columns == 0)
			{
				top = bottom + RowGap;
			}

			var x = i % columns * (width + ColumnGap);
			var heading = new FigureLabel(texts.Wrap(FigureTextKind.Route, headings[i], width - SampleWidth - TextGap), x + SampleWidth + TextGap, top);
			var middle = top + (heading.Text.LineHeight / 2);
			var sample = new FigureStroke([new FigurePoint(x, middle), new FigurePoint(x + SampleWidth, middle)], hasArrowAtStart: false, hasArrowAtEnd: false);
			var route = new FigurePlacedRoute(document.Routes[i], FigureRouteStroke.Of(i), sample, heading);
			map.Routes.Add(route);
			var y = heading.Box.Bottom;
			for (var j = 0; j < numbered[i].Count; j++)
			{
				checkpoint.Check();
				y += StepGap;
				var step = numbered[i][j];
				var text = texts.Wrap(FigureTextKind.Step, sentences[i][j], width - number - TextGap);

				// The mark stands at the height of the first line.
				var over = Math.Max(0, (NumberedMark.Height - text.LineHeight) / 2);
				var label = new FigureLabel(text, x + number + TextGap, y + over);
				var mark = new FigureBox(x, label.Y + ((text.LineHeight - NumberedMark.Height) / 2), NumberedMark.Width(step.Number, fontFamily, measurer), NumberedMark.Height);
				route.Steps.Add(new FigurePlacedStep(step, mark, label));
				y = Math.Max(mark.Bottom, label.Box.Bottom);
			}

			bottom = Math.Max(bottom, y);
		}

		places.Height = bottom;
	}

	/// <summary>The name of a route and what it shows.</summary>
	private static List<FigureRun> Heading(FigureMapRoute route)
	{
		var runs = FigureTexts.Runs(route.Name + (route.Words is null ? "" : ":"), bold: true);
		if (route.Words is not null)
		{
			runs.Add(new FigureRun(" "));
			runs.AddRange(FigureTexts.Runs(route.Words));
		}

		return runs;
	}

	/// <summary>What happens at a step, or its parts for a step that says nothing.</summary>
	private List<FigureRun> Words(FigureNumberedStep step)
	{
		if (step.Text is not null)
		{
			return FigureTexts.Runs(step.Text);
		}

		var runs = new List<FigureRun>();
		var stops = step.Step.Stops;
		for (var i = 0; i < stops.Count; i++)
		{
			runs.Add(new FigureRun(i == 0 ? "From " : i == stops.Count - 1 ? " to " : i == 1 ? " through " : ", "));
			runs.AddRange(FigureTexts.Runs(places.Blocks[stops[i].Names[0]].Card.Block.Names));
		}

		return runs;
	}
}
