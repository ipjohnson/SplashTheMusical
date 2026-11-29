using System.Globalization;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// A short fluent way to build a <see cref="QuadrantDocument"/> for the common case: a title, the two axes, the four
/// quadrants and points. Each call adds the statement the source would have, in order. For classes, add
/// <see cref="QuadrantClassDef"/> statements to <see cref="QuadrantDocument.Statements"/>.
/// </summary>
/// <example>
/// <code>
/// var document = new QuadrantBuilder("Reach and engagement")
///     .XAxis("Low Reach", "High Reach")
///     .YAxis("Low Engagement", "High Engagement")
///     .Quadrant(1, "We should expand")
///     .Point("Campaign A", 0.3, 0.6)
///     .Point("Campaign B", 0.45, 0.23, "radius: 12", "color: #ff3300")
///     .Build();
/// </code>
/// </example>
public sealed class QuadrantBuilder
{
	private readonly QuadrantDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for no <c>title</c> statement.</param>
	public QuadrantBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds <c>x-axis left --&gt; right</c>, or <c>x-axis left</c> when <paramref name="right"/> is <c>null</c>.</summary>
	public QuadrantBuilder XAxis(string left, string? right = null) => Axis(QuadrantAxisKind.X, left, right);

	/// <summary>Adds <c>y-axis bottom --&gt; top</c>, or <c>y-axis bottom</c> when <paramref name="top"/> is <c>null</c>.</summary>
	public QuadrantBuilder YAxis(string bottom, string? top = null) => Axis(QuadrantAxisKind.Y, bottom, top);

	/// <summary>Adds <c>quadrant-N text</c>, where 1 is the top right, 2 the top left, 3 the bottom left and 4 the bottom right.</summary>
	public QuadrantBuilder Quadrant(int quadrant, string text)
	{
		ArgumentOutOfRangeException.ThrowIfLessThan(quadrant, 1);
		ArgumentOutOfRangeException.ThrowIfGreaterThan(quadrant, 4);
		_document.Statements.Add(new QuadrantLabel(quadrant, text));
		return this;
	}

	/// <summary>Adds <c>text: [x, y]</c> with the styles after it, such as <c>radius: 10</c>. Each position is from 0 to 1.</summary>
	public QuadrantBuilder Point(string text, double x, double y, params string[] styles) => Point(text, null, x, y, styles);

	/// <summary>Adds <c>text:::className: [x, y]</c> with the styles after it.</summary>
	public QuadrantBuilder Point(string text, string? className, double x, double y, params string[] styles)
	{
		ArgumentNullException.ThrowIfNull(styles);
		_document.Statements.Add(new QuadrantPoint(text, Position(x, nameof(x)), Position(y, nameof(y)))
		{
			ClassName = className,
			Styles = [.. styles],
		});
		return this;
	}

	public QuadrantDocument Build() => _document;

	private QuadrantBuilder Axis(QuadrantAxisKind axis, string start, string? end)
	{
		_document.Statements.Add(new QuadrantAxis(axis, start) { Arrow = end is not null, End = end });
		return this;
	}

	/// <summary>The shortest form of a position, which the lexer reads only as <c>1</c> or <c>0</c> and digits after a point.</summary>
	private static string Position(double value, string name)
	{
		if (!(value is >= 0 and <= 1))
		{
			throw new ArgumentOutOfRangeException(name, value, "A position is from 0 to 1.");
		}

		return value switch
		{
			0 => "0",
			1 => "1",
			_ => value.ToString("0.###############", CultureInfo.InvariantCulture),
		};
	}
}
