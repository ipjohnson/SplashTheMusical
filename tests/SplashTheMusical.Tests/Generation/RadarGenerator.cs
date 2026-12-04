using CsCheck;
using SplashTheMusical.Diagrams.Radar;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random radar charts: axes and curves with and without labels, curves whose entries go by position and curves whose
/// entries name every axis in any order, with extra entries for other names, every option, the title, empty or not,
/// and the accessibility statements. Names are <c>ID</c>s, some of them a keyword or <c>true</c> with more letters,
/// which the lexer reads as one <c>ID</c>. Labels are <see cref="GenText.Label"/> text, with quotes, backslashes, line
/// breaks and entity codes, and no HTML tag but <c>&lt;br&gt;</c> and no <c>%%</c>, as <see cref="PieGenerator"/>'s.
/// Values are whole, decimal, zero, and large and small enough that JavaScript writes them with an exponent.
/// </summary>
public static class RadarGenerator
{
	private static readonly string[] Names =
	[
		"A", "B", "C", "Speed", "my-axis", "x_1", "_u", "a-b-c", "maxi", "axis2", "curve-b", "Ticks", "Title", "truth", "circ", "a9",
	];

	private static readonly Gen<string> Name = Gen.OneOf(Names);

	private static readonly Gen<string> Line = GenText.Line.Select(GenText.Folded);

	private static readonly Gen<string?> Label = Gen.Frequency(
		(6, GenText.Label.Select(GenText.WithoutTags).Select(WithoutDirectives)),
		(1, Gen.Const("")),
		(3, Gen.Const((string?)null)));

	private static readonly Gen<double> Value = Gen.Frequency(
		(4, Gen.Int[0, 100].Select(i => (double)i)),
		(4, Gen.Select(Gen.Int[0, 100], Gen.Int[1, 99], (whole, hundredths) => whole + (hundredths / 100.0))),
		(1, Gen.Const(0.0)),
		(1, Gen.OneOf(Gen.Const(1.5e25), Gen.Const(2.5e-7))));

	private static readonly Gen<RadarAxis> Axis = Gen.Select(Name, Label, (name, label) => new RadarAxis(name, label));

	private static readonly Gen<(bool? ShowLegend, double? Ticks, double? Max, double? Min, RadarGraticule? Graticule)> Options =
		Gen.Select(
			Gen.Bool.Select(b => (bool?)b).OrNullable(),
			Gen.Int[0, 40].Select(i => (double?)i).OrNullable(),
			Value.Select(v => (double?)v).OrNullable(),
			Value.Select(v => (double?)v).OrNullable(),
			Gen.OneOf(RadarGraticule.Circle, RadarGraticule.Polygon).Select(g => (RadarGraticule?)g).OrNullable(),
			(showLegend, ticks, max, min, graticule) => (showLegend, ticks, max, min, graticule));

	public static Gen<RadarDocument> Document { get; } =
		Gen.Select(
			Gen.Frequency((1, Gen.Const("")), (3, Line)).OrNull(),
			Line.OrNull(),
			Gen.OneOf<string>(Line, GenText.Lines.Select(GenText.Folded)).OrNull(),
			Axis.List[0, 6],
			Options,
			(title, accTitle, accDescr, axes, options) => (title, accTitle, accDescr, axes, options))
		.SelectMany(d => Curve(d.axes).List[0, 4].Select(curves => new RadarDocument
		{
			DiagramTitle = d.title,
			AccessibilityTitle = d.accTitle,
			AccessibilityDescription = d.accDescr,
			Axes = d.axes,
			Curves = curves,
			ShowLegend = d.options.ShowLegend,
			Ticks = d.options.Ticks,
			Max = d.options.Max,
			Min = d.options.Min,
			Graticule = d.options.Graticule,
		}));

	/// <summary>A curve by position, or, when there are axes, one with an entry for each axis's name in any order.</summary>
	private static Gen<RadarCurve> Curve(List<RadarAxis> axes)
	{
		var byPosition = Value.Select(v => new RadarEntry(null, v)).List[1, 8];
		var axisNames = axes.Select(a => a.Name).Distinct(StringComparer.Ordinal).ToList();
		var byAxis = Gen.Select(
			Value.Array[axisNames.Count],
			Gen.Int.Array[axisNames.Count],
			Gen.Select(Name, Value, (name, value) => new RadarEntry(name, value)).List[0, 2],
			(values, keys, extra) =>
			{
				var entries = axisNames.Select((name, i) => (Key: keys[i], Entry: new RadarEntry(name, values[i]))).OrderBy(e => e.Key).Select(e => e.Entry).ToList();
				entries.AddRange(extra);
				return entries;
			});
		var entries = axisNames.Count == 0 ? byPosition : Gen.Frequency((1, byPosition), (1, byAxis));
		return Gen.Select(Name, Label, entries, (name, label, list) => new RadarCurve(name, label) { Entries = list });
	}

	private static string WithoutDirectives(string label) =>
		label.Contains("%%", StringComparison.Ordinal) ? GenText.Without(label, "%") : label;

	private static Gen<T?> OrNullable<T>(this Gen<T?> gen) where T : struct =>
		Gen.Frequency((2, gen), (1, Gen.Const((T?)null)));
}
