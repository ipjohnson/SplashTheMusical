namespace SplashTheMusical.Diagrams.TreeView;

/// <summary>
/// A short fluent way to build a <see cref="TreeViewDocument"/>: <see cref="Directory"/> adds a directory under the
/// current one and makes it current, <see cref="File"/> adds a file under it, and <see cref="Up"/> returns to its
/// parent. The top of the tree is current at the start.
/// </summary>
/// <example>
/// <code>
/// var document = new TreeViewBuilder()
///     .Directory("src")
///         .File("index.ts", description: "entry point")
///         .File("App.tsx", icon: "logos:react", cssClass: "highlight")
///     .Up()
///     .File("package.json")
///     .Build();
/// </code>
/// </example>
public sealed class TreeViewBuilder
{
	private readonly TreeViewDocument _document = new();
	private readonly Stack<List<TreeViewNode>> _path = new();

	public TreeViewBuilder() => _path.Push(_document.Nodes);

	/// <summary>Adds a directory to the current directory and makes it the current directory.</summary>
	public TreeViewBuilder Directory(string name, string? description = null, string? icon = null, string? cssClass = null)
	{
		var node = Node(name, TreeViewNodeType.Directory, description, icon, cssClass);
		_path.Push(node.Children);
		return this;
	}

	/// <summary>Adds a file to the current directory.</summary>
	public TreeViewBuilder File(string name, string? description = null, string? icon = null, string? cssClass = null)
	{
		_ = Node(name, TreeViewNodeType.File, description, icon, cssClass);
		return this;
	}

	/// <summary>Makes the current directory's parent the current directory.</summary>
	/// <exception cref="InvalidOperationException">The current directory is the top of the tree.</exception>
	public TreeViewBuilder Up()
	{
		if (_path.Count == 1)
		{
			throw new InvalidOperationException("The top of the tree has no parent.");
		}

		_ = _path.Pop();
		return this;
	}

	/// <summary>Sets the title, which the tree view renderer does not draw.</summary>
	public TreeViewBuilder Title(string title)
	{
		_document.DiagramTitle = title;
		return this;
	}

	public TreeViewDocument Build() => _document;

	private TreeViewNode Node(string name, TreeViewNodeType nodeType, string? description, string? icon, string? cssClass)
	{
		ArgumentNullException.ThrowIfNull(name);
		var node = new TreeViewNode(name, nodeType) { Description = description, Icon = icon, CssClass = cssClass };
		_path.Peek().Add(node);
		return node;
	}
}
