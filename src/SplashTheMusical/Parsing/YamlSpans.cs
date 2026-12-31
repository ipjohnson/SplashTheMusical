using System.Runtime.CompilerServices;

namespace SplashTheMusical.Parsing;

/// <summary>A place in the source: the 1-based line and column of a YAML node's first character, and its length on that line.</summary>
internal readonly struct YamlSpan(int line, int column, int length)
{
	public int Line { get; } = line;

	public int Column { get; } = column;

	public int Length { get; init; } = length;
}

/// <summary>
/// The places of the nodes <see cref="YamlReader"/> read, recorded when a caller asks for them. A node's place is kept
/// by its collection: the key and the value of each mapping entry, and each sequence item, by index.
/// </summary>
internal sealed class YamlSpans
{
	/// <summary>
	/// The index in <see cref="_children"/> of the last collection added with each identity hash. A collection is found
	/// by its reference, because <see cref="MermaidValue"/> compares by value and two collections may be equal.
	/// </summary>
	private readonly Dictionary<int, int> _last = [];

	private readonly List<Child> _children = [];

	/// <param name="columnShift">Added to every column, for YAML that was read with an indent taken off each line.</param>
	public YamlSpans(int columnShift = 0) => ColumnShift = columnShift;

	public int ColumnShift { get; }

	private readonly List<YamlSpan> _documents = [];

	/// <summary>The place of the document's root node.</summary>
	public YamlSpan Root { get; internal set; }

	/// <summary>The place of each document's root node, for <see cref="YamlReader.ReadDocuments"/>.</summary>
	public IReadOnlyList<YamlSpan> Documents => _documents;

	internal void AddDocument(YamlSpan root) => _documents.Add(root);

	internal void Add(MermaidValue collection, List<YamlSpan> spans)
	{
		var hash = RuntimeHelpers.GetHashCode(collection);
		var index = IndexOf(collection, hash);
		if (index >= 0)
		{
			var child = _children[index];
			_children[index] = new Child(child.Collection, [.. spans], child.Previous);
			return;
		}

		_children.Add(new Child(collection, [.. spans], _last.TryGetValue(hash, out var previous) ? previous : -1));
		_last[hash] = _children.Count - 1;
	}

	private int IndexOf(MermaidValue collection, int hash)
	{
		var index = _last.TryGetValue(hash, out var last) ? last : -1;
		while (index >= 0 && !ReferenceEquals(_children[index].Collection, collection))
		{
			index = _children[index].Previous;
		}

		return index;
	}

	private YamlSpan[] SpansOf(MermaidValue collection)
	{
		var index = IndexOf(collection, RuntimeHelpers.GetHashCode(collection));
		return index < 0 ? [] : _children[index].Spans;
	}

	/// <summary>The place of item <paramref name="index"/> of <paramref name="sequence"/>, or the empty span when it was not recorded.</summary>
	public YamlSpan Item(MermaidValue sequence, int index) =>
		SpansOf(sequence) is var spans && index < spans.Length ? spans[index] : default;

	/// <summary>The place of the key of entry <paramref name="index"/> of <paramref name="mapping"/>.</summary>
	public YamlSpan Key(MermaidValue mapping, int index) =>
		SpansOf(mapping) is var spans && (2 * index) < spans.Length ? spans[2 * index] : default;

	/// <summary>The place of the value of entry <paramref name="index"/> of <paramref name="mapping"/>.</summary>
	public YamlSpan Value(MermaidValue mapping, int index) =>
		SpansOf(mapping) is var spans && (2 * index) + 1 < spans.Length ? spans[(2 * index) + 1] : default;

	private readonly struct Child(MermaidValue collection, YamlSpan[] spans, int previous)
	{
		public MermaidValue Collection { get; } = collection;

		public YamlSpan[] Spans { get; } = spans;

		/// <summary>The index of the collection added before it with the same identity hash, or -1.</summary>
		public int Previous { get; } = previous;
	}
}
