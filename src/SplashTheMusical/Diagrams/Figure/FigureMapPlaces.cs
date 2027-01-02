namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the groups and the parts of a figure's map stand, as <see cref="FigureMapPlacer"/> finds them, and the steps of
/// its routes under them, as <see cref="FigureStepsPlacer"/> does. The heading of the map is in
/// <see cref="FigurePlaces.Labels"/>, and <see cref="FigurePlaces.Blocks"/> has each part by its names.
/// </summary>
internal sealed class FigureMapPlaces
{
	/// <summary>The groups, each before the ones that stand in it.</summary>
	public List<FigurePlacedGroup> Groups { get; } = [];

	public List<FigurePlacedBlock> Parts { get; } = [];

	/// <summary>The column of each route, in the order of the source.</summary>
	public List<FigurePlacedRoute> Routes { get; } = [];
}

/// <summary>A route with the numbers of its steps, its stroke, and the column that says what happens at each.</summary>
/// <param name="sample">A level line before the name, drawn with the stroke.</param>
/// <param name="heading">The name and what the route shows.</param>
internal sealed class FigurePlacedRoute(FigureMapRoute route, FigureRouteStroke stroke, FigureStroke sample, FigureLabel heading)
{
	public FigureMapRoute Route { get; } = route;

	public FigureRouteStroke Stroke { get; } = stroke;

	public FigureStroke Sample { get; } = sample;

	public FigureLabel Heading { get; } = heading;

	public List<FigurePlacedStep> Steps { get; } = [];
}

/// <summary>A step at its place in the column of its route.</summary>
/// <param name="mark">The box of its number.</param>
internal sealed class FigurePlacedStep(FigureNumberedStep step, FigureBox mark, FigureLabel label)
{
	public FigureNumberedStep Step { get; } = step;

	public FigureBox Mark { get; } = mark;

	public FigureLabel Label { get; } = label;
}

/// <summary>A group at its place, whose card is the whole frame with the name, the sentence and the notes at its top.</summary>
/// <param name="depth">How many groups it stands in.</param>
/// <param name="header">The height of its top, under which its parts stand.</param>
internal sealed class FigurePlacedGroup(FigureMapPart group, FigurePlacedBlock block, int depth, double header)
{
	public FigureMapPart Group { get; } = group;

	public FigurePlacedBlock Block { get; } = block;

	public int Depth { get; } = depth;

	public double Header { get; } = header;
}
