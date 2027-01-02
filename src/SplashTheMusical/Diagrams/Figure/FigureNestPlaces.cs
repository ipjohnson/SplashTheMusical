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

	/// <summary>The edges that are drawn, in the order of the source.</summary>
	public List<FigureNestEdge> Edges { get; } = [];
}

/// <summary>An edge of a nesting at its place.</summary>
internal sealed class FigureNestEdge(FigureRoute route)
{
	/// <summary>The line and the text, which <see cref="FigurePlaces.Routes"/> has too.</summary>
	public FigureRoute Route { get; } = route;

	/// <summary>The frames whose fills the line runs over, or <c>null</c> for the background, each once.</summary>
	public List<FigureNestFrame?> Under { get; } = [];

	/// <summary>The frame whose fill the text lies on, or <c>null</c> for the background.</summary>
	public FigureNestFrame? UnderText { get; set; }
}

/// <summary>The room that the edges of a nesting need beside the blocks. It grows until each line and each text has a place.</summary>
internal sealed class FigureNestRoom
{
	/// <summary>The gap between two blocks, between a block and the frame around it, and between a frame's words and what it holds.</summary>
	public double Gap { get; set; } = 24;

	/// <summary>The room for texts between the headings and the outermost blocks.</summary>
	public double Top { get; set; }

	/// <summary>The room for texts over a block.</summary>
	public Dictionary<FigureBlock, double> Above { get; } = [];

	/// <summary>The room for texts under the last block that a frame holds.</summary>
	public Dictionary<FigureBlock, double> Under { get; } = [];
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
	public FigurePlacedBlock Head { get; private set; } = head;

	/// <summary>The frame. Its height follows from what it holds.</summary>
	public FigureBox Box { get; set; } = box;

	public FigureNestOpening Opening { get; } = opening;

	public int Level { get; } = level;

	public bool IsShared { get; } = isShared;

	public FigureBlock Block => Head.Card.Block;

	public void StretchTo(double bottom) => Box = new FigureBox(Box.X, Box.Y, Box.Width, bottom - Box.Y);

	public void Move(double x, double y)
	{
		Box = new FigureBox(Box.X + x, Box.Y + y, Box.Width, Box.Height);
		Head = new FigurePlacedBlock(Head.Card, Head.Box.X + x, Head.Box.Y + y);
	}

	public DiagramTone Tone => Head.Card.Tone;
}
