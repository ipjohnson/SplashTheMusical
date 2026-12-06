// Upstream: packages/mermaid/src/diagrams/treeView/styles.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// The tree view's styles: the rules of <c>styles</c> in <c>styles.ts</c>, with the theme variables' <c>treeView</c>
/// mapping over <c>defaultTreeViewDiagramStyles</c>. A declaration whose value is outside
/// <see cref="CssDeclaration"/>'s grammar is left out, as mermaid.js's stylis drops one it cannot read. STM writes no
/// <c>white-space: pre</c>, which <see cref="CssDeclaration"/> does not take, so a run of spaces in a label is drawn as
/// one.
/// </summary>
internal static class TreeViewStyles
{
	private const string DefaultFontSize = "16px";

	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		CssDeclaration? Declare(string property, string option, string fallback) =>
			CssDeclaration.FromTheme(property, Option(config, option) ?? fallback);
		var fontSize = Declare("font-size", "labelFontSize", DefaultFontSize);
		return
		[
			Rule(".treeView-node-label", fontSize, Declare("fill", "labelColor", "black")),
			Rule(".treeView-node-dir", CssDeclaration.FromTheme("font-weight", "bold")),
			Rule(".treeView-node-line", Declare("stroke", "lineColor", "black")),
			Rule(".treeView-node-icon", Declare("color", "iconColor", "#546e7a")),
			Rule(".treeView-node-description", fontSize, Declare("fill", "descriptionColor", "#6a9955"), CssDeclaration.FromTheme("font-style", "italic")),
			Rule(".treeView-highlight-bg", Declare("fill", "highlightBg", "rgba(255, 193, 7, 0.15)"), Declare("stroke", "highlightStroke", "#ffc107"), CssDeclaration.FromTheme("stroke-width", "1")),
		];
	}

	/// <summary>
	/// The size in pixels of the labels and descriptions, from <c>labelFontSize</c>, or 16 when it is not a positive
	/// size in pixels.
	/// </summary>
	public static double FontSize(MermaidConfig config)
	{
		var size = (Option(config, "labelFontSize") ?? DefaultFontSize).Trim();
		return size.EndsWith("px", StringComparison.Ordinal)
			&& double.TryParse(size.AsSpan(0, size.Length - 2), NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels) && pixels > 0
			? pixels
			: 16;
	}

	/// <summary>
	/// The family the labels inherit from the root's rule, the theme's <c>fontFamily</c>.
	/// </summary>
	public static string FontFamily(MermaidConfig config)
	{
		var variables = config.ThemeVariables;
		var value = variables is { Kind: MermaidValueKind.Mapping } ? variables["fontFamily"] : null;
		return (value is { Kind: MermaidValueKind.String } font ? font.String : config.FontFamily ?? "").TrimEnd(';');
	}

	/// <summary>
	/// An option of the theme variables' <c>treeView</c> mapping as <c>cleanAndMerge</c> takes it over the default and
	/// the template writes it, or <c>null</c> when it is missing or null.
	/// </summary>
	private static string? Option(MermaidConfig config, string name)
	{
		var variables = config.ThemeVariables;
		var options = variables is { Kind: MermaidValueKind.Mapping } ? variables["treeView"] : null;
		return options is { Kind: MermaidValueKind.Mapping } && options[name] is { Kind: not MermaidValueKind.Null } value
			? PreambleParser.ToJsString(value)
			: null;
	}

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<CssDeclaration?> declarations) => new(CssSelector.Parse(selector), declarations);
}
