using SplashTheMusical.Config;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Levels;

/// <summary>
/// The colours, font and corner radius a level is drawn in, taken from the look of the render. Every colour is an opaque
/// <c>#rrggbb</c>, so both SVG outputs write it as it is, and each text colour has a contrast of at least 4.5 to 1 with
/// the fill it is drawn on.
/// </summary>
/// <remarks>
/// <see cref="Background"/> is the theme's <c>background</c> and <see cref="Surface"/> its <c>mainBkg</c>, which the
/// breadcrumbs sit on. <see cref="Text"/> is its <c>textColor</c> and <see cref="Muted"/> the text mixed into the
/// background. <see cref="Border"/> is its <c>nodeBorder</c> or <c>lineColor</c>. A pill is the text's colour with the
/// background's on it. A tone's chip is its hue mixed into the background, outlined in the hue and lettered in the hue
/// moved until it reads, so a dark look gets dark chips with light letters.
/// </remarks>
internal sealed class LevelStyle
{
	/// <summary>The share of the text's colour in <see cref="Muted"/>, the rest being the background's.</summary>
	private const double MutedText = 0.6;

	/// <summary>The share of a tone's hue in its chip's fill.</summary>
	private const double ChipHue = 0.16;

	/// <summary>The share of a tone's hue in its chip's outline.</summary>
	private const double OutlineHue = 0.55;

	/// <summary>The family a level is drawn in when the config names none.</summary>
	public const string DefaultFontFamily = "\"trebuchet ms\", verdana, arial, sans-serif";

	private readonly LevelInk[] _tones;

	private LevelStyle(SchemeColor background, SchemeColor surface, SchemeColor text, SchemeColor border, string fontFamily, double cornerRadius)
	{
		ReadOnlySpan<SchemeColor> grounds = [background, surface];
		var readable = SchemeColor.Readable(text, grounds);
		var muted = SchemeColor.Readable(SchemeColor.Mix(readable, background, MutedText), grounds);
		Background = background.Hex;
		Surface = surface.Hex;
		Text = readable.Hex;
		Muted = muted.Hex;
		Border = border.Hex;
		Divider = SchemeColor.Mix(border, background, 0.35).Hex;
		var pill = SchemeColor.Mix(readable, background, 0.9);
		Pill = new LevelInk(pill.Hex, pill.Hex, SchemeColor.Readable(background, [pill]).Hex);
		Required = SchemeColor.Readable(Hue(LevelTone.Red, muted), grounds).Hex;
		FontFamily = fontFamily;
		CornerRadius = cornerRadius;
		var tones = Enum.GetValues<LevelTone>();
		_tones = new LevelInk[tones.Length];
		foreach (var tone in tones)
		{
			var hue = Hue(tone, muted);
			var fill = SchemeColor.Mix(hue, background, ChipHue);
			_tones[(int)tone] = new LevelInk(fill.Hex, SchemeColor.Mix(hue, background, OutlineHue).Hex, SchemeColor.Readable(hue, [fill]).Hex);
		}
	}

	/// <summary>The style of mermaid's default theme, for a level drawn outside a render.</summary>
	public static LevelStyle Default { get; } = new(SchemeColor.White, SchemeColor.FromRgb(0xec, 0xec, 0xff), SchemeColor.FromRgb(0x33, 0x33, 0x33), SchemeColor.FromRgb(0x93, 0x70, 0xdb), DefaultFontFamily, 6);

	/// <summary>The fill of the frame and of the rows.</summary>
	public string Background { get; }

	/// <summary>The fill of the breadcrumbs' bar and of the switch.</summary>
	public string Surface { get; }

	public string Text { get; }

	/// <summary>Notes, previews, separators and the arrows that cannot move.</summary>
	public string Muted { get; }

	/// <summary>The frame's outline.</summary>
	public string Border { get; }

	/// <summary>The line between two rows.</summary>
	public string Divider { get; }

	/// <summary>A dark pill, such as a path's <c>{param}</c>.</summary>
	public LevelInk Pill { get; }

	/// <summary>The colour of a required field's <c>*</c>.</summary>
	public string Required { get; }

	/// <summary>A CSS <c>font-family</c> list, which STM measures by its first family it has tables for.</summary>
	public string FontFamily { get; }

	/// <summary>The radius of the frame's corners.</summary>
	public double CornerRadius { get; }

	/// <summary>The chip or badge of <paramref name="tone"/>.</summary>
	public LevelInk Tone(LevelTone tone) => _tones[(int)tone];

	/// <summary>The style of the render's look: its theme variables, the config's <c>fontFamily</c> and the look's corner radius.</summary>
	public static LevelStyle From(DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		return From(context.Config, context.Look.CornerRadius);
	}

	/// <summary>The style of <paramref name="config"/>'s theme variables and <c>fontFamily</c>.</summary>
	/// <param name="cornerRadius">The look's corner radius, or <c>null</c> for 6.</param>
	public static LevelStyle From(MermaidConfig config, double? cornerRadius)
	{
		ArgumentNullException.ThrowIfNull(config);
		var variables = config.ThemeVariables;
		var background = Opaque(Variable(variables, "background"), SchemeColor.White, SchemeColor.White);
		var dark = background.Luminance < 0.18;
		var surface = Opaque(Variable(variables, "mainBkg") ?? Variable(variables, "primaryColor"), background, background);
		var text = Opaque(Variable(variables, "textColor") ?? Variable(variables, "primaryTextColor"), background, dark ? SchemeColor.White : SchemeColor.Black);
		var border = Opaque(Variable(variables, "nodeBorder") ?? Variable(variables, "primaryBorderColor") ?? Variable(variables, "lineColor"), background, SchemeColor.Mix(text, background, MutedText));
		var font = config.FontFamily is { Length: > 0 } family ? family : DefaultFontFamily;
		return new LevelStyle(background, surface, text, border, font, cornerRadius ?? 6);
	}

	// The hues of the tones. Neutral takes the muted text's colour.
	private static SchemeColor Hue(LevelTone tone, SchemeColor muted) => tone switch
	{
		LevelTone.Blue => SchemeColor.FromRgb(0x25, 0x63, 0xeb),
		LevelTone.Green => SchemeColor.FromRgb(0x16, 0xa3, 0x4a),
		LevelTone.Orange => SchemeColor.FromRgb(0xea, 0x58, 0x0c),
		LevelTone.Teal => SchemeColor.FromRgb(0x0d, 0x94, 0x88),
		LevelTone.Red => SchemeColor.FromRgb(0xdc, 0x26, 0x26),
		LevelTone.Amber => SchemeColor.FromRgb(0xd9, 0x77, 0x06),
		LevelTone.Grey => SchemeColor.FromRgb(0x6b, 0x72, 0x80),
		_ => muted,
	};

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

/// <summary>The fill, outline and letters of a chip, a badge or a pill, each as <c>#rrggbb</c>.</summary>
internal readonly struct LevelInk(string fill, string stroke, string text)
{
	public string Fill { get; } = fill;

	public string Stroke { get; } = stroke;

	public string Text { get; } = text;
}

/// <summary>The marks of each HTTP method and status class, as an OpenAPI level colours them.</summary>
internal static class LevelTones
{
	/// <summary>GET blue, POST green, PUT orange, PATCH teal, DELETE red, and any other method neutral.</summary>
	public static LevelTone OfMethod(string method) => method.ToUpperInvariant() switch
	{
		"GET" => LevelTone.Blue,
		"POST" => LevelTone.Green,
		"PUT" => LevelTone.Orange,
		"PATCH" => LevelTone.Teal,
		"DELETE" => LevelTone.Red,
		_ => LevelTone.Neutral,
	};

	/// <summary>2xx green, 3xx grey, 4xx amber, 5xx red, and any other status, such as <c>default</c> or 1xx, neutral.</summary>
	public static LevelTone OfStatus(string status) => status.Length == 3 ? status[0] switch
	{
		'2' => LevelTone.Green,
		'3' => LevelTone.Grey,
		'4' => LevelTone.Amber,
		'5' => LevelTone.Red,
		_ => LevelTone.Neutral,
	} : LevelTone.Neutral;
}
