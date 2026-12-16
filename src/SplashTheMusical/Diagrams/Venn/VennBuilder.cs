
namespace SplashTheMusical.Diagrams.Venn;

/// <summary>A short fluent way to build a <see cref="VennDocument"/>: a title, then sets, unions, texts and styles, in order.</summary>
/// <example>
/// <code>
/// var document = new VennBuilder("Team overlap")
///     .Set("A", "Frontend", 20)
///     .Set("B", "Backend", 12)
///     .Union(["A", "B"], "APIs", 3)
///     .Text(["A"], "A1", "React")
///     .Style(["A"], ("fill", "#ff6b6b"))
///     .Build();
/// </code>
/// </example>
public sealed class VennBuilder
{
	private readonly VennDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public VennBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds <c>set id["label"]:size</c>.</summary>
	public VennBuilder Set(string id, string? label = null, double? size = null)
	{
		ArgumentNullException.ThrowIfNull(id);
		_document.Subsets.Add(new VennSubset([id], label, size));
		return this;
	}

	/// <summary>Adds <c>union sets["label"]:size</c>, the overlap of two or more sets.</summary>
	public VennBuilder Union(IReadOnlyList<string> sets, string? label = null, double? size = null)
	{
		ArgumentNullException.ThrowIfNull(sets);
		_document.Subsets.Add(new VennSubset([.. sets], label, size));
		return this;
	}

	/// <summary>Adds the text node <c>id["label"]</c> in the area of <paramref name="sets"/>.</summary>
	public VennBuilder Text(IReadOnlyList<string> sets, string id, string? label = null)
	{
		ArgumentNullException.ThrowIfNull(sets);
		ArgumentNullException.ThrowIfNull(id);
		_document.Texts.Add(new VennText([.. sets], id, label));
		return this;
	}

	/// <summary>Adds <c>style targets name:value, ...</c>.</summary>
	public VennBuilder Style(IReadOnlyList<string> targets, params (string Name, string Value)[] properties)
	{
		ArgumentNullException.ThrowIfNull(targets);
		ArgumentNullException.ThrowIfNull(properties);
		var styleProperties = new List<VennStyleProperty>(properties.Length);
		foreach (var (name, value) in properties)
		{
			styleProperties.Add(new VennStyleProperty(name, value));
		}

		_document.Styles.Add(new VennStyle([.. targets], styleProperties));
		return this;
	}

	public VennDocument Build() => _document;
}
