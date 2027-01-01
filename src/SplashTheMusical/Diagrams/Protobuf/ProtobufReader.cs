using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Schemas;
using Kind = SplashTheMusical.Diagrams.Protobuf.ProtobufTokenKind;

namespace SplashTheMusical.Diagrams.Protobuf;

/// <summary>
/// Reads a <c>.proto</c> file, after the keyword line <c>protobuf</c>, into a <see cref="ProtobufDocument"/>. It is a
/// recursive descent over the tokens of <see cref="ProtobufLexer"/>, by the language specifications of proto2, proto3
/// and editions at <c>https://protobuf.dev/reference/protobuf/</c>. Where they leave something open, it reads what
/// protobuf's own compiler <c>protoc</c> reads.
/// </summary>
/// <remarks>
/// What cannot be read is an error, and a name that one scope declares twice is one too. What a file's syntax does not
/// allow and a level can still show, such as <c>required</c> in proto3, is a warning. After an error the reader goes on
/// at the next declaration. It does not look up a type, and it does not compare the numbers of two fields.
/// </remarks>
internal ref partial struct ProtobufReader
{
	/// <summary>The most characters of a token that a problem repeats.</summary>
	private const int LongestQuoted = 40;

	private readonly ReadOnlySpan<char> _source;
	private readonly DiagramParseContext _context;
	private readonly ProtobufFile _file;
	private readonly List<MermaidDiagnostic> _problems = [];
	private readonly StringBuilder _name = new();
	private readonly StringBuilder _value = new();
	private ProtobufLexer _lexer;
	private ResourceGuard _guard;

	// Whether the file has an edition of 2024 or later.
	private bool _isEdition2024;

	// The offset of the last token with an error, so a wrong token has one.
	private int _wrongAt = -1;

	// The offset of the first token of the statement that is read.
	private int _statement;

	// The blocks with no '{' that are not read, and so leave a '}' over.
	private int _unopened;
	private bool _mayLeaveEnd;
	private bool _skipping;

	private ProtobufReader(ReadOnlySpan<char> source, int start, DiagramParseContext context)
	{
		_source = source;
		_context = context;
		_guard = ResourceGuard.Start(source, context);
		_lexer = new ProtobufLexer(source, start);
		Next();
		_file = new ProtobufFile(Current.Line, Current.Column);
	}

	public static ProtobufDocument? Read(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		ArgumentNullException.ThrowIfNull(context);
		var start = KeywordLine.After(source, Math.Min(context.BodyStart, source.Length), ProtobufDocument.Type, context);
		if (start < 0)
		{
			return null;
		}

		var reader = new ProtobufReader(source, start, context);
		reader.ReadFile();
		return reader.Report() ? new ProtobufDocument { Text = source[start..].ToString(), File = reader._file } : null;
	}

	/// <summary>Adds the problems in the order of the source, and gives whether none is an error.</summary>
	private readonly bool Report()
	{
		_problems.Sort(InSourceOrder);
		var read = true;
		foreach (var problem in _problems)
		{
			_context.Add(problem);
			read &= problem.Severity != DiagnosticSeverity.Error;
		}

		return read;
	}

	private static int InSourceOrder(MermaidDiagnostic a, MermaidDiagnostic b)
	{
		var order = a.Line.CompareTo(b.Line);
		order = order != 0 ? order : a.Column.CompareTo(b.Column);
		return order != 0 ? order : string.CompareOrdinal(a.Message, b.Message);
	}

	private readonly ProtobufToken Current => _lexer.Current;

	private readonly bool At(char symbol) => Current.Kind == Kind.Symbol && _source[Current.Start] == symbol;

	private readonly bool At(string word) => Current.Kind == Kind.Name && _lexer.Text.SequenceEqual(word);

	private void Next()
	{
		_lexer.Next();
		if (_lexer.Problem is { } problem && !_skipping)
		{
			_wrongAt = Current.Start;
			_problems.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, problem, _lexer.ProblemLine, _lexer.ProblemColumn) { Length = _lexer.ProblemLength });
		}
	}

	private readonly void Warn(string message, ProtobufToken token) => Add(DiagnosticSeverity.Warning, message, token);

	private void Error(string message, ProtobufToken token)
	{
		if (token.Start != _wrongAt)
		{
			_wrongAt = token.Start;
			Add(DiagnosticSeverity.Error, message, token);
		}
	}

	private readonly void Add(DiagnosticSeverity severity, string message, ProtobufToken token) =>
		_problems.Add(new MermaidDiagnostic(severity, message, token.Line, token.Column) { Length = token.Length });

	/// <summary>Adds an error at the current token, which is not <paramref name="what"/>, and gives <c>false</c>.</summary>
	private bool Expected(string what)
	{
		// A string with no end holds what should stand after it.
		if (!_lexer.Previous.Unterminated)
		{
			Error($"Expected {what}, not {Found()}.", Current);
		}

		return false;
	}

	private readonly string Found()
	{
		if (Current.Kind == Kind.End)
		{
			return "the end of the file";
		}

		var text = _lexer.Text;
		if (Current.Kind == Kind.Symbol && text[0] is < ' ' or > '~')
		{
			return $"the character U+{(text.Length == 2 ? char.ConvertToUtf32(text[0], text[1]) : text[0]).ToString("X4", System.Globalization.CultureInfo.InvariantCulture)}";
		}

		return text.Length > LongestQuoted ? $"'{text[..LongestQuoted].ToString()}…'" : $"'{text.ToString()}'";
	}

	private bool Take(char symbol, string what)
	{
		if (!At(symbol))
		{
			return Expected(what);
		}

		Next();
		return true;
	}

	private bool TakeName(string what, out ProtobufToken token)
	{
		token = Current;
		if (Current.Kind != Kind.Name)
		{
			return Expected(what);
		}

		Next();
		return true;
	}

	private readonly string TextOf(ProtobufToken token) => _source.Slice(token.Start, token.Length).ToString();

	/// <summary>Ends a declaration with its <c>;</c>, and gives <c>false</c> when what stands there is not the next declaration.</summary>
	private bool End(ProtobufDeclaration declaration)
	{
		if (At(';'))
		{
			Next();
			DescribeAfter(declaration);
			return true;
		}

		Expected("';'");
		return Current.Line > _lexer.Previous.Line && (Current.Kind == Kind.Name || At('}'));
	}

	private readonly void DescribeAfter(ProtobufDeclaration declaration)
	{
		if (_lexer.CommentAfter() is { } comment)
		{
			declaration.Description = declaration.Description is { } above ? $"{above}\n{comment}" : comment;
		}
	}

	/// <summary>
	/// Reads the <c>{</c> of a declaration. Without one it gives <c>false</c>, or it reads on as if it were there when the
	/// next line starts with a word, and then <paramref name="assumed"/> is <c>true</c>.
	/// </summary>
	private bool Open(ProtobufDeclaration declaration, out bool assumed)
	{
		assumed = false;
		if (At('{'))
		{
			Next();
			DescribeAfter(declaration);
			return true;
		}

		Expected("'{'");
		assumed = Current.Kind == Kind.Name && Current.Line > _lexer.Previous.Line;
		_mayLeaveEnd = !assumed && !At(';');
		return assumed;
	}

	/// <summary>Whether the block of <paramref name="declaration"/> ends here, at its <c>}</c> or at the end of the file.</summary>
	private bool Close(ProtobufDeclaration declaration, string what, bool assumed)
	{
		SkipUnopenedEnds();
		_statement = Current.Start;
		if (At('}'))
		{
			Next();
			if (_lexer.Previous.Line == declaration.Line)
			{
				DescribeAfter(declaration);
			}

			return true;
		}

		if (Current.Kind != Kind.End)
		{
			return false;
		}

		if (assumed || _unopened > 0)
		{
			_wrongAt = Current.Start;
		}

		Error($"The {what} '{declaration.Name}' of line {declaration.Line} has no '}}' at its end.", Current);
		return true;
	}

	/// <summary>Takes each <c>}</c> of a block whose missing <c>{</c> is an error already.</summary>
	private void SkipUnopenedEnds()
	{
		while (_unopened > 0 && At('}'))
		{
			_unopened--;
			Next();
		}
	}

	/// <summary>Ends one statement of a block or of the file, and skips the rest of one that was not read.</summary>
	private void EndStatement(bool read)
	{
		if (!read)
		{
			_unopened += !SkipStatement() && _mayLeaveEnd ? 1 : 0;
		}

		_mayLeaveEnd = false;
		_guard.Statement(_lexer.Cursor);
	}

	/// <summary>
	/// Skips to the next declaration: after the <c>;</c> or the block that ends this one, or to the <c>}</c> around it or
	/// a line that starts with the keyword of a declaration. It gives whether it skipped a block.
	/// </summary>
	private bool SkipStatement()
	{
		if (IsEndInString())
		{
			return false;
		}

		var block = false;
		var braces = 0;
		_skipping = true;
		while (Current.Kind != Kind.End)
		{
			if (braces == 0 && Current.Start > _statement && Current.Line > _lexer.Previous.Line && Current.Kind == Kind.Name && IsDeclaration(_lexer.Text))
			{
				break;
			}

			if (At('{'))
			{
				braces++;
			}
			else if (At('}'))
			{
				if (braces == 0)
				{
					break;
				}

				braces--;
				if (braces == 0)
				{
					block = true;
					_skipping = false;
					Next();

					// The block was the value of an option.
					if (!At(';') && !At(',') && !At(']'))
					{
						break;
					}

					_skipping = true;
					continue;
				}
			}
			else if (braces == 0 && At(';'))
			{
				_skipping = false;
				Next();
				break;
			}

			Next();
		}

		_skipping = false;
		return block;
	}

	/// <summary>Whether the token before this one is a string with no end that holds the <c>;</c> of its statement.</summary>
	private readonly bool IsEndInString()
	{
		var before = _lexer.Previous;
		return before.Unterminated && _source.Slice(before.Start, before.Length).TrimEnd().EndsWith(";");
	}

	private static bool IsDeclaration(ReadOnlySpan<char> word) => word switch
	{
		"import" or "package" or "option" or "message" or "enum" or "service" or "extend" => true,
		"oneof" or "rpc" or "reserved" or "extensions" => true,
		_ => false,
	};

	/// <summary>Counts <paramref name="name"/> as declared in <paramref name="scope"/>, and refuses a second one.</summary>
	private void Declare(HashSet<string> scope, string name, ProtobufToken token, string where)
	{
		if (!scope.Add(name))
		{
			Error($"{where} declares '{name}' twice.", token);
		}
	}

	private void ReadFile()
	{
		if (At("syntax") || At("edition"))
		{
			EndStatement(ReadSyntax());
		}

		var names = new HashSet<string>(StringComparer.Ordinal);
		while (Current.Kind != Kind.End)
		{
			_statement = Current.Start;
			if (At('}'))
			{
				Error("The '}' has no '{' before it.", Current);
				Next();
			}
			else
			{
				EndStatement(ReadFileStatement(names));
			}

			SkipUnopenedEnds();
		}
	}

	private bool ReadFileStatement(HashSet<string> names)
	{
		if (At(';'))
		{
			Next();
			return true;
		}

		if (Current.Kind == Kind.Name)
		{
			switch (_lexer.Text)
			{
				case "import":
					return ReadImport();
				case "package":
					return ReadPackage();
				case "service":
					return ReadService(names);
				case "syntax" or "edition":
					Error($"The {TextOf(Current)} line is the first line of a file, before every other declaration.", Current);
					return false;
			}
		}

		return ReadScopeStatement(_file, names, "The file", 0, out var read)
			? read
			: Expected("a declaration, such as 'message', 'enum' or 'service'");
	}

	private bool ReadSyntax()
	{
		var isEdition = At("edition");
		var first = Current;
		var description = _lexer.CommentAbove();
		Next();
		if (!Take('=', "'='"))
		{
			return false;
		}

		var value = Current;
		if (!TakeString(isEdition ? "an edition in quotes, such as \"2023\"" : "\"proto2\" or \"proto3\"", out var name))
		{
			return false;
		}

		if (isEdition)
		{
			_file.Syntax = ProtobufSyntax.Edition;
			_isEdition2024 = string.CompareOrdinal(name, "2024") >= 0;
			if (name.Length != 4 || name.AsSpan().ContainsAnyExceptInRange('0', '9') || string.CompareOrdinal(name, "2023") < 0)
			{
				Error($"An edition is a year from 2023 on, such as \"2023\", and '{name}' is none.", value);
			}
		}
		else
		{
			_file.Syntax = name == "proto2" ? ProtobufSyntax.Proto2 : ProtobufSyntax.Proto3;
			if (name is not ("proto2" or "proto3"))
			{
				Error($"The syntax is \"proto2\" or \"proto3\", and not '{name}'. A later version of the language is an edition.", value);
			}
		}

		var line = new ProtobufDeclaration(name, first.Line, first.Column) { Description = description };
		_file.SyntaxLine = line;
		return End(line);
	}

	private bool ReadImport()
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		Next();
		string? modifier = null;
		if (Current.Kind == Kind.Name && _lexer.Text is "public" or "weak" or "option")
		{
			modifier = TextOf(Current);
			if (modifier == "option" && !_isEdition2024)
			{
				Warn("'import option' needs edition 2024 or later.", Current);
			}
			else if (modifier == "weak" && _isEdition2024)
			{
				Warn("Edition 2024 and later have no 'import weak'. They have 'import option'.", Current);
			}

			Next();
		}

		if (!TakeString("the path of a file in quotes", out var path))
		{
			return false;
		}

		var import = new ProtobufImport(path, first.Line, first.Column) { Modifier = modifier, Description = description };
		_file.Imports.Add(import);
		return End(import);
	}

	private bool ReadPackage()
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		if (_file.Package is { } other)
		{
			Error($"The file has the package '{other.Name}' from line {other.Line} on, and a file has one package.", first);
		}

		Next();
		_name.Clear();
		if (!TakeFullName("the name of the package", dotFirst: false))
		{
			return false;
		}

		var package = new ProtobufDeclaration(_name.ToString(), first.Line, first.Column) { Description = description };
		_file.Package ??= package;
		return End(package);
	}

	/// <summary>
	/// Adds names with dots between them, such as <c>shop.orders</c>, to <see cref="_name"/>. <paramref name="dotFirst"/>
	/// lets a dot stand before them.
	/// </summary>
	private bool TakeFullName(string what, bool dotFirst)
	{
		if (dotFirst && At('.'))
		{
			_name.Append('.');
			Next();
		}

		return TakeNamePart(what) && TakeNameParts();
	}

	/// <summary>Adds each dot and the name after it to <see cref="_name"/>.</summary>
	private bool TakeNameParts()
	{
		while (At('.'))
		{
			_name.Append('.');
			Next();
			if (!TakeNamePart("a name after the '.'"))
			{
				return false;
			}
		}

		return true;
	}

	private bool TakeNamePart(string what)
	{
		if (!TakeName(what, out var part))
		{
			return false;
		}

		_name.Append(_source.Slice(part.Start, part.Length));
		return true;
	}

	/// <summary>
	/// Reads a string, or several in a row, which are one. <paramref name="text"/> is what stands between the quotes, with
	/// each escape as it is written.
	/// </summary>
	private bool TakeString(string what, out string text)
	{
		text = "";
		if (Current.Kind != Kind.String)
		{
			return Expected(what);
		}

		_name.Clear();
		while (Current.Kind == Kind.String)
		{
			_name.Append(_source.Slice(Current.Start + 1, Current.Length - (Current.Unterminated ? 1 : 2)));
			Next();
		}

		text = _name.ToString();
		return true;
	}

	/// <summary>Reads an option of a line of its own, such as <c>option deprecated = true;</c>.</summary>
	private bool ReadOptionStatement(List<ProtobufOption> options)
	{
		var first = Current;
		var description = _lexer.CommentAbove();
		Next();
		return ReadOption(options, first, description) && End(options[^1]);
	}

	/// <summary>Reads the options in <c>[</c> and <c>]</c> after a declaration, when it has any.</summary>
	private bool ReadOptionList(List<ProtobufOption> options)
	{
		if (!At('['))
		{
			return true;
		}

		do
		{
			Next();
			if (!ReadOption(options, Current, null))
			{
				return false;
			}
		}
		while (At(','));

		return Take(']', "',' or ']'");
	}

	private bool ReadOption(List<ProtobufOption> options, ProtobufToken first, string? description)
	{
		_name.Clear();
		while (true)
		{
			if (At('('))
			{
				_name.Append('(');
				Next();
				if (!TakeFullName("the name of an option", dotFirst: true) || !Take(')', "')'"))
				{
					return false;
				}

				_name.Append(')');
			}
			else if (!TakeNamePart("the name of an option"))
			{
				return false;
			}

			if (!At('.'))
			{
				break;
			}

			_name.Append('.');
			Next();
		}

		var name = _name.ToString();
		if (!Take('=', "'='") || !ReadValue(name))
		{
			return false;
		}

		options.Add(new ProtobufOption(name, _value.ToString(), first.Line, first.Column) { Description = description });
		return true;
	}

	/// <summary>Reads the value of the option <paramref name="name"/> into <see cref="_value"/>.</summary>
	private bool ReadValue(string name)
	{
		_value.Clear();
		if (At('{'))
		{
			return ReadAggregate(name);
		}

		var signed = At('-') || At('+');
		if (signed)
		{
			TakeValue();
		}

		switch (Current.Kind)
		{
			case Kind.Integer or Kind.Float:
				TakeValue();
				return true;
			case Kind.Name when !signed || _lexer.Text is "inf" or "nan":
				TakeValue();
				while (!signed && At('.'))
				{
					TakeValue();
					if (Current.Kind != Kind.Name)
					{
						return Expected("a name after the '.'");
					}

					TakeValue();
				}

				return true;
			case Kind.String when !signed:
				while (Current.Kind == Kind.String)
				{
					TakeValue();
				}

				return true;
			default:
				return Expected(signed ? "a number" : $"the value of the option '{name}'");
		}
	}

	/// <summary>Reads a value in braces, which is a message in protobuf's text format, to the <c>}</c> that ends it.</summary>
	private bool ReadAggregate(string name)
	{
		var line = Current.Line;
		var braces = 0;
		do
		{
			if (Current.Kind == Kind.End)
			{
				Error($"The value of the option '{name}' of line {line} has no '}}' at its end.", Current);
				return false;
			}

			braces += At('{') ? 1 : At('}') ? -1 : 0;
			TakeValue();
			if (IsEndInString())
			{
				return false;
			}
		}
		while (braces > 0);

		return true;
	}

	private void TakeValue()
	{
		if (_value.Length > 0 && Current.Start > _lexer.Previous.End)
		{
			_value.Append(' ');
		}

		_value.Append(_lexer.Text);
		Next();
	}
}
