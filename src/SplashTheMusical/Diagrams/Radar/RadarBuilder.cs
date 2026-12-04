namespace SplashTheMusical.Diagrams.Radar;

/// <summary>A short fluent way to build a <see cref="RadarDocument"/>: a title, the axes, the curves and the scale.</summary>
/// <example>
/// <code>
/// var document = new RadarBuilder("Grades")
///     .Axis("m", "Math")
///     .Axis("s", "Science")
///     .Curve("a", "Alice", 85, 90)
///     .Curve("b", "Bob", 70, 75)
///     .Max(100)
///     .Build();
/// </code>
/// </example>
public sealed class RadarBuilder
{
	private readonly RadarDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public RadarBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds the axis <c>name["label"]</c>, or <c>name</c> when <paramref name="label"/> is <c>null</c>.</summary>
	public RadarBuilder Axis(string name, string? label = null)
	{
		ArgumentNullException.ThrowIfNull(name);
		_document.Axes.Add(new RadarAxis(name, label));
		return this;
	}

	/// <summary>Adds the curve <c>name["label"]{values}</c>, with one value per axis in the axes' order.</summary>
	public RadarBuilder Curve(string name, string? label, params ReadOnlySpan<double> values)
	{
		ArgumentNullException.ThrowIfNull(name);
		var curve = new RadarCurve(name, label);
		foreach (var value in values)
		{
			curve.Entries.Add(new RadarEntry(null, value));
		}

		_document.Curves.Add(curve);
		return this;
	}

	/// <summary>Sets the <c>max</c> option, the value at the outer edge.</summary>
	public RadarBuilder Max(double max)
	{
		_document.Max = max;
		return this;
	}

	/// <summary>Sets the <c>min</c> option, the value at the centre.</summary>
	public RadarBuilder Min(double min)
	{
		_document.Min = min;
		return this;
	}

	public RadarDocument Build() => _document;
}
