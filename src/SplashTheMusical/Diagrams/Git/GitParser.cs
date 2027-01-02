// Upstream grammar: packages/parser/src/language/gitGraph/gitGraph.langium
// Upstream grammar: packages/parser/src/language/gitGraph/reference.langium
// Upstream grammar: packages/parser/src/language/common/common.langium
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;
using Kind = SplashTheMusical.Diagrams.Git.GitTokenKind;

namespace SplashTheMusical.Diagrams.Git;

/// <summary>
/// The parser of <c>packages/parser/src/language/gitGraph/gitGraph.langium</c> at mermaid 12.3.0, over the tokens of
/// <see cref="GitLexer"/>:
/// <code>
/// entry GitGraph: NEWLINE* ('gitGraph' | 'gitGraph' ':' | 'gitGraph:' | ('gitGraph' Direction ':'))
///   (NEWLINE | TitleAndAccessibilities | statements+=Statement)*;
/// Statement: Commit | Branch | Merge | Checkout | CherryPicking;
/// Direction: dir=('LR' | 'TB' | 'BT');
/// Commit: 'commit' ('id:' id=STRING | 'msg:'? message=STRING | 'tag:' tags+=STRING
///   | 'type:' type=('NORMAL' | 'REVERSE' | 'HIGHLIGHT'))* EOL;
/// Branch: 'branch' name=(REFERENCE|STRING) ('order:' order=INT)? EOL;
/// Merge: 'merge' branch=(REFERENCE|STRING) ('id:' id=STRING | 'tag:' tags+=STRING
///   | 'type:' type=('NORMAL' | 'REVERSE' | 'HIGHLIGHT'))* EOL;
/// Checkout: ('checkout'|'switch') branch=(REFERENCE|STRING) EOL;
/// CherryPicking: 'cherry-pick' ('id:' id=STRING | 'tag:' tags+=STRING | 'parent:' parent=STRING)* EOL;
/// fragment TitleAndAccessibilities: ((accDescr=ACC_DESCR | accTitle=ACC_TITLE | title=TITLE) EOL)+;
/// EOL: NEWLINE+ | EOF;
/// </code>
/// A repeated assignment keeps the last value. The text is prepared as mermaid.js prepares every diagram's, by
/// <see cref="FlowchartText.Prepare"/>, and the whole of it is lexed first. mermaid.js refuses the parse on any lexer
/// or parser error. After the parse, <c>gitGraphParser.ts</c>'s <c>populate</c> runs each statement through the db,
/// which <see cref="GitDb"/> ports, and mermaid.js refuses the first statement the db throws on. The parser runs the db
/// as it goes and reports its error only when the whole text parses.
/// </summary>
internal ref struct GitParser
{
	private readonly ReadOnlySpan<char> _text;
	private readonly ReadOnlySpan<GitToken> _tokens;
	private readonly GitDocument _document;
	private ResourceGuard _guard;
	private SourceCursor _cursor;
	private AnnotationReader _annotations;
	private int _at;
	private string? _error;
	private int _errorAt;
	private string? _dbError;

	private GitDb _db;
	private PooledStringTable _names;
	private PooledChars _value;
	private PooledChars _restored;

	private GitParser(ReadOnlySpan<char> source, ReadOnlySpan<char> text, ReadOnlySpan<GitToken> tokens, DiagramParseContext context, GitDocument document)
	{
		_text = text;
		_tokens = tokens;
		_document = document;
		_guard = ResourceGuard.Start(text, context);
		_cursor = new SourceCursor(text);
		_annotations = new AnnotationReader(source, text, context, GitAnnotations.Words);
		_db = GitDb.Start();
	}

	public static GitDocument? Parse(ReadOnlySpan<char> source, DiagramParseContext context)
	{
		var body = source[context.BodyStart..];
		var text = new PooledChars(body.Length + 16);
		var tokens = new PooledList<GitToken>(32);
		try
		{
			FlowchartText.Prepare(body, ref text, foldSpaceAfterBraces: false);
			var lexerError = GitLexer.Lex(text.AsSpan(), 0, ref tokens);
			var document = new GitDocument();
			var parser = new GitParser(source, text.AsSpan(), tokens.AsSpan(), context, document);
			try
			{
				var parsed = parser.ParseGitGraph();
				if (lexerError is not null || !parsed)
				{
					parser.Report(source, context, lexerError);
					return null;
				}

				if (parser._dbError is { } error)
				{
					var (line, column) = TextPosition.Of(source, context.BodyStart);
					context.AddError(error, line, column);
					return null;
				}

				parser._annotations.Finish(document);
				GitAnnotations.Check(document, context);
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
		_db.Dispose();
		_names.Dispose();
		_value.Dispose();
		_restored.Dispose();
		_annotations.Dispose();
	}

	private readonly GitToken Current => _tokens[_at];

	private readonly Kind Peek => _tokens[_at].Kind;

	private GitToken Take()
	{
		var token = _tokens[_at];
		_at = Math.Min(_at + 1, _tokens.Length - 1);
		return token;
	}

	private bool ParseGitGraph()
	{
		SkipNewLines();
		_annotations.ReadPreamble();
		if (!ParseHeader())
		{
			return false;
		}

		while (true)
		{
			switch (Peek)
			{
				case Kind.NewLine:
					_ = Take();
					continue;
				case Kind.AccDescr or Kind.AccTitle or Kind.Title:
					_ = _annotations.Above(Current.Start, AnnotationWords.Setting);
					if (!ParseTitleOrAccessibility())
					{
						return false;
					}

					break;
				case Kind.Commit or Kind.Branch or Kind.Merge or Kind.Checkout or Kind.Switch or Kind.CherryPick:
					var above = _annotations.Above(Current.Start, GitAnnotations.PlaceOf(Peek));
					if (ParseStatement() is not { } statement)
					{
						return false;
					}

					statement.Annotations = above;
					_document.Statements.Add(statement);
					_guard.Elements(_document.Statements.Count, _cursor);
					if (_dbError is null)
					{
						_dbError = _db.Apply(statement, _document.Statements.Count - 1);
					}

					break;
				case Kind.End:
					return true;
				default:
					return Fail("Expecting token of type 'EOF' but found");
			}

			_cursor.Advance(Math.Min(Current.Start, _text.Length) - _cursor.Position);
			_guard.Statement(_cursor);
		}
	}

	/// <summary><c>'gitGraph' | 'gitGraph' ':' | 'gitGraph:' | ('gitGraph' Direction ':')</c>.</summary>
	private bool ParseHeader()
	{
		if (Peek == Kind.GitGraphColon)
		{
			_ = Take();
			return true;
		}

		if (Peek != Kind.GitGraph)
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [gitGraph]\n  2. [gitGraph, :]\n  3. [gitGraph:]\n  4. [gitGraph, LR, :]\n  5. [gitGraph, TB, :]\n  6. [gitGraph, BT, :]\nbut found:");
		}

		_ = Take();
		if (Peek == Kind.Colon)
		{
			_ = Take();
			return true;
		}

		if (Peek is Kind.LR or Kind.TB or Kind.BT)
		{
			var direction = Take().Kind;
			_document.Direction = direction switch
			{
				Kind.TB => GitDirection.TB,
				Kind.BT => GitDirection.BT,
				_ => GitDirection.LR,
			};
			if (Peek != Kind.Colon)
			{
				return Fail("Expecting token of type ':' but found");
			}

			_ = Take();
		}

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

	private GitStatement? ParseStatement()
	{
		var keyword = Take().Kind;
		GitStatement? statement = keyword switch
		{
			Kind.Commit => ParseCommit(),
			Kind.Branch => ParseBranch(),
			Kind.Merge => ParseMerge(),
			Kind.Checkout or Kind.Switch => ParseName() is { } name ? new GitCheckout(name) : null,
			_ => ParseCherryPick(),
		};
		return statement is not null && ParseEndOfLine() ? statement : null;
	}

	private GitCommit? ParseCommit()
	{
		var commit = new GitCommit();
		while (true)
		{
			switch (Peek)
			{
				case Kind.Id:
					_ = Take();
					if ((commit.Id = ParseString(name: true)) is null)
					{
						return null;
					}

					break;
				case Kind.Msg:
					_ = Take();
					if ((commit.Message = ParseString(name: false)) is null)
					{
						return null;
					}

					break;
				case Kind.String:
					commit.Message = ParseString(name: false);
					break;
				case Kind.Tag:
					_ = Take();
					if (ParseString(name: false) is not { } tag)
					{
						return null;
					}

					commit.Tags.Add(tag);
					break;
				case Kind.Type:
					_ = Take();
					if (ParseType() is not { } type)
					{
						return null;
					}

					commit.Type = type;
					break;
				default:
					return commit;
			}
		}
	}

	private GitBranch? ParseBranch()
	{
		if (ParseName() is not { } name)
		{
			return null;
		}

		var branch = new GitBranch(name);
		if (Peek == Kind.Order)
		{
			_ = Take();
			if (Peek != Kind.Int)
			{
				Fail("Expecting token of type 'INT' but found");
				return null;
			}

			var order = Take();
			branch.Order = double.Parse(_text.Slice(order.Start, order.Length), NumberStyles.None, CultureInfo.InvariantCulture);
		}

		return branch;
	}

	private GitMerge? ParseMerge()
	{
		if (ParseName() is not { } name)
		{
			return null;
		}

		var merge = new GitMerge(name);
		while (true)
		{
			switch (Peek)
			{
				case Kind.Id:
					_ = Take();
					if ((merge.Id = ParseString(name: true)) is null)
					{
						return null;
					}

					break;
				case Kind.Tag:
					_ = Take();
					if (ParseString(name: false) is not { } tag)
					{
						return null;
					}

					merge.Tags.Add(tag);
					break;
				case Kind.Type:
					_ = Take();
					if (ParseType() is not { } type)
					{
						return null;
					}

					merge.Type = type;
					break;
				default:
					return merge;
			}
		}
	}

	private GitCherryPick? ParseCherryPick()
	{
		var cherryPick = new GitCherryPick();
		while (true)
		{
			switch (Peek)
			{
				case Kind.Id:
					_ = Take();
					if ((cherryPick.Id = ParseString(name: true)) is null)
					{
						return null;
					}

					break;
				case Kind.Tag:
					_ = Take();
					if (ParseString(name: false) is not { } tag)
					{
						return null;
					}

					cherryPick.Tags.Add(tag);
					break;
				case Kind.Parent:
					_ = Take();
					if ((cherryPick.Parent = ParseString(name: true)) is null)
					{
						return null;
					}

					break;
				default:
					return cherryPick;
			}
		}
	}

	/// <summary><c>REFERENCE | STRING</c>: a branch name, interned.</summary>
	private string? ParseName()
	{
		if (Peek == Kind.Reference)
		{
			var token = Take();
			return _names[_names.GetOrAdd(_text.Slice(token.Start, token.Length))];
		}

		if (Peek == Kind.String)
		{
			return ParseString(name: true);
		}

		Fail("Expecting: one of these possible Token sequences:\n  1. [REFERENCE]\n  2. [STRING]\nbut found:");
		return null;
	}

	/// <summary>A <c>STRING</c>'s value. A name, such as a commit id, is interned, so each distinct one is one string.</summary>
	private string? ParseString(bool name)
	{
		if (Peek != Kind.String)
		{
			Fail("Expecting token of type 'STRING' but found");
			return null;
		}

		var token = Take();
		_value.Truncate(0);
		CommonTerminals.StringValue(_text.Slice(token.Start, token.Length), ref _value);
		if (!name)
		{
			return Store();
		}

		ReadOnlySpan<char> value = _value.AsSpan();
		if (FlowchartText.HasPlaceholder(value))
		{
			_restored.Truncate(0);
			FlowchartText.Restore(value, ref _restored);
			value = _restored.AsSpan();
		}

		return _names[_names.GetOrAdd(value)];
	}

	private GitCommitType? ParseType()
	{
		switch (Peek)
		{
			case Kind.Normal:
				_ = Take();
				return GitCommitType.Normal;
			case Kind.Reverse:
				_ = Take();
				return GitCommitType.Reverse;
			case Kind.Highlight:
				_ = Take();
				return GitCommitType.Highlight;
			default:
				Fail("Expecting: one of these possible Token sequences:\n  1. [NORMAL]\n  2. [REVERSE]\n  3. [HIGHLIGHT]\nbut found:");
				return null;
		}
	}

	/// <summary><c>EOL: NEWLINE+ | EOF</c>.</summary>
	private bool ParseEndOfLine()
	{
		if (Peek == Kind.End)
		{
			return true;
		}

		if (Peek != Kind.NewLine)
		{
			return Fail("Expecting: one of these possible Token sequences:\n  1. [NEWLINE]\n  2. [EOF]\nbut found:");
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
