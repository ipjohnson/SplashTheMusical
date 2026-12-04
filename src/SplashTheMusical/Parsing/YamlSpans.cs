namespace SplashTheMusical.Parsing;

/// <summary>A place in the source: the 1-based line and column of a YAML node's first character, and its length on that line.</summary>
internal readonly record struct YamlSpan(int Line, int Column, int Length);

/// <summary>
/// The places of the nodes <see cref="YamlReader"/> read, recorded when a caller asks for them. A node's place is kept
/// by its collection: the key and the value of each mapping entry, and each sequence item, by index.
/// </summary>
internal sealed class YamlSpans
{
	private readonly Dictionary<MermaidValue, YamlSpan[]> _children = new(ReferenceEqualityComparer.Instance);

	/// <param name="columnShift">Added to every column, for YAML that was read with an indent taken off each line.</param>
	public YamlSpans(int columnShift = 0) => ColumnShift = columnShift;

	public int ColumnShift { get; }

	/// <summary>The place of the document's root node.</summary>
	public YamlSpan Root { get; internal set; }

	internal void Add(MermaidValue collection, List<YamlSpan> spans) => _children[collection] = [.. spans];

	/// <summary>The place of item <paramref name="index"/> of <paramref name="sequence"/>, or the empty span when it was not recorded.</summary>
	public YamlSpan Item(MermaidValue sequence, int index) =>
		_children.TryGetValue(sequence, out var spans) && index < spans.Length ? spans[index] : default;

	/// <summary>The place of the key of entry <paramref name="index"/> of <paramref name="mapping"/>.</summary>
	public YamlSpan Key(MermaidValue mapping, int index) =>
		_children.TryGetValue(mapping, out var spans) && (2 * index) < spans.Length ? spans[2 * index] : default;

	/// <summary>The place of the value of entry <paramref name="index"/> of <paramref name="mapping"/>.</summary>
	public YamlSpan Value(MermaidValue mapping, int index) =>
		_children.TryGetValue(mapping, out var spans) && (2 * index) + 1 < spans.Length ? spans[(2 * index) + 1] : default;
}
