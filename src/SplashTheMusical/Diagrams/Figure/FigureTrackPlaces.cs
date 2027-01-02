namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the parts of a figure's tracks stand, as <see cref="FigureTrackPlacer"/> finds them. The texts beside the blocks
/// are <see cref="FigurePlaces.Labels"/>, and the edges are <see cref="FigurePlaces.Routes"/>.
/// </summary>
internal sealed class FigureTrackPlaces
{
	/// <summary>The panel over each track, which holds its name and its sentence.</summary>
	public List<FigureBox> Headers { get; } = [];

	/// <summary>The bands across the tracks: one for each group, and one for the stages in a row that have none.</summary>
	public List<FigureBox> Bands { get; } = [];

	/// <summary>The level lines between two stages of a band and over each row of the table, with a gap at each text of an edge.</summary>
	public List<FigureStroke> Rules { get; } = [];

	/// <summary>The line of each track, in parts: one into each of its stations, and one past the stages after its last.</summary>
	public List<FigureTrackLine> Lines { get; } = [];

	/// <summary>The blocks of every track, each after the one it stands beside.</summary>
	public List<FigurePlacedBlock> Stations { get; } = [];

	/// <summary>The lines between a station and what stands beside it.</summary>
	public List<FigureStroke> Ways { get; } = [];
}

/// <summary>A part of a track's line.</summary>
/// <param name="passes">Whether it passes a stage that the track does not have, where it is thin.</param>
internal sealed class FigureTrackLine(FigureStroke stroke, bool passes)
{
	public FigureStroke Stroke { get; } = stroke;

	public bool Passes { get; } = passes;
}
