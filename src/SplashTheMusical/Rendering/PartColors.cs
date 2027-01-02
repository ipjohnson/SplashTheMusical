using SplashTheMusical.Animations;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Looks;

namespace SplashTheMusical.Rendering;

/// <summary>How strongly a part of a chart is drawn, which says what the chart's title is about.</summary>
internal enum PartStrength
{
	/// <summary>No part of the chart is in focus.</summary>
	Plain,

	/// <summary>The title is about this part.</summary>
	Focus,

	/// <summary>The title is about another part.</summary>
	Beside,
}

/// <summary>
/// What a part of a chart, such as a slice, is drawn in, each colour as <c>#rrggbb</c>. The renderer draws
/// <see cref="Outline"/> inside the part's edge and leaves <see cref="PartColors.Gap"/> of the background between two
/// parts that touch, so a reader who sees no hue tells them apart.
/// </summary>
internal sealed class PartPaint(string fill, string outline, double outlineWidth, string text, string flow, double flowOpacity)
{
	public string Fill { get; } = fill;

	/// <summary>A shade of the part's colour, at a contrast of at least 3 to 1 with the background. It is <see cref="Fill"/> where that has the contrast.</summary>
	public string Outline { get; } = outline;

	public double OutlineWidth { get; } = outlineWidth;

	/// <summary>A text on <see cref="Fill"/>, at a contrast of at least 4.5 to 1. A text beside the part has the look's own colour.</summary>
	public string Text { get; } = text;

	/// <summary>The part's colour in an area that others cross, such as a sankey's flow, drawn with <see cref="FlowOpacity"/>.</summary>
	public string Flow { get; } = flow;

	public double FlowOpacity { get; } = flowOpacity;
}

/// <summary>
/// The colours of the parts of a chart that are areas, such as the slices of a pie, in three strengths. They are the
/// ten of a sankey's nodes in every look, adapted to a dark background.
/// </summary>
/// <remarks>
/// <see cref="DiagramTones.Series"/> has other colours, for lines and bars that a marker or a texture tells apart. Those
/// are all about as light as each other, so two areas in them that touch differ by their hue alone. Two neighbours here
/// differ in lightness too.
/// </remarks>
internal sealed class PartColors(SchemeColor background, SchemeColor text)
{
	/// <summary>The width of the background between two parts that touch.</summary>
	public const double Gap = 2;

	/// <summary>The least contrast of two parts that touch. The neighbours in <see cref="Palette"/> have 1.38 to 1 or more.</summary>
	private const double ApartContrast = 1.25;

	/// <summary>d3-scale-chromatic's <c>schemeTableau10</c>, which mermaid.js gives a sankey's nodes.</summary>
	private static readonly string[] Ten = BuildTen();

	private readonly bool _dark = DiagramTones.IsDark(background);

	public static IReadOnlyList<string> Palette => Ten;

	private static string[] BuildTen() => ["#4e79a7", "#f28e2c", "#e15759", "#76b7b2", "#59a14f", "#edc949", "#af7aa1", "#ff9da7", "#9c755f", "#bab0ab"];

	/// <summary>The colours on the background of the look and the theme a diagram is drawn in.</summary>
	public static PartColors Of(DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var background = DiagramTones.BackgroundOf(context.Config.ThemeVariables);
		return new PartColors(background, DiagramTones.TextOf(context.Config.ThemeVariables, background));
	}

	/// <summary>The strength of a part, where <paramref name="anyFocused"/> says whether the chart has a part in focus.</summary>
	public static PartStrength StrengthOf(bool focused, bool anyFocused) =>
		focused ? PartStrength.Focus : anyFocused ? PartStrength.Beside : PartStrength.Plain;

	/// <summary>
	/// The theme variables of <paramref name="names"/>, such as <c>pie1</c>, that the diagram or the host's config sets
	/// itself, one for each of the first parts, and <c>null</c> for a part without one. A theme gives each of them a
	/// colour, which is not the author's and is left out.
	/// </summary>
	public static string?[] Given(DiagramRenderContext context, IReadOnlyList<string> names, int count)
	{
		ArgumentNullException.ThrowIfNull(context);
		ArgumentNullException.ThrowIfNull(names);
		var key = context.Styles.Key;
		var document = key.DocumentConfig["themeVariables"];
		var site = key.Site.Initialized.InitializedVariables;
		var given = new string?[count];
		for (var i = 0; i < count && i < names.Count; i++)
		{
			// A host may lock a variable that the diagram sets, and the drawn value is then another one.
			var drawn = AnimationRoles.Variable(context.Config.ThemeVariables, names[i]);
			if (drawn is not null && (drawn == AnimationRoles.Variable(document, names[i]) || drawn == AnimationRoles.Variable(site, names[i])))
			{
				given[i] = drawn;
			}
		}

		return given;
	}

	/// <summary>The pairs that touch among <paramref name="count"/> parts in a row, as <see cref="Assign"/> takes them.</summary>
	public static List<(int First, int Second)> Row(int count)
	{
		var touching = new List<(int First, int Second)>(Math.Max(0, count));
		for (var i = 1; i < count; i++)
		{
			touching.Add((i - 1, i));
		}

		return touching;
	}

	/// <summary>The pairs of a row whose last part touches its first one, as the slices of a pie do.</summary>
	public static List<(int First, int Second)> Ring(int count)
	{
		var touching = Row(count);
		if (count > 2)
		{
			touching.Add((count - 1, 0));
		}

		return touching;
	}

	/// <summary>
	/// The colour of each part: its own, or the next of the ten, which start again after the last. A part that touches
	/// one of its colour, or one as light, takes another of the ten.
	/// </summary>
	/// <param name="given">The author's colour of each part, which is kept as it is, or <c>null</c>. One that khroma does not read counts as none.</param>
	/// <param name="touching">The pairs of parts that touch.</param>
	public string[] Assign(IReadOnlyList<string?> given, IReadOnlyList<(int First, int Second)> touching)
	{
		ArgumentNullException.ThrowIfNull(given);
		ArgumentNullException.ThrowIfNull(touching);
		var colors = new SchemeColor?[given.Count];
		var neighbours = new List<int>?[given.Count];
		for (var i = 0; i < colors.Length; i++)
		{
			colors[i] = Read(given[i]);
		}

		foreach (var (first, second) in touching)
		{
			(neighbours[first] ??= []).Add(second);
			(neighbours[second] ??= []).Add(first);
		}

		var assigned = new string[colors.Length];
		for (var i = 0; i < colors.Length; i++)
		{
			var color = colors[i] ?? Next(i, neighbours[i], colors);
			colors[i] = color;
			assigned[i] = color.Hex;
		}

		return assigned;
	}

	/// <summary>The paint of a part whose colour <see cref="Assign"/> gave.</summary>
	public PartPaint Paint(string color, PartStrength strength)
	{
		var plain = SchemeColor.FromKhroma(color);
		switch (strength)
		{
			case PartStrength.Focus:
				// White would wash a colour out on a dark background, so only one that is too dark is made lighter there.
				var strong = Stronger(plain, _dark ? 3.6 : 1.9, _dark ? 1 : 1.2);
				return Of(strong, Stronger(strong, DiagramTones.TextContrast, 1.3), 2.5, strong, 0.8);
			case PartStrength.Beside:
				return Of(Faint(plain), Stronger(plain, DiagramTones.LineContrast, 1), 1, plain, 0.15);
			default:
				return Of(plain, Stronger(plain, DiagramTones.LineContrast, 1), 1, plain, 0.4);
		}

		PartPaint Of(SchemeColor fill, SchemeColor outline, double width, SchemeColor flow, double opacity) =>
			new(fill.Hex, outline.Hex, width, TextOn(fill).Hex, flow.Hex, opacity);
	}

	/// <summary>The colour moved away from the background to a contrast of <paramref name="least"/>, and of <paramref name="factor"/> times its own.</summary>
	private SchemeColor Stronger(SchemeColor color, double least, double factor) =>
		SchemeColor.Readable(color, [background], Math.Max(least, SchemeColor.Contrast(color, background) * factor));

	/// <summary>The look's text colour or its background, whichever reads on <paramref name="fill"/> first, or a shade of the text that does.</summary>
	private SchemeColor TextOn(SchemeColor fill) =>
		SchemeColor.Contrast(text, fill) < DiagramTones.TextContrast && SchemeColor.Contrast(background, fill) >= DiagramTones.TextContrast
			? background
			: SchemeColor.Readable(text, [fill], DiagramTones.TextContrast);

	/// <summary>The colour mixed into the background, and so far that a strong colour is no stronger than a part in focus.</summary>
	private SchemeColor Faint(SchemeColor color)
	{
		var most = _dark ? 2.4 : 1.35;
		var weight = 0.35;
		var faint = SchemeColor.Mix(color, background, weight);
		while (weight > 0.05 && SchemeColor.Contrast(faint, background) > most)
		{
			weight -= 0.01;
			faint = SchemeColor.Mix(color, background, weight);
		}

		return faint;
	}

	private SchemeColor Next(int part, List<int>? neighbours, SchemeColor?[] colors)
	{
		var best = Adapted(part);
		if (neighbours is null)
		{
			return best;
		}

		var bestContrast = 0.0;
		for (var turn = 0; turn < Ten.Length; turn++)
		{
			var candidate = Adapted(part + turn);
			var contrast = double.PositiveInfinity;
			foreach (var neighbour in neighbours)
			{
				if (colors[neighbour] is { } other)
				{
					contrast = Math.Min(contrast, SchemeColor.Contrast(candidate, other));
				}
			}

			if (contrast >= ApartContrast)
			{
				return candidate;
			}

			if (contrast > bestContrast)
			{
				(best, bestContrast) = (candidate, contrast);
			}
		}

		return best;
	}

	/// <summary>One of the ten. On a dark background it has the contrast of a line, and on a light one the palest is kept as it is.</summary>
	private SchemeColor Adapted(int turn) =>
		SchemeColor.Readable(SchemeColor.FromKhroma(Ten[turn % Ten.Length]), [background], _dark ? DiagramTones.LineContrast : 1.4);

	private SchemeColor? Read(string? color)
	{
		if (color is null || !Themes.Khroma.TryRgba(color.Trim(), out var r, out var g, out var b, out var a))
		{
			return null;
		}

		return SchemeColor.Mix(SchemeColor.FromRgb(r, g, b), background, Math.Clamp(a, 0, 1));
	}
}
