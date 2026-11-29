using CsCheck;
using SplashTheMusical.Diagrams.XyChart;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random XY charts in the form <see cref="XyChartParser"/> gives them: both headers and every orientation, the title
/// and the accessibility text in each form the writer has, x-axes with categories, a range or only a title, y-axes with
/// a range or only a title, and line and bar plots with and without titles and point labels, in any order. Text is
/// <see cref="GenText.Label"/> text, with line breaks, entity codes and HTML line breaks.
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
			});
}
