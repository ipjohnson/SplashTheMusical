namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the groups and the parts of a figure's map stand, as <see cref="FigureMapPlacer"/> finds them. The heading of the
/// map is in <see cref="FigurePlaces.Labels"/>, and <see cref="FigurePlaces.Blocks"/> has each part by its names.
/// </summary>
internal sealed class FigureMapPlaces
{
	/// <summary>The groups, each before the ones that stand in it.</summary>
	public List<FigurePlacedGroup> Groups { get; } = [];

	public List<FigurePlacedBlock> Parts { get; } = [];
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
