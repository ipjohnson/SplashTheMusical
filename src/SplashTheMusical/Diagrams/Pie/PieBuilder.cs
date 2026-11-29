namespace SplashTheMusical.Diagrams.Pie;

/// <summary>A short fluent way to build a <see cref="PieDocument"/>: a title, <c>showData</c> and the sections, in order.</summary>
/// <example>
/// <code>
/// var document = new PieBuilder("Pets adopted by volunteers")
///     .Section("Dogs", 386)
///     .Section("Cats", 85)
///     .ShowData()
///     .Build();
/// </code>
/// </example>
public sealed class PieBuilder
{
	private readonly PieDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public PieBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds the section <c>"label" : value</c>.</summary>
	public PieBuilder Section(string label, double value)
	{
		ArgumentNullException.ThrowIfNull(label);
		_document.Sections.Add(new PieSection(label, value));
		return this;
	}

	/// <summary>Draws each value beside its legend label, as <c>pie showData</c> does.</summary>
	public PieBuilder ShowData()
	{
		_document.ShowData = true;
		return this;
	}

	public PieDocument Build() => _document;
}
