namespace SplashTheMusical.Layout.Rough;

/// <summary>
/// The options roughjs's renderer reads, with the defaults of <c>RoughGenerator</c>. Like roughjs's options object, it
/// holds the <see cref="Randomizer"/> its first draw makes, so a set of options is used for one call only, as the
/// generator's merge of the defaults and a caller's options gives each call its own.
/// </summary>
internal sealed record RoughOptions
{
	public double MaxRandomnessOffset { get; init; } = 2;

	public double Roughness { get; init; } = 1;

	public double Bowing { get; init; } = 1;

	public double CurveFitting { get; init; } = 0.95;

	public double CurveTightness { get; init; }

	public double CurveStepCount { get; init; } = 9;

	/// <summary>The seed of <see cref="RoughRandom"/>. 0 draws from <see cref="Unseeded"/>.</summary>
	public int Seed { get; init; }

	public bool DisableMultiStroke { get; init; }

	public bool PreserveVertices { get; init; }

	/// <summary>The fill colour, or null for none. The generator fills a shape whose fill is set.</summary>
	public string? Fill { get; init; }

	/// <summary>The fill style. Only <c>solid</c> is ported, and <see cref="RoughGenerator"/> refuses another with a fill.</summary>
	public string FillStyle { get; init; } = "hachure";

	/// <summary>The stroke colour. The generator leaves out a shape's outline when it is <c>none</c>.</summary>
	public string Stroke { get; init; } = "#000";

	public double FillShapeRoughnessGain { get; init; } = 0.8;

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
	internal RoughOptions AlterSeed() => this with { Randomizer = null, Seed = Seed != 0 ? unchecked(Seed + 1) : 0 };

	internal double Random() => (Randomizer ??= new RoughRandom(Seed, Unseeded)).Next();
}
