using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the blocks of a figure's chains stand, as <see cref="FigureNestPlacer"/> finds them. The headings of the chains
/// are <see cref="FigurePlaces.Labels"/>.
/// </summary>
internal sealed class FigureNestPlaces
{
	/// <summary>Where the two halves meet, from the picture's left, or <c>null</c> for one chain.</summary>
	public double? Seam { get; set; }

	/// <summary>The blocks that hold others, each after the one that holds it.</summary>
	public List<FigureNestFrame> Frames { get; } = [];

	/// <summary>The blocks that hold none and stand in one chain, or in a block of both.</summary>
	public List<FigurePlacedBlock> Cards { get; } = [];

	/// <summary>The blocks on the seam that hold none.</summary>
	public List<FigurePlacedBlock> Shared { get; } = [];
}

/// <summary>The side at which a frame has no border, because what it holds reaches over the seam there.</summary>
internal enum FigureNestOpening
{
	None,
	Left,
	Right,
}

/// <summary>A block around what it holds.</summary>
/// <param name="level">How many frames are around it.</param>
/// <param name="isShared">Whether it stands on the seam.</param>
internal sealed class FigureNestFrame(FigurePlacedBlock head, FigureBox box, FigureNestOpening opening, int level, bool isShared)
{
	/// <summary>The name, the sentence and the rows, which stand over what the frame holds. Its box has no outline of its own.</summary>
	public FigurePlacedBlock Head { get; } = head;

	/// <summary>The frame. Its height follows from what it holds.</summary>
	public FigureBox Box { get; set; } = box;

	public FigureNestOpening Opening { get; } = opening;

	public int Level { get; } = level;

	public bool IsShared { get; } = isShared;

	public FigureBlock Block => Head.Card.Block;

	public void StretchTo(double bottom) => Box = new FigureBox(Box.X, Box.Y, Box.Width, bottom - Box.Y);

	public DiagramTone Tone => Head.Card.Tone;
}
