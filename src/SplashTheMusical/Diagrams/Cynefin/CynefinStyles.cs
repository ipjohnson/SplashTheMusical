// Upstream: packages/mermaid/src/diagrams/cynefin/styles.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>
/// The Cynefin diagram's styles: the rules of <c>styles</c> in <c>styles.ts</c>, from the theme variable
/// <c>cynefin</c>, which every theme fills.
/// </summary>
/// <remarks>
/// The template computes <c>itemFontSize - 1</c> and <c>domainFontSize + 2</c> with JavaScript's operators, so a
/// size given as a string subtracts as a number and adds as text. A declaration whose value is outside
/// <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis drops one it cannot read.
/// </remarks>
internal static class CynefinStyles
{
	/// <summary>The size the root rule gives text that no rule of the type sizes.</summary>
	private const double RootFontSize = 16;

	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var theme = Variables(config);
		CssDeclaration? Theme(string property, string name, string unit = "") => CssDeclaration.FromTheme(property, theme?[name], unit);
		CssDeclaration? Fixed(string property, string value) => CssDeclaration.FromTheme(property, value);
		return
		[
			Rule(".cynefinDomain", Fixed("stroke", "none")),
			Rule(".cynefinDomainLabel", Theme("font-size", "domainFontSize", "px"), Fixed("font-weight", "bold"), Theme("fill", "labelColor")),
			Rule(".cynefinSubtitle", Fixed("font-size", Minus(theme?["itemFontSize"], 1) + "px"), Theme("fill", "textColor"), Fixed("font-style", "italic")),
			Rule(".cynefinItem", Fixed("fill-opacity", "0.95"), Theme("stroke", "boundaryColor"), Fixed("stroke-width", "1")),
			Rule(".cynefinItemText", Theme("font-size", "itemFontSize", "px"), Theme("fill", "textColor")),
			Rule(".cynefinItemOverflow", Fixed("fill-opacity", "0.6"), Theme("stroke", "boundaryColor"), Fixed("stroke-width", "1"), Fixed("stroke-dasharray", "3 2")),
			Rule(".cynefinBoundary", Theme("stroke", "boundaryColor"), Theme("stroke-width", "boundaryWidth"), Fixed("stroke-dasharray", "6 3")),
			Rule(".cynefinCliff", Theme("stroke", "cliffColor"), Theme("stroke-width", "cliffWidth")),
			Rule(".cynefinConfusion", Theme("stroke", "boundaryColor"), Fixed("stroke-width", "1.5"), Fixed("stroke-dasharray", "4 2")),
			Rule(".cynefinArrowLine", Theme("stroke", "arrowColor"), Theme("stroke-width", "arrowWidth"), Fixed("fill", "none")),
			Rule(".cynefinArrowHead", Theme("fill", "arrowColor"), Fixed("stroke", "none")),
			Rule(".cynefinArrowLabel", Fixed("font-size", Minus(theme?["itemFontSize"], 1) + "px"), Theme("fill", "textColor")),
			Rule(".cynefinTitle", Fixed("font-size", Plus(theme?["domainFontSize"], 2) + "px"), Fixed("font-weight", "bold"), Theme("fill", "labelColor")),
		];
	}

	/// <summary>The theme variable <c>cynefin</c>, or <c>null</c> when the theme has none.</summary>
	public static MermaidValue? Variables(MermaidConfig config) =>
		config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables && variables["cynefin"] is { Kind: MermaidValueKind.Mapping } cynefin
			? cynefin
			: null;

	/// <summary>The colour of the theme variable as a <c>fill</c> attribute, or <c>null</c> when it is not a paint the writer takes.</summary>
	public static string? Paint(MermaidValue? theme, string name) =>
		theme?[name] is { Kind: MermaidValueKind.String or MermaidValueKind.Number } value
		&& PreambleParser.ToJsString(value) is var text
		&& SvgValues.IsAllowedPaint(text)
			? text
			: null;

	/// <summary>The pixels of the text the rule sizes with <c>${value}px</c>, or the root's size when the browser drops the rule.</summary>
	public static double FontSize(string text) =>
		double.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out var size)
		&& double.IsFinite(size)
		&& size >= 0
			? size
			: RootFontSize;

	/// <summary>The theme value as <c>${value}</c> writes it.</summary>
	public static string Text(MermaidValue? value) => value is null ? "undefined" : PreambleParser.ToJsString(value);

	/// <summary><c>value - n</c> as <c>${}</c> writes it.</summary>
	public static string Minus(MermaidValue? value, double n) => JsNumber.ToString(ToNumber(value) - n);

	/// <summary><c>value + n</c> as <c>${}</c> writes it: a sum for a number, the text followed by the number for a string.</summary>
	public static string Plus(MermaidValue? value, double n) =>
		value is { Kind: MermaidValueKind.String } ? value.String + JsNumber.ToString(n) : JsNumber.ToString(ToNumber(value) + n);

	/// <summary>JavaScript's <c>Number(value)</c>, which <c>-</c> applies.</summary>
	private static double ToNumber(MermaidValue? value) => value switch
	{
		null => double.NaN,
		{ Kind: MermaidValueKind.Null } => 0,
		{ Kind: MermaidValueKind.Boolean } => value.Boolean ? 1 : 0,
		{ Kind: MermaidValueKind.Number } => value.Number,
		{ Kind: MermaidValueKind.String } => JsDate.ToNumber(value.String),
		_ => double.NaN,
	};

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
