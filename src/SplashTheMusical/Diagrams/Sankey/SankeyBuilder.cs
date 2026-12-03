namespace SplashTheMusical.Diagrams.Sankey;

/// <summary>A short fluent way to build a <see cref="SankeyDocument"/>: one call per link, in order.</summary>
/// <example>
/// <code>
/// var document = new SankeyBuilder()
///     .Link("Solar", "Grid", 59.9)
///     .Link("Grid", "Homes", 113.7)
///     .Build();
/// </code>
/// </example>
public sealed class SankeyBuilder
{
	private readonly SankeyDocument _document = new();

	/// <summary>Adds the record <c>source,target,value</c>.</summary>
	public SankeyBuilder Link(string source, string target, double value)
	{
		ArgumentNullException.ThrowIfNull(source);
		ArgumentNullException.ThrowIfNull(target);
		_document.Links.Add(new SankeyLink(source, target, value));
		return this;
	}

	public SankeyDocument Build() => _document;
}
