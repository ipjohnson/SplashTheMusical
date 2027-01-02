using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the parts of a figure stand, and the lines of its edges. <see cref="FigurePlacer"/> finds the places of a main
/// path, to which <see cref="FigureRouter"/> adds the lines. <see cref="FigureTrackPlacer"/> finds both for tracks, and
/// <see cref="FigureLanePlacer"/> for lanes. <see cref="FigureMapPlacer"/> finds the places of a map.
/// <see cref="FigureNestPlacer"/> finds those of blocks inside blocks, to which <see cref="FigureNestRouter"/> adds the
/// lines. Every place is from the picture's top left.
/// </summary>
internal sealed class FigurePlaces(FigureDirection direction)
{
	public FigureDirection Direction { get; } = direction;

	public double Width { get; set; }

	public double Height { get; set; }

	/// <summary>The blocks above the path, in the order of the source.</summary>
	public List<FigurePlacedBlock> Row { get; } = [];

	/// <summary>The blocks of the path, in the order it runs.</summary>
	public List<FigurePlacedBlock> Path { get; } = [];

	/// <summary>The blocks at the left of the path, or above one that runs to the right, in the order they stand.</summary>
	public List<FigurePlacedBlock> Left { get; } = [];

	/// <summary>The blocks at the right of the path, or below one that runs to the right, in the order they stand.</summary>
	public List<FigurePlacedBlock> Right { get; } = [];

	/// <summary>The hop from each block of the path to the next.</summary>
	public List<FigurePlacedHop> Hops { get; } = [];

	public List<FigureStub> Stubs { get; } = [];

	/// <summary>What only a figure of tracks has, or <c>null</c> for one of another arrangement.</summary>
	public FigureTrackPlaces? Tracks { get; set; }

	/// <summary>What only a figure of lanes has, or <c>null</c> for one of another arrangement.</summary>
	public FigureLanePlaces? Lanes { get; set; }

	/// <summary>The groups and the parts of a map, or <c>null</c> for a figure of another arrangement.</summary>
	public FigureMapPlaces? Map { get; set; }

	/// <summary>What only a figure of chains has, or <c>null</c> for one of another arrangement.</summary>
	public FigureNestPlaces? Nest { get; set; }

	/// <summary>The headings of the parts, the notes of the row, the texts of the stages, the tracks, the lanes and the table, and the labels of the clock.</summary>
	public List<FigureLabel> Labels { get; } = [];

	/// <summary>The level lines over each row of the table and between two stages of a band, with a gap at each text of an edge.</summary>
	public List<FigureStroke> Rules { get; } = [];

	/// <summary>The room for the lines between the path and the blocks at its left or above it, or an empty box.</summary>
	public FigureBox LeftChannel { get; set; }

	/// <summary>The room for the lines between the path and the blocks at its right or below it, or an empty box.</summary>
	public FigureBox RightChannel { get; set; }

	/// <summary>The room for the lines outside the blocks at the left or above them.</summary>
	public FigureBox LeftOutside { get; set; }

	/// <summary>The room for the lines outside the blocks at the right or below them.</summary>
	public FigureBox RightOutside { get; set; }

	/// <summary>The bottom of the row and its notes, or 0 without one.</summary>
	public double RowEnd { get; set; }

	/// <summary>Where the longest of the path and its sides ends, along the path.</summary>
	public double End { get; set; }

	/// <summary>The lines that join the blocks of the row.</summary>
	public List<FigureStroke> RowLines { get; } = [];

	/// <summary>The lines of the edges, with their texts.</summary>
	public List<FigureRoute> Routes { get; } = [];

	/// <summary>The place of each block by each of its names.</summary>
	public Dictionary<string, FigurePlacedBlock> Blocks { get; } = new(StringComparer.Ordinal);

	/// <summary>The hop of each point by the point's name.</summary>
	public Dictionary<string, FigurePlacedHop> Points { get; } = new(StringComparer.Ordinal);
}

/// <summary>A box of the picture.</summary>
internal readonly struct FigureBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public double Right => X + Width;

	public double Bottom => Y + Height;

	public double MiddleX => X + (Width / 2);

	public double MiddleY => Y + (Height / 2);
}

/// <summary>Which point of a line of text stands at the label's <see cref="FigureLabel.X"/>.</summary>
internal enum FigureAnchor
{
	Start,
	Middle,
	End,
}

/// <summary>A text at its place.</summary>
internal sealed class FigureLabel(FigureLines text, double x, double y, FigureAnchor anchor = FigureAnchor.Start)
{
	public FigureLines Text { get; } = text;

	/// <summary>Where the start, the middle or the end of each line stands.</summary>
	public double X { get; } = x;

	/// <summary>The top of the first line.</summary>
	public double Y { get; } = y;

	public FigureAnchor Anchor { get; } = anchor;

	public FigureBox Box
	{
		get
		{
			var width = Text.Width;
			return new FigureBox(Anchor switch { FigureAnchor.Start => X, FigureAnchor.Middle => X - (width / 2), _ => X - width }, Y, width, Text.Height);
		}
	}
}

/// <summary>A measured block. What stands in it is placed from its own top left.</summary>
internal sealed class FigureCard(FigureBlock block, DiagramTone tone, double width)
{
	public FigureBlock Block { get; } = block;

	public DiagramTone Tone { get; } = tone;

	public double Width { get; } = width;

	public double Height { get; set; }

	/// <summary>The radius of the corners. An end is a pill.</summary>
	public double Radius { get; set; }

	/// <summary>The least width at which its texts break into the same lines.</summary>
	public double LeastWidth { get; set; }

	/// <summary>Its number on the path, from 1, or 0 for a block that is not on it.</summary>
	public int Number { get; init; }

	/// <summary>The box of the number, or an empty one.</summary>
	public FigureBox NumberBox { get; set; }

	/// <summary>The box of the tone's sign, or an empty one for a tone without a sign.</summary>
	public FigureBox SignBox { get; set; }

	/// <summary>The name, the sentence, the rows and the notes, from top to bottom.</summary>
	public List<FigureLabel> Labels { get; } = [];

	public List<FigurePlacedMark> Marks { get; } = [];
}

/// <summary>A mark of a block, which is its name in a pill.</summary>
internal sealed class FigurePlacedMark(string name, FigureBox box, FigureLabel label)
{
	public string Name { get; } = name;

	public FigureBox Box { get; } = box;

	public FigureLabel Label { get; } = label;
}

/// <summary>A block at its place.</summary>
internal sealed class FigurePlacedBlock(FigureCard card, double x, double y)
{
	public FigureCard Card { get; } = card;

	public FigureBox Box { get; } = new(x, y, card.Width, card.Height);
}

/// <summary>The line from a block of the path to the next, with what stands on it and beside it.</summary>
internal sealed class FigurePlacedHop(FigureHop hop, double x1, double y1, double x2, double y2)
{
	public FigureHop Hop { get; } = hop;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	/// <summary>The box of the point's diamond, or <c>null</c> without a point.</summary>
	public FigureBox? Diamond { get; set; }

	/// <summary>What makes it go on.</summary>
	public FigureLabel? Event { get; set; }

	/// <summary>The name of the point, which stands where no edge of the point leaves.</summary>
	public FigureLabel? Name { get; set; }
}

/// <summary>
/// The edges into one target that each come from every state or from more than three. Each is a sentence, and they share
/// a dashed line into the target.
/// </summary>
internal sealed class FigureStub(FigureEnd target, double x, double y1, double y2)
{
	public FigureEnd Target { get; } = target;

	public List<FigureStubSentence> Sentences { get; } = [];

	/// <summary>Where the upright line from the sentences into the target stands.</summary>
	public double X { get; } = x;

	public double Y1 { get; } = y1;

	/// <summary>
	/// The target's end of the line. It is <see cref="Y1"/> for a target that is not a block of a side. The sentence of
	/// such a stub stands among the blocks of the side, and its line has to cross the channel, as an edge's does.
	/// </summary>
	public double Y2 { get; } = y2;
}

/// <summary>What a stub says of one edge, such as <c>close: from any state that has not ended</c>.</summary>
/// <param name="sign">The box of the sign of the edge's kind before the text, or <c>null</c> for a kind without one.</param>
internal sealed class FigureStubSentence(FigureEdge edge, FigureLabel label, FigureBox? sign)
{
	public FigureBox? Sign { get; } = sign;

	public FigureEdge Edge { get; } = edge;

	public FigureLabel Label { get; } = label;
}
