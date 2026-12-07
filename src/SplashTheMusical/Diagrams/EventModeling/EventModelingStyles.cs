// Upstream: packages/mermaid/src/diagrams/eventmodeling/styles.js
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// The event modeling diagram's styles. <c>styles.js</c> gives none. A box's text is HTML in mermaid.js, which no rule
/// colours, so it is the browser's black. STM draws it as SVG text, which the root rule would colour, so a rule gives
/// <c>text.em-box-text</c> the black of the HTML.
/// </summary>
internal static class EventModelingStyles
{
	public static List<CssRule> Rules(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		return [new CssStyleRule(CssSelector.Parse(".em-box-text"), CssDeclaration.FromTheme("fill", "#000000"))];
	}
}
