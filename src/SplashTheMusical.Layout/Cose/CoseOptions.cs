using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Layout.Cose;

/// <summary>cytoscape-cose-bilkent's <c>quality</c>, which sets layout-base's <c>LayoutConstants.QUALITY</c>.</summary>
internal enum CoseQuality
{
	/// <summary><c>draft</c>: the cooling adjuster is the cooling cycle.</summary>
	Draft = 0,

	/// <summary><c>default</c>: the cooling adjuster is a third of the cooling cycle.</summary>
	Default = 1,

	/// <summary><c>proof</c>: the cooling adjuster stays 1, the slowest cooling.</summary>
	Proof = 2,
}

/// <summary>
/// The options of cytoscape-cose-bilkent 4.1.0 that change positions, with its defaults. Its <c>getUserOptions</c>
/// copies them into cose-base's and layout-base's constants before each layout, and the layout reads them from there.
/// The constants layout-base computes when it loads, such as <c>MIN_REPULSION_DIST</c> and
/// <c>DEFAULT_RADIAL_SEPARATION</c>, keep the values of the default edge length.
/// </summary>
internal sealed record CoseOptions
{
	/// <summary>What mermaid's cose-bilkent layout passes: <c>quality: "proof"</c> and the defaults.</summary>
	public static CoseOptions Mermaid { get; } = BuildMermaid();

	private static CoseOptions BuildMermaid() => new() { Quality = CoseQuality.Proof };

	public CoseQuality Quality { get; init; } = CoseQuality.Default;

	/// <summary><c>nodeRepulsion</c>, <c>DEFAULT_REPULSION_STRENGTH</c>.</summary>
	public double NodeRepulsion { get; init; } = 4500;

	/// <summary><c>idealEdgeLength</c>, <c>DEFAULT_EDGE_LENGTH</c>.</summary>
	public double IdealEdgeLength { get; init; } = 50;

	/// <summary><c>edgeElasticity</c>, <c>DEFAULT_SPRING_STRENGTH</c>.</summary>
	public double EdgeElasticity { get; init; } = 0.45;

	/// <summary><c>nestingFactor</c>, <c>PER_LEVEL_IDEAL_EDGE_LENGTH_FACTOR</c>.</summary>
	public double NestingFactor { get; init; } = 0.1;

	/// <summary><c>gravity</c>, <c>DEFAULT_GRAVITY_STRENGTH</c>.</summary>
	public double Gravity { get; init; } = 0.25;

	/// <summary><c>numIter</c>, <c>MAX_ITERATIONS</c>.</summary>
	public double NumIter { get; init; } = 2500;

	/// <summary><c>tile</c>: whether nodes without edges are tiled in a compound node of their own.</summary>
	public bool Tile { get; init; } = true;

	/// <summary><c>tilingPaddingVertical</c>: the space between the rows of tiled nodes.</summary>
	public double TilingPaddingVertical { get; init; } = 10;

	/// <summary><c>tilingPaddingHorizontal</c>: the space between the tiled nodes of a row.</summary>
	public double TilingPaddingHorizontal { get; init; } = 10;

	/// <summary><c>gravityRange</c>, <c>DEFAULT_GRAVITY_RANGE_FACTOR</c>.</summary>
	public double GravityRange { get; init; } = 3.8;

	/// <summary><c>gravityCompound</c>, <c>DEFAULT_COMPOUND_GRAVITY_STRENGTH</c>.</summary>
	public double GravityCompound { get; init; } = 1.0;

	/// <summary><c>gravityRangeCompound</c>, <c>DEFAULT_COMPOUND_GRAVITY_RANGE_FACTOR</c>.</summary>
	public double GravityRangeCompound { get; init; } = 1.5;

	/// <summary><c>initialEnergyOnIncremental</c>, <c>DEFAULT_COOLING_FACTOR_INCREMENTAL</c>.</summary>
	public double InitialEnergyOnIncremental { get; init; } = 0.5;

	/// <summary><c>randomize</c>. When it is false the layout is incremental and starts from the given positions.</summary>
	public bool Randomize { get; init; } = true;

	/// <summary>
	/// Whether the layout takes <c>Math.pow</c>, <c>Math.sin</c> and <c>Math.cos</c> as Node 22's V8 computes them,
	/// <see cref="JsMath.Pow"/>, <see cref="JsMath.Sin"/> and <see cref="JsMath.Cos"/>, in which
	/// <c>tools/oracle/cose-fixture.mjs</c> records its layouts. When it is false, the default, the layout takes them as
	/// Chromium 157's V8 computes them, where the oracle's mermaid.js runs: <see cref="JsMath.ChromiumPow"/>,
	/// <see cref="JsMath.ChromiumSin"/> and <see cref="JsMath.ChromiumCos"/>.
	/// </summary>
	public bool NodeMath { get; init; }
}
