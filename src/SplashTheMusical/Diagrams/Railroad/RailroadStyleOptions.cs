// Upstream: packages/mermaid/src/diagrams/railroad/styles.ts
// Upstream: packages/mermaid/src/diagrams/railroad/railroadTypes.ts
using System.Globalization;
using SplashTheMusical.Config;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Railroad;

/// <summary>
/// What <c>buildRailroadStyleOptions</c> in <c>styles.ts</c> gives the renderer and the stylesheet: the config's
/// <c>railroad</c> values over defaults from the theme variables, over <c>DEFAULT_RAILROAD_CONFIG</c>. A value that is
/// not a number of 0 or more, not a colour of <c>COLOR_VALUE_PATTERN</c> or not a font list of
/// <c>FONT_FAMILY_PATTERN</c> falls back to the default.
/// </summary>
/// <remarks>
/// mermaid.js reads the theme variables over the <c>default</c> theme's, so a variable the theme lacks is the default
/// theme's.
/// </remarks>
internal sealed record RailroadStyleOptions
{
	private static readonly MermaidValue? DefaultTheme = Themes.Theme.Variables("default", null);

	public double Padding { get; init; } = 10;

	public double VerticalSeparation { get; init; } = 8;

	public double HorizontalSeparation { get; init; } = 10;

	public double ArcRadius { get; init; } = 10;

	public double FontSize { get; init; } = 14;

	public string FontFamily { get; init; } = "monospace";

	public string TerminalFill { get; init; } = "#FFFFC0";

	public string TerminalStroke { get; init; } = "#000000";

	public string TerminalTextColor { get; init; } = "#000000";

	public string NonTerminalFill { get; init; } = "#FFFFFF";

	public string NonTerminalStroke { get; init; } = "#000000";

	public string NonTerminalTextColor { get; init; } = "#000000";

	public string LineColor { get; init; } = "#000000";

	public double StrokeWidth { get; init; } = 2;

	public string MarkerFill { get; init; } = "#000000";

	public string SpecialFill { get; init; } = "#F0E0FF";

	public string SpecialStroke { get; init; } = "#8800CC";

	public string RuleNameColor { get; init; } = "#000066";

	public double MarkerRadius { get; init; } = 5;

	/// <summary><c>buildRailroadStyleOptions()</c> of <paramref name="config"/>.</summary>
	public static RailroadStyleOptions From(MermaidConfig config)
	{
		ArgumentNullException.ThrowIfNull(config);
		var themeVariables = config.ThemeVariables is { Kind: MermaidValueKind.Mapping } variables ? variables : null;
		MermaidValue? Theme(string name) => themeVariables?[name] is { Kind: not MermaidValueKind.Null } value ? value : DefaultTheme?[name];
		MermaidValue? Either(string first, string second) => Theme(first) ?? Theme(second);

		var fallback = new RailroadStyleOptions();
		var theme = new RailroadStyleOptions
		{
			FontFamily = FontFamilyOf(Theme("fontFamily"), fallback.FontFamily),
			FontSize = ThemeFontSize(Theme("fontSize")) ?? fallback.FontSize,
			TerminalFill = ColorOf(Either("secondBkg", "secondaryColor"), fallback.TerminalFill),
			TerminalStroke = ColorOf(Either("secondaryBorderColor", "lineColor"), fallback.TerminalStroke),
			TerminalTextColor = ColorOf(Either("secondaryTextColor", "textColor"), fallback.TerminalTextColor),
			NonTerminalFill = ColorOf(Either("mainBkg", "background"), fallback.NonTerminalFill),
			NonTerminalStroke = ColorOf(Either("primaryBorderColor", "lineColor"), fallback.NonTerminalStroke),
			NonTerminalTextColor = ColorOf(Either("primaryTextColor", "textColor"), fallback.NonTerminalTextColor),
			LineColor = ColorOf(Theme("lineColor"), fallback.LineColor),
			MarkerFill = ColorOf(Theme("lineColor"), fallback.MarkerFill),
			SpecialFill = ColorOf(Either("tertiaryColor", "secondaryColor"), fallback.SpecialFill),
			SpecialStroke = ColorOf(Either("tertiaryBorderColor", "secondaryBorderColor"), fallback.SpecialStroke),
			RuleNameColor = ColorOf(Either("titleColor", "textColor"), fallback.RuleNameColor),
		};

		var railroad = config.Railroad;
		return new RailroadStyleOptions
		{
			Padding = NumberOf(railroad.Padding, theme.Padding),
			VerticalSeparation = NumberOf(railroad.VerticalSeparation, theme.VerticalSeparation),
			HorizontalSeparation = NumberOf(railroad.HorizontalSeparation, theme.HorizontalSeparation),
			ArcRadius = NumberOf(railroad.ArcRadius, theme.ArcRadius),
			FontSize = NumberOf(railroad.FontSize, theme.FontSize),
			FontFamily = FontFamilyOf(railroad.FontFamily, theme.FontFamily),
			TerminalFill = ColorOf(railroad.TerminalFill, theme.TerminalFill),
			TerminalStroke = ColorOf(railroad.TerminalStroke, theme.TerminalStroke),
			TerminalTextColor = ColorOf(railroad.TerminalTextColor, theme.TerminalTextColor),
			NonTerminalFill = ColorOf(railroad.NonTerminalFill, theme.NonTerminalFill),
			NonTerminalStroke = ColorOf(railroad.NonTerminalStroke, theme.NonTerminalStroke),
			NonTerminalTextColor = ColorOf(railroad.NonTerminalTextColor, theme.NonTerminalTextColor),
			LineColor = ColorOf(railroad.LineColor, theme.LineColor),
			StrokeWidth = NumberOf(railroad.StrokeWidth, theme.StrokeWidth),
			MarkerFill = ColorOf(railroad.MarkerFill, theme.MarkerFill),
			SpecialFill = ColorOf(railroad.SpecialFill, theme.SpecialFill),
			SpecialStroke = ColorOf(railroad.SpecialStroke, theme.SpecialStroke),
			RuleNameColor = ColorOf(railroad.RuleNameColor, theme.RuleNameColor),
			MarkerRadius = NumberOf(railroad.MarkerRadius, theme.MarkerRadius),
		};
	}

	/// <summary><c>sanitizeNumberValue</c>: a finite number of 0 or more, else the fallback.</summary>
	private static double NumberOf(double? value, double fallback) =>
		value is { } number && double.IsFinite(number) && number >= 0 ? number : fallback;

	/// <summary><c>parseThemeFontSize</c>: the number at the start of the value when it is finite and more than 0.</summary>
	private static double? ThemeFontSize(MermaidValue? value)
	{
		var number = value switch
		{
			{ Kind: MermaidValueKind.Number } => value.Number,
			{ Kind: MermaidValueKind.String } => ParseFloat(value.String),
			_ => double.NaN,
		};
		return double.IsFinite(number) && number > 0 ? number : null;
	}

	/// <summary>JavaScript's <c>Number.parseFloat</c> on a decimal number: the longest number at the start, after white space.</summary>
	private static double ParseFloat(string text)
	{
		var span = text.AsSpan().TrimStart();
		var end = 0;
		if (end < span.Length && span[end] is '+' or '-')
		{
			end++;
		}

		var digits = 0;
		while (end < span.Length && char.IsAsciiDigit(span[end]))
		{
			end++;
			digits++;
		}

		if (end < span.Length && span[end] == '.')
		{
			end++;
			while (end < span.Length && char.IsAsciiDigit(span[end]))
			{
				end++;
				digits++;
			}
		}

		if (digits == 0)
		{
			return double.NaN;
		}

		if (end < span.Length && span[end] is 'e' or 'E')
		{
			var exponent = end + 1;
			if (exponent < span.Length && span[exponent] is '+' or '-')
			{
				exponent++;
			}

			if (exponent < span.Length && char.IsAsciiDigit(span[exponent]))
			{
				end = exponent;
				while (end < span.Length && char.IsAsciiDigit(span[end]))
				{
					end++;
				}
			}
		}

		return double.Parse(span[..end], NumberStyles.Float, CultureInfo.InvariantCulture);
	}

	private static string FontFamilyOf(MermaidValue? value, string fallback) =>
		value is { Kind: MermaidValueKind.String } ? FontFamilyOf(value.String, fallback) : fallback;

	/// <summary><c>sanitizeFontFamilyValue</c>: the trimmed text when it matches <c>/^[\w "',.-]+$/</c>, else the fallback.</summary>
	private static string FontFamilyOf(string? value, string fallback)
	{
		if (value is null)
		{
			return fallback;
		}

		var trimmed = value.Trim();
		if (trimmed.Length == 0)
		{
			return fallback;
		}

		foreach (var c in trimmed)
		{
			if (!(char.IsAsciiLetterOrDigit(c) || c is '_' or ' ' or '"' or '\'' or ',' or '.' or '-'))
			{
				return fallback;
			}
		}

		return trimmed;
	}

	private static string ColorOf(MermaidValue? value, string fallback) =>
		value is { Kind: MermaidValueKind.String } ? ColorOf(value.String, fallback) : fallback;

	/// <summary>
	/// <c>sanitizeColorValue</c>: the trimmed text when it is a hex colour of 3, 4, 6 or 8 digits, a colour function of
	/// digits, white space and <c>%+,./-</c>, or a word of letters, else the fallback.
	/// </summary>
	private static string ColorOf(string? value, string fallback)
	{
		if (value is null)
		{
			return fallback;
		}

		var trimmed = value.Trim();
		return IsColor(trimmed) ? trimmed : fallback;
	}

	private static bool IsColor(string text)
	{
		if (text.Length > 1 && text[0] == '#')
		{
			var hex = text.AsSpan(1);
			return hex.Length is 3 or 4 or 6 or 8 && !hex.ContainsAnyExcept("0123456789abcdefABCDEF");
		}

		var open = text.IndexOf('(', StringComparison.Ordinal);
		if (open > 0)
		{
			if (text[^1] != ')' || open + 2 > text.Length - 1)
			{
				return false;
			}

			var name = text.AsSpan(0, open);
			if (!(name.Equals("rgb", StringComparison.OrdinalIgnoreCase) || name.Equals("rgba", StringComparison.OrdinalIgnoreCase)
				|| name.Equals("hsl", StringComparison.OrdinalIgnoreCase) || name.Equals("hsla", StringComparison.OrdinalIgnoreCase)
				|| name.Equals("hwb", StringComparison.OrdinalIgnoreCase) || name.Equals("lab", StringComparison.OrdinalIgnoreCase)
				|| name.Equals("lch", StringComparison.OrdinalIgnoreCase) || name.Equals("oklab", StringComparison.OrdinalIgnoreCase)
				|| name.Equals("oklch", StringComparison.OrdinalIgnoreCase)))
			{
				return false;
			}

			foreach (var c in text.AsSpan(open + 1, text.Length - open - 2))
			{
				if (!(char.IsAsciiDigit(c) || PreambleParser.IsSpace(c) || c is '%' or '+' or ',' or '.' or '/' or '-'))
				{
					return false;
				}
			}

			return true;
		}

		return text.Length > 0 && IsLetters(text);
	}

	private static bool IsLetters(string text)
	{
		foreach (var c in text)
		{
			if (!char.IsAsciiLetter(c))
			{
				return false;
			}
		}

		return true;
	}
}
