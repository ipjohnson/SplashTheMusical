using InauguralSwim;

namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// The options roughjs's renderer reads, with the defaults of <c>RoughGenerator</c>. Like roughjs's options object, it
/// holds the <see cref="Randomizer"/> its first draw makes, so a set of options is used for one call only, as the
/// generator's merge of the defaults and a caller's options gives each call its own.
/// </summary>
internal sealed class RoughOptions
{
	public RoughOptions()
	{
	}

	/// <summary>A copy of <paramref name="options"/>, whose properties an object initializer then changes.</summary>
	public RoughOptions(RoughOptions options)
		: this()
	{
		MaxRandomnessOffset = options.MaxRandomnessOffset;
		Roughness = options.Roughness;
		Bowing = options.Bowing;
		CurveFitting = options.CurveFitting;
		CurveTightness = options.CurveTightness;
		CurveStepCount = options.CurveStepCount;
		Seed = options.Seed;
		DisableMultiStroke = options.DisableMultiStroke;
		DisableMultiStrokeFill = options.DisableMultiStrokeFill;
		PreserveVertices = options.PreserveVertices;
		Fill = options.Fill;
		FillStyle = options.FillStyle;
		Stroke = options.Stroke;
		StrokeWidth = options.StrokeWidth;
		FillWeight = options.FillWeight;
		HachureAngle = options.HachureAngle;
		HachureGap = options.HachureGap;
		DashOffset = options.DashOffset;
		DashGap = options.DashGap;
		ZigzagOffset = options.ZigzagOffset;
		StrokeLineDash = options.StrokeLineDash;
		StrokeLineDashOffset = options.StrokeLineDashOffset;
		FillLineDash = options.FillLineDash;
		FillLineDashOffset = options.FillLineDashOffset;
		FillShapeRoughnessGain = options.FillShapeRoughnessGain;
		NodeMath = options.NodeMath;
		Check = options.Check;
		Budget = options.Budget;
		Simplification = options.Simplification;
		Unseeded = options.Unseeded;
		Randomizer = options.Randomizer;
	}

	public double MaxRandomnessOffset { get; init; } = 2;

	public double Roughness { get; init; } = 1;

	public double Bowing { get; init; } = 1;

	public double CurveFitting { get; init; } = 0.95;

	public double CurveTightness { get; init; }

	public double CurveStepCount { get; init; } = 9;

	/// <summary>The seed of <see cref="RoughRandom"/>. 0 draws from <see cref="Unseeded"/>.</summary>
	public int Seed { get; init; }

	public bool DisableMultiStroke { get; init; }

	/// <summary>Whether a pattern fill draws each of its lines once, where <see cref="DisableMultiStroke"/> is the outline's.</summary>
	public bool DisableMultiStrokeFill { get; init; }

	public bool PreserveVertices { get; init; }

	/// <summary>
	/// Whether the drawable is written in STM's light drawing, which no roughjs option gives: its paths through
	/// <see cref="RoughLightPath"/> rather than <c>opsToPath</c>. The generator draws as it does without it.
	/// <see cref="Budget"/> holds it, which a render shares across its options, so the options are no larger.
	/// </summary>
	public bool Light => Budget.Light;

	/// <summary>
	/// A <see cref="FillStyle"/> of STM's own: a hachure fill that the stylesheet colours through its path's stroke, as
	/// the rules of a swimlane's title and body do. roughjs fills with <c>hachure</c> in a style it does not know, so
	/// without <see cref="Light"/> the name changes nothing. It is a fill style and not a flag, so the options are no
	/// larger.
	/// </summary>
	public const string StrokedHachure = "stroked-hachure";

	/// <summary>
	/// Whether the fill is <see cref="StrokedHachure"/>. The light drawing then keeps a covering fill of a rectangle a
	/// stroked path: one line along the rectangle, as wide as its other side.
	/// </summary>
	public bool StrokedFill => FillStyle == StrokedHachure;

	/// <summary>The fill colour, or null for none. The generator fills a shape whose fill is set.</summary>
	public string? Fill { get; init; }

	/// <summary>
	/// The fill style: <c>solid</c>, <c>hachure</c>, <c>zigzag</c>, <c>cross-hatch</c>, <c>dots</c>, <c>dashed</c> or
	/// <c>zigzag-line</c>. roughjs fills with <c>hachure</c> in any other.
	/// </summary>
	public string FillStyle { get; init; } = "hachure";

	/// <summary>The stroke colour. The generator leaves out a shape's outline when it is <c>none</c>.</summary>
	public string Stroke { get; init; } = "#000";

	public double StrokeWidth { get; init; } = 1;

	/// <summary>The width of a pattern fill's lines and of its dots, or, when negative, half <see cref="StrokeWidth"/>.</summary>
	public double FillWeight { get; init; } = -1;

	/// <summary>The angle of the hachure lines in degrees.</summary>
	public double HachureAngle { get; init; } = -41;

	/// <summary>The distance between hachure lines, or, when negative, 4 times <see cref="StrokeWidth"/>.</summary>
	public double HachureGap { get; init; } = -1;

	/// <summary>A dash's length in the <c>dashed</c> style, or, when negative, the hachure gap.</summary>
	public double DashOffset { get; init; } = -1;

	/// <summary>The gap between dashes in the <c>dashed</c> style, or, when negative, the hachure gap.</summary>
	public double DashGap { get; init; } = -1;

	/// <summary>A tooth's length in the <c>zigzag-line</c> style, or, when negative, the hachure gap.</summary>
	public double ZigzagOffset { get; init; } = -1;

	/// <summary>The <c>stroke-dasharray</c> of the outline's paths, or null for none.</summary>
	public IReadOnlyList<double>? StrokeLineDash { get; init; }

	public double StrokeLineDashOffset { get; init; }

	/// <summary>The <c>stroke-dasharray</c> of a pattern fill's path, or null for none.</summary>
	public IReadOnlyList<double>? FillLineDash { get; init; }

	public double FillLineDashOffset { get; init; }

	public double FillShapeRoughnessGain { get; init; } = 0.8;

	/// <summary>
	/// Whether the fills, ellipses, arcs and path arcs take <c>Math.sin</c> and <c>Math.cos</c> as Node 22's V8 computes
	/// them, <see cref="JsMath.Sin"/> and <see cref="JsMath.Cos"/>, in which <c>tools/oracle/rough-fixture.mjs</c>
	/// records its drawings. When it is false, the default, they take them as Chromium's V8 computes them, where mermaid.js
	/// runs: <see cref="JsMath.ChromiumSin"/> and <see cref="JsMath.ChromiumCos"/>.
	/// </summary>
	public bool NodeMath { get; init; }

	/// <summary>
	/// Ticked once per scan line and per line of a pattern fill, whose count grows with the shape's size, so the render's
	/// token and deadline stop the fill of a large shape.
	/// </summary>
	public LayoutCheck Check { get; init; } = LayoutCheck.None;

	/// <summary>Counts the strokes of the pattern fills, which a render shares across its calls.</summary>
	public RoughStrokeBudget Budget { get; init; } = RoughStrokeBudget.None;

	/// <summary>
	/// How much <c>path</c> simplifies a path's points before it strokes them as linear paths. 0 stands for roughjs's
	/// unset option, and a value of 1 or more strokes the path's own segments.
	/// </summary>
	public double Simplification { get; init; }

	/// <summary>The stand-in for <c>Math.random</c>, which roughjs draws from when <see cref="Seed"/> is 0.</summary>
	public Func<double>? Unseeded { get; init; }

	/// <summary>The generator the first draw makes from <see cref="Seed"/>, or null before it.</summary>
	public RoughRandom? Randomizer { get; set; }

	/// <summary>The seed the options' draws have left, as roughjs's <c>randomizer.seed</c> holds it, or <see cref="Seed"/> before the first.</summary>
	public int EndSeed => Randomizer?.Seed ?? Seed;

	/// <summary><c>cloneOptionsAlterSeed</c>: a copy with no randomizer and, unless the seed is 0, the next seed.</summary>
	internal RoughOptions AlterSeed() => new(this) { Randomizer = null, Seed = Seed != 0 ? unchecked(Seed + 1) : 0 };

	internal double Random() => (Randomizer ??= new RoughRandom(Seed, Unseeded)).Next();

	/// <summary>A draw of <c>Math.random</c>, which the pattern fills make whatever the seed.</summary>
	internal double MathRandom() => Unseeded is { } random
		? random()
		: throw new InvalidOperationException("roughjs's pattern fill draws from Math.random, and RoughOptions.Unseeded is not set.");
}
