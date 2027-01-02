using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the parts of a figure's lanes stand, as <see cref="FigureLanePlacer"/> finds them. The names at the left and the
/// labels of the clock are <see cref="FigurePlaces.Labels"/>, and each moment is one of <see cref="FigurePlaces.Routes"/>.
/// </summary>
internal sealed class FigureLanePlaces
{
	/// <summary>The band behind each lane, in their order, or one for each panel and lane.</summary>
	public List<FigureBox> Bands { get; } = [];

	/// <summary>Whether the clock has no end, so the bands are torn at their right.</summary>
	public bool RunsOn { get; set; }

	/// <summary>The box of each panel's words and its clock, over the lanes.</summary>
	public List<FigureBox> Headers { get; } = [];

	/// <summary>The zigzags between two panels, where time is left out or the scale changes.</summary>
	public List<FigureSeam> Seams { get; } = [];

	/// <summary>The line under each part of the strip that a panel opens.</summary>
	public List<FigureBox> Lenses { get; } = [];

	/// <summary>What leads from each of <see cref="Lenses"/> to its panel.</summary>
	public List<FigureShade> Shades { get; } = [];

	/// <summary>The lines from the parts of the strip to the texts over them.</summary>
	public List<FigureStroke> Flags { get; } = [];

	/// <summary>The upright lines of the clock, with a gap at each text.</summary>
	public List<FigureStroke> Grid { get; } = [];

	/// <summary>The parts of the strip and then the spans, lane by lane and row by row. A span has one in each panel that shows it.</summary>
	public List<FigureLaneBar> Bars { get; } = [];

	/// <summary>The signs of the moments that lead nowhere.</summary>
	public List<FigureMomentSign> Moments { get; } = [];

	/// <summary>The numbers of the texts that have no room in the lanes.</summary>
	public List<FigureLaneNumber> Numbers { get; } = [];

	/// <summary>The texts of <see cref="Numbers"/>, which stand under the picture.</summary>
	public List<FrameNote> Notes { get; } = [];
}

/// <summary>An upright zigzag through the lanes.</summary>
internal sealed class FigureSeam(double x, double top, double bottom)
{
	public double X { get; } = x;

	public double Top { get; } = top;

	public double Bottom { get; } = bottom;
}

/// <summary>A shade that widens, or narrows, from the strip to a panel.</summary>
internal sealed class FigureShade(double fromLeft, double fromRight, double top, double toLeft, double toRight, double bottom)
{
	public double FromLeft { get; } = fromLeft;

	public double FromRight { get; } = fromRight;

	public double Top { get; } = top;

	public double ToLeft { get; } = toLeft;

	public double ToRight { get; } = toRight;

	public double Bottom { get; } = bottom;
}

/// <summary>A span at its place.</summary>
internal sealed class FigureLaneBar(FigureSpan span, DiagramTone tone, FigureBox box)
{
	public FigureSpan Span { get; } = span;

	public DiagramTone Tone { get; } = tone;

	/// <summary>The bar. One that is torn goes past the start or the end of the clock.</summary>
	public FigureBox Box { get; } = box;

	/// <summary>Whether the span starts before its panel, which tears the left of the bar.</summary>
	public bool IsTornAtStart { get; init; }

	/// <summary>Whether the span goes on past its panel or the clock, which tears the right of the bar.</summary>
	public bool IsTornAtEnd { get; init; }

	/// <summary>The texts in the bar, beside it or over it.</summary>
	public List<FigureLabel> Labels { get; } = [];

	/// <summary>Whether the name stands in the bar.</summary>
	public bool HoldsName { get; set; }

	/// <summary>Whether the other texts stand in the bar.</summary>
	public bool HoldsWords { get; set; }

	/// <summary>The sign of the tone before the name, or <c>null</c> for a tone without one and for a name with no place.</summary>
	public FigureBox? Sign { get; set; }

	public List<FigurePlacedMark> Marks { get; } = [];

	/// <summary>Where the hatch of a wait starts, which is after the texts in the bar.</summary>
	public double HatchFrom { get; set; }
}

/// <summary>The diamond at a moment that leads nowhere.</summary>
internal sealed class FigureMomentSign(FigureBox box, DiagramTone tone)
{
	public FigureBox Box { get; } = box;

	public DiagramTone Tone { get; } = tone;
}

/// <summary>A number in the lanes, whose text stands under the picture.</summary>
/// <param name="isInBar">Whether it stands in the bar of its span.</param>
internal sealed class FigureLaneNumber(int number, FigureBox box, bool isInBar)
{
	public int Number { get; } = number;

	public FigureBox Box { get; } = box;

	public bool IsInBar { get; } = isInBar;
}
