using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;

namespace SplashTheMusical.Looks;

/// <summary>A meaning a role or an edge kind has, which <see cref="DiagramTones"/> gives its paint. The set is closed.</summary>
internal enum DiagramTone
{
	/// <summary>Nothing to point out.</summary>
	Plain,

	/// <summary>Something works here.</summary>
	Active,

	/// <summary>It needs a person.</summary>
	Ask,

	/// <summary>It ended well, or it passed.</summary>
	Good,

	/// <summary>It is over, off or in the background.</summary>
	Muted,

	/// <summary>A second kind of work, apart from <see cref="Active"/>.</summary>
	Other,

	/// <summary>Something went wrong.</summary>
	Fail,
}

/// <summary>The sign of a tone, which tells it without its colour and which <see cref="ToneDrawing.WriteSign"/> draws.</summary>
internal enum ToneSign
{
	None,
	Play,
	Question,
	Tick,
	Bar,
	Ring,
	Cross,

	/// <summary>An exclamation mark, which a critical task of a gantt chart has. No tone has it.</summary>
	Important,

	/// <summary>An arrow that goes round, which a message that tries again has. No tone has it.</summary>
	Again,
}

/// <summary>
/// The paint of a tone, each colour as <c>#rrggbb</c>. <see cref="Outline"/> has a contrast of at least 3 to 1 with
/// <see cref="Fill"/> and the background, and <see cref="Text"/> and <see cref="Label"/> of at least 4.5 to 1.
/// </summary>
internal sealed class TonePaint(string fill, string outline, string text, string label, ToneSign sign)
{
	public string Fill { get; } = fill;

	/// <summary>The outline, the disc of the sign and the lines of a wait's hatch.</summary>
	public string Outline { get; } = outline;

	/// <summary>Text in the look's own text colour.</summary>
	public string Text { get; } = text;

	/// <summary>Text in the tone's colour, such as an edge's label.</summary>
	public string Label { get; } = label;

	public ToneSign Sign { get; } = sign;
}

/// <summary>
/// The line of an edge kind. <see cref="Line"/> has a contrast of at least 3 to 1 with the background, and
/// <see cref="Text"/> of at least 4.5 to 1 with it and with the fill of the kind's tone.
/// </summary>
internal sealed class EdgePaint(string line, string text, string? dash, ToneSign sign)
{
	public string Line { get; } = line;

	/// <summary>The edge's label.</summary>
	public string Text { get; } = text;

	/// <summary>The <c>stroke-dasharray</c>, or <c>null</c> for a solid line.</summary>
	public string? Dash { get; } = dash;

	/// <summary>The sign beside the edge's label.</summary>
	public ToneSign Sign { get; } = sign;
}

/// <summary>
/// What a look draws the tones, the edge kinds, the numbered marks and the series of a chart in. A look gives its colours
/// of <c>active</c>, <c>done</c> and <c>blocked</c>, and the theme its background, text, nodes and lines. Every other
/// colour is derived from them, and each is moved towards black or white until it reaches its contrast, so a host's look
/// and a theme of mermaid give every tone too.
/// </summary>
internal sealed class DiagramTones
{
	/// <summary>The contrast a line or a sign keeps with what it is drawn on, which WCAG asks of a graphic.</summary>
	public const double LineContrast = 3;

	/// <summary>The contrast text keeps with what it is drawn on.</summary>
	public const double TextContrast = 4.5;

	/// <summary>The least angle between two hues that do not read as shades of one.</summary>
	private const double HueApart = 30;

	/// <summary>The HSL saturation under which a colour reads as grey, whose hue no other colour is kept apart from.</summary>
	private const double Grey = 0.25;

	private readonly TonePaint[] _tones;
	private readonly EdgePaint[] _edges;

	private DiagramTones(TonePaint[] tones, EdgePaint[] edges, string markFill, string markText, string[] series)
	{
		_tones = tones;
		_edges = edges;
		MarkFill = markFill;
		MarkText = markText;
		Series = series;
	}

	public TonePaint this[DiagramTone tone] => _tones[(int)tone];

	/// <summary>An ordinary edge.</summary>
	public EdgePaint Flow => Edge(DiagramTone.Plain);

	/// <summary>An edge that says something went wrong.</summary>
	public EdgePaint Fail => Edge(DiagramTone.Fail);

	/// <summary>An edge that says a person steps in.</summary>
	public EdgePaint Act => Edge(DiagramTone.Ask);

	/// <summary>The disc of a numbered mark, at a contrast of at least 3 to 1 with the background and every tone's fill.</summary>
	public string MarkFill { get; }

	/// <summary>The number on <see cref="MarkFill"/>.</summary>
	public string MarkText { get; }

	/// <summary>
	/// The colours of a chart's series in their order, each at a contrast of at least 3 to 1 with the background. The
	/// first is the look's colour of <c>active</c>, or near it. None is a red, which would read as a failure. Areas that
	/// touch, such as the slices of a pie, take <see cref="Rendering.PartColors"/>.
	/// </summary>
	public string[] Series { get; }

	/// <summary>The line of an edge whose kind has <paramref name="tone"/>.</summary>
	public EdgePaint Edge(DiagramTone tone) => _edges[(int)tone];

	/// <summary>The tones of the look and the theme a diagram is drawn in.</summary>
	public static DiagramTones Of(DiagramRenderContext context) => From(context.Config.ThemeVariables, context.Styles.Key.Site.LookRoles);

	/// <param name="themeVariables">The theme variables of the render's config.</param>
	/// <param name="own">The look's colours of the roles, as <see cref="AnimationRoles.Of"/> gives them, or <c>null</c> for the defaults.</param>
	public static DiagramTones From(MermaidValue? themeVariables, RoleColors? own)
	{
		var background = BackgroundOf(themeVariables);
		var text = TextOf(themeVariables, background);
		var line = Read(themeVariables, "lineColor", "lineColor", text);
		var node = Read(themeVariables, "mainBkg", "primaryColor", background);
		var outline = Read(themeVariables, "nodeBorder", "primaryBorderColor", line);
		return From(background, text, line, node, outline, own ?? AnimationRoles.Default(IsDark(background)));
	}

	/// <summary>The background the theme variables give a diagram, or white.</summary>
	internal static SchemeColor BackgroundOf(MermaidValue? themeVariables) => Read(themeVariables, "background", "background", SchemeColor.White);

	/// <summary>The text colour the theme variables give a diagram, or the one of black and white that reads on <paramref name="background"/>.</summary>
	internal static SchemeColor TextOf(MermaidValue? themeVariables, SchemeColor background) =>
		Read(themeVariables, "primaryTextColor", "textColor", IsDark(background) ? SchemeColor.White : SchemeColor.Black);

	private static SchemeColor Read(MermaidValue? themeVariables, string name, string other, SchemeColor fallback) =>
		AnimationRoles.Opaque(AnimationRoles.Variable(themeVariables, name) ?? AnimationRoles.Variable(themeVariables, other), fallback);

	/// <summary>The tones of a look by its own colours, before a theme holds them.</summary>
	public static DiagramTones From(SchemeColor background, SchemeColor text, SchemeColor line, SchemeColor node, SchemeColor outline, RoleColors roles)
	{
		var dark = IsDark(background);
		var active = AnimationRoles.Opaque(roles.Info, text);
		var good = AnimationRoles.Opaque(roles.Ok, text);
		var fail = AnimationRoles.Opaque(roles.Fail, text);
		var amber = Hex(dark ? "#fbbf24" : "#c98a00");
		var violet = Hex(dark ? "#a78bfa" : "#7c3aed");
		var teal = Hex(dark ? "#2dd4bf" : "#0d9488");
		var magenta = Hex(dark ? "#e879f9" : "#c026d3");
		var ask = Apart([amber, violet, teal], [active, good, fail]);
		var other = Apart([violet, teal, magenta], [active, good, fail, ask, outline]);

		TonePaint Tone(SchemeColor color, SchemeColor fill, SchemeColor ink, ToneSign sign)
		{
			ReadOnlySpan<SchemeColor> behind = [background, fill];
			return new TonePaint(
				fill.Hex,
				SchemeColor.Readable(color, behind, LineContrast).Hex,
				SchemeColor.Readable(ink, behind, TextContrast).Hex,
				SchemeColor.Readable(color, behind, TextContrast).Hex,
				sign);
		}

		TonePaint Tint(SchemeColor color, ToneSign sign) => Tone(color, SchemeColor.Mix(color, background, dark ? 0.2 : 0.14), text, sign);

		var muted = SchemeColor.Mix(text, background, 0.5);
		TonePaint[] tones =
		[
			Tone(outline, node, text, ToneSign.None),
			Tint(active, ToneSign.Play),
			Tint(ask, ToneSign.Question),
			Tint(good, ToneSign.Tick),
			Tone(muted, SchemeColor.Mix(muted, background, dark ? 0.25 : 0.18), SchemeColor.Mix(text, background, 0.75), ToneSign.Bar),
			Tint(other, ToneSign.Ring),
			Tint(fail, ToneSign.Cross),
		];

		var edges = new EdgePaint[tones.Length];
		for (var i = 0; i < edges.Length; i++)
		{
			var tone = tones[i];
			edges[i] = (DiagramTone)i == DiagramTone.Plain
				? new EdgePaint(SchemeColor.Readable(line, [background], LineContrast).Hex, tone.Text, null, tone.Sign)
				: new EdgePaint(tone.Outline, tone.Label, Dash((DiagramTone)i), tone.Sign);
		}

		var fills = new SchemeColor[tones.Length + 1];
		fills[0] = background;
		for (var i = 0; i < tones.Length; i++)
		{
			fills[i + 1] = Hex(tones[i].Fill);
		}

		var mark = SchemeColor.Readable(text, fills, LineContrast);
		return new DiagramTones(tones, edges, mark.Hex, SchemeColor.Readable(background, [mark], TextContrast).Hex, SeriesOf(background, active));
	}

	/// <summary><see cref="Series"/> of a look with the colour <paramref name="active"/>.</summary>
	/// <remarks>
	/// A chart writes a bar's value in one colour over bars of every series, so no series is darker than
	/// <see cref="SeriesText"/> can be read on.
	/// </remarks>
	public static string[] SeriesOf(SchemeColor background, SchemeColor active)
	{
		string[] others = IsDark(background)
			? ["#f5a45d", "#5fc9bf", "#d39ac5", "#f0d264", "#8ccb7e", "#7fb0e6", "#ffb3bd", "#c9a28f", "#c8c2be"]
			: ["#f28e2b", "#2f9c95", "#b86aa3", "#c9a21a", "#59a14f", "#4e79a7", "#e0798a", "#9c755f", "#8b8680"];
		var series = new List<string>(others.Length + 1) { InBand(active, background).Hex };
		foreach (var other in others)
		{
			var color = Hex(other);
			if (color.Saturation < Grey || active.Saturation < Grey || HueDistance(color, active) >= HueApart)
			{
				series.Add(InBand(color, background).Hex);
			}
		}

		return series.ToArray();
	}

	/// <summary>The colour of a value written on a bar, readable on every one of <paramref name="series"/>.</summary>
	public static string SeriesText(SchemeColor text, string[] series)
	{
		var fills = new SchemeColor[series.Length];
		for (var i = 0; i < fills.Length; i++)
		{
			fills[i] = Hex(series[i]);
		}

		return SchemeColor.Readable(text, fills, TextContrast).Hex;
	}

	/// <summary>The line of a kind: a failure is dashed, a person's step dotted and a second kind of work dash-dotted.</summary>
	private static string? Dash(DiagramTone tone) => tone switch
	{
		DiagramTone.Fail => "8 4",
		DiagramTone.Ask => "2 4",
		DiagramTone.Other => "10 3 2 3",
		_ => null,
	};

	// Lightens a colour black is not readable on, then moves it to the contrast of a line, which is darker only on a light background.
	private static SchemeColor InBand(SchemeColor color, SchemeColor background) =>
		SchemeColor.Readable(Lightened(color), [background], LineContrast);

	private static SchemeColor Lightened(SchemeColor color)
	{
		var light = color;
		for (var step = 1; step < 50 && SchemeColor.Contrast(light, SchemeColor.Black) < TextContrast + 0.1; step++)
		{
			light = SchemeColor.Mix(SchemeColor.White, color, step / 50.0);
		}

		return light;
	}

	/// <summary>The first candidate whose hue is apart from those of <paramref name="used"/>, or the one furthest from them.</summary>
	private static SchemeColor Apart(ReadOnlySpan<SchemeColor> candidates, ReadOnlySpan<SchemeColor> used)
	{
		var best = candidates[0];
		var bestDistance = -1.0;
		foreach (var candidate in candidates)
		{
			var distance = 180.0;
			foreach (var color in used)
			{
				if (color.Saturation >= Grey)
				{
					distance = Math.Min(distance, HueDistance(candidate, color));
				}
			}

			if (distance >= HueApart)
			{
				return candidate;
			}

			if (distance > bestDistance)
			{
				(best, bestDistance) = (candidate, distance);
			}
		}

		return best;
	}

	/// <summary>The angle between the hues of two colours, from 0 to 180.</summary>
	internal static double HueDistance(SchemeColor a, SchemeColor b)
	{
		var distance = Math.Abs(a.Hue - b.Hue);
		return Math.Min(distance, 360 - distance);
	}

	internal static bool IsDark(SchemeColor background) => background.Luminance < 0.18;

	private static SchemeColor Hex(string color) => SchemeColor.FromKhroma(color);
}
