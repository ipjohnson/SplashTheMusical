// Upstream grammar: packages/parser/src/language/architecture/architecture.langium
// Upstream grammar: packages/parser/src/language/architecture/arch.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Architecture.ArchitectureTokenKind;

namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// The parser of <c>packages/parser/src/language/architecture/architecture.langium</c> at mermaid 12.3.0, over the
/// tokens of <see cref="ArchitectureLexer"/>:
/// <code>
/// entry Architecture: NEWLINE* "architecture-beta" (NEWLINE | TitleAndAccessibilities | Statement)*;
/// fragment Statement: groups+=Group | services+=Service | junctions+=Junction | edges+=Edge | alignments+=Alignment;
/// fragment LeftPort: ':' lhsDir=ARROW_DIRECTION;
/// fragment RightPort: rhsDir=ARROW_DIRECTION ':';
/// fragment Arrow: LeftPort lhsInto?=ARROW_INTO? ('--' | '-' title=ARCH_TITLE '-') rhsInto?=ARROW_INTO? RightPort;
/// Group: 'group' id=ID icon=ARCH_ICON? title=ARCH_TITLE? ('in' in=ID)? EOL;
/// Service: 'service' id=ID (iconText=STRING | icon=ARCH_ICON)? title=ARCH_TITLE? ('in' in=ID)? EOL;
/// Junction: 'junction' id=ID ('in' in=ID)? EOL;
/// Edge: lhsId=ID lhsGroup?=ARROW_GROUP? Arrow rhsId=ID rhsGroup?=ARROW_GROUP? EOL;
/// Alignment: 'align' direction=('row' | 'column') members+=ID members+=ID+ EOL;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE) EOL)+;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated assignment keeps the last value. <c>ArchitectureValueConverter</c> reads an icon without its parentheses,
/// and a title without its brackets, trimmed, and without its outer quotes and the backslashes of <c>\"</c> and
/// <c>\'</c> when it is quoted. The text is prepared as mermaid.js prepares every diagram's, by
/// <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first. mermaid.js refuses the parse on any lexer
/// or parser error. After the parse, the checks of <c>architectureDb.ts</c> refuse what mermaid.js refuses, in the
/// order <c>populateDb</c> adds the statements: the groups, the services, the junctions, the edges and the alignments.
/// </summary>
internal ref struct ArchitectureParser
{
	private const byte Unregistered = 0;
	private const byte RegisteredGroup = 1;
	private const byte RegisteredNode = 2;

	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<ArchitectureToken> _tokens;
	private readonly ArchitectureDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private int _at;
	private string? _error;
	private int _errorAt;

	private PooledStringTable _ids;
	private PooledList<ArchitectureGroup> _groups;
	private PooledList<ArchitectureService> _services;
	private PooledList<ArchitectureJunction> _junctions;
	private PooledList<ArchitectureEdge> _edges;
	private PooledList<ArchitectureAlignment> _alignments;
	private PooledList<string> _members;
	private PooledChars _value;
	private PooledChars _restored;

	private ArchitectureParser(ReadOnlySpan<char> text, ReadOnlySpan<ArchitectureToken> tokens, DiagramParseContext context, ArchitectureDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
	}

	public static ArchitectureDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<ArchitectureToken>(64);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = ArchitectureLexer.Lex(text.AsSpan(), 0, ref tokens);
			var document = new ArchitectureDocument();
			var parser = new ArchitectureParser(text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				var parsed = parser.ParseArchitecture();
				if (lexerError is not null || !parsed)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				if (parser.DbError() is { } dbError)
				{
					var (line, _) = TextPosition.Of(source, context.BodyStart);
					context.AddError(dbError, line, 1);
					return null;
				}

				document.Groups.AddRange(parser._groups.AsSpan());
				document.Services.AddRange(parser._services.AsSpan());
				document.Junctions.AddRange(parser._junctions.AsSpan());
				document.Edges.AddRange(parser._edges.AsSpan());
				document.Alignments.AddRange(parser._alignments.AsSpan());
				return document;
			}
			finally
			{
				parser.Dispose();
			}
		}
		finally
		{
			text.Dispose();
			tokens.Dispose();
		}
	}

	private void Dispose()
	{
		_ids.Dispose();
		_groups.Dispose();
		_services.Dispose();
		_junctions.Dispose();
		_edges.Dispose();
		_alignments.Dispose();
		_members.Dispose();
		_value.Dispose();
		_restored.Dispose();
	}

	private readonly ArchitectureToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private ArchitectureToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseArchitecture()
	{
		SkipNewLines();
		if (Peek != Kind.ArchitectureBeta)
		{
			return Fail("Expecting token of type 'architecture-beta' but found");
		}

		_ = Take();
		while (true)
		{
			var parsed = Peek switch
			{
				Kind.NewLine => Skip(),
				Kind.AccDescr or Kind.AccTitle or Kind.Title => ParseTitleOrAccessibility(),
				Kind.Group => ParseGroup(),
				Kind.Service => ParseService(),
				Kind.Junction => ParseJunction(),
				Kind.Id => ParseEdge(),
				Kind.Align => ParseAlignment(),
				Kind.End => true,
				_ => Fail("Expecting token of type 'EOF' but found"),
			};
			if (!parsed || Peek == Kind.End)
			{
				return parsed;
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	private bool Skip()
	{
		_ = Take();
		return true;
	}

	private bool ParseTitleOrAccessibility()
	{
		var token = Take();
		var text = _text.Slice(token.Start, token.Length);
		_value.Truncate(0);
		switch (token.Kind)
		{
			case Kind.AccDescr:
				CommonTerminals.AccDescrValue(text, ref _value);
				_document.AccessibilityDescription = Store();
				break;
			case Kind.AccTitle:
				CommonTerminals.AccTitleValue(text, ref _value);
				_document.AccessibilityTitle = Store();
				break;
			default:
				CommonTerminals.TitleValue(text, ref _value);
				_document.DiagramTitle = Store();
				break;
		}

		return ParseEndOfLine();
	}

	/// <summary><c>Group: 'group' id=ID icon=ARCH_ICON? title=ARCH_TITLE? ('in' in=ID)? EOL</c>.</summary>
	private bool ParseGroup()
	{
		_ = Take();
		if (!TakeId(out var id))
		{
			return false;
		}

		var group = new ArchitectureGroup(id);
		if (Peek == Kind.Icon)
		{
			group.Icon = IconValue(Take());
		}

		if (Peek == Kind.ArchTitle)
		{
			group.Title = TitleValue(Take());
		}

		if (!ParseParent(out var parent) || !ParseEndOfLine())
		{
			return false;
		}

		group.Parent = parent;
		_groups.Add(group);
		_guard.Elements(_groups.Count + _services.Count + _junctions.Count, _cursor);
		return true;
	}

	/// <summary><c>Service: 'service' id=ID (iconText=STRING | icon=ARCH_ICON)? title=ARCH_TITLE? ('in' in=ID)? EOL</c>.</summary>
	private bool ParseService()
	{
		_ = Take();
		if (!TakeId(out var id))
		{
			return false;
		}

		var service = new ArchitectureService(id);
		if (Peek == Kind.String)
		{
			var token = Take();
			_value.Truncate(0);
			CommonTerminals.StringValue(_text.Slice(token.Start, token.Length), ref _value);
			service.IconText = Store();
		}
		else if (Peek == Kind.Icon)
		{
			service.Icon = IconValue(Take());
		}

		if (Peek == Kind.ArchTitle)
		{
			service.Title = TitleValue(Take());
		}

		if (!ParseParent(out var parent) || !ParseEndOfLine())
		{
			return false;
		}

		service.Parent = parent;
		_services.Add(service);
		_guard.Elements(_groups.Count + _services.Count + _junctions.Count, _cursor);
		return true;
	}

	/// <summary><c>Junction: 'junction' id=ID ('in' in=ID)? EOL</c>.</summary>
	private bool ParseJunction()
	{
		_ = Take();
		if (!TakeId(out var id) || !ParseParent(out var parent) || !ParseEndOfLine())
		{
			return false;
		}

		_junctions.Add(new ArchitectureJunction(id) { Parent = parent });
		_guard.Elements(_groups.Count + _services.Count + _junctions.Count, _cursor);
		return true;
	}

	/// <summary><c>Edge: lhsId=ID lhsGroup?=ARROW_GROUP? Arrow rhsId=ID rhsGroup?=ARROW_GROUP? EOL</c>.</summary>
	private bool ParseEdge()
	{
		_ = TakeId(out var lhsId);
		var lhsGroup = TakeIf(Kind.ArrowGroup);
		if (!Expect(Kind.Colon, "':'") || !TakeDirection(out var lhsDir))
		{
			return false;
		}

		var lhsInto = TakeIf(Kind.ArrowInto);
		string? title = null;
		if (Peek == Kind.Dash)
		{
			_ = Take();
			if (Peek != Kind.ArchTitle)
			{
				return Fail("Expecting token of type 'ARCH_TITLE' but found");
			}

			title = TitleValue(Take());
			if (!Expect(Kind.Dash, "'-'"))
			{
				return false;
			}
		}
		else if (!Expect(Kind.DoubleDash, "'--'"))
		{
			return false;
		}

		var rhsInto = TakeIf(Kind.ArrowInto);
		if (!TakeDirection(out var rhsDir) || !Expect(Kind.Colon, "':'") || !TakeId(out var rhsId))
		{
			return false;
		}

		var rhsGroup = TakeIf(Kind.ArrowGroup);
		if (!ParseEndOfLine())
		{
			return false;
		}

		_edges.Add(new ArchitectureEdge(lhsId, lhsDir, rhsId, rhsDir)
		{
			LhsInto = lhsInto,
			LhsGroup = lhsGroup,
			RhsInto = rhsInto,
			RhsGroup = rhsGroup,
			Title = title,
		});
		_guard.Elements(_edges.Count, _cursor);
		return true;
	}

	/// <summary><c>Alignment: 'align' direction=('row' | 'column') members+=ID members+=ID+ EOL</c>.</summary>
	private bool ParseAlignment()
	{
		_ = Take();
		ArchitectureAlignmentDirection direction;
		if (Peek == Kind.Row)
		{
			direction = ArchitectureAlignmentDirection.Row;
		}
		else if (Peek == Kind.Column)
		{
			direction = ArchitectureAlignmentDirection.Column;
		}
		else
		{
			return Fail("Expecting: one of these possible Token sequences: 'row' or 'column' but found");
		}

		_ = Take();
		_members.Truncate(0);
		while (Peek == Kind.Id)
		{
			_ = TakeId(out var member);
			_members.Add(member);
		}

		if (_members.Count < 2)
		{
			return Fail("Expecting token of type 'ID' but found");
		}

		if (!ParseEndOfLine())
		{
			return false;
		}

		var alignment = new ArchitectureAlignment(direction);
		alignment.Members.AddRange(_members.AsSpan());
		_alignments.Add(alignment);
		_guard.Elements(_alignments.Count, _cursor);
		return true;
	}

	/// <summary><c>('in' in=ID)?</c>.</summary>
	private bool ParseParent(out string? parent)
	{
		parent = null;
		if (!TakeIf(Kind.In))
		{
			return true;
		}

		if (!TakeId(out var id))
		{
			return false;
		}

		parent = id;
		return true;
	}

	private bool TakeId(out string id)
	{
		if (Peek != Kind.Id)
		{
			id = "";
			return Fail("Expecting token of type 'ID' but found");
		}

		var token = Take();
		id = _ids[_ids.GetOrAdd(_text.Slice(token.Start, token.Length))];
		return true;
	}

	private bool TakeDirection(out ArchitectureDirection direction)
	{
		direction = ArchitectureDirection.Left;
		if (Peek != Kind.Direction)
		{
			return Fail("Expecting token of type 'ARROW_DIRECTION' but found");
		}

		var letter = _text[Take().Start];
		direction = letter switch
		{
			'L' => ArchitectureDirection.Left,
			'R' => ArchitectureDirection.Right,
			'T' => ArchitectureDirection.Top,
			_ => ArchitectureDirection.Bottom,
		};
		return true;
	}

	private bool TakeIf(Kind kind)
	{
		if (Peek != kind)
		{
			return false;
		}

		_ = Take();
		return true;
	}

	private bool Expect(Kind kind, string name) =>
		TakeIf(kind) || Fail($"Expecting token of type {name} but found");

	/// <summary><c>EOL: NEWLINE+ | EOF</c>.</summary>
	private bool ParseEndOfLine()
	{
		if (Peek == Kind.End)
		{
			return true;
		}

		if (Peek != Kind.NewLine)
		{
			return Fail("Expecting token of type 'NEWLINE' but found");
		}

		SkipNewLines();
		return true;
	}

	private void SkipNewLines()
	{
		while (Peek == Kind.NewLine)
		{
			_ = Take();
		}
	}

	/// <summary><c>ArchitectureValueConverter</c> of <c>ARCH_ICON</c>: <c>input.replace(/[()]/g, '').trim()</c>.</summary>
	private string IconValue(ArchitectureToken token) => _ids[_ids.GetOrAdd(_text.Slice(token.Start + 1, token.Length - 2))];

	/// <summary><c>ArchitectureValueConverter</c> of <c>ARCH_TITLE</c>, as <see cref="ReadTitle"/>.</summary>
	private string TitleValue(ArchitectureToken token)
	{
		_value.Truncate(0);
		ReadTitle(_text.Slice(token.Start, token.Length), ref _value);
		return Store();
	}

	/// <summary>
	/// <c>ArchitectureValueConverter</c> of an <c>ARCH_TITLE</c> token: the text between the brackets, trimmed, and when
	/// it starts and ends with the same quote, without them, with <c>\"</c> and <c>\'</c> read as the quote and trimmed
	/// again.
	/// </summary>
	internal static void ReadTitle(ReadOnlySpan<char> token, ref PooledChars output)
	{
		var title = Trim(token[1..^1]);
		if (title.IsEmpty || title[0] is not ('"' or '\'') || title[^1] != title[0])
		{
			output.AddRange(title);
			return;
		}

		var start = output.Count;
		var inner = title.Length > 1 ? title[1..^1] : [];
		for (var i = 0; i < inner.Length; i++)
		{
			if (inner[i] == '\\' && i + 1 < inner.Length && inner[i + 1] is '"' or '\'')
			{
				i++;
			}

			output.Add(inner[i]);
		}

		var unescaped = output.AsSpan()[start..];
		var trimmed = Trim(unescaped);
		if (trimmed.Length != unescaped.Length)
		{
			trimmed.CopyTo(unescaped);
			output.Truncate(start + trimmed.Length);
		}
	}

	/// <summary>JavaScript's <c>trim</c>.</summary>
	private static ReadOnlySpan<char> Trim(ReadOnlySpan<char> text)
	{
		var start = 0;
		var end = text.Length;
		while (start < end && PreambleParser.IsSpace(text[start]))
		{
			start++;
		}

		while (end > start && PreambleParser.IsSpace(text[end - 1]))
		{
			end--;
		}

		return text[start..end];
	}

	/// <summary>
	/// The first error <c>architectureDb.ts</c> throws as <c>populateDb</c> adds the statements, or <c>null</c>. An edge to
	/// a group passes the db's check that its ends exist and then fails reading the group's <c>in</c> from the nodes.
	/// </summary>
	private readonly string? DbError()
	{
		var count = _ids.Count;
		var registered = new PooledBytes(count);
		var parents = new PooledInts(count);
		var seen = new PooledList<bool>(count);
		try
		{
			for (var i = 0; i < count; i++)
			{
				registered.Add(Unregistered);
				parents.Add(-1);
				seen.Add(false);
			}

			foreach (var group in _groups.AsSpan())
			{
				if (AddError("group", group.Id, group.Parent, RegisteredGroup, registered.AsSpan(), parents.AsSpan()) is { } error)
				{
					return error;
				}
			}

			foreach (var service in _services.AsSpan())
			{
				if (AddError("service", service.Id, service.Parent, RegisteredNode, registered.AsSpan(), parents.AsSpan()) is { } error)
				{
					return error;
				}
			}

			foreach (var junction in _junctions.AsSpan())
			{
				if (AddError("junction", junction.Id, junction.Parent, RegisteredNode, registered.AsSpan(), parents.AsSpan()) is { } error)
				{
					return error;
				}
			}

			foreach (var edge in _edges.AsSpan())
			{
				if (EdgeError(edge, registered.AsSpan(), parents.AsSpan()) is { } error)
				{
					return error;
				}
			}

			foreach (var alignment in _alignments.AsSpan())
			{
				var direction = alignment.Direction == ArchitectureAlignmentDirection.Row ? "row" : "column";
				for (var flag = 0; flag < seen.Count; flag++)
				{
					seen[flag] = false;
				}

				foreach (var member in alignment.Members)
				{
					var index = IndexOf(member);
					if (registered[index] != RegisteredNode)
					{
						return $"align {direction} references [{member}], which is not a service or junction";
					}

					if (seen[index])
					{
						return $"align {direction} lists [{member}] more than once";
					}

					seen[index] = true;
				}
			}

			return null;
		}
		finally
		{
			registered.Dispose();
			parents.Dispose();
			seen.Dispose();
		}
	}

	private readonly int IndexOf(string id)
	{
		_ = _ids.TryGetIndex(id, out var index);
		return index;
	}

	/// <summary>
	/// What <c>addGroup</c>, <c>addService</c> or <c>addJunction</c> throws, or <c>null</c> after it registers the id in
	/// <paramref name="registered"/>, <c>registeredIds</c>, and its group in <paramref name="parents"/>.
	/// </summary>
	private readonly string? AddError(string kind, string id, string? parent, byte registeredAs, Span<byte> registered, Span<int> parents)
	{
		var index = IndexOf(id);
		if (registered[index] != Unregistered)
		{
			return $"The {kind} id [{id}] is already in use by another {(registered[index] == RegisteredGroup ? "group" : "node")}";
		}

		if (parent is not null)
		{
			if (id == parent)
			{
				return $"The {kind} [{id}] cannot be placed within itself";
			}

			var parentIndex = IndexOf(parent);
			if (registered[parentIndex] == Unregistered)
			{
				return $"The {kind} [{id}]'s parent does not exist. Please make sure the parent is created before this {kind}";
			}

			if (registered[parentIndex] == RegisteredNode)
			{
				return $"The {kind} [{id}]'s parent is not a group";
			}

			parents[index] = parentIndex;
		}

		registered[index] = registeredAs;
		return null;
	}

	/// <summary>What <c>addEdge</c> throws, or <c>null</c>.</summary>
	private readonly string? EdgeError(ArchitectureEdge edge, Span<byte> registered, Span<int> parents)
	{
		var lhs = IndexOf(edge.LhsId);
		var rhs = IndexOf(edge.RhsId);
		if (registered[lhs] == Unregistered)
		{
			return $"The left-hand id [{edge.LhsId}] does not yet exist. Please create the service/group before declaring an edge to it.";
		}

		if (registered[rhs] == Unregistered)
		{
			return $"The right-hand id [{edge.RhsId}] does not yet exist. Please create the service/group before declaring an edge to it.";
		}

		if (registered[lhs] == RegisteredGroup || registered[rhs] == RegisteredGroup)
		{
			return "Cannot read properties of undefined (reading 'in')";
		}

		var sameGroup = parents[lhs] >= 0 && parents[lhs] == parents[rhs];
		if (edge.LhsGroup && sameGroup)
		{
			return $"The left-hand id [{edge.LhsId}] is modified to traverse the group boundary, but the edge does not pass through two groups.";
		}

		if (edge.RhsGroup && sameGroup)
		{
			return $"The right-hand id [{edge.RhsId}] is modified to traverse the group boundary, but the edge does not pass through two groups.";
		}

		return null;
	}

	/// <summary><see cref="_value"/> as a string, with mermaid.js's entity placeholders turned back into the source's text.</summary>
	private string Store()
	{
		var value = _value.AsSpan();
		if (!FlowchartText.HasPlaceholder(value))
		{
			return value.ToString();
		}

		_restored.Truncate(0);
		FlowchartText.Restore(value, ref _restored);
		return _restored.AsSpan().ToString();
	}

	private bool Fail(string message)
	{
		if (_error is null)
		{
			_error = message;
			_errorAt = _at;
		}

		return false;
	}

	/// <summary>Adds the errors as langium's <c>MermaidParseError</c> writes them.</summary>
	private readonly void Report(ReadOnlySpan<char> source, DiagramParseContext context, string? lexerError)
	{
		string? parserError = null;
		if (_error is not null)
		{
			var token = _tokens[_errorAt];
			var (line, column) = TextPosition.Of(_text, token.Start);
			var image = token.Kind == Kind.End ? "EOF" : _text.Slice(token.Start, token.Length).ToString();
			parserError = string.Create(CultureInfo.InvariantCulture, $"Parse error on line {line}, column {column}: {_error} `{image}`.");
		}

		var refused = _error is null ? default : _tokens[_errorAt];
		LangiumError.Add(context, $"Parsing failed: {lexerError} {parserError}".Trim(), source, _text, lexerError, _error is null ? -1 : refused.Start, refused.Length);
	}
}
