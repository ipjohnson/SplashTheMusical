using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.GraphQL;

/// <summary>
/// Reads a GraphQL schema after the keyword line <c>graphql</c> into a <see cref="GraphQLDocument"/>, by recursive
/// descent over the tokens of <see cref="GraphQLLexer"/>. It follows the type system part of the grammar in appendix C of
/// the GraphQL specification of September 2026, and checks nothing that the grammar does not say. What
/// <see cref="GraphQLSchema"/> finds then, such as a type that is not defined, is a warning.
/// </summary>
/// <remarks>
/// The first wrong token of a definition is an error, and the reader goes on from the next definition. So a schema with a
/// mistake in two definitions gives two errors, and no document.
/// </remarks>
internal ref struct GraphQLReader
{
	private readonly ReadOnlySpan<char> _source;
	private readonly ReadOnlySpan<GraphQLToken> _tokens;
	private readonly DiagramParseContext _context;
	private int _at;

	/// <summary>The index of the token the definition being read fails at, or -1.</summary>
	private int _failedAt;
	private string _problem;
	private bool _hasProblems;

	/// <summary>The index of the keyword of the definition being read, and of its name, or -1 before they are read.</summary>
	private int _keyword;
	private int _name;

	/// <summary>The index of the <c>extend</c> that a description stands before, which GraphQL does not allow, or -1.</summary>
	private int _describedExtend;

	private GraphQLReader(ReadOnlySpan<char> source, ReadOnlySpan<GraphQLToken> tokens, DiagramParseContext context)
	{
		_source = source;
		_tokens = tokens;
		_context = context;
		_failedAt = -1;
		_problem = "";
	}

	/// <summary>The document, or <c>null</c> with an error for each definition that is not one.</summary>
	/// <exception cref="MermaidResourceLimitException">The source is over a limit of <paramref name="context"/>.</exception>
	public static GraphQLDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = KeywordLine.After(source, Math.Min(context.BodyStart, source.Length), GraphQLDocument.Type, context);
		if (start < 0)
		{
			return null;
		}

		var tokens = new PooledList<GraphQLToken>(64);
		try
		{
			GraphQLLexer.Lex(source, start, context, ref tokens);
			var reader = new GraphQLReader(source, tokens.AsSpan(), context);
			var definitions = reader.ReadDefinitions();
			return reader._hasProblems ? null : new GraphQLDocument
			{
				Text = source[start..].ToString(),
				Definitions = definitions,
				Schema = GraphQLSchema.Of(definitions, context),
			};
		}
		finally
		{
			tokens.Dispose();
		}
	}

	private List<GraphQLDefinition> ReadDefinitions()
	{
		var definitions = new List<GraphQLDefinition>();
		var before = -1;
		do
		{
			var first = _at;
			_context.Checkpoint.Check(_tokens[first].Line, _tokens[first].Column);
			var (keyword, name) = (_keyword, _name);
			_keyword = -1;
			_name = -1;
			_describedExtend = -1;
			var definition = ReadDefinition();
			if (definition is not null && _describedExtend < 0)
			{
				definitions.Add(definition);
				before = first;
				continue;
			}

			if (before >= 0 && _failedAt == first && TookKeyword(before, Math.Max(keyword, name), first))
			{
				(_keyword, _name) = (keyword, name);
				ReportUnfinished(first - 1);
				_failedAt = -1;
				_at = first - 1;
			}
			else if (definition is not null)
			{
				_failedAt = _at;
				Recover(first, _at);
			}
			else if (_failedAt >= 0)
			{
				Recover(first, Math.Max(first, Math.Max(_keyword, _name)) + 1);
			}

			before = -1;
		}
		while (_tokens[_at].Kind != GraphQLTokenKind.End);
		return definitions;
	}

	/// <summary>
	/// Whether the definition whose first token is <paramref name="before"/> took the keyword of the next definition for
	/// the name of a type, as <c>union A =</c> does when its types are missing. What the keyword defines is then at
	/// <paramref name="first"/>, where the reader failed. <paramref name="header"/> is the definition's own name.
	/// </summary>
	private readonly bool TookKeyword(int before, int header, int first) =>
		first - 1 > header
			&& StartsDefinition(first - 1)
			&& StartsLine(first - 1)
			&& _tokens[first - 1].Column <= _tokens[before].Column;

	/// <summary>Reads a definition, or gives <c>null</c> when it fails or is an operation, which has its error then.</summary>
	private GraphQLDefinition? ReadDefinition()
	{
		var first = _at;
		var description = ReadDescription();
		if (StartsOperation(_at))
		{
			SkipOperation(first);
			return null;
		}

		var isExtension = Is(_at, "extend");
		if (isExtension)
		{
			if (description is not null)
			{
				_describedExtend = _at;
			}

			_at++;
		}

		if (KindOf(_at) is not { } kind)
		{
			_ = Fail(isExtension ? "what to extend, such as type or enum" : "a definition, such as type or enum");
			return null;
		}

		_keyword = _at;
		var place = Place(_at);
		var name = "";
		_at++;
		if (kind != GraphQLKind.Schema)
		{
			if (kind == GraphQLKind.Directive && !Expect('@'))
			{
				return null;
			}

			_name = _at;
			if (!ReadName("a name", out name, out place))
			{
				return null;
			}
		}

		var arguments = kind == GraphQLKind.Directive && !isExtension && At('(') ? ReadInputs(')', "an argument") : [];
		var interfaces = new List<GraphQLType>();
		if (kind is GraphQLKind.Object or GraphQLKind.Interface && Is(_at, "implements"))
		{
			_at++;
			ReadTypes(interfaces, '&', "an interface");
		}

		var directives = ReadDirectives();
		var fields = new List<GraphQLField>();
		var members = new List<GraphQLType>();
		var values = new List<GraphQLEnumValue>();
		var locations = new List<string>();
		var isRepeatable = false;
		switch (_failedAt < 0 ? kind : GraphQLKind.Scalar)
		{
			case GraphQLKind.Schema when At('{') || !isExtension:
				fields = ReadOperations();
				break;
			case GraphQLKind.Object or GraphQLKind.Interface when At('{'):
				fields = ReadFields();
				break;
			case GraphQLKind.Input when At('{'):
				fields = ReadInputs('}', "an input field");
				break;
			case GraphQLKind.Enum when At('{'):
				values = ReadEnumValues();
				break;
			case GraphQLKind.Union when Take('='):
				ReadTypes(members, '|', "a type");
				break;
			case GraphQLKind.Directive when !isExtension:
				isRepeatable = Is(_at, "repeatable");
				_at += isRepeatable ? 1 : 0;
				ReadLocations(locations, isRepeatable);
				break;
		}

		if (_failedAt < 0 && isExtension && interfaces.Count + directives.Count + fields.Count + members.Count + values.Count == 0)
		{
			_ = Fail(kind switch
			{
				GraphQLKind.Scalar or GraphQLKind.Directive => "a directive that the extension adds",
				GraphQLKind.Object or GraphQLKind.Interface => "'implements', a directive or '{' with what the extension adds",
				GraphQLKind.Union => "a directive or '=' with what the extension adds",
				_ => "a directive or '{' with what the extension adds",
			});
		}

		return _failedAt >= 0
			? null
			: new GraphQLDefinition(kind, name, place, isExtension)
			{
				Description = description,
				Interfaces = interfaces,
				Directives = directives,
				Fields = fields,
				Arguments = arguments,
				Members = members,
				Values = values,
				Locations = locations,
				IsRepeatable = isRepeatable,
			};
	}

	/// <summary>Reads names with <paramref name="separator"/> between them, which may also stand before the first.</summary>
	private void ReadTypes(List<GraphQLType> types, char separator, string what)
	{
		_ = Take(separator);
		do
		{
			if (!ReadName(what, out var name, out var place))
			{
				return;
			}

			types.Add(new GraphQLType(name, name, place));
		}
		while (Take(separator));
	}

	private List<GraphQLField> ReadOperations()
	{
		var operations = new List<GraphQLField>();
		if (!Expect('{'))
		{
			return operations;
		}

		do
		{
			if (!Is(_at, "query") && !Is(_at, "mutation") && !Is(_at, "subscription"))
			{
				_ = Fail(operations.Count == 0 ? "query, mutation or subscription" : "query, mutation, subscription or '}'");
				return operations;
			}

			if (!ReadName("", out var name, out var place) || !Expect(':') || !ReadName("a type", out var type, out var typePlace))
			{
				return operations;
			}

			operations.Add(new GraphQLField(name, place, new GraphQLType(type, type, typePlace)));
		}
		while (!Take('}'));
		return operations;
	}

	private List<GraphQLField> ReadFields()
	{
		var fields = new List<GraphQLField>();
		_at++;
		do
		{
			var description = ReadDescription();
			if (!ReadName(fields.Count == 0 ? "a field" : "a field or '}'", out var name, out var place))
			{
				return fields;
			}

			var arguments = At('(') ? ReadInputs(')', "an argument") : [];
			if (_failedAt >= 0 || !Expect(':') || ReadType() is not { } type)
			{
				return fields;
			}

			var directives = ReadDirectives();
			fields.Add(new GraphQLField(name, place, type) { Description = description, Arguments = arguments, Directives = directives });
		}
		while (_failedAt < 0 && !Take('}'));
		return fields;
	}

	/// <summary>Reads arguments or input fields, which may have a default, from the opening bracket to <paramref name="close"/>.</summary>
	private List<GraphQLField> ReadInputs(char close, string what)
	{
		var inputs = new List<GraphQLField>();
		_at++;
		do
		{
			var description = ReadDescription();
			if (!ReadName(inputs.Count == 0 ? what : $"{what} or '{close}'", out var name, out var place) || !Expect(':') || ReadType() is not { } type)
			{
				return inputs;
			}

			GraphQLValue? value = null;
			if (Take('='))
			{
				value = ReadValue();
				if (value is null)
				{
					return inputs;
				}
			}

			var directives = ReadDirectives();
			inputs.Add(new GraphQLField(name, place, type) { Description = description, Default = value, Directives = directives });
		}
		while (_failedAt < 0 && !Take(close));
		return inputs;
	}

	private List<GraphQLEnumValue> ReadEnumValues()
	{
		var values = new List<GraphQLEnumValue>();
		_at++;
		do
		{
			var description = ReadDescription();
			if (Is(_at, "true") || Is(_at, "false") || Is(_at, "null"))
			{
				_ = Fail("an enum value, which true, false and null cannot be");
				return values;
			}

			if (!ReadName(values.Count == 0 ? "an enum value" : "an enum value or '}'", out var name, out var place))
			{
				return values;
			}

			var directives = ReadDirectives();
			values.Add(new GraphQLEnumValue(name, place) { Description = description, Directives = directives });
		}
		while (_failedAt < 0 && !Take('}'));
		return values;
	}

	private void ReadLocations(List<string> locations, bool isRepeatable)
	{
		if (!Is(_at, "on"))
		{
			_ = Fail(isRepeatable ? "'on'" : "'repeatable' or 'on'");
			return;
		}

		_at++;
		_ = Take('|');
		do
		{
			if (!IsLocation(_at))
			{
				_ = Fail("a directive location, such as OBJECT or FIELD_DEFINITION");
				return;
			}

			locations.Add(Text(_at).ToString());
			_at++;
		}
		while (Take('|'));
	}

	/// <summary>Reads the directives applied at the token, which may be none.</summary>
	private List<GraphQLDirective> ReadDirectives()
	{
		var directives = new List<GraphQLDirective>();
		while (_failedAt < 0 && Take('@'))
		{
			if (!ReadName("the name of a directive", out var name, out _))
			{
				break;
			}

			var arguments = new List<GraphQLArgument>();
			if (Take('('))
			{
				do
				{
					if (!ReadName(arguments.Count == 0 ? "an argument" : "an argument or ')'", out var argument, out _) || !Expect(':') || ReadValue() is not { } value)
					{
						return directives;
					}

					arguments.Add(new GraphQLArgument(argument, value));
				}
				while (!Take(')'));
			}

			directives.Add(new GraphQLDirective(name, arguments));
		}

		return directives;
	}

	private GraphQLType? ReadType()
	{
		var depth = 0;
		while (At('['))
		{
			depth++;
			CheckDepth(depth);
			_at++;
		}

		if (!ReadName("a type", out var name, out var place))
		{
			return null;
		}

		if (depth == 0)
		{
			return new GraphQLType(name, Take('!') ? name + "!" : name, place);
		}

		var text = new StringBuilder();
		for (var i = 0; i < depth; i++)
		{
			text.Append('[');
		}

		text.Append(name);
		while (true)
		{
			if (Take('!'))
			{
				text.Append('!');
			}

			if (depth == 0)
			{
				return new GraphQLType(name, text.ToString(), place);
			}

			if (!Expect(']'))
			{
				return null;
			}

			text.Append(']');
			depth--;
		}
	}

	private GraphQLValue? ReadValue()
	{
		var content = _tokens[_at].IsString ? Content(_at) : null;
		var text = new StringBuilder();
		return AppendValue(text, 0) ? new GraphQLValue(text.ToString(), content) : null;
	}

	/// <summary>Reads a value and appends it as <see cref="GraphQLValue.Text"/> holds it.</summary>
	private bool AppendValue(StringBuilder text, int depth)
	{
		CheckDepth(depth);
		switch (_tokens[_at].Kind)
		{
			case GraphQLTokenKind.Name or GraphQLTokenKind.Number or GraphQLTokenKind.String:
				text.Append(Text(_at));
				_at++;
				return true;
			case GraphQLTokenKind.BlockString:
				GraphQLStrings.AppendQuoted(text, Content(_at));
				_at++;
				return true;
		}

		var isList = Take('[');
		if (!isList && !Take('{'))
		{
			return Fail("a value");
		}

		var close = isList ? ']' : '}';
		text.Append(isList ? '[' : '{');
		for (var i = 0; !Take(close); i++)
		{
			if (i > 0)
			{
				text.Append(", ");
			}

			if (!isList)
			{
				if (!ReadName("a field of the value or '}'", out var name, out _) || !Expect(':'))
				{
					return false;
				}

				text.Append(name).Append(": ");
			}

			if (!AppendValue(text, depth + 1))
			{
				return false;
			}
		}

		text.Append(close);
		return true;
	}

	private string? ReadDescription()
	{
		if (!_tokens[_at].IsString)
		{
			return null;
		}

		var description = Content(_at);
		_at++;
		return description;
	}

	/// <summary>What the string at a token holds, without its quotes and escapes.</summary>
	private readonly string Content(int index)
	{
		var text = Text(index);
		return _tokens[index].Kind == GraphQLTokenKind.String
			? GraphQLStrings.Value(text[1..^1])
			: GraphQLStrings.BlockValue(text[3..^3]);
	}

	private bool ReadName(string what, out string name, out YamlSpan place)
	{
		place = Place(_at);
		if (_tokens[_at].Kind != GraphQLTokenKind.Name)
		{
			name = "";
			return Fail(what);
		}

		name = Text(_at).ToString();
		_at++;
		return true;
	}

	private readonly ReadOnlySpan<char> Text(int index) => _source.Slice(_tokens[index].Start, _tokens[index].Length);

	private readonly YamlSpan Place(int index) => new(_tokens[index].Line, _tokens[index].Column, _tokens[index].Length);

	/// <summary>Whether the token is the name <paramref name="word"/>.</summary>
	private readonly bool Is(int index, string word) =>
		_tokens[index].Kind == GraphQLTokenKind.Name && Text(index).SequenceEqual(word);

	private readonly bool IsPunctuator(int index, char c) =>
		_tokens[index].Kind == GraphQLTokenKind.Punctuator && _source[_tokens[index].Start] == c;

	private readonly bool At(char c) => IsPunctuator(_at, c);

	private bool Take(char c)
	{
		if (!At(c))
		{
			return false;
		}

		_at++;
		return true;
	}

	private bool Expect(char c) => Take(c) || Fail($"'{c}'");

	/// <summary>Keeps the token as the one the definition fails at, and gives <c>false</c>.</summary>
	private bool Fail(string expected)
	{
		var token = _tokens[_at];
		var found = token.Kind == GraphQLTokenKind.End ? "the end of the schema" : token.IsString ? "a string" : $"'{Text(_at)}'";
		_failedAt = _at;
		_problem = token.Problem ?? $"Expected {expected}, and found {found}.";
		return false;
	}

	private void Report(int index, string problem)
	{
		var token = _tokens[index];
		_context.AddError(problem, token.Line, token.Column, token.Length);
		_hasProblems = true;
	}

	private readonly void CheckDepth(int depth)
	{
		if (depth > _context.Limits.MaxRecursionDepth)
		{
			throw new MermaidResourceLimitException(
				nameof(ResourceLimits.MaxRecursionDepth), depth, _context.Limits.MaxRecursionDepth, _tokens[_at].Line, _tokens[_at].Column);
		}
	}

	/// <summary>
	/// Reports the problem of the definition whose first token is <paramref name="first"/>, and moves on to the next
	/// definition, which is at <paramref name="from"/> or behind it.
	/// </summary>
	/// <remarks>
	/// A keyword may also be a name, so a definition with no closing bracket takes the keyword after it for a field, and
	/// fails only behind it. When a line before the failure looks like the start of a definition, the problem is there.
	/// </remarks>
	private void Recover(int first, int from)
	{
		var next = NextDefinition(first, from);
		if (_describedExtend >= 0)
		{
			Report(_describedExtend, "An extension has no description. Only a definition has one.");
		}
		else if (next < _failedAt)
		{
			ReportUnfinished(next);
		}
		else
		{
			Report(_failedAt, _problem);
		}

		_failedAt = -1;
		_at = next > from && _tokens[next].Kind != GraphQLTokenKind.End ? WithDescription(next) : next;
	}

	/// <summary>Reports that the token starts a definition before the one being read ends.</summary>
	private void ReportUnfinished(int index)
	{
		var name = _name < 0 ? "schema" : $"{Text(_keyword)} '{Text(_name)}'";
		Report(index, $"'{Text(index)}' starts a definition, and the {name} before it is not finished.");
	}

	/// <summary>
	/// The index of the first token from <paramref name="from"/> on that starts a definition, or of the end. Inside braces
	/// and before the failure, it has to start a line that is not indented more than <paramref name="first"/>.
	/// </summary>
	private readonly int NextDefinition(int first, int from)
	{
		var depth = 0;
		var closed = false;
		var index = first;
		for (; _tokens[index].Kind != GraphQLTokenKind.End; index++)
		{
			if (index >= from && StartsDefinition(index))
			{
				var start = WithDescription(index);
				var startsLine = StartsLine(start);
				if ((startsLine && _tokens[start].Column <= _tokens[first].Column)
					|| (index >= _failedAt && depth == 0 && (startsLine || closed)))
				{
					break;
				}
			}

			closed = depth > 0 && IsPunctuator(index, '}');
			depth = DepthAfter(index, depth);
		}

		return index;
	}

	/// <summary>The index of the description that starts the line before the keyword at <paramref name="index"/>, or of the keyword.</summary>
	private readonly int WithDescription(int index) =>
		index > 0 && _tokens[index - 1].IsString && StartsLine(index - 1) ? index - 1 : index;

	/// <summary>The count of open braces after the token, when <paramref name="depth"/> are open before it.</summary>
	private readonly int DepthAfter(int index, int depth) =>
		IsPunctuator(index, '{') ? depth + 1 : IsPunctuator(index, '}') ? Math.Max(depth - 1, 0) : depth;

	/// <summary>Reports the operation or fragment at the token as one problem, and moves past its selection set.</summary>
	private void SkipOperation(int first)
	{
		var what = At('{') ? "query" : Text(_at).ToString();
		Report(_at, $"The diagram type {GraphQLDocument.Type} draws a schema, and a {what} is not part of one.");
		var depth = 0;
		var parentheses = 0;
		do
		{
			// An argument's value may hold braces, which are not the selection set's.
			parentheses += At('(') ? 1 : At(')') ? -1 : 0;
			var closes = parentheses <= 0 && At('}') && depth == 1;
			depth = parentheses > 0 ? depth : DepthAfter(_at, depth);
			_at++;
			if (closes)
			{
				return;
			}
		}
		while (_tokens[_at].Kind != GraphQLTokenKind.End
			&& !(StartsDefinition(_at) && StartsLine(_at) && _tokens[_at].Column <= _tokens[first].Column));
	}

	/// <summary>Whether the token is a keyword of a definition or an operation, with what follows one behind it.</summary>
	private readonly bool StartsDefinition(int index)
	{
		if (StartsOperation(index))
		{
			return !IsPunctuator(index, '{');
		}

		var isExtension = Is(index, "extend");
		if (isExtension && _tokens[index + 1].Line > _tokens[index].Line)
		{
			return false;
		}

		return KindOf(isExtension ? index + 1 : index) switch
		{
			null => false,
			GraphQLKind.Directive => IsPunctuator(index + (isExtension ? 2 : 1), '@'),
			GraphQLKind.Schema => IsPunctuator(index + (isExtension ? 2 : 1), '{') || IsPunctuator(index + (isExtension ? 2 : 1), '@'),
			_ => isExtension || (IsNameOnLine(index + 1) && !GoesOnInBody(index + 2)),
		};
	}

	/// <summary>
	/// Whether the token is a field or the end of a body, so the keyword and the name before it are a field with no
	/// <c>:</c> and no definition.
	/// </summary>
	private readonly bool GoesOnInBody(int index) =>
		IsPunctuator(index, '}') || (_tokens[index].Kind == GraphQLTokenKind.Name && IsPunctuator(index + 1, ':'));

	private readonly bool StartsLine(int index) => index == 0 || _tokens[index].Line > _tokens[index - 1].Line;

	/// <summary>Whether an operation or a fragment starts at the token. A query may be only its selection set.</summary>
	private readonly bool StartsOperation(int index)
	{
		if (IsPunctuator(index, '{'))
		{
			return StartsLine(index);
		}

		return Is(index, "fragment")
			? IsNameOnLine(index + 1)
			: (Is(index, "query") || Is(index, "mutation") || Is(index, "subscription"))
				&& (IsNameOnLine(index + 1)
					|| IsPunctuator(index + 1, '{')
					|| IsPunctuator(index + 1, '@')
					|| (IsPunctuator(index + 1, '(') && IsPunctuator(index + 2, '$')));
	}

	private readonly bool IsNameOnLine(int index) =>
		_tokens[index].Kind == GraphQLTokenKind.Name && _tokens[index].Line == _tokens[index - 1].Line;

	private readonly GraphQLKind? KindOf(int index) => _tokens[index].Kind != GraphQLTokenKind.Name ? null : Text(index) switch
	{
		"schema" => GraphQLKind.Schema,
		"scalar" => GraphQLKind.Scalar,
		"type" => GraphQLKind.Object,
		"interface" => GraphQLKind.Interface,
		"union" => GraphQLKind.Union,
		"enum" => GraphQLKind.Enum,
		"input" => GraphQLKind.Input,
		"directive" => GraphQLKind.Directive,
		_ => null,
	};

	private readonly bool IsLocation(int index) => _tokens[index].Kind == GraphQLTokenKind.Name && Text(index) is
		"QUERY" or "MUTATION" or "SUBSCRIPTION" or "FIELD" or "FRAGMENT_DEFINITION" or "FRAGMENT_SPREAD" or "INLINE_FRAGMENT" or "VARIABLE_DEFINITION"
		or "SCHEMA" or "SCALAR" or "OBJECT" or "FIELD_DEFINITION" or "ARGUMENT_DEFINITION" or "INTERFACE" or "UNION" or "ENUM" or "ENUM_VALUE"
		or "INPUT_OBJECT" or "INPUT_FIELD_DEFINITION" or "DIRECTIVE_DEFINITION";
}
