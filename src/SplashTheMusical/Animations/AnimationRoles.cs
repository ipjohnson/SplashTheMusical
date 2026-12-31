using SplashTheMusical.Looks;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Animations;

/// <summary>
/// The colours of a role: <see cref="Color"/> draws a ring, a link, a badge, a count and a filled slot, and
/// <see cref="On"/> draws text and glyphs on it.
/// </summary>
internal readonly struct RolePaint(string color, string on)
{
	public string Color { get; } = color;

	public string On { get; } = on;
}

/// <summary>The base colours of the four roles a look gives, as <c>#rrggbb</c>.</summary>
internal readonly struct RoleColors(string ok, string fail, string warn, string info)
{
	public string Ok { get; } = ok;

	public string Fail { get; } = fail;

	public string Warn { get; } = warn;

	public string Info { get; } = info;

	/// <summary>Whether the two are both <c>null</c> or give the same colours.</summary>
	public static bool Same(RoleColors? first, RoleColors? second) => first is { } a && second is { } b
		? a.Ok == b.Ok && a.Fail == b.Fail && a.Warn == b.Warn && a.Info == b.Info
		: first is null && second is null;
}

/// <summary>
/// The colours the state actions draw in, from the theme and the look. Each role's colour is the look's colour of
/// <c>done</c>, <c>blocked</c> and <c>active</c> for ok, fail and info, or a default, moved towards black or white until
/// it has a contrast of 3 to 1 with the theme's background, which WCAG asks of a graphic. Its text has a contrast of 4.5
/// to 1 on it. A badge or a count without a role is the theme's text on the background, in a border of the line colour.
/// </summary>
internal sealed class AnimationRoles
{
	/// <summary>The contrast a role's colour and the neutral border keep with the background.</summary>
	public const double GraphicContrast = 3;

	/// <summary>The contrast text keeps with what it is drawn on.</summary>
	public const double TextContrast = 4.5;

	// Mermaider's categorical green, red, orange and blue.
	private static RoleColors Light => new("#59a14f", "#e15759", "#f28e2b", "#4e79a7");

	private readonly RolePaint[] _roles;

	/// <summary>The role's name in the block, the manifest and the metadata: <c>ok</c>, <c>fail</c>, <c>warn</c> or <c>info</c>.</summary>
	public static string Name(AnimationRole role) => role switch
	{
		AnimationRole.Ok => "ok",
		AnimationRole.Fail => "fail",
		AnimationRole.Warn => "warn",
		_ => "info",
	};

	private AnimationRoles(SchemeColor background, RolePaint[] roles, RolePaint neutral, string border, RolePaint node)
	{
		Background = background.Hex;
		Node = node;
		_roles = roles;
		Neutral = neutral;
		Border = border;
	}

	/// <summary>The theme's background, opaque.</summary>
	public string Background { get; }

	/// <summary>A badge or a count without a role: the background with the theme's text.</summary>
	public RolePaint Neutral { get; }

	/// <summary>The outline of a neutral badge or count and of a meter's empty slots.</summary>
	public string Border { get; }

	/// <summary>A replica of a node: the theme's node fill in <see cref="RolePaint.Color"/> and its outline in <see cref="RolePaint.On"/>.</summary>
	public RolePaint Node { get; }

	public RolePaint this[AnimationRole role] => _roles[(int)role];

	public RolePaint Of(AnimationRole? role) => role is { } named ? this[named] : Neutral;

	/// <param name="themeVariables">The theme variables of the render's config.</param>
	/// <param name="look">The render's look, whose roles give the base colours when it is a <see cref="StmLook"/> or a <see cref="ColorSchemeLook"/>.</param>
	public static AnimationRoles From(MermaidValue? themeVariables, IDiagramLook? look) => From(themeVariables, Of(look));

	/// <param name="themeVariables">The theme variables of the render's config.</param>
	/// <param name="own">The look's base colours of the roles, as <see cref="Of"/> gives them, or <c>null</c> for the defaults.</param>
	public static AnimationRoles From(MermaidValue? themeVariables, RoleColors? own)
	{
		var background = Opaque(Variable(themeVariables, "background"), SchemeColor.White);
		var dark = background.Luminance < 0.18;
		var colors = own ?? Default(dark);
		var text = Opaque(Variable(themeVariables, "primaryTextColor") ?? Variable(themeVariables, "textColor"), dark ? SchemeColor.White : SchemeColor.Black);
		var line = Opaque(Variable(themeVariables, "lineColor"), text);
		RolePaint[] roles =
		[
			Paint(Opaque(colors.Ok, text), background),
			Paint(Opaque(colors.Fail, text), background),
			Paint(Opaque(colors.Warn, text), background),
			Paint(Opaque(colors.Info, text), background),
		];
		var neutral = new RolePaint(background.Hex, SchemeColor.Readable(text, [background], TextContrast).Hex);
		var fill = Opaque(Variable(themeVariables, "mainBkg") ?? Variable(themeVariables, "primaryColor"), background);
		var outline = Opaque(Variable(themeVariables, "nodeBorder") ?? Variable(themeVariables, "primaryBorderColor"), line);
		return new AnimationRoles(background, roles, neutral, SchemeColor.Readable(line, [background], GraphicContrast).Hex, new RolePaint(fill.Hex, outline.Hex));
	}

	/// <summary>The base colours of the roles a <see cref="StmLook"/> or a <see cref="ColorSchemeLook"/> gives, or <c>null</c> for another look.</summary>
	public static RoleColors? Of(IDiagramLook? look) => look switch
	{
		StmLook stm => stm.Roles,
		ColorSchemeLook scheme => scheme.Roles,
		_ => null,
	};

	/// <summary>The base colours of the roles in a look that gives none, such as the mermaid.js look.</summary>
	public static RoleColors Default(bool dark) => dark ? Brighter(Light) : Light;

	/// <summary>The base colour of <c>warn</c>, which no look's class gives.</summary>
	public static string Warn(bool dark) => dark ? Khroma.Lighten(Light.Warn, 18) : Light.Warn;

	private static RolePaint Paint(SchemeColor color, SchemeColor background)
	{
		var solid = SchemeColor.Readable(color, [background], GraphicContrast);
		return new RolePaint(solid.Hex, SchemeColor.Readable(SchemeColor.White, [solid], TextContrast).Hex);
	}

	private static RoleColors Brighter(RoleColors colors) => new(
		Khroma.Lighten(colors.Ok, 18),
		Khroma.Lighten(colors.Fail, 18),
		Khroma.Lighten(colors.Warn, 18),
		Khroma.Lighten(colors.Info, 18));

	/// <summary>The theme variable <paramref name="name"/> when it is a string, or <c>null</c>.</summary>
	internal static string? Variable(MermaidValue? variables, string name) =>
		variables is { Kind: MermaidValueKind.Mapping } map && map.Entries.TryGetValue(name, out var value) && value.Kind == MermaidValueKind.String
			? value.String
			: null;

	/// <summary>The colour laid over white, as a browser paints it on a page, or the fallback for a colour khroma does not read.</summary>
	internal static SchemeColor Opaque(string? color, SchemeColor fallback)
	{
		if (color is null || !Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a))
		{
			return fallback;
		}

		a = Math.Clamp(a, 0, 1);
		return SchemeColor.Mix(SchemeColor.FromRgb(r, g, b), SchemeColor.White, a);
	}
}
