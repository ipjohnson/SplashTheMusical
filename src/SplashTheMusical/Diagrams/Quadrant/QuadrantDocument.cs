namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// A quadrant chart: the statements <c>quadrant.jison</c> parses, in source order. mermaid.js's <c>quadrantDb.ts</c>
/// lets a later axis or quadrant statement replace the text of an earlier one, keeps every point and lets a
/// <c>classDef</c> after a point still style it, so the model keeps the statements and <see cref="QuadrantDb"/> runs
/// them as the db does. Text is what the grammar's action gives the db, trimmed, with entity codes such as
/// <c>#quot;</c> as written.
/// </summary>
public sealed class QuadrantDocument : MermaidDocument
{
	public override string DiagramType => "quadrantChart";

	/// <summary>The text of the last <c>title</c> statement, trimmed, or <c>null</c> when there is none.</summary>
	public string? DiagramTitle { get; set; }

	public List<QuadrantStatement> Statements { get; init; } = [];
}

/// <summary>One statement of a quadrant chart.</summary>
public abstract class QuadrantStatement;

/// <summary>The axis of an <see cref="QuadrantAxis"/> statement.</summary>
public enum QuadrantAxisKind
{
	/// <summary><c>x-axis</c>: the text of the left end, and of the right end after <c>--&gt;</c>.</summary>
	X,

	/// <summary><c>y-axis</c>: the text of the bottom end, and of the top end after <c>--&gt;</c>.</summary>
	Y,
}

/// <summary>
/// <c>x-axis start</c>, <c>x-axis start --&gt;</c> or <c>x-axis start --&gt; end</c>, and the same for <c>y-axis</c>.
/// The db sets the start's text alone when there is no end, and adds <c> ⟶ </c> to it when the source has the arrow.
/// </summary>
public sealed class QuadrantAxis(QuadrantAxisKind axis, string start) : QuadrantStatement
{
	public QuadrantAxisKind Axis { get; } = axis;

	/// <summary>The left end of the x axis or the bottom end of the y axis.</summary>
	public string Start { get; } = start;

	/// <summary>Whether the source has <c>--&gt;</c>. It is <c>true</c> when <see cref="End"/> is set.</summary>
	public bool Arrow { get; init; }

	/// <summary>The right end of the x axis or the top end of the y axis, or <c>null</c> when there is none.</summary>
	public string? End { get; init; }
}

/// <summary><c>quadrant-1 text</c> to <c>quadrant-4 text</c>: the text of one quadrant.</summary>
public sealed class QuadrantLabel(int quadrant, string text) : QuadrantStatement
{
	/// <summary>1 for the top right, 2 for the top left, 3 for the bottom left and 4 for the bottom right.</summary>
	public int Quadrant { get; } = quadrant;

	public string Text { get; } = text;
}

/// <summary>
/// <c>text: [x, y]</c>, <c>text:::class: [x, y]</c>, and either with styles after it, such as
/// <c>radius: 10, color: #ff0000</c>.
/// </summary>
public sealed class QuadrantPoint(string text, string x, string y) : QuadrantStatement
{
	public string Text { get; } = text;

	/// <summary>
	/// The position along the x axis as the source writes it, from 0 to 1: what the lexer's <c>(1)|(0(.\d+)?)</c>
	/// matches, such as <c>0.30</c>. mermaid.js reads it as a number, and its <c>.</c> matches any character but a
	/// line end, so a value such as <c>0,5</c> is not a number.
	/// </summary>
	public string X { get; } = x;

	/// <summary>The position along the y axis, written as <see cref="X"/> is.</summary>
	public string Y { get; } = y;

	/// <summary>The class after <c>:::</c>, or <c>null</c> when there is none. It need not be defined.</summary>
	public string? ClassName { get; init; }

	/// <summary>
	/// The styles after the point, each trimmed, such as <c>radius: 10</c>: the names <c>radius</c>, <c>color</c>,
	/// <c>stroke-color</c> and <c>stroke-width</c> with a value the db accepts.
	/// </summary>
	public List<string> Styles { get; init; } = [];
}

/// <summary><c>classDef name styles</c>: the styles of the points of a class, as <see cref="QuadrantPoint.Styles"/> are written.</summary>
public sealed class QuadrantClassDef(string name, List<string> styles) : QuadrantStatement
{
	public string Name { get; } = name;

	public List<string> Styles { get; } = styles;
}
