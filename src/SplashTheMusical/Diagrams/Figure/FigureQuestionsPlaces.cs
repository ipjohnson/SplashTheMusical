using SplashTheMusical.Looks;

namespace SplashTheMusical.Diagrams.Figure;

/// <summary>
/// Where the parts of a figure with questions stand, as <see cref="FigureQuestionsPlacer"/> finds them: a row for each
/// answer, a column for each outcome, and a table of what happens there under the columns. Every place is from the
/// picture's top left.
/// </summary>
internal sealed class FigureQuestionsPlaces
{
	public double Width { get; set; }

	public double Height { get; set; }

	/// <summary>The questions, each in a band over its answers.</summary>
	public List<FigurePlacedQuestion> Questions { get; } = [];

	/// <summary>The answers of every question, in the order they are asked.</summary>
	public List<FigurePlacedAnswer> Answers { get; } = [];

	/// <summary>The outcomes, in the order of the source.</summary>
	public List<FigureColumn> Columns { get; } = [];

	/// <summary>The headings of the two parts and of the table's rows.</summary>
	public List<FigureLabel> Labels { get; } = [];

	/// <summary>The thin lines between two rows, with no height.</summary>
	public List<FigureBox> Rules { get; } = [];

	/// <summary>The lines that join the numbers of the answers that the traced case was asked, down to the one that decided.</summary>
	public List<FigureStroke> Trail { get; } = [];

	/// <summary>What the traced case was, or <c>null</c> without a case or its text.</summary>
	public FigurePlacedCase? Case { get; set; }

	/// <summary>The room at the left of the table that nothing stands in, which takes the notes.</summary>
	public FigureBox Corner { get; set; }
}

/// <summary>A question at its place.</summary>
internal sealed class FigurePlacedQuestion(FigureQuestion question, FigureBox band, FigureLabel label)
{
	public FigureQuestion Question { get; } = question;

	public FigureBox Band { get; } = band;

	public FigureLabel Label { get; } = label;
}

/// <summary>What the traced case says of an answer.</summary>
internal enum FigureAnswerState
{
	/// <summary>The figure traces no case.</summary>
	Listed,

	/// <summary>It was asked, and the case went on.</summary>
	Asked,

	/// <summary>It decided the case.</summary>
	Decided,

	/// <summary>An answer above it had decided.</summary>
	NotAsked,
}

/// <summary>An answer at its place, which is a row of the picture.</summary>
internal sealed class FigurePlacedAnswer(FigureAnswer answer, int number, FigureAnswerState state, FigureBox box)
{
	public FigureAnswer Answer { get; } = answer;

	/// <summary>Its number in the whole list, from 1.</summary>
	public int Number { get; } = number;

	public FigureAnswerState State { get; } = state;

	/// <summary>The row, from one side of the picture to the other.</summary>
	public FigureBox Box { get; } = box;

	public FigureBox NumberBox { get; init; }

	public required FigureLabel Label { get; init; }

	/// <summary>The text at the right end of the row, or <c>null</c>.</summary>
	public FigureLabel? Note { get; init; }

	/// <summary>The column it leads to, or <c>null</c> for an outcome the figure does not have.</summary>
	public FigureColumn? Column { get; init; }

	/// <summary>The level line to <see cref="Column"/>, with a gap at each column it crosses, or <c>null</c> without one.</summary>
	public FigureStroke? Line { get; init; }

	/// <summary>The radius of the dot at the line's end.</summary>
	public double DotRadius { get; init; }
}

/// <summary>An outcome: its upright line, its box and its column of the table.</summary>
internal sealed class FigureColumn(FigurePlacedBlock block, FigureBlock outcome, double x)
{
	/// <summary>The box with the name alone. What happens there stands in <see cref="Cells"/>.</summary>
	public FigurePlacedBlock Block { get; } = block;

	public FigureBlock Outcome { get; } = outcome;

	/// <summary>The middle of the upright line.</summary>
	public double X { get; } = x;

	/// <summary>The parts of the upright line from the first dot to the box, each wider than the one above it.</summary>
	public List<FigureColumnPart> Parts { get; } = [];

	public List<FigureLabel> Cells { get; } = [];

	public List<FigurePlacedMark> Marks { get; } = [];

	/// <summary>Whether the traced case ended here.</summary>
	public bool IsTraced { get; init; }
}

/// <summary>An upright part of a column between two dots, or between the last dot and the box.</summary>
internal readonly struct FigureColumnPart(double top, double bottom, double width)
{
	public double Top { get; } = top;

	public double Bottom { get; } = bottom;

	public double Width { get; } = width;
}

/// <summary>The panel that says what the traced case was.</summary>
internal sealed class FigurePlacedCase(int number, FigureBox panel, FigureBox numberBox, FigureLabel heading, FigureLabel text)
{
	/// <summary>The number of the answer that decided.</summary>
	public int Number { get; } = number;

	public FigureBox Panel { get; } = panel;

	public FigureBox NumberBox { get; } = numberBox;

	public FigureLabel Heading { get; } = heading;

	public FigureLabel Text { get; } = text;
}
