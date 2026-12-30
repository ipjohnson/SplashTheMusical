// Upstream: packages/mermaid/src/diagrams/quadrant-chart/quadrantDb.ts
// Upstream: packages/mermaid/src/diagrams/quadrant-chart/utils.ts
using System.Globalization;
using SplashTheMusical.Diagrams.State;

namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// The port of <c>quadrantDb.ts</c>: the data its setters give <c>QuadrantBuilder</c> after the statements of a
/// <see cref="QuadrantDocument"/> run in order. Each text is what <c>textSanitizer</c> trims, before
/// <c>sanitizeText</c>. A later axis or quadrant statement replaces the texts it sets and keeps the others, and
/// <c>addPoints</c> puts each new point first.
/// </summary>
internal sealed class QuadrantDb
{
	/// <summary>What the grammar's action adds to the start of an axis that has <c>--&gt;</c> and no end.</summary>
	public const string Arrow = " ⟶ ";

	private QuadrantDb() { }

	/// <summary>
	/// <c>getDiagramTitle</c>: the last <c>title</c> statement's text, or empty. mermaid.js 12.3.0 draws no title
	/// from the front matter's <c>title</c>.
	/// </summary>
	public string Title { get; private set; } = "";

	/// <summary>The texts of quadrants 1 to 4, at indexes 0 to 3. Empty when no statement sets one.</summary>
	public string[] Quadrants { get; } = ["", "", "", ""];

	public string XAxisLeft { get; private set; } = "";

	public string XAxisRight { get; private set; } = "";

	public string YAxisBottom { get; private set; } = "";

	public string YAxisTop { get; private set; } = "";

	/// <summary>The points in the builder's order: the last point of the source first.</summary>
	public List<QuadrantDbPoint> Points { get; } = [];

	/// <summary>The styles of each class, the last <c>classDef</c> of a name winning.</summary>
	public Dictionary<string, QuadrantStyles> Classes { get; } = new(StringComparer.Ordinal);

	public static QuadrantDb From(QuadrantDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var db = new QuadrantDb { Title = document.DiagramTitle ?? "" };
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case QuadrantAxis axis:
					var start = axis.End is null && axis.Arrow ? StateLexer.Trim(axis.Start + Arrow).ToString() : axis.Start;
					if (axis.Axis == QuadrantAxisKind.X)
					{
						db.XAxisLeft = start;
						db.XAxisRight = axis.End ?? db.XAxisRight;
					}
					else
					{
						db.YAxisBottom = start;
						db.YAxisTop = axis.End ?? db.YAxisTop;
					}

					break;
				case QuadrantLabel label when label.Quadrant is >= 1 and <= 4:
					db.Quadrants[label.Quadrant - 1] = label.Text;
					break;
				case QuadrantPoint point:
					db.Points.Insert(0, new QuadrantDbPoint(point.Text, point.ClassName ?? "", point.X, point.Y, ParseStyles(point.Styles)));
					break;
				case QuadrantClassDef classDef:
					db.Classes[classDef.Name] = ParseStyles(classDef.Styles);
					break;
			}
		}

		return db;
	}

	/// <summary><c>parseStyles</c> of styles <see cref="StyleError"/> accepts.</summary>
	public static QuadrantStyles ParseStyles(List<string> styles)
	{
		double? radius = null;
		string? color = null;
		string? strokeColor = null;
		string? strokeWidth = null;
		foreach (var style in styles)
		{
			var key = Split(style, out var value);
			switch (key)
			{
				case "radius":
					radius = double.Parse(value, NumberStyles.None, CultureInfo.InvariantCulture);
					break;
				case "color":
					color = value.ToString();
					break;
				case "stroke-color":
					strokeColor = value.ToString();
					break;
				case "stroke-width":
					strokeWidth = value.ToString();
					break;
			}
		}

		return new QuadrantStyles(radius, color, strokeColor, strokeWidth);
	}

	/// <summary>
	/// The message <c>parseStyles</c> throws for one style, or <c>null</c> when it accepts it. A style is split at
	/// <c>/\s*:\s*/</c> into a name and a value: the name must be <c>radius</c>, <c>color</c>, <c>stroke-color</c> or
	/// <c>stroke-width</c>, and the value a number, a hex code, a hex code and a number of pixels.
	/// </summary>
	public static string? StyleError(ReadOnlySpan<char> style)
	{
		var key = Split(style, out var value);
		var hasValue = StateLexer.Trim(style).Contains(':');
		return key switch
		{
			"radius" => hasValue && IsDigits(value) ? null : Invalid(key, value, hasValue, "number"),
			"color" or "stroke-color" => hasValue && IsHexCode(value) ? null : Invalid(key, value, hasValue, "hex code"),
			"stroke-width" => hasValue && value.EndsWith("px", StringComparison.Ordinal) && IsDigits(value[..^2])
				? null
				: Invalid(key, value, hasValue, "number of pixels (eg. 10px)"),
			_ => $"style named {key} is not supported.",
		};
	}

	/// <summary>
	/// <c>style.trim().split(/\s*:\s*/)</c>'s first two parts: the text before the first <c>:</c> without the space
	/// before it, and the text from after the space that follows it to the next <c>:</c>, without the space before that.
	/// The value is empty when there is no <c>:</c>.
	/// </summary>
	private static ReadOnlySpan<char> Split(ReadOnlySpan<char> style, out ReadOnlySpan<char> value)
	{
		var text = StateLexer.Trim(style);
		var colon = text.IndexOf(':');
		if (colon < 0)
		{
			value = [];
			return text;
		}

		var rest = StateLexer.TrimStart(text[(colon + 1)..]);
		var next = rest.IndexOf(':');
		value = next < 0 ? rest : StateLexer.TrimEnd(rest[..next]);
		return StateLexer.TrimEnd(text[..colon]);
	}

	/// <summary><c>InvalidStyleError</c>'s message. A style without <c>:</c> has the value <c>undefined</c>.</summary>
	private static string Invalid(ReadOnlySpan<char> style, ReadOnlySpan<char> value, bool hasValue, string type) =>
		$"value for {style} {(hasValue ? value : "undefined")} is invalid, please use a valid {type}";

	/// <summary><c>/^\d+$/</c>.</summary>
	private static bool IsDigits(ReadOnlySpan<char> text) => !text.IsEmpty && QuadrantLexer.Digits(text) == text.Length;

	/// <summary><c>/^#?([\dA-Fa-f]{6}|[\dA-Fa-f]{3})$/</c>.</summary>
	private static bool IsHexCode(ReadOnlySpan<char> text)
	{
		if (text.StartsWith('#'))
		{
			text = text[1..];
		}

		return text.Length is 3 or 6 && !text.ContainsAnyExcept(HexDigits);
	}

	private static readonly System.Buffers.SearchValues<char> HexDigits = System.Buffers.SearchValues.Create("0123456789abcdefABCDEF");
}

/// <summary>A point of <see cref="QuadrantDb.Points"/>: its text, class, position as the source writes it, and styles.</summary>
internal sealed class QuadrantDbPoint(string text, string className, string x, string y, QuadrantStyles styles)
{
	public string Text { get; } = text;

	public string ClassName { get; } = className;

	public string X { get; } = x;

	public string Y { get; } = y;

	public QuadrantStyles Styles { get; } = styles;
}

/// <summary>The <c>StylesObject</c> of <c>parseStyles</c>: what a point's or a class's styles set.</summary>
internal sealed class QuadrantStyles(double? radius, string? color, string? strokeColor, string? strokeWidth)
{
	public double? Radius { get; } = radius;

	public string? Color { get; } = color;

	public string? StrokeColor { get; } = strokeColor;

	public string? StrokeWidth { get; } = strokeWidth;
}
