// Upstream: packages/mermaid/src/diagrams/treemap/db.ts, packages/mermaid/src/diagrams/treemap/renderer.ts
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// The keys of the <c>treemap</c> config that <c>draw</c> reads, as <c>TreeMapDB.getConfig</c> gives them: the default
/// config's <c>treemap</c> with the diagram's over it, read as <c>draw</c> reads each one.
/// </summary>
/// <remarks>
/// <c>treemap</c> is not in mermaid's config schema, so <see cref="MermaidConfig"/> has no property for it. The keys come
/// from the config the render's <see cref="MermaidStyles"/> were resolved from, merged again once per styles.
/// </remarks>
internal sealed class TreemapConfig
{
	/// <summary><c>config.padding ?? 10</c>, the gap between siblings.</summary>
	public double Padding { get; private init; } = 10;

	/// <summary><c>config.nodeWidth ? config.nodeWidth * 10 : 960</c>.</summary>
	public double Width { get; private init; } = 1000;

	/// <summary><c>config.nodeHeight ? config.nodeHeight * 10 : 500</c>.</summary>
	public double Height { get; private init; } = 400;

	/// <summary><c>config.showValues !== false</c>.</summary>
	public bool ShowValues { get; private init; } = true;

	/// <summary><c>config.diagramPadding ?? 8</c>.</summary>
	public double DiagramPadding { get; private init; } = 8;

	/// <summary><c>config.useMaxWidth || false</c>.</summary>
	public bool UseMaxWidth { get; private init; } = true;

	/// <summary><c>config.valueFormat</c>, or <c>null</c> for the default <c>,</c>.</summary>
	public MermaidValue? ValueFormat { get; private init; }

	/// <summary>The treemap config of a render's styles, merged once and kept by them.</summary>
	public static TreemapConfig Of(MermaidStyles styles)
	{
		ArgumentNullException.ThrowIfNull(styles);
		return styles.LayoutValue(styles, static s => From(ConfigMerge.Apply(s.Key.Site, s.Key.DocumentConfig, s.Key.DiagramType)["treemap"]), static value => value as TreemapConfig);
	}

	/// <summary>The keys of a <c>treemap</c> mapping, with defaultConfig.ts's values where it has none.</summary>
	internal static TreemapConfig From(MermaidValue? treemap)
	{
		MermaidValue? Key(string name) => treemap is { Kind: MermaidValueKind.Mapping } ? treemap[name] : null;
		var nodeWidth = Key("nodeWidth") ?? MermaidValue.FromNumber(100);
		var nodeHeight = Key("nodeHeight") ?? MermaidValue.FromNumber(40);
		return new TreemapConfig
		{
			Padding = Key("padding") is { Kind: not MermaidValueKind.Null } padding ? ToNumber(padding) : 10,
			Width = Truthy(nodeWidth) ? ToNumber(nodeWidth) * 10 : 960,
			Height = Truthy(nodeHeight) ? ToNumber(nodeHeight) * 10 : 500,
			ShowValues = Key("showValues") is not { Kind: MermaidValueKind.Boolean, Boolean: false },
			DiagramPadding = Key("diagramPadding") is { Kind: not MermaidValueKind.Null } diagramPadding ? ToNumber(diagramPadding) : 8,
			UseMaxWidth = Key("useMaxWidth") is not { } useMaxWidth || Truthy(useMaxWidth),
			ValueFormat = Key("valueFormat"),
		};
	}

	/// <summary>JavaScript's truthiness of a config value.</summary>
	public static bool Truthy(MermaidValue value) => PreambleParser.IsTruthy(value);

	/// <summary>JavaScript's <c>Number(value)</c>, which <c>*</c>, <c>-</c> and d3's <c>+x</c> apply.</summary>
	private static double ToNumber(MermaidValue value) => value.Kind switch
	{
		MermaidValueKind.Null => 0,
		MermaidValueKind.Boolean => value.Boolean ? 1 : 0,
		MermaidValueKind.Number => value.Number,
		MermaidValueKind.String => JsDate.ToNumber(value.String),
		MermaidValueKind.Sequence when value.Items.Count == 0 => 0,
		MermaidValueKind.Sequence when value.Items.Count == 1 => ToNumber(value.Items[0]),
		_ => double.NaN,
	};
}
