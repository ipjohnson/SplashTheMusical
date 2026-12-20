using SplashTheMusical.Animations;
using SplashTheMusical.Config;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Looks;

/// <summary>
/// A look as a <see cref="Mermaid"/> uses it: its themes over the instance's, its config defaults under the instance's
/// site config, its rules and its classes as the stylesheet takes them.
/// </summary>
internal sealed class ResolvedLook
{
	private readonly StyleClass[] _classes;

	/// <param name="perCall">Whether a render gave the look in <see cref="RenderOptions.DiagramLook"/>.</param>
	public ResolvedLook(IDiagramLook look, IThemeProvider themes, MermaidValue? siteConfig, bool perCall = false)
	{
		ArgumentNullException.ThrowIfNull(look);
		ArgumentNullException.ThrowIfNull(look.Name, nameof(look));
		Look = look;
		PerCall = perCall;
		Themes = look.Themes is { } own ? new LookThemes(own, themes) : themes;
		ConfigDefaults = look.ConfigDefaults;
		Rules = look is StmLook stm ? stm.Rules : look as ILookRules;
		Options = look.Options ?? LookOptions.Default;
		Roles = AnimationRoles.Of(look);
		var classes = look.Classes ?? [];
		_classes = new StyleClass[classes.Count];
		for (var i = 0; i < _classes.Length; i++)
		{
			var c = classes[i];
			_classes[i] = new StyleClass(c.Name, c.Styles ?? [], c.TextStyles ?? []);
		}

		Site = SiteOf(siteConfig);
	}

	public IDiagramLook Look { get; }

	/// <summary>
	/// Whether a render gave the look and the instance does not know it, so the styles of its renders are
	/// <see cref="MermaidStyleKey.HasCallConfig"/> and the style cache keeps a bounded number of them.
	/// </summary>
	public bool PerCall { get; }

	/// <summary>The look's themes over the instance's, or the instance's when the look adds none.</summary>
	public IThemeProvider Themes { get; }

	public MermaidValue? ConfigDefaults { get; }

	/// <summary>The rules a look of the core adds to mermaid.js's stylesheet, or <c>null</c>.</summary>
	public ILookRules? Rules { get; }

	public LookOptions Options { get; }

	/// <summary>The look's base colours of the roles, or <c>null</c> for the defaults.</summary>
	public RoleColors? Roles { get; }

	/// <summary>The instance's site config with the look's config defaults under it.</summary>
	public ConfigSite Site { get; }

	/// <summary>A site config of one call with the look's config defaults under it.</summary>
	public ConfigSite SiteOf(MermaidValue? siteConfig) => new(ConfigMerge.UnderSite(ConfigDefaults, siteConfig), Themes, Rules, Options.Sheen is not null, Roles);

	/// <summary>The diagram's classes, after the look's classes the diagram does not define.</summary>
	public IReadOnlyList<StyleClass> Classes(IReadOnlyList<StyleClass> diagram)
	{
		if (_classes.Length == 0)
		{
			return diagram;
		}

		var merged = new List<StyleClass>(_classes.Length + diagram.Count);
		foreach (var styleClass in _classes)
		{
			if (!HasClass(diagram, styleClass.Id))
			{
				merged.Add(styleClass);
			}
		}

		merged.AddRange(diagram);
		return merged;
	}

	private static bool HasClass(IReadOnlyList<StyleClass> classes, string id)
	{
		foreach (var styleClass in classes)
		{
			if (styleClass.Id == id)
			{
				return true;
			}
		}

		return false;
	}
}

/// <summary>A look's themes, then the themes of the <see cref="Mermaid"/>.</summary>
internal sealed class LookThemes(IThemeProvider look, IThemeProvider themes) : IThemeProvider
{
	public bool HasTheme(string name) => look.HasTheme(name) || themes.HasTheme(name);

	public MermaidValue GetThemeVariables(string name, MermaidValue? overrides) =>
		look.HasTheme(name) ? look.GetThemeVariables(name, overrides) : themes.GetThemeVariables(name, overrides);
}
