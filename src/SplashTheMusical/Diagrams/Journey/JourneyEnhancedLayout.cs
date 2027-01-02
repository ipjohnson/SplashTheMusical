using SplashTheMusical.Animations;
using SplashTheMusical.Looks;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>A user journey in the enhanced layout. Every place is on the canvas.</summary>
internal sealed class JourneyCurveDrawing(FrameLayout frame, JourneyColors colors, double cornerRadius)
{
	public FrameLayout Frame { get; } = frame;

	public JourneyColors Colors { get; } = colors;

	/// <summary>The radius of a section band's corners.</summary>
	public double CornerRadius { get; } = cornerRadius;

	/// <summary>The rows the tasks wrap into, from the top.</summary>
	public List<JourneyRow> Rows { get; } = [];

	/// <summary>Each task by its id.</summary>
	public Dictionary<string, JourneyStop> Stops { get; } = new(StringComparer.Ordinal);

	/// <summary>The bands of each section by its id, in the order of the source.</summary>
	public Dictionary<string, List<JourneyBand>> Sections { get; } = new(StringComparer.Ordinal);
}

/// <summary>What the enhanced layout draws in besides the people, each as <c>#rrggbb</c>.</summary>
internal sealed class JourneyColors(DiagramTones tones, string background)
{
	public DiagramTones Tones { get; } = tones;

	public string Background { get; } = background;

	public required string Text { get; init; }

	/// <summary>The scores at the left of a row, and the words of a task without a score.</summary>
	public required string Quiet { get; init; }

	public required string Curve { get; init; }

	public required string Grid { get; init; }

	/// <summary>The grid line of the score 3, between a good step and a bad one.</summary>
	public required string Middle { get; init; }

	/// <summary>The paint of a score, by the face mermaid.js gives it.</summary>
	public TonePaint Paint(JourneyMood mood) => Tones[mood switch
	{
		JourneyMood.Smile => DiagramTone.Good,
		JourneyMood.Sad => DiagramTone.Fail,
		_ => DiagramTone.Muted,
	}];
}

/// <summary>A row of tasks with its own part of the curve.</summary>
internal sealed class JourneyRow
{
	public List<JourneyBand> Bands { get; } = [];

	/// <summary>The level lines at the scores, each in parts that leave room for the texts.</summary>
	public List<JourneyStroke> Grid { get; } = [];

	/// <summary>The upright lines between two sections.</summary>
	public List<JourneyStroke> Borders { get; } = [];

	/// <summary>The areas between the curve and the score 3.</summary>
	public List<JourneyArea> Areas { get; } = [];

	/// <summary>The parts of the curve. A task without a score, and nothing else, ends one.</summary>
	public List<List<JourneyBezier>> Curves { get; } = [];

	/// <summary>The end of the curve at the right of the row, when it goes on to a task of the next one.</summary>
	public (double X, double Y, string Task)? Onward { get; set; }

	public List<JourneyStop> Stops { get; } = [];

	/// <summary>The scores at the left and the names of the lanes.</summary>
	public List<JourneyText> Texts { get; } = [];
}

/// <summary>A task of the journey: its point on the curve, and what stands around the point and under it.</summary>
/// <param name="id">The id of <see cref="JourneyAnimation.TaskId"/>.</param>
/// <param name="head">The face, or the words of a task without a score.</param>
internal sealed class JourneyStop(string id, ShapeBounds head)
{
	public string Id { get; } = id;

	public ShapeBounds Head { get; } = head;

	/// <summary>The face, or <c>null</c> for a task without a score.</summary>
	public JourneyPoint? Point { get; set; }

	/// <summary>The words of a task without a score.</summary>
	public JourneyText? Missing { get; set; }

	/// <summary>The number of a score that stands out, over the face or under it.</summary>
	public ShapeBounds Score { get; set; } = ShapeBounds.None;

	/// <summary>The height under the row where the leader of a callout turns right, or <c>null</c> when nothing stands under it.</summary>
	public double? Turn { get; set; }

	/// <summary>Where a badge, a meter and a count have room: away from the quote, or else from the edge the face is near.</summary>
	public StateStack Stack => Quote.IsEmpty ? Point is { Mood: JourneyMood.Smile } ? StateStack.Below : StateStack.Above
		: Quote.MaxY <= Head.MinY ? StateStack.Below : StateStack.Above;

	/// <summary>What stands under the curve: the name, the people, the fix and the cells, as wide as the task's column.</summary>
	public ShapeBounds Foot { get; set; }

	/// <summary>The card of the quote.</summary>
	public ShapeBounds Quote { get; set; } = ShapeBounds.None;

	/// <summary>The line from the point down to the name, in parts that leave room for the quotes.</summary>
	public List<JourneyStroke> Drops { get; } = [];

	/// <summary>The line from the point to its quote.</summary>
	public JourneyStroke? Stem { get; set; }

	/// <summary>The cards of the quote and the fix, and the cells of the lanes.</summary>
	public List<JourneyPanel> Panels { get; } = [];

	public List<JourneyPersonMark> Marks { get; } = [];

	/// <summary>The numbered marks of the notes about the task, each by its middle.</summary>
	public List<(int Number, double X, double Y)> Notes { get; } = [];

	public List<JourneyText> Texts { get; } = [];
}

/// <summary>A section over its tasks. A section that goes on in the next row has a band in each.</summary>
/// <param name="id">The id of <see cref="JourneyAnimation.SectionId"/>.</param>
/// <param name="opens">Whether the section starts in this row.</param>
/// <param name="closes">Whether the section ends in this row.</param>
internal sealed class JourneyBand(string? id, ShapeBounds box, bool opens, bool closes)
{
	public string? Id { get; } = id;

	public ShapeBounds Box { get; } = box;

	public bool Opens { get; } = opens;

	public bool Closes { get; } = closes;

	public JourneyText? Name { get; set; }

	/// <summary>The numbered marks of the notes about the section, each by its middle.</summary>
	public List<(int Number, double X, double Y)> Notes { get; } = [];
}

/// <summary>A level or an upright line.</summary>
internal readonly struct JourneyStroke(double x1, double y1, double x2, double y2, bool isMiddle = false)
{
	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	/// <summary>Whether it is the line of the score 3.</summary>
	public bool IsMiddle { get; } = isMiddle;
}

/// <summary>
/// A cubic Bézier curve whose controls stand at thirds of its width, so its parameter runs evenly from left to right.
/// </summary>
/// <param name="task">The id of the task that the curve runs to, which it shows with.</param>
internal readonly struct JourneyBezier(double x1, double y1, double c1, double c2, double x2, double y2, string task)
{
	public string Task { get; } = task;

	public double X1 { get; } = x1;

	public double Y1 { get; } = y1;

	/// <summary>The height of the first control.</summary>
	public double C1 { get; } = c1;

	/// <summary>The height of the second control.</summary>
	public double C2 { get; } = c2;

	public double X2 { get; } = x2;

	public double Y2 { get; } = y2;

	public double Third => (X2 - X1) / 3;

	public double HeightAt(double t)
	{
		var u = 1 - t;
		return (u * u * u * Y1) + (3 * u * u * t * C1) + (3 * u * t * t * C2) + (t * t * t * Y2);
	}

	/// <summary>The part between two parameters, each of which counts as 0 before the start and as 1 after the end.</summary>
	public JourneyBezier Part(double from, double to)
	{
		if (from <= 0 && to >= 1)
		{
			return this;
		}

		(from, to) = (Math.Max(from, 0), Math.Min(to, 1));
		var (y1, y2) = (HeightAt(from), HeightAt(to));
		var third = (to - from) / 3;
		return new JourneyBezier(
			X1 + ((X2 - X1) * from),
			y1,
			y1 + (third * SlopeAt(from)),
			y2 - (third * SlopeAt(to)),
			to < 1 ? X1 + ((X2 - X1) * to) : X2,
			y2,
			Task);
	}

	private double SlopeAt(double t)
	{
		var u = 1 - t;
		return 3 * ((u * u * (C1 - Y1)) + (2 * u * t * (C2 - C1)) + (t * t * (Y2 - C2)));
	}
}

/// <summary>An area between the curve and the score 3, over it or under it.</summary>
internal sealed class JourneyArea(bool isGood, double middle)
{
	public bool IsGood { get; } = isGood;

	/// <summary>The height of the score 3.</summary>
	public double Middle { get; } = middle;

	public List<JourneyBezier> Edge { get; } = [];
}

/// <summary>The face at a task's score.</summary>
/// <param name="isFull">Whether the face is filled: a highest score that is not sad, or a lowest that does not smile.</param>
internal sealed class JourneyPoint(double x, double y, double radius, JourneyMood mood, bool isFull)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Radius { get; } = radius;

	public JourneyMood Mood { get; } = mood;

	public bool IsFull { get; } = isFull;
}

/// <summary>A person of the journey, who has the same mark under each task and in the legend.</summary>
internal sealed class JourneyPerson(string name, string initials, double width, string fill, string outline, string text)
{
	public string Name { get; } = name;

	public string Initials { get; } = initials;

	public double Width { get; } = width;

	public string Fill { get; } = fill;

	public string Outline { get; } = outline;

	public string Text { get; } = text;
}

/// <summary>A person's mark under a task, by its left and its middle.</summary>
internal readonly struct JourneyPersonMark(JourneyPerson person, double x, double middle)
{
	public JourneyPerson Person { get; } = person;

	public double X { get; } = x;

	public double Middle { get; } = middle;
}

internal enum JourneyPanelKind
{
	Quote,
	Fix,
	Cell,

	/// <summary>The cell of a task that has no text in the lane.</summary>
	EmptyCell,
}

/// <summary>The card or the cell under a text.</summary>
internal readonly struct JourneyPanel(JourneyPanelKind kind, ShapeBounds bounds)
{
	public JourneyPanelKind Kind { get; } = kind;

	public ShapeBounds Bounds { get; } = bounds;
}

internal enum JourneyTextKind
{
	Section,
	Task,
	Score,
	Axis,
	Missing,
	Quote,

	/// <summary>The word over a fix.</summary>
	FixHeading,
	Fix,

	/// <summary>The name of a lane.</summary>
	Lane,
	Cell,
}

/// <summary>
/// A text around its middle. One of <see cref="JourneyTextKind.Axis"/> ends at <see cref="X"/>, and one of
/// <see cref="JourneyTextKind.Lane"/> starts there.
/// </summary>
internal sealed class JourneyText(JourneyTextKind kind, List<string> lines, double x, double middle, string color)
{
	public JourneyTextKind Kind { get; } = kind;

	public List<string> Lines { get; } = lines;

	public double X { get; } = x;

	public double Middle { get; } = middle;

	public string Color { get; } = color;
}
