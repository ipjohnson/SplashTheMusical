namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>A short fluent way to build a <see cref="TreemapDocument"/>: sections, leaves and classes, in order.</summary>
/// <example>
/// <code>
/// var document = new TreemapBuilder()
///     .Section("Products", products => products
///         .Section("Electronics", electronics => electronics
///             .Leaf("Phones", 50)
///             .Leaf("Computers", 30, "important"))
///         .Leaf("Clothing", 40))
///     .ClassDef("important", "fill:#f96,stroke:#333")
///     .Build();
/// </code>
/// </example>
public sealed class TreemapBuilder
{
	private readonly TreemapDocument _document;
	private readonly List<TreemapNode> _nodes;

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public TreemapBuilder(string? title = null)
	{
		_document = new TreemapDocument { DiagramTitle = title };
		_nodes = _document.Nodes;
	}

	private TreemapBuilder(TreemapDocument document, List<TreemapNode> nodes)
	{
		_document = document;
		_nodes = nodes;
	}

	/// <summary>Adds the section <c>"name"</c>, whose children <paramref name="children"/> adds.</summary>
	public TreemapBuilder Section(string name, Action<TreemapBuilder>? children = null, string? className = null)
	{
		ArgumentNullException.ThrowIfNull(name);
		var section = new TreemapNode(name) { ClassName = className };
		_nodes.Add(section);
		children?.Invoke(new TreemapBuilder(_document, section.Children));
		return this;
	}

	/// <summary>Adds the leaf <c>"name": value</c>.</summary>
	public TreemapBuilder Leaf(string name, double value, string? className = null)
	{
		ArgumentNullException.ThrowIfNull(name);
		_nodes.Add(new TreemapNode(name, value) { ClassName = className });
		return this;
	}

	/// <summary>Adds the statement <c>classDef name styles</c>, such as <c>classDef important fill:#f96</c>.</summary>
	public TreemapBuilder ClassDef(string name, string styles)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(styles);
		_document.ClassDefs.Add(new TreemapClassDef(name, styles));
		return this;
	}

	public TreemapDocument Build() => _document;
}
