using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams.Figure;
using SplashTheMusical.Diagrams.State;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.XyChart;

/// <summary>
/// The annotations of an XY chart, which <c>docs/enhanced-diagrams.md</c> gives: the words it takes, the values they
/// hold, and the check of them once the whole source is read, because the axis and the values may come after them.
/// </summary>
internal static class XyChartAnnotations
{
	private const int Axis = AnnotationWords.FirstStatement;
	private const int Plot = AnnotationWords.FirstStatement + 1;

	public static AnnotationWords Words { get; } = BuildWords();

	private static AnnotationWords BuildWords() => new(
		"An XY chart",
		["an axis", "a line or a bar"],
		[
			new AnnotationWord("target", AnnotationValue.Some, "a number of the y-axis, a colon and a text", 1 << AnnotationWords.Diagram, repeats: true),
			new AnnotationWord("event", AnnotationValue.Some, "a category or a number of the x-axis, a colon and a text", 1 << AnnotationWords.Diagram, repeats: true),
			new AnnotationWord("callout", AnnotationValue.Some, "max, min, first, last, or a category or a number of the x-axis, with a colon and a text or without", 1 << Plot, repeats: true),
		]);

	/// <summary>The place of an annotation above the statement that starts with a token of <paramref name="kind"/>.</summary>
	public static int PlaceOf(XyChartTokenKind kind) => kind switch
	{
		XyChartTokenKind.XAxis or XyChartTokenKind.YAxis => Axis,
		XyChartTokenKind.Line or XyChartTokenKind.Bar => Plot,
		_ => AnnotationWords.Setting,
	};

	/// <summary>
	/// Adds a warning for each value that is not one its word takes, and for each <c>@event</c> and <c>@callout</c> at a
	/// place the chart does not have.
	/// </summary>
	public static void Check(XyChartDocument document, DiagramParseContext context)
	{
		XyChartPlaces? places = null;
		for (var i = 0; i < document.DiagramAnnotations.Count; i++)
		{
			var annotation = document.DiagramAnnotations[i];
			if (annotation.Ignored || annotation.Value is not { } value || annotation.Word is not ("target" or "event"))
			{
				continue;
			}

			if (Read(value, needsText: true) is not { } mark || (annotation.Word == "target" && Number(mark.Place) is null))
			{
				AnnotationReader.RefuseValue(context, Words, annotation);
			}
			else if (annotation.Word == "event")
			{
				places ??= new XyChartPlaces(document, XyChartDb.From(document, null));
				if (!places.Has(mark))
				{
					AnnotationReader.RefuseValue(context, annotation, places.Missing("event", mark));
				}
			}
		}

		var plot = -1;
		foreach (var statement in document.Statements)
		{
			if (statement is not XyChartPlot)
			{
				continue;
			}

			plot++;
			for (var i = 0; i < statement.Annotations.Count; i++)
			{
				var annotation = statement.Annotations[i];
				if (annotation is not { Word: "callout", Ignored: false, Value: { } value })
				{
					continue;
				}

				if (Read(value, needsText: false) is not { } mark)
				{
					AnnotationReader.RefuseValue(context, Words, annotation);
				}
				else if (!IsKeyword(mark))
				{
					places ??= new XyChartPlaces(document, XyChartDb.From(document, null));
					var data = places.Db.Plots[plot];
					if (!places.Has(mark))
					{
						AnnotationReader.RefuseValue(context, annotation, places.Missing("callout", mark));
					}
					else if (places.ValueAt(data, mark) < 0)
					{
						AnnotationReader.RefuseValue(context, annotation, places.WithoutValue(data, mark));
					}
				}
			}
		}
	}

	/// <summary>
	/// The place and the text of a <c>@target</c>, an <c>@event</c> or a <c>@callout</c>, or <c>null</c> when
	/// <paramref name="value"/> has no place, no text after its colon, or quotes that do not close.
	/// </summary>
	/// <param name="value">The value of the annotation.</param>
	/// <param name="needsText">Whether a value without a colon and a text is none.</param>
	public static XyChartMark? Read(string value, bool needsText)
	{
		var colon = FigureSyntax.ColonIn(value, quotes: true);
		var place = StateLexer.Trim(colon < 0 ? value : value.AsSpan(0, colon));
		var text = colon < 0 ? default : StateLexer.Trim(value.AsSpan(colon + 1));
		if (colon < 0 ? needsText : text.Length == 0)
		{
			return null;
		}

		var quoted = place.Length > 0 && place[0] == '"';
		if (quoted)
		{
			place = place[1..];
			if (place.IndexOf('"') != place.Length - 1)
			{
				return null;
			}

			place = StateLexer.Trim(place[..^1]);
		}

		return place.Length == 0 ? null : new XyChartMark(place.ToString(), quoted, colon < 0 ? null : text.ToString());
	}

	/// <summary>Whether a <c>@callout</c> names its value by what it is. A category of the same name is quoted.</summary>
	public static bool IsKeyword(XyChartMark mark) => !mark.Quoted && mark.Place is "max" or "min" or "first" or "last";

	/// <summary>The number <paramref name="text"/> is in the chart's own form, which has no exponent, or <c>null</c>.</summary>
	public static double? Number(string text) =>
		XyChartLexer.NumberLength(text) == text.Length
		&& double.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var number)
		&& double.IsFinite(number)
			? number
			: null;
}

/// <summary>What a <c>@target</c>, an <c>@event</c> or a <c>@callout</c> names, and its text.</summary>
internal readonly struct XyChartMark(string place, bool quoted, string? text)
{
	/// <summary>The part before the colon, without its quotes.</summary>
	public string Place { get; } = place;

	public bool Quoted { get; } = quoted;

	/// <summary>The part after the colon, or <c>null</c> without one.</summary>
	public string? Text { get; } = text;
}

/// <summary>
/// The places of a chart's x-axis as the enhanced layout has them: its categories, or its numbers, which count the
/// values from 1 when the source gives neither. Each plot fills them from the first on, also one above the
/// <c>x-axis</c> statement.
/// </summary>
internal sealed class XyChartPlaces
{
	// A list of the categories in a warning ends near this length.
	private const int ListLength = 80;

	private const double Tolerance = 1e-6;

	private readonly List<string>? _categories;
	private readonly bool _counted;
	private readonly double _from;
	private readonly double _to;
	private string? _list;

	public XyChartPlaces(XyChartDocument document, XyChartDb db)
	{
		Db = db;
		_categories = db.XAxis.Categories;
		if (_categories is not null)
		{
			return;
		}

		_counted = true;
		foreach (var statement in document.Statements)
		{
			_counted &= statement is not XyChartAxis { Axis: XyChartAxisKind.X, Range: not null };
		}

		_from = _counted ? 1 : db.XAxis.Min;
		_to = _counted ? 1 : db.XAxis.Max;
		if (_counted)
		{
			foreach (var plot in db.Plots)
			{
				_to = Math.Max(_to, plot.Data.Count);
			}
		}
	}

	public XyChartDb Db { get; }

	/// <summary>Whether the axis has the category or the number that <paramref name="mark"/> names.</summary>
	public bool Has(XyChartMark mark) => PlaceOf(mark) is not null;

	/// <summary>The index of the category that <paramref name="mark"/> names, or the number, or <c>null</c> when the axis has neither.</summary>
	public double? PlaceOf(XyChartMark mark)
	{
		if (_categories is not null)
		{
			var index = CategoryAt(mark);
			return index < 0 ? null : index;
		}

		return XyChartAnnotations.Number(mark.Place) is { } number && number >= Math.Min(_from, _to) && number <= Math.Max(_from, _to) ? number : null;
	}

	/// <summary>The index of the value that <paramref name="plot"/> has at <paramref name="mark"/>, or -1.</summary>
	public int ValueAt(XyChartDbPlot plot, XyChartMark mark)
	{
		var index = _categories is not null ? CategoryAt(mark) : IndexOf(XyChartAnnotations.Number(mark.Place), plot.Data.Count);
		return index >= 0 && index < plot.Data.Count && plot.Data[index].Value is not null ? index : -1;
	}

	/// <summary>The warning that the axis has no place <paramref name="mark"/>.</summary>
	public string Missing(string word, XyChartMark mark) =>
		_categories is null
			? $"'@{word}' names '{mark.Place}', and the x-axis has the numbers from {JsNumber.ToString(_from)} to {JsNumber.ToString(_to)}."
			: $"'@{word}' names the category '{mark.Place}', which the x-axis does not have. {_list ??= ListOf(_categories)}";

	/// <summary>The warning that <paramref name="plot"/> has no value at the place <paramref name="mark"/> of the axis.</summary>
	public string WithoutValue(XyChartDbPlot plot, XyChartMark mark)
	{
		var name = plot.Kind == XyChartPlotKind.Line ? "line" : "bar";
		var count = 0;
		while (count < plot.Data.Count && plot.Data[count].Value is not null)
		{
			count++;
		}

		// A plot keeps the empty places of the categories it was given before a later x-axis statement.
		var last = _counted ? count : count == plot.Data.Count ? _to : _from + ((_to - _from) / (plot.Data.Count - 1) * (count - 1));
		var places = _categories is not null
			? count == 1 ? "It has one for the first category alone." : $"It has one for each of the first {count} categories."
			: count == 1
				? $"Its one value stands at {JsNumber.ToString(_from)}."
				: $"Its {count} values stand at even steps from {JsNumber.ToString(_from)} to {JsNumber.ToString(last)}.";
		return $"'@callout' names '{mark.Place}', where the {name} has no value. {places}";
	}

	/// <summary>
	/// The index of the first category that <paramref name="mark"/> names, or -1. The chart reads a category without quotes
	/// without the space in it, so a mark without quotes may have that space.
	/// </summary>
	private int CategoryAt(XyChartMark mark)
	{
		var index = IndexOf(mark.Place);
		return index < 0 && !mark.Quoted && mark.Place.Contains(' ', StringComparison.Ordinal)
			? IndexOf(mark.Place.Replace(" ", "", StringComparison.Ordinal))
			: index;
	}

	private int IndexOf(string category)
	{
		for (var i = 0; i < _categories!.Count; i++)
		{
			if (_categories[i] == category)
			{
				return i;
			}
		}

		return -1;
	}

	/// <summary>The index of the value at <paramref name="number"/> of a plot with <paramref name="count"/> values, or -1.</summary>
	private int IndexOf(double? number, int count)
	{
		if (number == _from)
		{
			return 0;
		}

		if (number is not { } at || count < 2)
		{
			return -1;
		}

		var index = (at - _from) / (_counted ? 1 : (_to - _from) / (count - 1));
		var nearest = Math.Floor(index + 0.5);
		return nearest >= 0 && nearest < count && Math.Abs(index - nearest) <= Tolerance ? (int)nearest : -1;
	}

	private static string ListOf(List<string> categories)
	{
		if (categories.Count == 0)
		{
			return "It has none.";
		}

		if (categories[0].Length > ListLength)
		{
			return $"It has {categories.Count} of them.";
		}

		var list = new StringBuilder("It has ").Append(categories[0]);
		for (var i = 1; i < categories.Count; i++)
		{
			if (list.Length + categories[i].Length > ListLength)
			{
				return list.Append(" and ").Append(categories.Count - i).Append(" more.").ToString();
			}

			_ = list.Append(i == categories.Count - 1 ? " and " : ", ").Append(categories[i]);
		}

		return list.Append('.').ToString();
	}
}
