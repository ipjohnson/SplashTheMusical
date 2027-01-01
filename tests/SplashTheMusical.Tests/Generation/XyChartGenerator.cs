using System.Text;
using CsCheck;
using SplashTheMusical.Diagrams.XyChart;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random XY charts in the form <see cref="XyChartParser"/> gives them: both headers and every orientation, the title
/// and the accessibility text in each form the writer has, x-axes with categories, a range or only a title, y-axes with
/// a range or only a title, and line and bar plots with and without titles and point labels, in any order. Every second chart has
/// annotations. Text is <see cref="GenText.Label"/> text, with line breaks, entity codes and HTML line breaks.
/// </summary>
/// <remarks>
/// No text holds <c>"</c>, which no quoted text holds, or <c>%</c>, which starts a comment at the start of a line.
/// Every chart has a plot, because mermaid.js fails to draw a chart without one.
/// </remarks>
public static class XyChartGenerator
{
	private static readonly Gen<string> Text = GenText.Label.Select(t => GenText.WithoutTags(GenText.Without(t, "\"%")));

	private static readonly Gen<double> Value = Gen.Frequency(
		(6, Gen.Int[-1000, 1000].Select(i => (double)i)),
		(4, Gen.Int[-100_000, 100_000].Select(i => i / 1000.0)),
		(1, Gen.OneOf(Gen.Const(-0.0), Gen.Const(0.1), Gen.Const(1e-7), Gen.Const(123456789012.5), Gen.Const(1e21), Gen.Const(-2.5e-12))));

	private static readonly Gen<XyChartRange> Range = Gen.Select(Value, Value, (min, max) => new XyChartRange(min, max));

	private static readonly Gen<XyChartStatement> XAxis = Gen.Frequency(
		(3, Gen.Select(Text.OrNull(), Text.List[1, 6], (title, categories) => (XyChartStatement)new XyChartAxis(XyChartAxisKind.X) { Title = title, Categories = categories })),
		(2, Gen.Select(Text.OrNull(), Range, (title, range) => (XyChartStatement)new XyChartAxis(XyChartAxisKind.X) { Title = title, Range = range })),
		(1, Text.Select(title => (XyChartStatement)new XyChartAxis(XyChartAxisKind.X) { Title = title })));

	private static readonly Gen<XyChartStatement> YAxis = Gen.Frequency(
		(2, Gen.Select(Text.OrNull(), Range, (title, range) => (XyChartStatement)new XyChartAxis(XyChartAxisKind.Y) { Title = title, Range = range })),
		(1, Text.Select(title => (XyChartStatement)new XyChartAxis(XyChartAxisKind.Y) { Title = title })));

	private static readonly Gen<XyChartPoint> Point = Gen.Select(Value, Gen.Frequency((4, Gen.Const((string?)null)), (1, Text.Select(t => (string?)t))), (value, label) => new XyChartPoint(value, label));

	private static readonly Gen<XyChartPlot> Plot =
		Gen.Select(
			Gen.OneOf(Enum.GetValues<XyChartPlotKind>()),
			Text.OrNull(),
			Point.List[1, 8],
			(kind, title, points) => new XyChartPlot(kind) { Title = title, Points = points });

	private static readonly Gen<List<XyChartStatement>> Statements =
		Gen.Select(
			Gen.Frequency((2, XAxis), (2, YAxis), (3, Plot.Select(p => (XyChartStatement)p))).List[0, 5],
			Plot,
			Gen.Int[0, 5],
			(statements, plot, at) =>
			{
				statements.Insert(Math.Min(at, statements.Count), plot);
				return statements;
			});

	private static readonly Gen<XyChartOrientation?> Orientation = Gen.OneOf(
		Gen.Const((XyChartOrientation?)null),
		Gen.Const((XyChartOrientation?)XyChartOrientation.Vertical),
		Gen.Const((XyChartOrientation?)XyChartOrientation.Horizontal));

	public static Gen<XyChartDocument> Document { get; } =
		Gen.Select(
			Gen.Bool,
			Orientation,
			Text.OrNull(),
			GenText.Line.OrNull(),
			Gen.OneOf(GenText.Line, GenText.Lines).OrNull(),
			Statements,
			(beta, orientation, title, accTitle, description, statements) => new XyChartDocument
			{
				Beta = beta,
				Orientation = orientation,
				DiagramTitle = title,
				AccessibilityTitle = accTitle,
				AccessibilityDescription = description,
				Statements = statements,
			})
			.SelectMany(document => Gen.Select(Gen.UInt, GenText.Line, (seed, text) => Annotated(document, seed, text)));

	/// <summary>The chart with annotations the parser refuses none of, on every second seed.</summary>
	private static XyChartDocument Annotated(XyChartDocument document, uint seed, string text)
	{
		if (seed % 2 == 0)
		{
			return document;
		}

		var random = new Random((int)seed);
		var db = XyChartDb.From(document, null);
		var ranged = document.Statements.Exists(s => s is XyChartAxis { Axis: XyChartAxisKind.X, Range: not null });
		var longest = db.Plots.Max(p => p.Data.Count);
		MermaidAnnotation[] whole =
		[
			new("target", $"{Number(random.Next(-2000, 2000) / 8.0)}: {text}"), new("target", $".5: {text}"), new("subtitle", text),
			new("look", "mermaid"), new("note", text), new("source", text),
		];
		document.DiagramAnnotations =
		[
			.. Pick(random, whole),
			.. Pick(random, [.. Enumerable.Range(0, db.XAxis.Categories?.Count ?? longest).SelectMany(i => At("event", i, longest, $": {text}"))]),
		];
		var plot = 0;
		foreach (var statement in document.Statements)
		{
			MermaidAnnotation[] above = [new("note", text), new("note", "Ask @ada first")];
			if (statement is XyChartPlot)
			{
				var data = db.Plots[plot++].Data;
				var values = data.Count(d => d.Value is not null);
				above =
				[
					.. above, new("callout", "max"), new("callout", $"min: {text}"), new("callout", "first"), new("callout", $"last: {text}"),
					.. At("callout", random.Next(Math.Min(values, db.XAxis.Categories?.Count ?? values)), data.Count, ""),
				];
			}

			statement.Annotations = Pick(random, above);
		}

		return document;

		// The place of a plot's value, or none for a category that no comment can hold.
		IEnumerable<MermaidAnnotation> At(string word, int index, int count, string rest)
		{
			if (db.XAxis.Categories is { } categories)
			{
				// A category given twice stands at its first place.
				return categories[index].Length > 0 && !categories[index].Contains('\n', StringComparison.Ordinal)
					? [new(word, $"\"{categories[index]}\"{rest}")]
					: [];
			}

			var (min, max) = (db.XAxis.Min, db.XAxis.Max);
			return [new(word, (ranged ? Number(count == 1 || index == 0 ? min : index == count - 1 ? max : min + ((max - min) / (count - 1) * index)) : Number(index + 1)) + rest)];
		}
	}

	private static string Number(double value)
	{
		var text = new StringBuilder();
		XyChartWriter.WriteNumber(value, text);
		return text.ToString();
	}

	private static MermaidAnnotation[] Pick(Random random, params MermaidAnnotation[] annotations) => [.. annotations.Where(_ => random.Next(3) == 0)];
}
