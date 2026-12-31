// Upstream grammar: packages/mermaid/src/diagrams/user-journey/parser/journey.jison
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>The terminals of <c>journey.jison</c>, named as the grammar names them.</summary>
internal enum JourneyTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, after <see cref="Eof"/> or where an exclusive condition reaches the end of the input.</summary>
	End,

	/// <summary><c>EOF</c>, which the <c>&lt;&lt;EOF&gt;&gt;</c> rule returns at the end of the input.</summary>
	Eof,

	/// <summary>A rule whose action returns no token. The lexer never hands it out.</summary>
	Skip,
	Newline,
	Journey,

	/// <summary><c>title</c>: <c>title</c>, one character of <c>\s</c> and the text after it.</summary>
	Title,
	AccTitle,
	AccTitleValue,
	AccDescr,
	AccDescrValue,
	AccDescrMultilineValue,

	/// <summary><c>section</c>: <c>section</c>, one character of <c>\s</c> and the name after it.</summary>
	Section,

	/// <summary><c>taskName</c>: <c>[^#:\n;]+</c>.</summary>
	TaskName,

	/// <summary><c>taskData</c>: <c>:</c> and <c>[^#\n;]+</c>. The token holds the text after the <c>:</c>.</summary>
	TaskData,

	/// <summary>A <c>:</c> that no text follows. No grammar rule accepts it.</summary>
	Colon,

	/// <summary><c>INVALID</c>: a <c>;</c>, the one character no other rule takes. No grammar rule accepts it.</summary>
	Invalid,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct JourneyToken(JourneyTokenKind kind, int start, int length)
{
	public JourneyTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>journey.jison</c> at mermaid 12.3.0. jison tries the rules of the current start condition in the
/// order the grammar lists them and takes the first that matches. The grammar is <c>case-insensitive</c>, which folds
/// ASCII letters only, and jison adds <c>\b</c> after <c>journey</c>, the one rule that ends in a letter. Each start
/// condition is a method that checks its rules in that order, and every condition but the first is exclusive, so only
/// the first has the <c>&lt;&lt;EOF&gt;&gt;</c> rule. The rules of the first condition are, in order:
/// <code>
/// \%%(?!\{)[^\n]*         skip
/// [^\}]\%\%[^\n]*         skip, with the character before the comment
/// [\n]+                   NEWLINE
/// \s+                     skip
/// \#[^\n]*                skip
/// "journey"               journey
/// "title"\s[^#\n;]+       title
/// accTitle\s*":"\s*       begin acc_title, acc_title          (acc_title: (?!\n|;|#)*[^\n]* popState, acc_title_value)
/// accDescr\s*":"\s*       begin acc_descr, acc_descr          (acc_descr: (?!\n|;|#)*[^\n]* popState, acc_descr_value)
/// accDescr\s*"{"\s*       begin acc_descr_multiline           ([\}] popState; [^\}]* acc_descr_multiline_value)
/// "section"\s[^#:\n;]+    section
/// [^#:\n;]+               taskName
/// ":"[^#\n;]+             taskData
/// ":"                     :
/// &lt;&lt;EOF&gt;&gt;                 EOF
/// .                       INVALID
/// </code>
/// jison compiles the first rule's <c>\%%</c> to one <c>%</c>, so a <c>%</c> that no <c>{</c> follows starts a
/// comment. The second rule skips a character other than <c>}</c> that <c>%%</c> follows, a line break too, and the
/// rest of its line. The value rules' <c>(?!\n|;|#)*</c> compiles to a lookahead that may repeat no times, so the value runs
/// to the end of its line. <c>\s</c> is JavaScript's, so the <c>\s</c> after <c>title</c> or <c>section</c> may be a
/// line break. As jison does, the lexer marks itself done when it starts on the end of the input, still tries the
/// rules there, and returns <c>$end</c> from then on.
/// </summary>
internal ref struct JourneyLexer
{
	private const byte Initial = 0;
	private const byte AccTitleCondition = 1;
	private const byte AccDescrCondition = 2;
	private const byte AccDescrMultiline = 3;

	private readonly ReadOnlySpan<char> _text;
	private PooledBytes _conditions;
	private int _at;
	private bool _done;

	private JourneyLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_conditions = new PooledBytes(4);
		_conditions.Add(Initial);
	}

	/// <summary>Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="JourneyTokenKind.End"/>.</summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<JourneyToken> tokens)
	{
		var lexer = new JourneyLexer(text);
		try
		{
			while (true)
			{
				var token = lexer.Next();
				tokens.Add(token);
				if (token.Kind == JourneyTokenKind.End)
				{
					return;
				}
			}
		}
		finally
		{
			lexer._conditions.Dispose();
		}
	}

	private readonly byte Condition => _conditions[_conditions.Count - 1];

	private void Push(byte condition) => _conditions.Add(condition);

	// jison's popState leaves the first condition in place.
	private void Pop()
	{
		if (_conditions.Count > 1)
		{
			_conditions.Truncate(_conditions.Count - 1);
		}
	}

	private JourneyToken Next()
	{
		while (true)
		{
			if (_done)
			{
				return new JourneyToken(JourneyTokenKind.End, _text.Length, 0);
			}

			if (_at >= _text.Length)
			{
				_done = true;
			}

			var token = Condition switch
			{
				Initial => InitialRule(),
				AccTitleCondition => LineValue(JourneyTokenKind.AccTitleValue),
				AccDescrCondition => LineValue(JourneyTokenKind.AccDescrValue),
				_ => MultilineRule(),
			};
			if (token.Kind != JourneyTokenKind.Skip)
			{
				return token;
			}
		}
	}

	private JourneyToken Take(JourneyTokenKind kind, int length)
	{
		var token = new JourneyToken(kind, _at, length);
		_at += length;
		return token;
	}

	private JourneyToken Skip(int length)
	{
		_at += length;
		return new JourneyToken(JourneyTokenKind.Skip, _at, 0);
	}

	private JourneyToken InitialRule()
	{
		var text = _text;
		var at = _at;
		if (at >= text.Length)
		{
			return Take(JourneyTokenKind.Eof, 0);
		}

		var c = text[at];
		var next = At(at + 1);
		if (c == '%' && next != '{')
		{
			return Skip(LineEnd(at) - at);
		}

		if (c != '}' && next == '%' && At(at + 2) == '%')
		{
			return Skip(LineEnd(at + 3) - at);
		}

		if (c == '\n')
		{
			var end = at;
			while (end < text.Length && text[end] == '\n')
			{
				end++;
			}

			return Take(JourneyTokenKind.Newline, end - at);
		}

		if (PreambleParser.IsSpace(c))
		{
			return Skip(SkipSpace(at) - at);
		}

		if (c == '#')
		{
			return Skip(LineEnd(at) - at);
		}

		if (GanttLexer.IsKeyword(text, at, "journey") && !IsWordChar(At(at + "journey".Length)))
		{
			return Take(JourneyTokenKind.Journey, "journey".Length);
		}

		if (ValueLength(at, "title", colonEnds: false) is > 0 and var title)
		{
			return Take(JourneyTokenKind.Title, title);
		}

		if (GanttLexer.IsKeyword(text, at, "acctitle"))
		{
			var end = SkipSpace(at + "acctitle".Length);
			if (At(end) == ':')
			{
				Push(AccTitleCondition);
				return Take(JourneyTokenKind.AccTitle, SkipSpace(end + 1) - at);
			}
		}

		if (GanttLexer.IsKeyword(text, at, "accdescr"))
		{
			var end = SkipSpace(at + "accdescr".Length);
			if (At(end) == ':')
			{
				Push(AccDescrCondition);
				return Take(JourneyTokenKind.AccDescr, SkipSpace(end + 1) - at);
			}

			if (At(end) == '{')
			{
				Push(AccDescrMultiline);
				return Skip(SkipSpace(end + 1) - at);
			}
		}

		if (ValueLength(at, "section", colonEnds: true) is > 0 and var section)
		{
			return Take(JourneyTokenKind.Section, section);
		}

		if (c is not (':' or ';'))
		{
			return Take(JourneyTokenKind.TaskName, RunLength(at, colonEnds: true));
		}

		if (c == ';')
		{
			return Take(JourneyTokenKind.Invalid, 1);
		}

		var data = RunLength(at + 1, colonEnds: false);
		if (data > 0)
		{
			_at = at + 1;
			return Take(JourneyTokenKind.TaskData, data);
		}

		return Take(JourneyTokenKind.Colon, 1);
	}

	/// <summary><c>(?!\n|;|#)*[^\n]*</c>, which pops the condition.</summary>
	private JourneyToken LineValue(JourneyTokenKind kind)
	{
		Pop();
		return Take(kind, LineEnd(_at) - _at);
	}

	/// <summary><c>[\}]</c>, which pops the condition, then <c>[^\}]*</c>.</summary>
	private JourneyToken MultilineRule()
	{
		if (At(_at) == '}')
		{
			Pop();
			return Skip(1);
		}

		var close = _text[_at..].IndexOf('}');
		return Take(JourneyTokenKind.AccDescrMultilineValue, close < 0 ? _text.Length - _at : close);
	}

	/// <summary>
	/// The length of <c>keyword\s[^#\n;]+</c> at <paramref name="at"/>, or of <c>keyword\s[^#:\n;]+</c> when
	/// <paramref name="colonEnds"/> is true, or 0.
	/// </summary>
	private readonly int ValueLength(int at, string keyword, bool colonEnds)
	{
		if (!GanttLexer.IsKeyword(_text, at, keyword) || !PreambleParser.IsSpace(At(at + keyword.Length)))
		{
			return 0;
		}

		var start = at + keyword.Length + 1;
		var length = RunLength(start, colonEnds);
		return length > 0 ? start + length - at : 0;
	}

	/// <summary>The length of <c>[^#\n;]*</c> at <paramref name="at"/>, or of <c>[^#:\n;]*</c> when <paramref name="colonEnds"/> is true.</summary>
	private readonly int RunLength(int at, bool colonEnds)
	{
		var end = at;
		while (end < _text.Length && _text[end] is not ('#' or '\n' or ';') && !(colonEnds && _text[end] == ':'))
		{
			end++;
		}

		return end - at;
	}

	private readonly char At(int at) => at < _text.Length ? _text[at] : '\0';

	private readonly int SkipSpace(int at)
	{
		while (at < _text.Length && PreambleParser.IsSpace(_text[at]))
		{
			at++;
		}

		return at;
	}

	private readonly int LineEnd(int at)
	{
		if (at >= _text.Length)
		{
			return _text.Length;
		}

		var end = _text[at..].IndexOf('\n');
		return end < 0 ? _text.Length : at + end;
	}

	/// <summary>JavaScript's <c>\w</c>.</summary>
	private static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
