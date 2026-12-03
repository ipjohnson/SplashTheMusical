namespace SplashTheMusical.Diagrams.Mindmap;

/// <summary>
/// A short fluent way to build a <see cref="MindmapDocument"/>: a root, and children added under the node that
/// <see cref="Child"/> last added or <see cref="Up"/> returned to. Each node's level is left to the writer, which indents
/// it two spaces more than its parent.
/// </summary>
/// <example>
/// <code>
/// var document = new MindmapBuilder("Plans", MindmapShape.Circle)
///     .Child("Work").Child("Ship", MindmapShape.Rect).Up()
///     .Child("Review").Up().Up()
///     .Child("Home", icon: "fa fa-house")
///     .Build();
/// </code>
/// </example>
public sealed class MindmapBuilder
{
	private readonly MindmapDocument _document = new();
	private readonly Stack<MindmapNode> _path = new();

	/// <summary>Starts a mindmap with its root.</summary>
	public MindmapBuilder(string root, MindmapShape shape = MindmapShape.Default, string? icon = null)
	{
		var node = new MindmapNode(root, shape) { Icon = icon };
		_document.Root = node;
		_path.Push(node);
	}

	/// <summary>Adds a child to the current node and makes it the current node.</summary>
	public MindmapBuilder Child(string label, MindmapShape shape = MindmapShape.Default, string? icon = null)
	{
		var node = new MindmapNode(label, shape) { Icon = icon };
		_path.Peek().Children.Add(node);
		_path.Push(node);
		return this;
	}

	/// <summary>Makes the current node's parent the current node.</summary>
	/// <exception cref="InvalidOperationException">The current node is the root.</exception>
	public MindmapBuilder Up()
	{
		if (_path.Count == 1)
		{
			throw new InvalidOperationException("The root has no parent.");
		}

		_ = _path.Pop();
		return this;
	}

	public MindmapDocument Build() => _document;
}
