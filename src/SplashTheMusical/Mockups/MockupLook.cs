using System.Globalization;
using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;
using SplashTheMusical.Text;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The custom properties a look gives a mockup's canvas, over the preset's. A look gives them when the diagram is drawn
/// in a theme that is not one of mermaid's, such as the theme of one of STM's looks, of a colour scheme or of a host's
/// look. In one of mermaid's themes, as the mermaid.js look draws, the preset's own light or dark values stay, because
/// mermaid's themes have no accent and no roles.
/// </summary>
/// <remarks>
/// <c>--bg</c> is the theme's <c>background</c>, <c>--surface</c> its node fill and <c>--border</c> its node outline.
/// <c>--text</c> is its text colour and <c>--muted</c> the text mixed into the background, each moved until it has a
/// contrast of 4.5 to 1 on both. <c>--accent</c> and the four roles are the colours the animation's roles take from the
/// look. <c>--radius</c> is <see cref="LookOptions.CornerRadius"/>, and <c>--font</c> the first family of the config's
/// <c>fontFamily</c> that STM measures. A look without one of these leaves the preset's value.
/// </remarks>
internal static class MockupLook
{
	/// <summary>The share of the text's colour in <c>--muted</c>, the rest being the background's.</summary>
	private const double MutedText = 0.6;

	/// <summary>The custom properties the render's look gives, or <c>null</c> in one of mermaid's themes.</summary>
	public static Dictionary<string, string>? Variables(DiagramRenderContext context)
	{
		var config = context.Config;
		if (config.Theme is not { Length: > 0 } theme || MermaidThemes.Default.HasTheme(theme))
		{
			return null;
		}

		var themeVariables = config.ThemeVariables;
		var background = Opaque(Variable(themeVariables, "background"), SchemeColor.White, SchemeColor.White);
		var dark = background.Luminance < 0.18;
		var surface = Opaque(Variable(themeVariables, "mainBkg") ?? Variable(themeVariables, "primaryColor"), background, background);
		ReadOnlySpan<SchemeColor> fills = [background, surface];
		var given = Opaque(Variable(themeVariables, "textColor") ?? Variable(themeVariables, "primaryTextColor"), background, dark ? SchemeColor.White : SchemeColor.Black);
		var text = SchemeColor.Readable(given, fills);
		var muted = SchemeColor.Readable(SchemeColor.Mix(text, background, MutedText), fills);
		var border = Opaque(Variable(themeVariables, "nodeBorder") ?? Variable(themeVariables, "primaryBorderColor") ?? Variable(themeVariables, "lineColor"), background, muted);
		var roles = AnimationRoles.From(themeVariables, context.Styles.Key.Site.LookRoles);
		var variables = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			["--bg"] = background.Hex,
			["--surface"] = surface.Hex,
			["--text"] = text.Hex,
			["--muted"] = muted.Hex,
			["--border"] = border.Hex,
			["--accent"] = roles[AnimationRole.Info].Color,
			["--on-accent"] = roles[AnimationRole.Info].On,
			["--ok"] = roles[AnimationRole.Ok].Color,
			["--warn"] = roles[AnimationRole.Warn].Color,
			["--fail"] = roles[AnimationRole.Fail].Color,
			["--info"] = roles[AnimationRole.Info].Color,
		};
		if (context.Look.CornerRadius is { } radius)
		{
			variables["--radius"] = string.Create(CultureInfo.InvariantCulture, $"{radius}px");
		}

		if (Measured(config.FontFamily) is { } font)
		{
			variables["--font"] = font;
		}

		return variables;
	}

	/// <summary>The first family of a CSS list such as <c>"trebuchet ms", verdana, arial, sans-serif</c> that STM measures, or <c>null</c>.</summary>
	public static string? Measured(string? families)
	{
		if (families is null)
		{
			return null;
		}

		foreach (var part in families.Split(',', ';'))
		{
			var family = part.Trim().Trim('"', '\'').Trim();
			if (family.Equals("monospace", StringComparison.OrdinalIgnoreCase) || (family.Length > 0 && FontTables.FindFamily(family) >= 0))
			{
				return family;
			}
		}

		return null;
	}

	private static string? Variable(MermaidValue? variables, string name) =>
		variables is { Kind: MermaidValueKind.Mapping } map && map.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
			? value.String
			: null;

	/// <summary>The colour laid over <paramref name="under"/> where it has an alpha, or <paramref name="fallback"/> when it is unset or khroma does not read it.</summary>
	private static SchemeColor Opaque(string? color, SchemeColor under, SchemeColor fallback)
	{
		if (color is null || !Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a))
		{
			return fallback;
		}

		return SchemeColor.Mix(SchemeColor.FromRgb(r, g, b), under, Math.Clamp(a, 0, 1));
	}
}
