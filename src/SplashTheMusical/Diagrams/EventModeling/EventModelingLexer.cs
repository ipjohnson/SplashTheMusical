// Upstream grammar: packages/parser/src/language/eventmodeling/event-modeling.langium
using System.Buffers;
using System.Globalization;
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.EventModeling;

internal enum EventModelingTokenKind : byte
{
	EventModeling,
	TimeFrame,
	ResetFrame,
	Entity,
	Data,
	Note,
	Gwt,
	Given,
	When,
	Then,
	EntityType,
	DataType,
	Arrow,
	OpenReference,
	CloseReference,
	Backtick,
	Dot,
	Id,
	FrameId,
	DataInline,
	DataBlock,
	End,
}

internal readonly struct EventModelingToken(EventModelingTokenKind kind, int start, int length)
{
	public EventModelingTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;
}

/// <summary>
/// The lexer langium builds for <c>event-modeling.langium</c> at mermaid 12.3.0. The hidden <c>EM_WS</c> comes first,
/// then the keywords, longest first, then the terminals in the grammar's order:
/// <code>
/// terminal EM_ID: /[_a-zA-Z][\w_]*/;
/// terminal EM_FID: /\d{1,3}/;
/// terminal EM_DATA_INLINE: /\{(.*)\}|"(.*)"|'(.*)'/;
/// terminal EM_DATA_BLOCK: /\{[\t ]*\r?\n(?:[\S\s]*?\r?\n)?\}(?:\r?\n|(?!\S))/;
/// EM_ACC_DESCR EM_ACC_TITLE EM_TITLE, and the hidden EM_YAML EM_DIRECTIVE EM_SINGLE_LINE_COMMENT
/// hidden terminal EM_ML_COMMENT: /\/\*[\s\S]*?\*\//;
/// hidden terminal EM_SL_COMMENT: /\/\/[^\n\r]*/;
/// </code>
/// A keyword that <c>EM_ID</c> also matches gives way to a longer <c>EM_ID</c>, so a keyword is a whole word, and
/// <c>EventModelingTokenBuilder</c> lets <c>eventmodeling</c> match only before space, <c>%%</c> or the end. The
/// terminals <c>EM_ACC_DESCR</c>, <c>EM_ACC_TITLE</c> and <c>EM_TITLE</c> never match, because <c>EM_WS</c> takes
/// their leading space and <c>EM_ID</c> their word first. A character no token matches is a lexer error that skips to
/// the next place a token matches.
/// </summary>
internal ref struct EventModelingLexer
{
	private const string Keyword = "eventmodeling";

	/// <summary>The characters JavaScript's <c>.</c> does not match.</summary>
	private static readonly SearchValues<char> LineTerminators = SearchValues.Create(['\n', '\r', (char)0x2028, (char)0x2029]);

	private readonly ReadOnlySpan<char> _source;

	// The lexer asks at rising offsets, so the end of the current line and the last of each inline delimiter on it
	// are found once per line, and the end of the next data block once until it is passed.
	private int _lineEnd = -1;
	private int _lastBrace;
	private int _lastDouble;
	private int _lastSingle;
	private int _blockFrom = -1;
	private int _blockAt;

	private EventModelingLexer(ReadOnlySpan<char> source) => _source = source;

	/// <summary>
	/// Adds the tokens of <paramref name="source"/> that are not hidden, ending with
	/// <see cref="EventModelingTokenKind.End"/>, and returns the message of the first lexer error, or <c>null</c>.
	/// </summary>
	public static string? Lex(ReadOnlySpan<char> source, ref PooledList<EventModelingToken> tokens)
	{
		var lexer = new EventModelingLexer(source);
		string? error = null;
		var at = 0;
		while (at < source.Length)
		{
			if (lexer.Match(at, out var kind, out var length))
			{
				if (kind is { } visible)
				{
					tokens.Add(new EventModelingToken(visible, at, length));
				}

				at += length;
				continue;
			}

			var skipped = at + 1;
			while (skipped < source.Length && !lexer.Match(skipped, out _, out _))
			{
				skipped++;
			}

			if (error is null)
			{
				var (line, column) = TextPosition.Of(source, at);
				error = string.Create(
					CultureInfo.InvariantCulture,
					$"Lexer error on line {line}, column {column}: unexpected character: ->{source[at]}<- at offset: {at}, skipped {skipped - at} characters.");
			}

			at = skipped;
		}

		tokens.Add(new EventModelingToken(EventModelingTokenKind.End, source.Length, 0));
		return error;
	}

	/// <summary>The entity type an <c>EmModelEntityType</c> keyword names, or <c>null</c> for another word.</summary>
	public static EventModelingEntityType? EntityType(ReadOnlySpan<char> word) => word switch
	{
		"rmo" => EventModelingEntityType.Rmo,
		"readmodel" => EventModelingEntityType.ReadModel,
		"ui" => EventModelingEntityType.Ui,
		"cmd" => EventModelingEntityType.Cmd,
		"command" => EventModelingEntityType.Command,
		"evt" => EventModelingEntityType.Evt,
		"event" => EventModelingEntityType.Event,
		"pcr" => EventModelingEntityType.Pcr,
		"processor" => EventModelingEntityType.Processor,
		_ => null,
	};

	/// <summary>The keyword of <paramref name="type"/>.</summary>
	public static string EntityTypeName(EventModelingEntityType type) => type switch
	{
		EventModelingEntityType.Rmo => "rmo",
		EventModelingEntityType.ReadModel => "readmodel",
		EventModelingEntityType.Ui => "ui",
		EventModelingEntityType.Cmd => "cmd",
		EventModelingEntityType.Command => "command",
		EventModelingEntityType.Evt => "evt",
		EventModelingEntityType.Event => "event",
		EventModelingEntityType.Pcr => "pcr",
		EventModelingEntityType.Processor => "processor",
		_ => throw new ArgumentOutOfRangeException(nameof(type), type, "The entity type is not one of the grammar's EmModelEntityType keywords."),
	};

	/// <summary>The data type an <c>EmDataType</c> keyword names, or <c>null</c> for another word.</summary>
	public static EventModelingDataType? DataType(ReadOnlySpan<char> word) => word switch
	{
		"json" => EventModelingDataType.Json,
		"jsobj" => EventModelingDataType.Jsobj,
		"figma" => EventModelingDataType.Figma,
		"salt" => EventModelingDataType.Salt,
		"uri" => EventModelingDataType.Uri,
		"md" => EventModelingDataType.Md,
		"html" => EventModelingDataType.Html,
		"text" => EventModelingDataType.Text,
		_ => null,
	};

	/// <summary>The keyword of <paramref name="type"/>.</summary>
	public static string DataTypeName(EventModelingDataType type) => type switch
	{
		EventModelingDataType.Json => "json",
		EventModelingDataType.Jsobj => "jsobj",
		EventModelingDataType.Figma => "figma",
		EventModelingDataType.Salt => "salt",
		EventModelingDataType.Uri => "uri",
		EventModelingDataType.Md => "md",
		EventModelingDataType.Html => "html",
		EventModelingDataType.Text => "text",
		_ => throw new ArgumentOutOfRangeException(nameof(type), type, "The data type is not one of the grammar's EmDataType keywords."),
	};

	/// <summary>The kind of the keyword <paramref name="word"/>, or <c>null</c> when it is no keyword but <c>eventmodeling</c>.</summary>
	public static EventModelingTokenKind? KeywordKind(ReadOnlySpan<char> word) => word switch
	{
		"tf" or "timeframe" => EventModelingTokenKind.TimeFrame,
		"rf" or "resetframe" => EventModelingTokenKind.ResetFrame,
		"entity" => EventModelingTokenKind.Entity,
		"data" => EventModelingTokenKind.Data,
		"note" => EventModelingTokenKind.Note,
		"gwt" => EventModelingTokenKind.Gwt,
		"given" => EventModelingTokenKind.Given,
		"when" => EventModelingTokenKind.When,
		"then" => EventModelingTokenKind.Then,
		_ when EntityType(word) is not null => EventModelingTokenKind.EntityType,
		_ when DataType(word) is not null => EventModelingTokenKind.DataType,
		_ => null,
	};

	/// <summary>The length of <c>EM_ID</c>'s match at the start of <paramref name="text"/>, or 0.</summary>
	public static int Word(ReadOnlySpan<char> text)
	{
		if (text.IsEmpty || !(char.IsAsciiLetter(text[0]) || text[0] == '_'))
		{
			return 0;
		}

		var length = 1;
		while (length < text.Length && FlowchartText.IsWordChar(text[length]))
		{
			length++;
		}

		return length;
	}

	/// <summary>
	/// The length of <c>EM_DATA_BLOCK</c>'s match at the start of <paramref name="text"/>, or 0. The optional group is
	/// greedy, so every close after a line of the block is tried before the close right after the opening line.
	/// </summary>
	public static int DataBlock(ReadOnlySpan<char> text)
	{
		var from = -1;
		var at = 0;
		return DataBlock(text, 0, ref from, ref at);
	}

	/// <summary>The first token in langium's order that matches at <paramref name="at"/>, with a <c>null</c> kind for a hidden one.</summary>
	private bool Match(int at, out EventModelingTokenKind? kind, out int length)
	{
		var text = _source[at..];
		var c = text[0];
		kind = null;
		if (PreambleParser.IsSpace(c))
		{
			length = 1;
			while (length < text.Length && PreambleParser.IsSpace(text[length]))
			{
				length++;
			}

			return true;
		}

		if ((length = Word(text)) > 0)
		{
			var word = text[..length];
			if (word.SequenceEqual(Keyword))
			{
				var after = text[length..];
				kind = after.IsEmpty || PreambleParser.IsSpace(after[0]) || after.StartsWith("%%") ? EventModelingTokenKind.EventModeling : EventModelingTokenKind.Id;
			}
			else
			{
				kind = KeywordKind(word) ?? EventModelingTokenKind.Id;
			}

			return true;
		}

		switch (c)
		{
			case '-' when text.StartsWith("->>"):
				kind = EventModelingTokenKind.Arrow;
				length = 3;
				return true;
			case '[' when text.StartsWith("[["):
				kind = EventModelingTokenKind.OpenReference;
				length = 2;
				return true;
			case ']' when text.StartsWith("]]"):
				kind = EventModelingTokenKind.CloseReference;
				length = 2;
				return true;
			case '`':
				kind = EventModelingTokenKind.Backtick;
				length = 1;
				return true;
			case '.':
				kind = EventModelingTokenKind.Dot;
				length = 1;
				return true;
		}

		if (char.IsAsciiDigit(c))
		{
			length = 1;
			while (length < 3 && length < text.Length && char.IsAsciiDigit(text[length]))
			{
				length++;
			}

			kind = EventModelingTokenKind.FrameId;
			return true;
		}

		if (c is '{' or '"' or '\'' && (length = DataInline(at)) > 0)
		{
			kind = EventModelingTokenKind.DataInline;
			return true;
		}

		if (c == '{' && (length = DataBlock(_source, at, ref _blockFrom, ref _blockAt)) > 0)
		{
			kind = EventModelingTokenKind.DataBlock;
			return true;
		}

		if ((length = CommonTerminals.Hidden(text)) > 0)
		{
			return true;
		}

		if (text.StartsWith("/*"))
		{
			var close = text[2..].IndexOf("*/");
			length = close < 0 ? 0 : close + 4;
			return length > 0;
		}

		if (text.StartsWith("//"))
		{
			var lineEnd = text.IndexOfAny('\r', '\n');
			length = lineEnd < 0 ? text.Length : lineEnd;
			return true;
		}

		length = 0;
		return false;
	}

	/// <summary>
	/// <c>EM_DATA_INLINE</c> at <paramref name="at"/>: from the delimiter there to the last of it on the line, where
	/// JavaScript's <c>.</c> stops.
	/// </summary>
	private int DataInline(int at)
	{
		if (at >= _lineEnd)
		{
			var rest = _source[at..];
			var end = rest.IndexOfAny(LineTerminators);
			var line = end < 0 ? rest : rest[..end];
			_lineEnd = at + line.Length;
			_lastBrace = at + line.LastIndexOf('}');
			_lastDouble = at + line.LastIndexOf('"');
			_lastSingle = at + line.LastIndexOf('\'');
		}

		var last = _source[at] switch
		{
			'{' => _lastBrace,
			'"' => _lastDouble,
			_ => _lastSingle,
		};
		return last > at ? last - at + 1 : 0;
	}

	/// <summary>
	/// <c>EM_DATA_BLOCK</c> at <paramref name="at"/>. <paramref name="from"/> and <paramref name="found"/> keep the
	/// last search for a close: the first <c>\n}</c> at or after <paramref name="from"/> that a terminator follows, or
	/// -1 for none.
	/// </summary>
	private static int DataBlock(ReadOnlySpan<char> source, int at, ref int from, ref int found)
	{
		var open = at + 1;
		while (open < source.Length && source[open] is ' ' or '\t')
		{
			open++;
		}

		if (source[open..].StartsWith("\r\n"))
		{
			open += 2;
		}
		else if (open < source.Length && source[open] == '\n')
		{
			open++;
		}
		else
		{
			return 0;
		}

		if (from < 0 || from > open || (found >= 0 && found < open))
		{
			from = open;
			found = -1;
			for (var n = LineFeed(source, open); n >= 0; n = LineFeed(source, n + 1))
			{
				if (n + 1 < source.Length && source[n + 1] == '}' && Terminator(source, n + 2) > 0)
				{
					found = n;
					break;
				}
			}
		}

		if (found >= 0)
		{
			return Terminator(source, found + 2) - at;
		}

		return open < source.Length && source[open] == '}' && Terminator(source, open + 1) is var end and > 0 ? end - at : 0;
	}

	private static int LineFeed(ReadOnlySpan<char> source, int from)
	{
		var at = source[from..].IndexOf('\n');
		return at < 0 ? -1 : from + at;
	}

	/// <summary><c>(?:\r?\n|(?!\S))</c> at <paramref name="at"/>: the end of the match, or 0 when it fails.</summary>
	private static int Terminator(ReadOnlySpan<char> source, int at)
	{
		if (source[at..].StartsWith("\r\n"))
		{
			return at + 2;
		}

		if (at == source.Length || PreambleParser.IsSpace(source[at]))
		{
			return at < source.Length && source[at] == '\n' ? at + 1 : at;
		}

		return 0;
	}
}
