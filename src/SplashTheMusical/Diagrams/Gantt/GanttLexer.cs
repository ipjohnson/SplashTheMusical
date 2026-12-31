// Upstream grammar: packages/mermaid/src/diagrams/gantt/parser/gantt.jison
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Gantt;

/// <summary>The terminals of <c>gantt.jison</c>, named as the grammar names them.</summary>
internal enum GanttTokenKind : byte
{
	/// <summary>jison's <c>$end</c>, after <see cref="Eof"/> or where a condition reaches the end of the input.</summary>
	End,

	/// <summary><c>EOF</c>, which the <c>$</c> rule returns at the end of the input.</summary>
	Eof,

	/// <summary>A rule whose action returns no token. The lexer never hands it out.</summary>
	Skip,

	/// <summary><c>open_directive</c>: <c>%%{</c>, whose condition the grammar does not define. No grammar rule accepts it.</summary>
	OpenDirective,

	Newline,
	Gantt,
	DateFormat,
	InclusiveEndDates,
	TopAxis,
	AxisFormat,
	TickInterval,
	Includes,
	Excludes,
	TodayMarker,

	/// <summary><c>weekday monday</c> and the other days. <see cref="GanttToken.Value"/> is the <see cref="DayOfWeek"/>.</summary>
	Weekday,

	/// <summary><c>weekend friday</c> or <c>weekend saturday</c>. <see cref="GanttToken.Value"/> is the <see cref="DayOfWeek"/>.</summary>
	Weekend,

	/// <summary><c>date</c>: <c>\d\d\d\d-\d\d-\d\d</c>. No grammar rule accepts it.</summary>
	Date,
	Title,

	/// <summary><c>accDescription</c> and its text. No grammar rule accepts it.</summary>
	AccDescription,
	Section,

	/// <summary><c>taskTxt</c>: <c>[^:\n]+</c>.</summary>
	TaskText,

	/// <summary><c>taskData</c>: <c>:</c> and <c>[^#\n;]+</c>. The token holds the text after the <c>:</c>.</summary>
	TaskData,

	/// <summary>A <c>:</c> that no text follows on its line. No grammar rule accepts it.</summary>
	Colon,

	/// <summary><c>INVALID</c>. No grammar rule accepts it.</summary>
	Invalid,
	AccTitle,
	AccTitleValue,
	AccDescr,
	AccDescrValue,
	AccDescrMultilineValue,

	/// <summary><c>click</c>: the ids after <c>click</c> and the space after it.</summary>
	Click,

	/// <summary><c>callbackname</c>: the text after <c>call</c> up to <c>(</c>.</summary>
	CallbackName,

	/// <summary><c>callbackargs</c>: the text between the parentheses.</summary>
	CallbackArgs,

	/// <summary><c>href</c>: the text between the quotes.</summary>
	Href,
}

/// <summary>A token: its kind and its text in the prepared source.</summary>
internal readonly struct GanttToken(GanttTokenKind kind, int start, int length, byte value = 0)
{
	public GanttTokenKind Kind { get; } = kind;

	public int Start { get; } = start;

	public int Length { get; } = length;

	public byte Value { get; } = value;

	public ReadOnlySpan<char> Text(ReadOnlySpan<char> text) => text.Slice(Start, Length);
}

/// <summary>
/// The lexer of <c>gantt.jison</c> at mermaid 12.3.0. jison tries the rules of the current start condition in the
/// order the grammar lists them and takes the first that matches. The grammar is <c>case-insensitive</c>, which
/// folds ASCII letters only. Each start condition is a method that checks its rules in that order, and every
/// condition but the first is exclusive. The rules of the first condition are, in order:
/// <code>
/// %%\{  accTitle\s*:\s*  accDescr\s*:\s*  accDescr\s*\{\s*  %%(?!\{)*[^\n]*  [^\}]%%*[^\n]*  %%*[^\n]*[\n]*
/// [\n]+  \s+  href[\s]+["]  call[\s]+  click[\s]+  gantt\b  dateFormat\s[^#\n;]+  inclusiveEndDates\b  topAxis\b
/// axisFormat\s[^#\n;]+  tickInterval\s[^#\n;]+  includes\s[^#\n;]+  excludes\s[^#\n;]+  todayMarker\s[^\n;]+
/// weekday\s+monday\b … weekday\s+sunday\b  weekend\s+friday\b  weekend\s+saturday\b  \d\d\d\d-\d\d-\d\d\b
/// title\s[^\n]+  accDescription\s[^#\n;]+  section\s[^\n]+  [^:\n]+  :[^#\n;]+  :  $  .
/// </code>
/// The third rule skips a character other than <c>}</c> that a <c>%</c> follows, a line break too, and the rest of
/// its line. <c>taskTxt</c> holds any text up to a <c>:</c> or a line break, so a line that starts with no keyword is
/// a task's name.
/// </summary>
internal ref struct GanttLexer
{
	private const byte Initial = 0;
	private const byte AccTitleCondition = 1;
	private const byte AccDescrCondition = 2;
	private const byte AccDescrMultiline = 3;
	private const byte HrefCondition = 4;
	private const byte CallbackNameCondition = 5;
	private const byte CallbackArgsCondition = 6;
	private const byte ClickCondition = 7;

	private static readonly string[] Days = BuildDays();

	private static string[] BuildDays() => ["sunday", "monday", "tuesday", "wednesday", "thursday", "friday", "saturday"];

	private readonly ReadOnlySpan<char> _text;
	private PooledBytes _conditions;
	private int _at;
	private bool _done;

	private GanttLexer(ReadOnlySpan<char> text)
	{
		_text = text;
		_conditions = new PooledBytes(4);
		_conditions.Add(Initial);
	}

	/// <summary>
	/// Lexes <paramref name="text"/> into <paramref name="tokens"/>, ending with <see cref="GanttTokenKind.End"/>. An
	/// <see cref="GanttTokenKind.OpenDirective"/> ends them too, because jison cannot go on after it.
	/// </summary>
	public static void Lex(ReadOnlySpan<char> text, ref PooledList<GanttToken> tokens)
	{
		var lexer = new GanttLexer(text);
		try
		{
			while (true)
			{
				var token = lexer.Next();
				tokens.Add(token);
				if (token.Kind is GanttTokenKind.End)
				{
					return;
				}

				if (token.Kind is GanttTokenKind.OpenDirective)
				{
					tokens.Add(new GanttToken(GanttTokenKind.End, text.Length, 0));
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
	private GanttToken Next()
	{
		while (true)
		{
			if (_done)
			{
				return new GanttToken(GanttTokenKind.End, _text.Length, 0);
			}

			if (_at >= _text.Length)
			{
				_done = true;
			}

			var token = Condition switch
			{
				Initial => InitialRule(),
				AccTitleCondition => LineValue(GanttTokenKind.AccTitleValue),
				AccDescrCondition => LineValue(GanttTokenKind.AccDescrValue),
				AccDescrMultiline => MultilineRule(),
				HrefCondition => DelimitedRule('"', GanttTokenKind.Href),
				CallbackNameCondition => CallbackNameRule(),
				CallbackArgsCondition => DelimitedRule(')', GanttTokenKind.CallbackArgs),
				_ => ClickRule(),
			};
			if (token.Kind != GanttTokenKind.Skip)
			{
				return token;
			}
		}
	}

	private GanttToken Take(GanttTokenKind kind, int length, byte value = 0)
	{
		var token = new GanttToken(kind, _at, length, value);
		_at += length;
		return token;
	}

	private GanttToken Skip(int length)
	{
		_at += length;
		return new GanttToken(GanttTokenKind.Skip, _at, 0);
	}

	private GanttToken InitialRule()
	{
		var text = _text;
		var at = _at;
		if (at >= text.Length)
		{
			return Take(GanttTokenKind.Eof, 0);
		}

		var c = text[at];
		var next = At(at + 1);
		if (c == '%' && next == '%' && At(at + 2) == '{')
		{
			return Take(GanttTokenKind.OpenDirective, 3);
		}

		if (IsKeyword(text, at, "acctitle"))
		{
			var end = SkipSpace(at + "acctitle".Length);
			if (At(end) == ':')
			{
				Push(AccTitleCondition);
				return Take(GanttTokenKind.AccTitle, SkipSpace(end + 1) - at);
			}
		}

		if (IsKeyword(text, at, "accdescr"))
		{
			var end = SkipSpace(at + "accdescr".Length);
			if (At(end) == ':')
			{
				Push(AccDescrCondition);
				return Take(GanttTokenKind.AccDescr, SkipSpace(end + 1) - at);
			}

			if (At(end) == '{')
			{
				Push(AccDescrMultiline);
				return Skip(SkipSpace(end + 1) - at);
			}
		}

		if (c == '%' && next == '%')
		{
			return Skip(LineEnd(at) - at);
		}

		if (c != '}' && next == '%')
		{
			return Skip(LineEnd(at + 1) - at);
		}

		if (c == '%')
		{
			var end = LineEnd(at);
			while (end < text.Length && text[end] == '\n')
			{
				end++;
			}

			return Skip(end - at);
		}

		if (c == '\n')
		{
			var end = at;
			while (end < text.Length && text[end] == '\n')
			{
				end++;
			}

			return Take(GanttTokenKind.Newline, end - at);
		}

		if (PreambleParser.IsSpace(c))
		{
			return Skip(SkipSpace(at) - at);
		}

		if (IsKeyword(text, at, "href"))
		{
			var end = SkipSpace(at + "href".Length);
			if (end > at + "href".Length && At(end) == '"')
			{
				Push(HrefCondition);
				return Skip(end + 1 - at);
			}
		}

		if (IsKeyword(text, at, "call") && SkipSpace(at + "call".Length) is var callEnd && callEnd > at + "call".Length)
		{
			Push(CallbackNameCondition);
			return Skip(callEnd - at);
		}

		if (IsKeyword(text, at, "click") && SkipSpace(at + "click".Length) is var clickEnd && clickEnd > at + "click".Length)
		{
			Push(ClickCondition);
			return Skip(clickEnd - at);
		}

		if (IsWord(text, at, "gantt"))
		{
			return Take(GanttTokenKind.Gantt, "gantt".Length);
		}

		if (ValueLength(at, "dateformat", hashEnds: true) is > 0 and var dateFormat)
		{
			return Take(GanttTokenKind.DateFormat, dateFormat);
		}

		if (IsWord(text, at, "inclusiveenddates"))
		{
			return Take(GanttTokenKind.InclusiveEndDates, "inclusiveEndDates".Length);
		}

		if (IsWord(text, at, "topaxis"))
		{
			return Take(GanttTokenKind.TopAxis, "topAxis".Length);
		}

		if (ValueLength(at, "axisformat", hashEnds: true) is > 0 and var axisFormat)
		{
			return Take(GanttTokenKind.AxisFormat, axisFormat);
		}

		if (ValueLength(at, "tickinterval", hashEnds: true) is > 0 and var tickInterval)
		{
			return Take(GanttTokenKind.TickInterval, tickInterval);
		}

		if (ValueLength(at, "includes", hashEnds: true) is > 0 and var includes)
		{
			return Take(GanttTokenKind.Includes, includes);
		}

		if (ValueLength(at, "excludes", hashEnds: true) is > 0 and var excludes)
		{
			return Take(GanttTokenKind.Excludes, excludes);
		}

		if (ValueLength(at, "todaymarker", hashEnds: false) is > 0 and var todayMarker)
		{
			return Take(GanttTokenKind.TodayMarker, todayMarker);
		}

		if (DayRule(at, "weekday", out var weekdayLength) is var weekday && weekdayLength > 0)
		{
			return Take(GanttTokenKind.Weekday, weekdayLength, (byte)weekday);
		}

		if (DayRule(at, "weekend", out var weekendLength) is var weekend && weekendLength > 0 && weekend is DayOfWeek.Friday or DayOfWeek.Saturday)
		{
			return Take(GanttTokenKind.Weekend, weekendLength, (byte)weekend);
		}

		if (IsDate(at))
		{
			return Take(GanttTokenKind.Date, 10);
		}

		if (IsKeyword(text, at, "title") && PreambleParser.IsSpace(At(at + 5)) && LineEnd(at + 6) > at + 6)
		{
			return Take(GanttTokenKind.Title, LineEnd(at + 6) - at);
		}

		if (ValueLength(at, "accdescription", hashEnds: true) is > 0 and var accDescription)
		{
			return Take(GanttTokenKind.AccDescription, accDescription);
		}

		if (IsKeyword(text, at, "section") && PreambleParser.IsSpace(At(at + 7)) && LineEnd(at + 8) > at + 8)
		{
			return Take(GanttTokenKind.Section, LineEnd(at + 8) - at);
		}

		if (c != ':')
		{
			var end = at;
			while (end < text.Length && text[end] is not (':' or '\n'))
			{
				end++;
			}

			return Take(GanttTokenKind.TaskText, end - at);
		}

		var dataEnd = at + 1;
		while (dataEnd < text.Length && text[dataEnd] is not ('#' or '\n' or ';'))
		{
			dataEnd++;
		}

		if (dataEnd > at + 1)
		{
			_at = at + 1;
			return Take(GanttTokenKind.TaskData, dataEnd - at - 1);
		}

		return Take(GanttTokenKind.Colon, 1);
	}

	/// <summary><c>[^\n]*</c>, which pops the condition.</summary>
	private GanttToken LineValue(GanttTokenKind kind)
	{
		Pop();
		return Take(kind, LineEnd(_at) - _at);
	}

	/// <summary><c>[\}]</c>, which pops the condition, then <c>[^\}]*</c>.</summary>
	private GanttToken MultilineRule()
	{
		if (At(_at) == '}')
		{
			Pop();
			return Skip(1);
		}

		var close = _text[_at..].IndexOf('}');
		return Take(GanttTokenKind.AccDescrMultilineValue, close < 0 ? _text.Length - _at : close);
	}

	/// <summary>The closing character, which pops the condition, then the text up to it.</summary>
	private GanttToken DelimitedRule(char close, GanttTokenKind kind)
	{
		if (At(_at) == close)
		{
			Pop();
			return Skip(1);
		}

		var end = _text[_at..].IndexOf(close);
		return Take(kind, end < 0 ? _text.Length - _at : end);
	}

	/// <summary><c>\([\s]*\)</c>, which pops the condition, <c>\(</c>, which begins <c>callbackargs</c>, then <c>[^(]*</c>.</summary>
	private GanttToken CallbackNameRule()
	{
		if (At(_at) == '(')
		{
			var end = SkipSpace(_at + 1);
			Pop();
			if (At(end) == ')')
			{
				return Skip(end + 1 - _at);
			}

			Push(CallbackArgsCondition);
			return Skip(1);
		}

		var open = _text[_at..].IndexOf('(');
		return Take(GanttTokenKind.CallbackName, open < 0 ? _text.Length - _at : open);
	}

	/// <summary><c>[\s\n]</c>, which pops the condition, then <c>[^\s\n]*</c>.</summary>
	private GanttToken ClickRule()
	{
		if (_at < _text.Length && PreambleParser.IsSpace(_text[_at]))
		{
			Pop();
			return Skip(1);
		}

		var end = _at;
		while (end < _text.Length && !PreambleParser.IsSpace(_text[end]))
		{
			end++;
		}

		return Take(GanttTokenKind.Click, end - _at);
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

	/// <summary>
	/// The length of <c>keyword\s[^#\n;]+</c> at <paramref name="at"/>, or of <c>keyword\s[^\n;]+</c> when
	/// <paramref name="hashEnds"/> is false, or 0.
	/// </summary>
	private readonly int ValueLength(int at, string keyword, bool hashEnds)
	{
		if (!IsKeyword(_text, at, keyword) || !PreambleParser.IsSpace(At(at + keyword.Length)))
		{
			return 0;
		}

		var start = at + keyword.Length + 1;
		var end = start;
		while (end < _text.Length && _text[end] is not ('\n' or ';') && !(hashEnds && _text[end] == '#'))
		{
			end++;
		}

		return end > start ? end - at : 0;
	}

	/// <summary><c>keyword\s+day\b</c> at <paramref name="at"/>: the day and the length, or a length of 0.</summary>
	private readonly DayOfWeek DayRule(int at, string keyword, out int length)
	{
		length = 0;
		if (!IsKeyword(_text, at, keyword))
		{
			return DayOfWeek.Sunday;
		}

		var dayAt = SkipSpace(at + keyword.Length);
		if (dayAt == at + keyword.Length)
		{
			return DayOfWeek.Sunday;
		}

		for (var i = 0; i < Days.Length; i++)
		{
			if (IsWord(_text, dayAt, Days[i]))
			{
				length = dayAt + Days[i].Length - at;
				return (DayOfWeek)i;
			}
		}

		return DayOfWeek.Sunday;
	}

	/// <summary><c>\d\d\d\d-\d\d-\d\d\b</c>.</summary>
	private readonly bool IsDate(int at)
	{
		if (at + 10 > _text.Length)
		{
			return false;
		}

		var date = _text.Slice(at, 10);
		for (var i = 0; i < 10; i++)
		{
			if (i is 4 or 7 ? date[i] != '-' : !char.IsAsciiDigit(date[i]))
			{
				return false;
			}
		}

		return !IsWordChar(At(at + 10));
	}

	/// <summary>Whether <paramref name="keyword"/>, in lower case, starts at <paramref name="at"/> with ASCII letters in any case.</summary>
	internal static bool IsKeyword(ReadOnlySpan<char> text, int at, string keyword)
	{
		if (at + keyword.Length > text.Length)
		{
			return false;
		}

		for (var i = 0; i < keyword.Length; i++)
		{
			var c = text[at + i];
			if (!char.IsAsciiLetter(c) || (c | 0x20) != keyword[i])
			{
				return false;
			}
		}

		return true;
	}

	/// <summary><see cref="IsKeyword"/> followed by jison's <c>\b</c>.</summary>
	private static bool IsWord(ReadOnlySpan<char> text, int at, string keyword) =>
		IsKeyword(text, at, keyword) && (at + keyword.Length >= text.Length || !IsWordChar(text[at + keyword.Length]));

	/// <summary>JavaScript's <c>\w</c>.</summary>
	private static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
