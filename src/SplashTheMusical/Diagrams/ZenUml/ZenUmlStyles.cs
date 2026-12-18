// Upstream: @zenuml/core 3.50.1 src/svg/renderToSvg.ts
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// <c>DEFAULT_THEME_STYLES</c> of <c>renderToSvg.ts</c>, which @zenuml/core writes in a <c>style</c> element of its
/// own. mermaid-zenuml has no <c>styles</c> function, so these are the diagram's only rules.
/// </summary>
/// <remarks>
/// <c>shape-rendering</c> is outside the allowlist of <see cref="CssDeclaration"/>, so the <c>crispEdges</c>
/// declarations are left out, and so is the rule that gives an icon's filled shapes a stroke.
/// </remarks>
internal static class ZenUmlStyles
{
	private const string Font = "Helvetica, Verdana, serif";

	public static List<CssRule> Rules() =>
	[
		Rule(".frame-border-outer", ("fill", "#666")),
		Rule(".frame-border-inner", ("fill", "#ffffff")),
		Rule(".frame-header-bg", ("fill", "#ffffff")),
		Rule(".frame-header-line", ("stroke", "#666"), ("stroke-width", "1")),
		Rule(".frame-title", ("font-family", Font), ("font-size", "16px"), ("font-weight", "600"), ("fill", "#222")),
		Rule(".participant-box", ("fill", "#ffffff"), ("stroke", "#666"), ("stroke-width", "2")),
		Rule(".participant-label", ("font-family", Font), ("font-size", "16px"), ("fill", "#222")),
		Rule(".participant-icon", ("color", "#222")),
		Rule(".lifeline", ("stroke", "#666"), ("stroke-width", "1")),
		Rule(".message-line", ("stroke", "#000"), ("stroke-width", "2")),
		Rule(".message-label", ("font-family", Font), ("font-size", "14px"), ("fill", "#222")),
		Rule(".arrow-head", ("fill", "#000"), ("stroke", "#000"), ("stroke-width", "2")),
		Rule(".arrow-open", ("fill", "none")),
		Rule(".occurrence", ("fill", "#dedede"), ("stroke", "#666"), ("stroke-width", "2")),
		Rule(".fragment-border", ("fill", "none"), ("stroke", "#666"), ("stroke-width", "1")),
		Rule(".fragment-header", ("fill", "#dedede"), ("fill-opacity", "0.498"), ("stroke", "none")),
		Rule(".fragment-label", ("font-family", Font), ("font-size", "14px"), ("font-weight", "600"), ("fill", "#000")),
		Rule(".fragment-condition", ("font-family", Font), ("font-size", "14px"), ("fill", "#000")),
		Rule(".fragment-separator", ("stroke", "#e5e7eb"), ("stroke-width", "1")),
		Rule(".fragment-section-label", ("font-family", Font), ("font-size", "14px"), ("fill", "#000")),
		Rule(".return-line", ("stroke", "#000"), ("stroke-width", "2"), ("stroke-dasharray", "6,4")),
		Rule(".return-arrow", ("stroke", "#000"), ("stroke-width", "2"), ("fill", "none")),
		Rule(".return-label", ("font-family", Font), ("font-size", "14px"), ("fill", "#222")),
		Rule(".return-icon", ("fill", "#222")),
		Rule(".divider-line", ("stroke", "#aaaa33"), ("stroke-width", "1")),
		Rule(".divider-bg", ("fill", "#fff5ad"), ("stroke", "#aaaa33"), ("stroke-width", "1")),
		Rule(".divider-label", ("font-family", Font), ("font-size", "14px"), ("fill", "#333")),
		Rule(".comment-text", ("font-family", Font), ("font-size", "14px"), ("fill", "#333"), ("opacity", "0.5")),
		Rule(".seq-number", ("font-family", Font), ("font-size", "12px"), ("font-weight", "100"), ("fill", "#6b7280")),
		Rule(".group-outline", ("fill", "none"), ("stroke", "#666")),
		Rule(".group-title-bg", ("fill", "#ffffff"), ("stroke", "none")),
		Rule(".group-title-text", ("font-family", Font), ("font-size", "13px"), ("font-weight", "400"), ("fill", "#222")),
	];

	private static CssStyleRule Rule(string selector, params ReadOnlySpan<(string Property, string Value)> declarations)
	{
		var list = new CssDeclaration?[declarations.Length];
		for (var i = 0; i < declarations.Length; i++)
		{
			var declaration = declarations[i];
			list[i] = CssDeclaration.FromTheme(declaration.Property, declaration.Value);
		}

		return new CssStyleRule(CssSelector.Parse(selector), list);
	}
}
