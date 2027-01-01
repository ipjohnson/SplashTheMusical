using SplashTheMusical.Looks;

namespace SplashTheMusical.Rendering;

/// <summary>What a <see cref="LegendEntry"/> draws before its text.</summary>
internal enum LegendSample
{
	Box,
	Line,
	Bar,
	Hatch,
	Mark,
	Sign,
	Diamond,
	Drawing,
	Series,
}

/// <summary>One sign of the picture with its words. The sample before the words is drawn as the picture draws the sign.</summary>
internal sealed class LegendEntry
{
	private LegendEntry(LegendSample sample, string text)
	{
		Sample = sample;
		Text = text;
	}

	public LegendSample Sample { get; }

	public string Text { get; }

	/// <summary>The paint of a box, a hatch, a mark or a sign, and of the sign after an edge's line or a bar.</summary>
	public TonePaint? Paint { get; private init; }

	/// <summary>The fill of a bar, which may be <c>none</c>, or of a diamond.</summary>
	public string? Fill { get; private init; }

	/// <summary>The outline of a bar or a diamond, or the colour of a line.</summary>
	public string? Stroke { get; private init; }

	/// <summary>The <c>stroke-dasharray</c> of a line or of a bar's outline.</summary>
	public string? Dash { get; private init; }

	/// <summary>The fill of a bar's first half.</summary>
	public string? Done { get; private init; }

	/// <summary>The name a mark is drawn with.</summary>
	public string? Name { get; private init; }

	/// <summary>Whether a box is a pill, as the end of a figure is.</summary>
	public bool IsPill { get; private init; }

	/// <summary>The width of a sample that <see cref="Draw"/> writes.</summary>
	public double Width { get; private init; }

	/// <summary>Writes the sample of a sign that only one diagram type has, by its left and its middle.</summary>
	public Action<SvgWriter, double, double>? Draw { get; private init; }

	/// <summary>A sign that only one diagram type has, such as a cardinality.</summary>
	/// <param name="draw">Writes the sign with its left at the first number and its middle at the height of the second.</param>
	public static LegendEntry Drawing(string text, double width, Action<SvgWriter, double, double> draw) => new(LegendSample.Drawing, text) { Width = width, Draw = draw };

	/// <summary>The paint of a chart's series.</summary>
	public SeriesPaint? Drawn { get; private init; }

	/// <summary>A series of a chart, as a bar with its texture or a line with its marker.</summary>
	public static LegendEntry Series(string text, SeriesPaint paint) => new(LegendSample.Series, text) { Drawn = paint };

	/// <summary>A block of a tone, with the tone's sign on it.</summary>
	public static LegendEntry Box(string text, TonePaint paint, bool isPill = false) => new(LegendSample.Box, text) { Paint = paint, IsPill = isPill };

	/// <summary>An edge whose kind has <paramref name="tone"/>, with the tone's sign after it.</summary>
	public static LegendEntry Edge(string text, DiagramTones tones, DiagramTone tone)
	{
		ArgumentNullException.ThrowIfNull(tones);
		var edge = tones.Edge(tone);
		return new(LegendSample.Line, text) { Paint = tones[tone], Stroke = edge.Line, Dash = edge.Dash };
	}

	/// <summary>A line with no tone, such as a chart's series or its target.</summary>
	public static LegendEntry Line(string text, string color, string? dash = null) => new(LegendSample.Line, text) { Stroke = color, Dash = dash };

	/// <summary>A bar, such as a task, its progress or its plan.</summary>
	/// <param name="fill">The fill, or <c>none</c> for an outline alone.</param>
	/// <param name="done">The fill of the bar's first half, for an entry that says how much is done.</param>
	/// <param name="sign">The paint of the sign after the bar, for an entry that a sign tells besides the colour.</param>
	public static LegendEntry Bar(string text, string fill, string? outline = null, string? dash = null, string? done = null, TonePaint? sign = null) =>
		new(LegendSample.Bar, text) { Fill = fill, Stroke = outline, Dash = dash, Done = done, Paint = sign };

	/// <summary>A point in time, such as a milestone.</summary>
	public static LegendEntry Diamond(string text, string fill, string outline) => new(LegendSample.Diamond, text) { Fill = fill, Stroke = outline };

	/// <summary>A wait in the tone of <paramref name="paint"/>.</summary>
	public static LegendEntry Hatch(string text, TonePaint paint) => new(LegendSample.Hatch, text) { Paint = paint };

	/// <summary>A mark the author named, drawn as its name in a pill.</summary>
	public static LegendEntry Mark(string text, string name, TonePaint paint) => new(LegendSample.Mark, text) { Name = name, Paint = paint };

	/// <summary>The sign of a tone alone. The tone has a sign, so it is not <see cref="DiagramTone.Plain"/>.</summary>
	public static LegendEntry Sign(string text, TonePaint paint) => new(LegendSample.Sign, text) { Paint = paint };
}
