using System.Runtime.CompilerServices;

namespace SplashTheMusical.Parsing;

/// <summary>An anchor <c>&amp;name</c> or an alias <c>*name</c>, at its place in the node that holds it.</summary>
internal abstract class YamlMark
{
	private protected YamlMark(YamlSpan span) => Span = span;

	/// <summary>The place of the <c>&amp;name</c> or <c>*name</c>, in the diagram's lines and columns.</summary>
	public YamlSpan Span { get; }

	/// <summary>The sequence or mapping that holds the node, or <c>null</c> when the node is a document's root.</summary>
	public MermaidValue? Parent { get; internal set; }

	/// <summary>The index of the node's item in <see cref="Parent"/>, or of its entry when <see cref="Parent"/> is a mapping, and -1 for a root.</summary>
	public int Index { get; internal set; } = -1;
}

/// <summary>An anchor and the node it names.</summary>
internal sealed class YamlAnchor : YamlMark
{
	internal YamlAnchor(string name, int document, YamlSpan span)
		: base(span)
	{
		Name = name;
		Document = document;
	}

	public string Name { get; }

	/// <summary>The index of the document that holds the anchor, which is 0 for <see cref="YamlReader.Read"/>.</summary>
	public int Document { get; }

	/// <summary>The node the anchor names. It is <c>null</c> while the reader is inside the node.</summary>
	public MermaidValue? Node { get; internal set; }

	/// <summary>The nodes of the anchored node, counted with itself and with the nodes its own aliases repeat.</summary>
	internal long Size { get; set; }

	/// <summary>How many levels of collections the anchored node holds, counting itself, so 0 for a scalar.</summary>
	internal int Height { get; set; }
}

/// <summary>An alias. Its value in the document is <see cref="YamlAnchor.Node"/> of <see cref="Anchor"/>, the same instance.</summary>
internal sealed class YamlAlias : YamlMark
{
	internal YamlAlias(YamlAnchor anchor, YamlSpan span)
		: base(span) => Anchor = anchor;

	public YamlAnchor Anchor { get; }
}

/// <summary>
/// The anchors and aliases <see cref="YamlReader"/> read. Giving one to the reader lets the YAML hold anchors and aliases,
/// which it refuses otherwise. An alias's value is the anchored node itself, so the document holds no copies, and an
/// alias is told from its anchored node by its place: <see cref="Alias"/> of the collection that holds it and its index.
/// </summary>
internal sealed class YamlAnchors
{
	private readonly List<YamlAnchor> _anchors = [];
	private readonly List<YamlAlias> _aliases = [];

	/// <summary>
	/// The marks of the collections with each identity hash. A collection is found by its reference, because
	/// <see cref="MermaidValue"/> compares by value and two collections may be equal.
	/// </summary>
	private readonly Dictionary<int, List<YamlMark>> _marks = [];

	/// <summary>Every anchor, in the order of the source.</summary>
	public IReadOnlyList<YamlAnchor> Anchors => _anchors;

	/// <summary>Every alias, in the order of the source.</summary>
	public IReadOnlyList<YamlAlias> Aliases => _aliases;

	/// <summary>The alias at item <paramref name="index"/> of a sequence, or at the value of entry <paramref name="index"/> of a mapping, or <c>null</c>.</summary>
	public YamlAlias? Alias(MermaidValue collection, int index) => Find(collection, index) as YamlAlias;

	/// <summary>The anchor of item <paramref name="index"/> of a sequence, or of the value of entry <paramref name="index"/> of a mapping, or <c>null</c>.</summary>
	public YamlAnchor? Anchor(MermaidValue collection, int index) => Find(collection, index) as YamlAnchor;

	/// <summary>The anchor of the root of document <paramref name="document"/>, or <c>null</c>.</summary>
	public YamlAnchor? RootAnchor(int document = 0)
	{
		foreach (var anchor in _anchors)
		{
			if (anchor.Parent is null && anchor.Index < 0 && anchor.Document == document && anchor.Node is not null)
			{
				return anchor;
			}
		}

		return null;
	}

	internal void Add(YamlAnchor anchor) => _anchors.Add(anchor);

	internal void Add(YamlAlias alias) => _aliases.Add(alias);

	/// <summary>Gives the marks of <paramref name="collection"/>'s entries, whose indexes are set, their parent.</summary>
	internal void Add(MermaidValue collection, List<YamlMark> marks)
	{
		var hash = RuntimeHelpers.GetHashCode(collection);
		if (!_marks.TryGetValue(hash, out var kept))
		{
			kept = [];
			_marks[hash] = kept;
		}

		foreach (var mark in marks)
		{
			mark.Parent = collection;
			kept.Add(mark);
		}
	}

	private YamlMark? Find(MermaidValue collection, int index)
	{
		if (!_marks.TryGetValue(RuntimeHelpers.GetHashCode(collection), out var marks))
		{
			return null;
		}

		foreach (var mark in marks)
		{
			if (ReferenceEquals(mark.Parent, collection) && mark.Index == index)
			{
				return mark;
			}
		}

		return null;
	}
}
