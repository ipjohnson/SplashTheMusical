// Upstream: packages/mermaid/src/diagrams/packet/styles.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Packet;

/// <summary>
/// The packet diagram's styles: the rules of <c>styles</c> in <c>styles.ts</c>, from <c>defaultPacketStyleOptions</c>
/// with the theme variable <c>packet</c> merged over them as <c>cleanAndMerge</c> does.
/// </summary>
/// <remarks>
/// A declaration whose value is outside <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis
/// drops one it cannot read.
/// </remarks>
internal static class PacketStyles
{
	/// <summary><c>defaultPacketStyleOptions</c>.</summary>
	private static readonly (string Name, string Value)[] Defaults = BuildDefaults();

	private static (string Name, string Value)[] BuildDefaults() =>
	[
		("byteFontSize", "10px"),
		("startByteColor", "black"),
		("endByteColor", "black"),
		("labelColor", "black"),
		("labelFontSize", "12px"),
		("titleColor", "black"),
		("titleFontSize", "14px"),
		("blockStrokeColor", "black"),
		("blockStrokeWidth", "1"),
		("blockFillColor", "#efefef"),
	];

	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		CssDeclaration? Theme(string property, string name) => CssDeclaration.FromTheme(property, Option(config, name));
		return
		[
			Rule(".packetByte", Theme("font-size", "byteFontSize")),
			Rule(".packetByte.start", Theme("fill", "startByteColor")),
			Rule(".packetByte.end", Theme("fill", "endByteColor")),
			Rule(".packetLabel", Theme("fill", "labelColor"), Theme("font-size", "labelFontSize")),
			Rule(".packetTitle", Theme("fill", "titleColor"), Theme("font-size", "titleFontSize")),
			Rule(".packetBlock", Theme("stroke", "blockStrokeColor"), Theme("stroke-width", "blockStrokeWidth"), Theme("fill", "blockFillColor")),
		];
	}

	/// <summary>
	/// The pixels of a font size option the rules write, such as <c>labelFontSize</c>: <c>12px</c> and <c>12.5px</c>,
	/// or <paramref name="fallback"/> when the option is not such a size.
	/// </summary>
	public static double FontSize(MermaidConfig config, string name, double fallback)
	{
		var value = Option(config, name);
		if (value is not { Kind: MermaidValueKind.String })
		{
			return fallback;
		}

		var text = value.String.AsSpan().Trim();
		return text.EndsWith("px", StringComparison.Ordinal)
			&& double.TryParse(text[..^2], NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels)
				? pixels
				: fallback;
	}

	/// <summary>The option of <c>themeVariables.packet</c>, or its default when the theme variable has no such key.</summary>
	private static MermaidValue Option(MermaidConfig config, string name)
	{
		if (config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables
			&& variables["packet"] is { Kind: MermaidValueKind.Mapping } packet
			&& packet[name] is { } value)
		{
			return value;
		}

		foreach (var (key, fallback) in Defaults)
		{
			if (key == name)
			{
				return MermaidValue.FromString(fallback);
			}
		}

		throw new ArgumentOutOfRangeException(nameof(name), name, null);
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
