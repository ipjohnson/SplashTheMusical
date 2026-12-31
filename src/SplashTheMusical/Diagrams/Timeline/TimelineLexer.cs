// Upstream grammar: packages/mermaid/src/diagrams/timeline/parser/timeline.jison
using SplashTheMusical.Diagrams.Gantt;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Timeline;

/// <summary>The terminals of <c>timeline.jison</c> that its lexer returns, named as the grammar names them.</summary>
internal enum TimelineTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, after <see cref="Eof"/> or where an exclusive condition reaches the end of the input.</summary>
	End,

	/// <summary><c>EOF</c>, which the <c>&lt;&lt;EOF&gt;&gt;</c> rule returns at the end of the input.</summary>
	Eof,

	/// <summary>A rule whose action returns no token. The lexer never hands it out.</summary>
	Skip,

	Newline,

	/// <summary><c>timeline</c>.</summary>
	Timeline,

	/// <summary><c>timeline_lr</c>: <c>timeline LR</c>.</summary>
	TimelineLr,

	/// <summary><c>timeline_td</c>: <c>timeline TD</c>.</summary>
	TimelineTd,

	/// <summary><c>title</c>: <c>title</c>, one space character and the rest of the line.</summary>
	Title,
	AccTitle,
	AccTitleValue,
	AccDescr,
	AccDescrValue,
	AccDescrMultilineValue,

	/// <summary><c>section</c>: <c>section</c>, one space character and the text up to a <c>:</c> or the line end.</summary>
	Section,

	/// <summary><c>event</c>: <c>:</c>, one space character and the text up to a line end or a <c>:</c> that a space follows.</summary>
	Event,

	/// <summary><c>period</c>: <c>[^#:\n]+</c>.</summary>
	Period,

	/// <summary><c>INVALID</c>: a <c>:</c> that starts no event. No grammar rule accepts it.</summary>
	Invalid,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct TimelineToken(TimelineTokenKind kind, int start, int length)
{
	public TimelineTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>timeline.jison</c> at mermaid 12.3.0. jison tries the rules of the current start condition in the
/// order the grammar lists them and takes the first that matches. The grammar is <c>case-insensitive</c>, which
/// folds ASCII letters only, and jison adds <c>\b</c> after a rule whose pattern ends in a letter, which here are the
/// three <c>timeline</c> rules. Each start condition is a method that checks its rules in that order, and every
/// condition but the first is exclusive, so only the first has the <c>&lt;&lt;EOF&gt;&gt;</c> rule. As jison does,
/// the lexer marks itself done when it starts on the end of the input, still tries the rules there, so a rule such as
/// <c>&lt;acc_descr_multiline&gt;[^\}]*</c> matches the empty rest, and returns <c>$end</c> from then on.
/// </summary>
/// <remarks>
/// <para>The first condition's rules, in order:</para>
/// <code>
/// \%%(?!\{)[^\n]*                  skip
/// [^\}]\%\%[^\n]*                  skip, with the character before the comment, a line break too
/// [\n]+                            NEWLINE
/// \s+                              skip
/// \#[^\n]*                         skip
/// "timeline"[ \t]+LR               timeline_lr
/// "timeline"[ \t]+TD               timeline_td
/// "timeline"                       timeline
/// "title"\s[^\n]+                  title
/// accTitle\s*":"\s*                begin acc_title, acc_title       (acc_title: (?!\n|;|#)*[^\n]* popState, acc_title_value)
/// accDescr\s*":"\s*                begin acc_descr, acc_descr       (acc_descr: (?!\n|;|#)*[^\n]* popState, acc_descr_value)
/// accDescr\s*"{"\s*                begin acc_descr_multiline        ([\}] popState; [^\}]* acc_descr_multiline_value)
/// "section"\s[^:\n]+               section
/// ":"\s(?:[^:\n]|":"(?!\s))+       event
/// [^#:\n]+                         period
/// &lt;&lt;EOF&gt;&gt;                          EOF
/// .                                INVALID
/// </code>
/// <para>
/// The acc rules' <c>(?!\n|;|#)*</c> compiles to a lookahead that may repeat no times, so the value runs to the end of
/// its line. A <c>\s</c> may be a line break, so <c>title</c> at the end of a line takes the next line as its text,
/// and <c>:</c> at the end of one starts an event of the next. Every character starts a rule but a <c>:</c> that no
/// space and event text follow, which is <c>INVALID</c>.
/// </para>
/// </remarks>
internal ref struct TimelineLexer
{
	private const byte Initial = 0;
	private const byte AccTitleCondition = 1;
	private const byte AccDescrCondition = 2;
	private const byte AccDescrMultiline = 3;

	private readonly ReadOnlySpan<char> _text;
	private PooledBytes _conditions;
	private int _at;
	private bool _done;

	private TimelineLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_conditions = new PooledBytes(4);
		_conditions.Add(Initial);
	}

	/// <summary>Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="TimelineTokenKind.End"/>.</summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<TimelineToken> tokens)
	{
		var lexer = new TimelineLexer(text);
		try
		{
			while (true)
			{
				var token = lexer.Next();
				tokens.Add(token);
				if (token.Kind is TimelineTokenKind.End)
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

	/// <summary>
	/// jison's <c>next</c> and <c>lex</c>: rules whose action returns no token are skipped. At the end of the input the
	/// rules are tried once more, so a rule that matches the empty string fires once, and then the input is over.
	/// </summary>
	private TimelineToken Next()
	{
		while (true)
		{
			if (_done)
			{
				return new TimelineToken(TimelineTokenKind.End, _text.Length, 0);
			}

			if (_at >= _text.Length)
			{
				_done = true;
			}

			var token = Condition switch
			{
				Initial => InitialRule(),
				AccTitleCondition => LineValue(TimelineTokenKind.AccTitleValue),
				AccDescrCondition => LineValue(TimelineTokenKind.AccDescrValue),
				_ => MultilineRule(),
			};
			if (token.Kind != TimelineTokenKind.Skip)
			{
				return token;
			}
		}
	}

	private TimelineToken Take(TimelineTokenKind kind, int length)
	{
		var token = new TimelineToken(kind, _at, length);
		_at += length;
		return token;
	}

	private TimelineToken Skip(int length)
	{
		_at += length;
		return new TimelineToken(TimelineTokenKind.Skip, _at, 0);
	}

	private TimelineToken InitialRule()
	{
		var text = _text;
		var at = _at;
		if (at >= text.Length)
		{
			return Take(TimelineTokenKind.Eof, 0);
		}

		var c = text[at];
		var next = At(at + 1);
		if (c == '%' && next == '%' && At(at + 2) != '{')
		{
			return Skip(LineEnd(at) - at);
		}

		if (c != '}' && next == '%' && At(at + 2) == '%')
		{
			return Skip(LineEnd(at + 1) - at);
		}

		if (c == '\n')
		{
			var end = at;
			while (end < text.Length && text[end] == '\n')
			{
				end++;
			}

			return Take(TimelineTokenKind.Newline, end - at);
		}

		if (PreambleParser.IsSpace(c))
		{
			return Skip(SkipSpace(at) - at);
		}

		if (c == '#')
		{
			return Skip(LineEnd(at) - at);
		}

		if (GanttLexer.IsKeyword(text, at, "timeline"))
		{
			var direction = at + "timeline".Length;
			while (direction < text.Length && text[direction] is ' ' or '\t')
			{
				direction++;
			}

			if (direction > at + "timeline".Length)
			{
				if (IsWord(text, direction, "lr"))
				{
					return Take(TimelineTokenKind.TimelineLr, direction + 2 - at);
				}

				if (IsWord(text, direction, "td"))
				{
					return Take(TimelineTokenKind.TimelineTd, direction + 2 - at);
				}
			}

			if (IsWord(text, at, "timeline"))
			{
				return Take(TimelineTokenKind.Timeline, "timeline".Length);
			}
		}

		if (GanttLexer.IsKeyword(text, at, "title") && PreambleParser.IsSpace(At(at + 5)) && LineEnd(at + 6) > at + 6)
		{
			return Take(TimelineTokenKind.Title, LineEnd(at + 6) - at);
		}

		if (GanttLexer.IsKeyword(text, at, "acctitle"))
		{
			var end = SkipSpace(at + "acctitle".Length);
			if (At(end) == ':')
			{
				Push(AccTitleCondition);
				return Take(TimelineTokenKind.AccTitle, SkipSpace(end + 1) - at);
			}
		}

		if (GanttLexer.IsKeyword(text, at, "accdescr"))
		{
			var end = SkipSpace(at + "accdescr".Length);
			if (At(end) == ':')
			{
				Push(AccDescrCondition);
				return Take(TimelineTokenKind.AccDescr, SkipSpace(end + 1) - at);
			}

			if (At(end) == '{')
			{
				Push(AccDescrMultiline);
				return Skip(SkipSpace(end + 1) - at);
			}
		}

		if (GanttLexer.IsKeyword(text, at, "section") && PreambleParser.IsSpace(At(at + 7)))
		{
			var end = at + 8;
			while (end < text.Length && text[end] is not (':' or '\n'))
			{
				end++;
			}

			if (end > at + 8)
			{
				return Take(TimelineTokenKind.Section, end - at);
			}
		}

		if (c == ':')
		{
			return PreambleParser.IsSpace(next) && EventEnd(at + 2) is var end && end > at + 2
				? Take(TimelineTokenKind.Event, end - at)
				: Take(TimelineTokenKind.Invalid, 1);
		}

		var periodEnd = at;
		while (periodEnd < text.Length && text[periodEnd] is not ('#' or ':' or '\n'))
		{
			periodEnd++;
		}

		return Take(TimelineTokenKind.Period, periodEnd - at);
	}

	/// <summary>The end of <c>(?:[^:\n]|":"(?!\s))+</c> from <paramref name="at"/>, which is <paramref name="at"/> when it matches nothing.</summary>
	private readonly int EventEnd(int at)
	{
		var end = at;
		while (end < _text.Length)
		{
			var c = _text[end];
			if (c == '\n' || (c == ':' && PreambleParser.IsSpace(At(end + 1))))
			{
				break;
			}

			end++;
		}

		return end;
	}

	/// <summary><c>(?!\n|;|#)*[^\n]*</c>, which pops the condition.</summary>
	private TimelineToken LineValue(TimelineTokenKind kind)
	{
		Pop();
		return Take(kind, LineEnd(_at) - _at);
	}

	/// <summary><c>[\}]</c>, which pops the condition, then <c>[^\}]*</c>.</summary>
	private TimelineToken MultilineRule()
	{
		if (At(_at) == '}')
		{
			Pop();
			return Skip(1);
		}

		var close = _text[_at..].IndexOf('}');
		return Take(TimelineTokenKind.AccDescrMultilineValue, close < 0 ? _text.Length - _at : close);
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

	/// <summary><see cref="GanttLexer.IsKeyword"/> followed by jison's <c>\b</c>.</summary>
	private static bool IsWord(ReadOnlySpan<char> text, int at, string keyword) =>
		GanttLexer.IsKeyword(text, at, keyword)
		&& (at + keyword.Length >= text.Length || !(char.IsAsciiLetterOrDigit(text[at + keyword.Length]) || text[at + keyword.Length] == '_'));
}
