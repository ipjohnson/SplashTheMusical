namespace SplashTheMusical.Diagrams.Ishikawa;

/// <summary>
/// A short fluent way to build an <see cref="IshikawaDocument"/>: the constructor sets the effect, <see cref="Cause"/>
/// adds a cause under the current node and makes it current, <see cref="Leaf"/> adds a cause without making it current,
/// and <see cref="Up"/> returns to the current node's parent. The effect is current at the start.
/// </summary>
/// <example>
/// <code>
/// var document = new IshikawaBuilder("Blurry Photo")
///     .Cause("Process")
///         .Leaf("Out of focus")
///     .Up()
///     .Cause("User")
///         .Leaf("Shaky hands")
///     .Build();
/// </code>
/// </example>
public sealed class IshikawaBuilder
{
	private readonly IshikawaDocument _document;
	private readonly Stack<IshikawaNode> _path = new();

	/// <summary>Starts a diagram whose effect, the root, is <paramref name="effect"/>.</summary>
	public IshikawaBuilder(string effect)
	{
		ArgumentNullException.ThrowIfNull(effect);
		var root = new IshikawaNode(effect);
		_document = new IshikawaDocument { Root = root };
		_path.Push(root);
	}

	/// <summary>Adds a cause under the current node and makes it the current node.</summary>
	public IshikawaBuilder Cause(string text)
	{
		_path.Push(Add(text));
		return this;
	}

	/// <summary>Adds a cause under the current node.</summary>
	public IshikawaBuilder Leaf(string text)
	{
		_ = Add(text);
		return this;
	}

	/// <summary>Makes the current node's parent the current node.</summary>
	/// <exception cref="InvalidOperationException">The current node is the effect.</exception>
	public IshikawaBuilder Up()
	{
		if (_path.Count == 1)
		{
			throw new InvalidOperationException("The effect has no parent.");
		}

		_ = _path.Pop();
		return this;
	}

	public IshikawaDocument Build() => _document;

	private IshikawaNode Add(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		var node = new IshikawaNode(text);
		_path.Peek().Children.Add(node);
		return node;
	}
}
