using System.Buffers;
using System.Globalization;
using System.Text;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Reads the YAML that mermaid.js accepts in front matter and in <c>@{ ... }</c> node metadata into a
/// <see cref="MermaidValue"/>. mermaid.js loads both with js-yaml and its <c>JSON_SCHEMA</c>, so plain scalars resolve to
/// null, booleans, numbers and strings by js-yaml's rules.
/// </summary>
/// <remarks>
/// <para>
/// Supported: block mappings, block sequences, a sequence at the same indentation as its key, compact entries such as
/// <c>- key: value</c>, flow mappings and flow sequences that may span lines, single-pair mappings inside a flow
/// sequence, such as <c>[a: 1]</c>, plain, single-quoted and double-quoted
/// scalars, which fold onto one line when they span lines, literal and folded block scalars with their chomping
/// indicators, and comments.
/// </para>
/// <para>
/// Anchors and aliases are read when the caller gives a <see cref="YamlAnchors"/>, and document markers when it calls
/// <see cref="ReadDocuments"/>. Front matter, node metadata and mockups ask for neither, so they refuse both. An
/// alias's value is its anchored node, the same instance, and the reader never copies it.
/// </para>
/// <para>
/// Not supported, each with an error: tags, complex keys, anchors on mapping keys, aliases as mapping keys, YAML
/// directives, plain scalars that continue on the next line inside a flow collection, and indentation indicators on block
/// scalars.
/// </para>
/// <para>
/// js-yaml stops at the first error, and so does the reader. Mapping keys are the key's text, where JavaScript would
/// convert a resolved key such as <c>~</c> or <c>0x10</c> back to a string.
/// </para>
/// </remarks>
internal ref struct YamlReader
{
	private static readonly SearchValues<char> BlockPlainStops = SearchValues.Create(":#\r\n");
	private static readonly SearchValues<char> FlowPlainStops = SearchValues.Create(":#\r\n,[]{}");
	private static readonly SearchValues<char> DoubleQuotedStops = SearchValues.Create("\"\\\r\n");
	private static readonly SearchValues<char> SingleQuotedStops = SearchValues.Create("'\r\n");
	private static readonly SearchValues<char> LineBreaks = SearchValues.Create("\r\n");

	private readonly List<MermaidDiagnostic> _diagnostics;
	private readonly int _maxDepth;
	private readonly int _firstLine;
	private readonly int _firstColumn;
	private readonly Checkpoint _checkpoint;
	private readonly YamlSpans? _spans;
	private readonly bool _plainText;
	private readonly YamlAnchors? _anchors;
	private readonly bool _documents;
	private readonly int _maxElements;
	private SourceCursor _cursor;
	private bool _failed;

	/// <summary>The place of the node read last, which a collection records for its entry when <see cref="_spans"/> is set.</summary>
	private YamlSpan _lastSpan;

	/// <summary>The anchors of the current document by name. A name's anchor has no node while the reader is inside it.</summary>
	private Dictionary<string, YamlAnchor>? _names;

	/// <summary>The anchor or alias of the node read last, which the collection that holds the node takes.</summary>
	private YamlMark? _lastMark;

	private int _document;

	/// <summary>The deepest collection entered since the anchor read last started, for <see cref="YamlAnchor.Height"/>.</summary>
	private int _deepest;

	/// <summary>The collection entries read, with those that aliases repeat, for <see cref="YamlAnchor.Size"/>.</summary>
	private long _nodes;

	/// <summary>The nodes that aliases repeat, which may not pass <see cref="ResourceLimits.MaxElements"/>.</summary>
	private long _repeated;

	private YamlReader(
		ReadOnlySpan<char> source,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits limits,
		int firstLine,
		int firstColumn,
		Checkpoint checkpoint,
		YamlSpans? spans,
		bool plainText,
		YamlAnchors? anchors,
		bool documents)
	{
		_cursor = new SourceCursor(source);
		_diagnostics = diagnostics;
		_maxDepth = limits.MaxRecursionDepth;
		_maxElements = limits.MaxElements;
		_firstLine = firstLine;
		_firstColumn = firstColumn;
		_checkpoint = checkpoint;
		_spans = spans;
		_plainText = plainText;
		_anchors = anchors;
		_documents = documents;
	}

	/// <summary>
	/// Reads one YAML document. An empty document is <see cref="MermaidValue.Null"/>. On an error the result is
	/// <c>null</c> and <paramref name="diagnostics"/> holds the error. <paramref name="firstLine"/> and
	/// <paramref name="firstColumn"/> are the position of <paramref name="source"/> in the diagram, for the diagnostics.
	/// <paramref name="checkpoint"/> is checked before each entry of a collection. <paramref name="spans"/>, when given,
	/// gets the place of every node. With <paramref name="plainText"/>, a plain scalar is its text, so <c>1.50</c>,
	/// <c>true</c>, <c>null</c> and <c>~</c> are strings, and only a missing value is <see cref="MermaidValue.Null"/>.
	/// <paramref name="anchors"/>, when given, lets the document hold anchors and aliases and gets them.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">
	/// The collections nest deeper than <see cref="ResourceLimits.MaxRecursionDepth"/>, counted through aliases, or the
	/// aliases repeat more nodes than <see cref="ResourceLimits.MaxElements"/>.
	/// </exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static MermaidValue? Read(
		ReadOnlySpan<char> source,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits? limits = null,
		int firstLine = 1,
		int firstColumn = 1,
		Checkpoint checkpoint = default,
		YamlSpans? spans = null,
		bool plainText = false,
		YamlAnchors? anchors = null)
	{
		var reader = new YamlReader(source, diagnostics, limits ?? ResourceLimits.Default, firstLine, firstColumn, checkpoint, spans, plainText, anchors, documents: false);
		return reader.ReadDocument();
	}

	/// <summary>
	/// Reads a stream of YAML documents, which <c>---</c> starts and <c>...</c> ends, as <see cref="Read"/> reads one.
	/// The first document needs no <c>---</c>. An empty stream has no documents, and a <c>---</c> with nothing after it
	/// is a document of <see cref="MermaidValue.Null"/>. An anchor names a node only in its own document.
	/// <paramref name="spans"/>, when given, gets the place of each document's root in <see cref="YamlSpans.Documents"/>.
	/// </summary>
	/// <exception cref="MermaidResourceLimitException">As <see cref="Read"/>, with the aliases of every document counted together.</exception>
	/// <exception cref="OperationCanceledException">The checkpoint's token is cancelled.</exception>
	public static List<MermaidValue>? ReadDocuments(
		ReadOnlySpan<char> source,
		List<MermaidDiagnostic> diagnostics,
		ResourceLimits? limits = null,
		int firstLine = 1,
		int firstColumn = 1,
		Checkpoint checkpoint = default,
		YamlSpans? spans = null,
		bool plainText = false,
		YamlAnchors? anchors = null)
	{
		var reader = new YamlReader(source, diagnostics, limits ?? ResourceLimits.Default, firstLine, firstColumn, checkpoint, spans, plainText, anchors, documents: true);
		return reader.ReadStream();
	}

	private readonly char Current => _cursor.Current;

	private readonly int Indent => _cursor.Column - 1;

	private MermaidValue? ReadDocument()
	{
		StartDocument();

		// js-yaml refuses a tab in the indentation only before the entry of a block mapping or sequence, so a document
		// that is a scalar or a flow collection may have one.
		if (!SkipBlankLines(allowTab: true))
		{
			return _failed ? null : MermaidValue.Null;
		}

		var value = ParseBareDocument();
		if (!_failed && !_cursor.IsAtEnd)
		{
			FailUnexpected("Unexpected content after the document.");
		}

		if (_spans is not null)
		{
			_spans.Root = _lastSpan;
		}

		return _failed ? null : value;
	}

	private List<MermaidValue>? ReadStream()
	{
		var documents = new List<MermaidValue>();
		while (SkipBlankLines(allowTab: true))
		{
			CheckEntry();
			MermaidValue? value;
			if (IsDocumentMarker() && Current == '.')
			{
				// An end marker with no document before it.
				_cursor.Advance(3);
				if (!FinishLine())
				{
					return null;
				}

				continue;
			}

			StartDocument();
			if (IsDocumentMarker())
			{
				_cursor.Advance(3);
				value = ParseExplicitDocument();
			}
			else
			{
				value = ParseBareDocument();
			}

			if (value is null)
			{
				return null;
			}

			documents.Add(value);
			_spans?.AddDocument(_lastSpan);
			if (_cursor.IsAtEnd)
			{
				break;
			}

			if (!IsDocumentMarker())
			{
				FailUnexpected("Unexpected content after the document.");
				return null;
			}

			if (Current == '.')
			{
				_cursor.Advance(3);
				if (!FinishLine())
				{
					return null;
				}
			}
		}

		return _failed ? null : documents;
	}

	/// <summary>Starts a document: its anchors are its own, and the node read before it is not in a collection.</summary>
	private void StartDocument()
	{
		if (_documents && _spans is not null)
		{
			_lastSpan = Here(0);
		}

		if (_anchors is null)
		{
			return;
		}

		if (_names is null)
		{
			_names = [];
		}
		else
		{
			_names.Clear();
			_document++;
		}

		_lastMark = null;
	}

	/// <summary>A document without a <c>---</c>, whose root is at the cursor.</summary>
	private MermaidValue? ParseBareDocument()
	{
		if (Current == '%' && _cursor.Column == 1)
		{
			return Fail("YAML directives are not supported.", RestOfLine());
		}

		if (IndentHoldsATab() && (IsSequenceEntry() || IsMappingEntry()))
		{
			return Fail("Tabs cannot be used for indentation.");
		}

		var value = ParseBlockNode(-1, 0);
		_lastMark = null;
		return value;
	}

	/// <summary>A document after its <c>---</c>. Its root is a scalar or a flow collection on the marker's line, or on the lines below.</summary>
	private MermaidValue? ParseExplicitDocument()
	{
		_cursor.SkipWhitespace();
		MermaidValue? value;
		if (_cursor.IsAtEnd || Current is '\r' or '\n' or '#')
		{
			_lastSpan = Here(0);
			if (!FinishLine())
			{
				return null;
			}

			if (!SkipBlankLines(allowTab: true))
			{
				return _failed ? null : MermaidValue.Null;
			}

			return IsDocumentMarker() ? MermaidValue.Null : ParseBareDocument();
		}

		if (_anchors is not null && Current == '&')
		{
			value = ParseAnchoredBlock(-1, sameIndentSequence: false, 0);
		}
		else if (_anchors is not null && Current == '*')
		{
			value = ParseBlockAlias(0);
		}
		else if (IsSequenceEntry() || IsMappingEntry())
		{
			return Fail("A block collection cannot start on the line of '---'.", IsSequenceEntry() ? 1 : RestOfLine());
		}
		else
		{
			value = ParseScalarLine(-1, 0);
		}

		_lastMark = null;
		return value;
	}

	/// <summary>A node whose first character is at the cursor, at the start of its line's content.</summary>
	private MermaidValue? ParseBlockNode(int parentIndent, int depth)
	{
		if (IsDocumentMarker())
		{
			if (_documents)
			{
				_lastSpan = Here(0);
				return MermaidValue.Null;
			}

			return Fail("Document markers are not supported.", 3);
		}

		if (_anchors is not null && Current == '&')
		{
			return ParseAnchoredBlock(parentIndent, sameIndentSequence: false, depth);
		}

		if (_anchors is not null && Current == '*')
		{
			return ParseBlockAlias(depth);
		}

		if (IsSequenceEntry())
		{
			return ParseBlockSequence(depth);
		}

		if (IsMappingEntry())
		{
			return ParseBlockMapping(depth);
		}

		return ParseScalarLine(parentIndent, depth);
	}

	private MermaidValue? ParseBlockSequence(int depth)
	{
		Enter(depth + 1);
		var indent = Indent;
		var start = Here(1);
		var items = new List<MermaidValue>();
		var spans = _spans is null ? null : new List<YamlSpan>();
		List<YamlMark>? marks = null;
		while (true)
		{
			CheckEntry();
			_cursor.Advance(1);
			var item = ParseEntryValue(indent, sameIndentSequence: false, compact: true, depth + 1);
			if (item is null)
			{
				return null;
			}

			marks = Keep(marks, items.Count);
			items.Add(item);
			spans?.Add(_lastSpan);
			if (_cursor.IsAtEnd || Indent < indent)
			{
				break;
			}

			if (Indent > indent)
			{
				return Fail("Bad indentation of a sequence entry.");
			}

			if (!IsSequenceEntry())
			{
				break;
			}
		}

		return Recorded(MermaidValue.FromItems(items), spans, marks, start);
	}

	private MermaidValue? ParseBlockMapping(int depth)
	{
		Enter(depth + 1);
		var indent = Indent;
		var start = Here(1);
		var entries = new OrderedDictionary<string, MermaidValue>();
		var spans = _spans is null ? null : new List<YamlSpan>();
		List<YamlMark>? marks = null;
		while (true)
		{
			CheckEntry();
			var (line, column) = Position();
			var keyStart = _cursor.Position;
			var key = ReadMappingKey();
			if (key is null)
			{
				return null;
			}

			var keyLength = KeyLength(keyStart);
			var keySpan = KeySpan(line, column, keyStart);
			var value = ParseEntryValue(indent, sameIndentSequence: true, compact: false, depth + 1);
			if (value is null)
			{
				return null;
			}

			marks = Keep(marks, entries.Count);
			if (!entries.TryAdd(key, value))
			{
				return FailAt(line, column, $"Duplicate mapping key '{key}'.", keyLength);
			}

			spans?.Add(keySpan);
			spans?.Add(_lastSpan);

			if (_cursor.IsAtEnd || Indent < indent || (_documents && IsDocumentMarker()))
			{
				break;
			}

			if (Indent > indent)
			{
				return Fail("Bad indentation of a mapping entry.");
			}

			if (!IsMappingEntry())
			{
				return _anchors is not null && Current is '&' or '*' ? FailKeyMark() : FailUnexpected("Expected a mapping entry.");
			}
		}

		return Recorded(MermaidValue.FromEntries(entries), spans, marks, start);
	}

	/// <summary>
	/// The value after a mapping key's <c>:</c> or a sequence entry's <c>-</c>. It is on the same line, on the lines
	/// below indented more than the parent, or missing, which is null.
	/// </summary>
	private MermaidValue? ParseEntryValue(int parentIndent, bool sameIndentSequence, bool compact, int depth)
	{
		_cursor.SkipWhitespace();
		if (_anchors is not null && Current == '&')
		{
			return ParseAnchoredBlock(parentIndent, sameIndentSequence, depth);
		}

		if (_anchors is not null && Current == '*')
		{
			return ParseBlockAlias(depth);
		}

		if (_cursor.IsAtEnd || Current is '\r' or '\n' or '#')
		{
			_lastSpan = Here(0);
			if (!FinishLine())
			{
				return null;
			}

			if (!SkipBlankLines())
			{
				return _failed ? null : MermaidValue.Null;
			}

			if (Indent > parentIndent || (sameIndentSequence && Indent == parentIndent && IsSequenceEntry()))
			{
				return ParseBlockNode(parentIndent, depth);
			}

			return MermaidValue.Null;
		}

		if (IsSequenceEntry())
		{
			return compact ? ParseBlockSequence(depth) : Fail("A block sequence cannot start on the line of its key.", 1);
		}

		if (compact && IsMappingEntry())
		{
			return ParseBlockMapping(depth);
		}

		return ParseScalarLine(parentIndent, depth);
	}

	/// <summary>
	/// An anchor in a block and its node, which is on the anchor's line, or on the lines below as the value of an entry
	/// is.
	/// </summary>
	private MermaidValue? ParseAnchoredBlock(int parentIndent, bool sameIndentSequence, int depth)
	{
		var anchor = ReadAnchor();
		if (anchor is null)
		{
			return null;
		}

		_cursor.SkipWhitespace();
		if (FailMarkAfterAnchor())
		{
			return null;
		}

		var below = _cursor.IsAtEnd || Current is '\r' or '\n' or '#';
		if (!below && IsSequenceEntry())
		{
			return Fail("A block sequence cannot start on the line of its anchor.", 1);
		}

		if (!below && IsMappingEntry())
		{
			return FailAt(anchor.Span.Line, anchor.Span.Column, "Anchors on mapping keys are not supported.", anchor.Span.Length);
		}

		var (nodes, deepest) = Open(anchor, depth);
		var value = below
			? ParseEntryValue(parentIndent, sameIndentSequence, compact: false, depth)
			: ParseScalarLine(parentIndent, depth);
		if (value is null)
		{
			return null;
		}

		if (_lastMark is not null)
		{
			// The node below has an anchor or is an alias of its own.
			return FailAt(
				_lastMark.Span.Line,
				_lastMark.Span.Column,
				_lastMark is YamlAlias ? "An alias cannot have an anchor." : "A node cannot have two anchors.",
				_lastMark.Span.Length);
		}

		return Close(anchor, value, nodes, deepest, depth);
	}

	/// <summary>An anchor in a flow collection, or in a block before a flow collection or a quoted scalar, and its node.</summary>
	private MermaidValue? ParseAnchoredInline(int depth, bool flow)
	{
		var anchor = ReadAnchor();
		if (anchor is null)
		{
			return null;
		}

		if (flow)
		{
			SkipFlowSpace();
		}
		else
		{
			_cursor.SkipWhitespace();
		}

		if (FailMarkAfterAnchor())
		{
			return null;
		}

		var (nodes, deepest) = Open(anchor, depth);
		MermaidValue? value = MermaidValue.Null;
		if (!_cursor.IsAtEnd && Current is not (',' or ']' or '}' or '\r' or '\n' or '#'))
		{
			value = ParseInlineNode(depth, flow);
			if (value is null)
			{
				return null;
			}
		}

		return Close(anchor, value, nodes, deepest, depth);
	}

	/// <summary>Fails on an anchor or an alias that follows an anchor.</summary>
	private bool FailMarkAfterAnchor()
	{
		switch (Current)
		{
			case '&':
				Fail("A node cannot have two anchors.", NameLength());
				return true;
			case '*':
				Fail("An alias cannot have an anchor.", NameLength());
				return true;
			default:
				return false;
		}
	}

	/// <summary>Reads the <c>&amp;name</c> at the cursor.</summary>
	private YamlAnchor? ReadAnchor()
	{
		var (line, column) = Position();
		var length = NameLength();
		if (length == 1)
		{
			Fail("An anchor needs a name.", 1);
			return null;
		}

		var anchor = new YamlAnchor(_cursor.Remaining[1..length].ToString(), _document, new YamlSpan(line, column, length));
		_cursor.Advance(length);
		_anchors!.Add(anchor);
		return anchor;
	}

	/// <summary>
	/// Makes <paramref name="anchor"/> the anchor of its name while its node is read, and starts counting the node's
	/// size and height. Returns what <see cref="Close"/> needs to restore.
	/// </summary>
	private (long Nodes, int Deepest) Open(YamlAnchor anchor, int depth)
	{
		_names![anchor.Name] = anchor;
		var saved = (_nodes, _deepest);
		_deepest = depth;
		return saved;
	}

	/// <summary>Gives <paramref name="anchor"/> its node, which aliases after it now name, and leaves it for the collection that holds it.</summary>
	private MermaidValue Close(YamlAnchor anchor, MermaidValue value, long nodes, int deepest, int depth)
	{
		anchor.Node = value;
		anchor.Size = _nodes - nodes + 1;
		anchor.Height = _deepest - depth;
		_deepest = Math.Max(deepest, _deepest);
		_names![anchor.Name] = anchor;
		_lastMark = anchor;
		return value;
	}

	/// <summary>An alias in a block, which ends its line.</summary>
	private MermaidValue? ParseBlockAlias(int depth)
	{
		var alias = ReadAlias(depth);
		if (alias is null)
		{
			return null;
		}

		_cursor.SkipWhitespace();
		if (Current == ':' && IsSpaceOrEnd(_cursor.Peek(1)))
		{
			return FailAt(alias.Span.Line, alias.Span.Column, "Aliases as mapping keys are not supported.", alias.Span.Length);
		}

		if (!FinishLine())
		{
			return null;
		}

		return SkipBlankLines() || !_failed ? alias.Anchor.Node : null;
	}

	/// <summary>
	/// Reads the <c>*name</c> at the cursor, at <paramref name="depth"/>. Its anchor must come before it, and its node
	/// must be complete. The nodes it repeats count toward <see cref="ResourceLimits.MaxElements"/>, and its node's
	/// collections toward <see cref="ResourceLimits.MaxRecursionDepth"/> from where the alias is.
	/// </summary>
	private YamlAlias? ReadAlias(int depth)
	{
		var (line, column) = Position();
		var length = NameLength();
		var span = Here(length);
		if (length == 1)
		{
			Fail("An alias needs a name.", 1);
			return null;
		}

		var name = _cursor.Remaining[1..length].ToString();
		if (!_names!.TryGetValue(name, out var anchor))
		{
			Fail($"No anchor '&{name}' comes before the alias '*{name}'.", length);
			return null;
		}

		if (anchor.Node is null)
		{
			Fail($"The alias '*{name}' is inside the node of its own anchor '&{name}'.", length);
			return null;
		}

		if (anchor.Height > 0)
		{
			Enter(depth + anchor.Height);
		}

		_repeated += anchor.Size;
		_nodes += anchor.Size - 1;
		if (_repeated > _maxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _repeated, _maxElements, line, column);
		}

		_cursor.Advance(length);
		var alias = new YamlAlias(anchor, new YamlSpan(line, column, length));
		_anchors!.Add(alias);
		_lastSpan = span;
		_lastMark = alias;
		return alias;
	}

	/// <summary>Counts an entry of a collection, and gives it the anchor or alias of the node read last. Returns the collection's marks.</summary>
	private List<YamlMark>? Keep(List<YamlMark>? marks, int index)
	{
		_nodes++;
		if (_lastMark is null)
		{
			return marks;
		}

		_lastMark.Index = index;
		marks ??= [];
		marks.Add(_lastMark);
		_lastMark = null;
		return marks;
	}

	/// <summary>Fails on the anchor or alias at the cursor, where a mapping key is.</summary>
	private MermaidValue? FailKeyMark() =>
		Fail(Current == '&' ? "Anchors on mapping keys are not supported." : "Aliases as mapping keys are not supported.", NameLength());

	/// <summary>A block scalar, or a scalar or flow collection followed by the end of its line.</summary>
	private MermaidValue? ParseScalarLine(int parentIndent, int depth)
	{
		if (Current is '|' or '>')
		{
			return ParseBlockScalar(parentIndent);
		}

		if (IsPlainStart(_cursor.Remaining, flow: false))
		{
			return ParsePlainLines(parentIndent);
		}

		var value = ParseInlineValue(depth, flow: false);
		if (value is null || !FinishLine())
		{
			return null;
		}

		return SkipBlankLines() || !_failed ? value : null;
	}

	/// <summary>
	/// A plain scalar in a block, which continues on the lines below that are indented more than its parent. The lines
	/// are folded as YAML folds them: a line break becomes a space, and each empty line between two lines becomes a line
	/// break. A comment ends the scalar.
	/// </summary>
	private MermaidValue? ParsePlainLines(int parentIndent)
	{
		var start = Here(0);
		var first = ReadPlainLine();
		var span = start with { Length = first.Length };
		StringBuilder? folded = null;
		while (true)
		{
			_cursor.SkipWhitespace();
			var comment = Current == '#';
			if (!FinishLine())
			{
				return null;
			}

			var nextLine = _cursor.Line;
			if (!SkipBlankLines() || comment || Indent <= parentIndent || IsMappingEntry() || IsDocumentMarker())
			{
				_lastSpan = span;
				return _failed ? null : Plain(folded is null ? first : folded.ToString());
			}

			folded ??= new StringBuilder().Append(first);
			var emptyLines = _cursor.Line - nextLine;
			if (emptyLines == 0)
			{
				folded.Append(' ');
			}
			else
			{
				folded.Append('\n', emptyLines);
			}

			folded.Append(ReadPlainLine());
		}
	}

	private ReadOnlySpan<char> ReadPlainLine()
	{
		var text = _cursor.Remaining[..PlainLength(_cursor.Remaining, flow: false)].TrimEnd(" \t");
		_cursor.Advance(text.Length);
		return text;
	}

	private MermaidValue? ParseInlineValue(int depth, bool flow)
	{
		if (_spans is null)
		{
			return ParseInlineNode(depth, flow);
		}

		var start = Here(0);
		var startLine = _cursor.Line;
		var startOffset = _cursor.Position;
		var value = ParseInlineNode(depth, flow);
		_lastSpan = start with { Length = _cursor.Line == startLine ? _cursor.Position - startOffset : 1 };
		return value;
	}

	private MermaidValue? ParseInlineNode(int depth, bool flow)
	{
		var c = Current;
		switch (c)
		{
			case '[':
			case '{':
				return ParseFlowCollection(depth);
			case '"':
				return ReadDoubleQuoted();
			case '\'':
				return ReadSingleQuoted();
			case '&' when _anchors is not null:
				return ParseAnchoredInline(depth, flow);
			case '*' when _anchors is not null:
				return ReadAlias(depth)?.Anchor.Node;
			case '&':
				return Fail("Anchors are not supported.", NameLength());
			case '*' when _cursor.Remaining.StartsWith("*]", StringComparison.Ordinal):
				// A state diagram's [*] starts a flow sequence of an alias.
				return Fail("Aliases are not supported. A value that starts with [*], such as a state diagram's route, is quoted: write \"[*] -> Idle\".", NameLength());
			case '*':
				return Fail("Aliases are not supported.", NameLength());
			case '!':
				return Fail("Tags are not supported.", NameLength());
			case '?' when IsSpaceOrEnd(_cursor.Peek(1)):
				return Fail("Complex mapping keys are not supported.", 1);
		}

		if (!IsPlainStart(_cursor.Remaining, flow))
		{
			return Fail($"A plain scalar cannot start with '{c}'.", char.IsHighSurrogate(c) && char.IsLowSurrogate(_cursor.Peek(1)) ? 2 : 1);
		}

		var length = PlainLength(_cursor.Remaining, flow);
		var text = _cursor.Remaining[..length].TrimEnd(" \t");
		var value = Plain(text);
		_cursor.Advance(text.Length);
		return value;
	}

	private MermaidValue? ParseFlowCollection(int depth)
	{
		Enter(depth + 1);
		var (line, column) = Position();
		var mapping = Current == '{';
		var close = mapping ? '}' : ']';
		var items = mapping ? null : new List<MermaidValue>();
		var entries = mapping ? new OrderedDictionary<string, MermaidValue>() : null;
		var spans = _spans is null ? null : new List<YamlSpan>();
		List<YamlMark>? marks = null;
		_cursor.Advance(1);
		while (true)
		{
			CheckEntry();
			SkipFlowSpace();
			if (_cursor.IsAtEnd)
			{
				return FailAt(line, column, $"The flow collection has no closing '{close}'.", 1);
			}

			if (Current == close)
			{
				_cursor.Advance(1);
				break;
			}

			var plain = IsPlainStart(_cursor.Remaining, flow: true);
			if (entries is not null)
			{
				var (keyLine, keyColumn) = Position();
				var keyStart = _cursor.Position;
				var key = ReadFlowKey();
				if (key is null)
				{
					return null;
				}

				var keyLength = KeyLength(keyStart);
				var keySpan = KeySpan(keyLine, keyColumn, keyStart);
				SkipFlowSpace();
				var value = MermaidValue.Null;
				var valueSpan = Here(0);
				plain = false;
				if (Current == ':')
				{
					_cursor.Advance(1);
					SkipFlowSpace();
					if (Current != ',' && Current != close && !_cursor.IsAtEnd)
					{
						plain = IsPlainStart(_cursor.Remaining, flow: true);
						var parsed = ParseInlineValue(depth + 1, flow: true);
						if (parsed is null)
						{
							return null;
						}

						value = parsed;
						valueSpan = _lastSpan;
					}
				}

				marks = Keep(marks, entries.Count);
				if (!entries.TryAdd(key, value))
				{
					return FailAt(keyLine, keyColumn, $"Duplicate mapping key '{key}'.", keyLength);
				}

				spans?.Add(keySpan);
				spans?.Add(valueSpan);
			}
			else
			{
				var itemStart = _cursor.Position;
				var value = ParseInlineValue(depth + 1, flow: true);
				if (value is null)
				{
					return null;
				}

				var itemSpan = _lastSpan;
				var itemMark = _lastMark;
				_lastMark = null;
				var itemEnd = _cursor.Position;
				while (Current is ' ' or '\t')
				{
					_cursor.Advance(1);
				}

				if (Current == ':' && (_cursor.Peek(1) is ',' or ']' or '}' || IsSpaceOrEnd(_cursor.Peek(1))))
				{
					// A single-pair mapping, as js-yaml reads [a: b]: the item is its key.
					if (value.Kind is MermaidValueKind.Sequence or MermaidValueKind.Mapping)
					{
						return Fail("Complex mapping keys are not supported.");
					}

					if (itemMark is not null)
					{
						return FailAt(
							itemMark.Span.Line,
							itemMark.Span.Column,
							itemMark is YamlAlias ? "Aliases as mapping keys are not supported." : "Anchors on mapping keys are not supported.",
							itemMark.Span.Length);
					}

					var key = plain ? _cursor.Source[itemStart..itemEnd].ToString() : value.String;
					_cursor.Advance(1);
					SkipFlowSpace();
					var pairValue = MermaidValue.Null;
					var pairSpan = Here(0);
					plain = false;
					if (Current != ',' && Current != close && !_cursor.IsAtEnd)
					{
						plain = IsPlainStart(_cursor.Remaining, flow: true);
						var parsed = ParseInlineValue(depth + 1, flow: true);
						if (parsed is null)
						{
							return null;
						}

						pairValue = parsed;
						pairSpan = _lastSpan;
					}

					var pair = new OrderedDictionary<string, MermaidValue> { [key] = pairValue };
					value = MermaidValue.FromEntries(pair);
					_spans?.Add(value, [itemSpan, pairSpan]);
					var pairMarks = Keep(null, 0);
					if (pairMarks is not null)
					{
						_anchors!.Add(value, pairMarks);
					}
				}

				_lastMark = itemMark;
				marks = Keep(marks, items!.Count);
				items.Add(value);
				spans?.Add(itemSpan);
			}

			var lineBefore = _cursor.Line;
			SkipFlowSpace();
			if (Current == ',')
			{
				_cursor.Advance(1);
				continue;
			}

			if (Current == close || _cursor.IsAtEnd)
			{
				continue;
			}

			if (plain && _cursor.Line > lineBefore)
			{
				return Fail(
					"Plain scalars that continue on the next line are not supported.",
					_cursor.Remaining[..PlainLength(_cursor.Remaining, flow: true)].TrimEnd(" \t").Length);
			}

			return Fail($"Expected ',' or '{close}'.", 1);
		}

		var collection = entries is not null ? MermaidValue.FromEntries(entries) : MermaidValue.FromItems(items!);
		if (spans is not null)
		{
			_spans!.Add(collection, spans);
		}

		if (marks is not null)
		{
			_anchors!.Add(collection, marks);
		}

		return collection;
	}

	private string? ReadFlowKey()
	{
		switch (Current)
		{
			case '"':
				var doubleQuoted = ReadDoubleQuoted();
				return doubleQuoted?.String;
			case '\'':
				var singleQuoted = ReadSingleQuoted();
				return singleQuoted?.String;
			case '[':
			case '{':
			case '?' when IsSpaceOrEnd(_cursor.Peek(1)):
				Fail("Complex mapping keys are not supported.", 1);
				return null;
			case ':' when !IsPlainStart(_cursor.Remaining, flow: true):
				// js-yaml reads a missing key as null, which JavaScript converts to the key "null".
				return "null";
			case '&' or '*' when _anchors is not null:
				FailKeyMark();
				return null;
		}

		if (!IsPlainStart(_cursor.Remaining, flow: true))
		{
			ParseInlineValue(0, flow: true);
			return null;
		}

		var text = _cursor.Remaining[..PlainLength(_cursor.Remaining, flow: true)].TrimEnd(" \t");
		_cursor.Advance(text.Length);
		return text.ToString();
	}

	/// <summary>Reads a block mapping key and its <c>:</c>. The caller has checked <see cref="IsMappingEntry"/>.</summary>
	private string? ReadMappingKey()
	{
		string key;
		switch (Current)
		{
			case '"':
				var doubleQuoted = ReadDoubleQuoted();
				if (doubleQuoted is null)
				{
					return null;
				}

				key = doubleQuoted.String;
				break;
			case '\'':
				var singleQuoted = ReadSingleQuoted();
				if (singleQuoted is null)
				{
					return null;
				}

				key = singleQuoted.String;
				break;
			default:
				var length = PlainLength(_cursor.Remaining, flow: false);
				key = _cursor.Remaining[..length].TrimEnd(" \t").ToString();
				_cursor.Advance(length);
				break;
		}

		_cursor.SkipWhitespace();
		_cursor.Advance(1);
		return key;
	}

	private MermaidValue? ReadDoubleQuoted() => ReadQuoted(doubleQuoted: true);

	private MermaidValue? ReadSingleQuoted() => ReadQuoted(doubleQuoted: false);

	private MermaidValue? ReadQuoted(bool doubleQuoted)
	{
		var rest = _cursor.Remaining[1..];
		var length = doubleQuoted
			? DoubleQuotedLength(rest, multiline: true, out var escaped)
			: SingleQuotedLength(rest, multiline: true, out escaped);
		if (length < 0)
		{
			return Fail("The quoted scalar has no closing quote.", RestOfLine());
		}

		var text = rest[..length];
		string value;
		if (escaped || text.ContainsAny('\r', '\n'))
		{
			var decoded = Decode(text, doubleQuoted);
			if (decoded is null)
			{
				return null;
			}

			value = decoded;
		}
		else
		{
			value = text.ToString();
		}

		_cursor.Advance(length + 2);
		return MermaidValue.FromString(value);
	}

	/// <summary>
	/// The value of a quoted scalar's text. Escapes are decoded in a double-quoted scalar and <c>''</c> in a
	/// single-quoted one. A line break and the spaces around it fold to a space, or to a line break for each empty line
	/// that follows it. An escaped line break is removed with the spaces after it.
	/// </summary>
	private string? Decode(ReadOnlySpan<char> text, bool doubleQuoted)
	{
		var builder = new StringBuilder(text.Length);

		// The length without the spaces and tabs that end the current line, which a line break removes.
		var kept = 0;
		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (c is '\r' or '\n')
			{
				builder.Length = kept;
				var breaks = 0;
				for (; i < text.Length && text[i] is ' ' or '\t' or '\r' or '\n'; i++)
				{
					if (text[i] == '\n' || (text[i] == '\r' && (i + 1 >= text.Length || text[i + 1] != '\n')))
					{
						breaks++;
					}
				}

				i--;
				if (breaks == 1)
				{
					builder.Append(' ');
				}
				else
				{
					builder.Append('\n', breaks - 1);
				}

				kept = builder.Length;
				continue;
			}

			if (!doubleQuoted || c != '\\')
			{
				builder.Append(c);
				if (!doubleQuoted && c == '\'')
				{
					i++;
				}

				if (c is not (' ' or '\t'))
				{
					kept = builder.Length;
				}

				continue;
			}

			var escape = text[++i];
			if (escape is '\r' or '\n')
			{
				if (escape == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
				{
					i++;
				}

				while (i + 1 < text.Length && text[i + 1] is ' ' or '\t')
				{
					i++;
				}

				kept = builder.Length;
				continue;
			}

			var simple = escape switch
			{
				'0' => '\0',
				'a' => '\a',
				'b' => '\b',
				't' or '\t' => '\t',
				'n' => '\n',
				'v' => '\v',
				'f' => '\f',
				'r' => '\r',
				'e' => (char)0x1B,
				' ' or '"' or '/' or '\\' => escape,
				'N' => (char)0x85,
				'_' => (char)0xA0,
				'L' => (char)0x2028,
				'P' => (char)0x2029,
				_ => (char)0xFFFF,
			};
			if (simple != (char)0xFFFF)
			{
				builder.Append(simple);
				kept = builder.Length;
				continue;
			}

			switch (escape)
			{
				case 'x' or 'u' or 'U':
					var digits = escape == 'x' ? 2 : escape == 'u' ? 4 : 8;
					if (i + digits >= text.Length
						|| !int.TryParse(text.Slice(i + 1, digits), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out var code)
						|| !Rune.IsValid(code))
					{
						Fail($"The escape sequence '\\{escape}' needs {digits} hexadecimal digits of a valid character.", OnLine(text.Length + 2));
						return null;
					}

					builder.Append(new Rune(code).ToString());
					kept = builder.Length;
					i += digits;
					break;
				default:
					Fail($"Unknown escape sequence '\\{escape}'.", OnLine(text.Length + 2));
					return null;
			}
		}

		return builder.ToString();
	}

	/// <summary>A <c>|</c> literal or <c>&gt;</c> folded block scalar, read by YAML's indentation and chomping rules.</summary>
	private MermaidValue? ParseBlockScalar(int parentIndent)
	{
		_lastSpan = Here(1);
		var literal = Current == '|';
		_cursor.Advance(1);
		var chomping = 0;
		for (var i = 0; i < 2; i++)
		{
			var c = Current;
			if (c is '-' or '+' && chomping == 0)
			{
				chomping = c == '-' ? -1 : 1;
				_cursor.Advance(1);
			}
			else if (char.IsAsciiDigit(c))
			{
				return Fail("Indentation indicators on block scalars are not supported.", 1);
			}
		}

		if (Current is not (' ' or '\t' or '\r' or '\n' or '#') && !_cursor.IsAtEnd)
		{
			return Fail($"Unexpected '{Current}' in a block scalar header.", 1);
		}

		if (!FinishLine())
		{
			return null;
		}

		var text = new StringBuilder();
		var contentIndent = -1;
		var emptyLines = 0;
		var hasContent = false;
		var previousMoreIndented = false;
		var leadingIndent = 0;
		while (!_cursor.IsAtEnd)
		{
			var rest = _cursor.Remaining;
			var lineEnd = rest.IndexOfAny(LineBreaks);
			if (lineEnd < 0)
			{
				lineEnd = rest.Length;
			}

			var spaces = rest[..lineEnd].IndexOfAnyExcept(' ');
			if (spaces < 0)
			{
				leadingIndent = Math.Max(leadingIndent, lineEnd);
				emptyLines++;
				_cursor.Advance(lineEnd);
				_cursor.SkipLineBreak();
				continue;
			}

			if (contentIndent < 0)
			{
				if (parentIndent < 0 && spaces == 0 && leadingIndent == 0)
				{
					return Fail("Missing indentation for block scalar.");
				}

				if (spaces <= parentIndent)
				{
					break;
				}

				contentIndent = spaces;
			}
			else if (spaces < contentIndent)
			{
				break;
			}

			var line = rest[contentIndent..lineEnd];
			var moreIndented = line[0] is ' ' or '\t';
			if (!hasContent)
			{
				text.Append('\n', emptyLines);
			}
			else if (literal || previousMoreIndented || moreIndented)
			{
				text.Append('\n', emptyLines + 1);
			}
			else if (emptyLines == 0)
			{
				text.Append(' ');
			}
			else
			{
				text.Append('\n', emptyLines);
			}

			text.Append(line);
			hasContent = true;
			previousMoreIndented = moreIndented;
			emptyLines = 0;
			_cursor.Advance(lineEnd);
			_cursor.SkipLineBreak();
		}

		// js-yaml reads the end of the document as a line of content.
		if (!hasContent && parentIndent < 0 && leadingIndent == 0)
		{
			return Fail("Missing indentation for block scalar.");
		}

		if (hasContent && chomping >= 0)
		{
			text.Append('\n');
		}

		if (chomping > 0)
		{
			text.Append('\n', emptyLines);
		}

		var value = MermaidValue.FromString(text.ToString());
		SkipBlankLines();
		return _failed ? null : value;
	}

	/// <summary>Moves past the rest of the line, which may hold a comment and nothing else.</summary>
	private bool FinishLine()
	{
		_cursor.SkipWhitespace();
		if (Current == '#' && IsAfterSpace())
		{
			_cursor.ReadToEndOfLine(TokenKind.Comment);
		}

		if (_cursor.IsAtEnd || _cursor.SkipLineBreak())
		{
			return true;
		}

		if (Current == ':')
		{
			Fail("A mapping value is not allowed here.", 1);
		}
		else
		{
			FailUnexpected("Unexpected content after the value.");
		}

		return false;
	}

	/// <summary>
	/// Skips blank lines and comment lines from the start of a line. It stops at the first character of the next line
	/// with content and returns <c>true</c>, or at the end and returns <c>false</c>. With <paramref name="allowTab"/>, a
	/// tab before the content is left for the caller to judge.
	/// </summary>
	private bool SkipBlankLines(bool allowTab = false)
	{
		while (!_cursor.IsAtEnd)
		{
			var lineStart = _cursor.Position;
			_cursor.SkipWhitespace();
			if (Current == '#')
			{
				_cursor.ReadToEndOfLine(TokenKind.Comment);
			}

			if (_cursor.SkipLineBreak())
			{
				continue;
			}

			if (_cursor.IsAtEnd)
			{
				return false;
			}

			if (!allowTab && _cursor.Source[lineStart.._cursor.Position].Contains('\t'))
			{
				Fail("Tabs cannot be used for indentation.");
				return false;
			}

			return true;
		}

		return false;
	}

	private readonly bool IndentHoldsATab()
	{
		var before = _cursor.Source[.._cursor.Position];
		var lineStart = before.LastIndexOfAny(LineBreaks) + 1;
		return before[lineStart..].Contains('\t');
	}

	/// <summary>Skips spaces, tabs, line breaks and comments inside a flow collection.</summary>
	private void SkipFlowSpace()
	{
		while (true)
		{
			_cursor.SkipWhitespaceAndLineBreaks();
			if (Current != '#' || !IsAfterSpace())
			{
				return;
			}

			_cursor.ReadToEndOfLine(TokenKind.Comment);
		}
	}

	private readonly bool IsAfterSpace()
	{
		var position = _cursor.Position;
		return position == 0 || _cursor.Source[position - 1] is ' ' or '\t' or '\r' or '\n';
	}

	private readonly bool IsSequenceEntry() => Current == '-' && IsSpaceOrEnd(_cursor.Peek(1));

	private readonly bool IsDocumentMarker()
	{
		var rest = _cursor.Remaining;
		return _cursor.Column == 1
			&& (rest.StartsWith("---", StringComparison.Ordinal) || rest.StartsWith("...", StringComparison.Ordinal))
			&& IsSpaceOrEnd(_cursor.Peek(3));
	}

	/// <summary>Whether the line at the cursor is a <c>key: value</c> entry with a plain or quoted key.</summary>
	private readonly bool IsMappingEntry()
	{
		var rest = _cursor.Remaining;
		if (rest.IsEmpty)
		{
			return false;
		}

		int end;
		switch (rest[0])
		{
			case '"':
				end = DoubleQuotedLength(rest[1..], multiline: false, out _);
				break;
			case '\'':
				end = SingleQuotedLength(rest[1..], multiline: false, out _);
				break;
			default:
				if (!IsPlainStart(rest, flow: false))
				{
					return false;
				}

				end = PlainLength(rest, flow: false);
				return end < rest.Length && rest[end] == ':';
		}

		if (end < 0)
		{
			return false;
		}

		var after = rest[(end + 2)..];
		var colon = after.IndexOfAnyExcept(" \t");
		return colon >= 0 && after[colon] == ':' && (colon + 1 == after.Length || IsSpaceOrEnd(after[colon + 1]));
	}

	private readonly (int Line, int Column) Position() =>
		(_cursor.Line + _firstLine - 1, _cursor.Line == 1 ? _cursor.Column + _firstColumn - 1 : _cursor.Column);

	/// <summary>The place at the cursor with <paramref name="length"/>, or the empty span when no spans are recorded.</summary>
	private readonly YamlSpan Here(int length)
	{
		if (_spans is null)
		{
			return default;
		}

		var (line, column) = Position();
		return new YamlSpan(line, column + _spans.ColumnShift, length);
	}

	/// <summary>The place of a key that starts at <paramref name="line"/> and <paramref name="column"/> and offset <paramref name="start"/>, without its <c>:</c>.</summary>
	private readonly YamlSpan KeySpan(int line, int column, int start) =>
		_spans is null ? default : new YamlSpan(line, column + _spans.ColumnShift, KeyText(start).Length);

	/// <summary>The length of the key that starts at offset <paramref name="start"/> and ends at the cursor, on its first line.</summary>
	private readonly int KeyLength(int start)
	{
		var text = KeyText(start);
		var lineEnd = text.IndexOfAny(LineBreaks);
		return lineEnd < 0 ? text.Length : lineEnd;
	}

	/// <summary>The text of the key that starts at offset <paramref name="start"/> and ends at the cursor, without its <c>:</c> and the spaces before it.</summary>
	private readonly ReadOnlySpan<char> KeyText(int start)
	{
		var text = _cursor.Source[start.._cursor.Position];
		if (text.Length > 0 && text[^1] == ':')
		{
			text = text[..^1];
		}

		return text.TrimEnd(" \t");
	}

	/// <summary>The length of the rest of the cursor's line, without the spaces and tabs that end it.</summary>
	private readonly int RestOfLine() => _cursor.Remaining[..OnLine(int.MaxValue)].TrimEnd(" \t").Length;

	/// <summary><paramref name="length"/>, or the length of the rest of the cursor's line when that is shorter.</summary>
	private readonly int OnLine(int length)
	{
		var rest = _cursor.Remaining;
		var lineEnd = rest.IndexOfAny(LineBreaks);
		return Math.Min(length, lineEnd < 0 ? rest.Length : lineEnd);
	}

	/// <summary>The length of the anchor, alias or tag at the cursor, which ends at a space or a flow indicator.</summary>
	private readonly int NameLength()
	{
		var rest = _cursor.Remaining;
		var length = 1;
		while (length < rest.Length && !IsSpaceOrEnd(rest[length]) && !IsFlowIndicator(rest[length]))
		{
			length++;
		}

		return length;
	}

	/// <summary>
	/// Keeps the places, anchors and aliases of <paramref name="collection"/>'s entries, and makes <paramref name="start"/>
	/// the place read last.
	/// </summary>
	private MermaidValue Recorded(MermaidValue collection, List<YamlSpan>? spans, List<YamlMark>? marks, YamlSpan start)
	{
		if (spans is not null)
		{
			_spans!.Add(collection, spans);
		}

		if (marks is not null)
		{
			_anchors!.Add(collection, marks);
		}

		_lastSpan = start;
		return collection;
	}

	private readonly void CheckEntry()
	{
		var (line, column) = Position();
		_checkpoint.Check(line, column);
	}

	private void Enter(int depth)
	{
		if (depth > _maxDepth)
		{
			var (line, column) = Position();
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxRecursionDepth), depth, _maxDepth, line, column);
		}

		_deepest = Math.Max(_deepest, depth);
	}

	/// <summary>Fails on the rest of the line, or on the document marker that starts it.</summary>
	private MermaidValue? FailUnexpected(string message) =>
		IsDocumentMarker() ? Fail("Document markers are not supported.", 3) : Fail(message, RestOfLine());

	/// <summary>Fails at the cursor on <paramref name="length"/> characters, or on its point when 0.</summary>
	private MermaidValue? Fail(string message, int length = 0)
	{
		var (line, column) = Position();
		return FailAt(line, column, message, length);
	}

	/// <summary>Records the first error and moves to the end, so every caller unwinds.</summary>
	private MermaidValue? FailAt(int line, int column, string message, int length = 0)
	{
		if (!_failed)
		{
			_failed = true;
			_diagnostics.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column) { Length = length });
		}

		_cursor.Advance(_cursor.Source.Length - _cursor.Position);
		return null;
	}

	private static bool IsSpaceOrEnd(char c) => c is ' ' or '\t' or '\r' or '\n' or '\0';

	private static bool IsFlowIndicator(char c) => c is ',' or '[' or ']' or '{' or '}';

	/// <summary>Whether a plain scalar can start at <paramref name="rest"/>, by js-yaml's rules.</summary>
	private static bool IsPlainStart(ReadOnlySpan<char> rest, bool flow)
	{
		if (rest.IsEmpty)
		{
			return false;
		}

		switch (rest[0])
		{
			case ' ' or '\t' or '\r' or '\n':
			case ',' or '[' or ']' or '{' or '}':
			case '#' or '&' or '*' or '!' or '|' or '>' or '\'' or '"' or '%' or '@' or '`':
				return false;
			case '-' or '?' or ':':
				var next = rest.Length > 1 ? rest[1] : '\0';
				return !IsSpaceOrEnd(next) && !(flow && IsFlowIndicator(next));
			default:
				return true;
		}
	}

	/// <summary>
	/// The length of the plain scalar at the start of <paramref name="rest"/>, with any trailing spaces. It stops at a line
	/// break, at <c>: </c>, at <c> #</c> and, in a flow collection, at a flow indicator.
	/// </summary>
	private static int PlainLength(ReadOnlySpan<char> rest, bool flow)
	{
		var stops = flow ? FlowPlainStops : BlockPlainStops;
		var offset = 0;
		while (true)
		{
			var found = rest[offset..].IndexOfAny(stops);
			if (found < 0)
			{
				return rest.Length;
			}

			var at = offset + found;
			var c = rest[at];
			var next = at + 1 < rest.Length ? rest[at + 1] : '\0';
			var stop = c switch
			{
				':' => IsSpaceOrEnd(next) || (flow && IsFlowIndicator(next)),
				'#' => at > 0 && rest[at - 1] is ' ' or '\t',
				_ => true,
			};
			if (stop)
			{
				return at;
			}

			offset = at + 1;
		}
	}

	/// <summary>
	/// The length of a double-quoted scalar's text, after its opening quote. -1 when it has no closing quote, -2 when it
	/// reaches a line break first and <paramref name="multiline"/> is <c>false</c>.
	/// </summary>
	private static int DoubleQuotedLength(ReadOnlySpan<char> rest, bool multiline, out bool escaped)
	{
		escaped = false;
		var offset = 0;
		while (true)
		{
			var found = rest[offset..].IndexOfAny(DoubleQuotedStops);
			if (found < 0)
			{
				return -1;
			}

			var at = offset + found;
			switch (rest[at])
			{
				case '"':
					return at;
				case '\\':
					escaped = true;
					if (at + 1 >= rest.Length)
					{
						return -1;
					}

					if (rest[at + 1] is '\r' or '\n' && !multiline)
					{
						return -2;
					}

					offset = at + 2;
					break;
				default:
					if (!multiline)
					{
						return -2;
					}

					offset = at + 1;
					break;
			}
		}
	}

	/// <summary>
	/// The length of a single-quoted scalar's text, after its opening quote. -1 when it has no closing quote, -2 when it
	/// reaches a line break first and <paramref name="multiline"/> is <c>false</c>.
	/// </summary>
	private static int SingleQuotedLength(ReadOnlySpan<char> rest, bool multiline, out bool escaped)
	{
		escaped = false;
		var offset = 0;
		while (true)
		{
			var found = rest[offset..].IndexOfAny(SingleQuotedStops);
			if (found < 0)
			{
				return -1;
			}

			var at = offset + found;
			if (rest[at] != '\'')
			{
				if (!multiline)
				{
					return -2;
				}

				offset = at + 1;
				continue;
			}

			if (at + 1 < rest.Length && rest[at + 1] == '\'')
			{
				escaped = true;
				offset = at + 2;
				continue;
			}

			return at;
		}
	}

	private readonly MermaidValue Plain(ReadOnlySpan<char> text) =>
		_plainText && text.Length > 0 ? MermaidValue.FromString(text.ToString()) : ResolvePlain(text);

	/// <summary>Resolves a plain scalar by js-yaml's <c>JSON_SCHEMA</c>: null, boolean, integer, float, then string.</summary>
	internal static MermaidValue ResolvePlain(ReadOnlySpan<char> text)
	{
		switch (text)
		{
			case "" or "~" or "null" or "Null" or "NULL":
				return MermaidValue.Null;
			case "true" or "True" or "TRUE":
				return MermaidValue.True;
			case "false" or "False" or "FALSE":
				return MermaidValue.False;
			case ".inf" or ".Inf" or ".INF" or "+.inf" or "+.Inf" or "+.INF":
				return MermaidValue.FromNumber(double.PositiveInfinity);
			case "-.inf" or "-.Inf" or "-.INF":
				return MermaidValue.FromNumber(double.NegativeInfinity);
			case ".nan" or ".NaN" or ".NAN":
				return MermaidValue.FromNumber(double.NaN);
		}

		return TryParseInteger(text, out var number) || TryParseFloat(text, out number)
			? MermaidValue.FromNumber(number)
			: MermaidValue.FromString(text.ToString());
	}

	/// <summary>js-yaml's integer: decimal, <c>0b</c>, <c>0o</c> or <c>0x</c>, with an optional sign and <c>_</c> separators.</summary>
	private static bool TryParseInteger(ReadOnlySpan<char> text, out double value)
	{
		value = 0;
		var negative = false;
		var digits = text;
		if (!digits.IsEmpty && digits[0] is '-' or '+')
		{
			negative = digits[0] == '-';
			digits = digits[1..];
		}

		if (digits.IsEmpty)
		{
			return false;
		}

		var radix = 10;
		if (digits.Length > 1 && digits[0] == '0' && digits[1] is 'b' or 'o' or 'x')
		{
			radix = digits[1] switch
			{
				'b' => 2,
				'o' => 8,
				_ => 16,
			};
			digits = digits[2..];
		}
		else if (digits[0] == '_')
		{
			return false;
		}

		if (digits.IsEmpty || digits[^1] == '_')
		{
			return false;
		}

		var hasDigits = false;
		foreach (var c in digits)
		{
			if (c == '_')
			{
				continue;
			}

			var digit = char.IsAsciiDigit(c) ? c - '0' : char.IsAsciiHexDigit(c) ? (c | 0x20) - 'a' + 10 : 99;
			if (digit >= radix)
			{
				return false;
			}

			value = (value * radix) + digit;
			hasDigits = true;
		}

		if (!hasDigits)
		{
			return false;
		}

		if (radix == 10)
		{
			value = ParseDouble(digits);
		}

		value = negative ? -value : value;
		return true;
	}

	/// <summary>
	/// js-yaml's float: <c>[-+]?[0-9][0-9_]*(\.[0-9_]*)?([eE][-+]?[0-9]+)?</c> or <c>\.[0-9_]+([eE][-+]?[0-9]+)?</c>,
	/// not ending in <c>_</c>. The infinities and NaN are matched before this.
	/// </summary>
	private static bool TryParseFloat(ReadOnlySpan<char> text, out double value)
	{
		value = 0;
		if (text.IsEmpty || text[^1] == '_')
		{
			return false;
		}

		var i = 0;
		if (text[0] == '.')
		{
			i = SkipDigits(text, 1, underscores: true);
			if (i == 1)
			{
				return false;
			}
		}
		else
		{
			if (text[0] is '-' or '+')
			{
				i++;
			}

			if (i >= text.Length || !char.IsAsciiDigit(text[i]))
			{
				return false;
			}

			i = SkipDigits(text, i + 1, underscores: true);
			if (i < text.Length && text[i] == '.')
			{
				i = SkipDigits(text, i + 1, underscores: true);
			}
		}

		if (i < text.Length && text[i] is 'e' or 'E')
		{
			i++;
			if (i < text.Length && text[i] is '-' or '+')
			{
				i++;
			}

			var exponent = i;
			i = SkipDigits(text, i, underscores: false);
			if (i == exponent)
			{
				return false;
			}
		}

		if (i != text.Length)
		{
			return false;
		}

		value = ParseDouble(text);
		return true;
	}

	private static int SkipDigits(ReadOnlySpan<char> text, int start, bool underscores)
	{
		var i = start;
		while (i < text.Length && (char.IsAsciiDigit(text[i]) || (underscores && text[i] == '_')))
		{
			i++;
		}

		return i;
	}

	/// <summary>Parses decimal text without its <c>_</c> separators, as JavaScript's <c>parseFloat</c> would. NaN when it cannot.</summary>
	private static double ParseDouble(ReadOnlySpan<char> text)
	{
		if (!text.Contains('_'))
		{
			return Parse(text);
		}

		var buffer = text.Length <= 128 ? stackalloc char[text.Length] : new char[text.Length];
		var length = 0;
		foreach (var c in text)
		{
			if (c != '_')
			{
				buffer[length++] = c;
			}
		}

		return Parse(buffer[..length]);

		static double Parse(ReadOnlySpan<char> digits) =>
			double.TryParse(digits, NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : double.NaN;
	}
}
