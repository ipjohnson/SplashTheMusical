using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Levels;

namespace SplashTheMusical;

public sealed partial class Mermaid
{
	/// <summary>
	/// The level a render of <paramref name="document"/> with <paramref name="options"/> draws, for a diagram drawn one
	/// level at a time, such as <c>openapi</c>: its trail, crumbs, rows, switch and page, with the ids its drawing gives
	/// them. <c>null</c> for a diagram of another type. A focus that names no level and a filter the level has not add
	/// their warnings to <see cref="RenderOptions.Diagnostics"/>, as the render does. For a data document drawn as an
	/// outline, <see cref="DiagramLevel.Outline"/> gives the mark and the box of each row.
	/// </summary>
	public DiagramLevel? Level(MermaidDocument document, RenderOptions? options = null)
	{
		ArgumentNullException.ThrowIfNull(document);
		if (ModuleFor(document) is not DiagramModuleBase module)
		{
			return null;
		}

		var site = options?.SiteConfig is { } given ? WithLockedKeys(given, _options.LockedKeys) : _siteConfig;
		var config = MermaidConfig.Resolve(site, document, document.DiagramType);
		var view = module.View(document, config, LevelChoice.Of(options), options?.Diagnostics);
		return view?.Describe(options?.SvgId ?? DefaultSvgId);
	}
}
