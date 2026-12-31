using System.Globalization;
using SplashTheMusical.Parsing;

namespace SplashTheMusical;

/// <summary>
/// JavaScript's <c>Date</c> with UTC as the local time zone, as the oracle page runs. A time is the milliseconds since
/// the epoch as a double, and <see cref="double.NaN"/> is an invalid date. <see cref="Parse"/> reads a string as V8's
/// <c>Date</c> constructor does.
/// </summary>
internal static class JsDate
{
	public const double MsPerDay = 86_400_000;

	private const double MaxTime = 8.64e15;

	/// <summary><c>new Date(year, month, date, hours, minutes, seconds, ms)</c>, which reads a year from 0 to 99 as 1900 on.</summary>
	public static double Local(double year, double month, double date = 1, double hours = 0, double minutes = 0, double seconds = 0, double ms = 0)
	{
		if (!double.IsNaN(year))
		{
			var whole = Math.Truncate(year);
			if (whole is >= 0 and <= 99)
			{
				year = 1900 + whole;
			}
		}

		return TimeClip(MakeDate(MakeDay(year, month, date), MakeTime(hours, minutes, seconds, ms)));
	}

	/// <summary><c>Date.UTC</c>, which is <see cref="Local"/> while the local time zone is UTC.</summary>
	public static double Utc(double year, double month, double date = 1, double hours = 0, double minutes = 0, double seconds = 0, double ms = 0) =>
		Local(year, month, date, hours, minutes, seconds, ms);

	public static double TimeClip(double time) =>
		!double.IsFinite(time) || Math.Abs(time) > MaxTime ? double.NaN : Math.Truncate(time) + 0.0;

	public static double MakeTime(double hours, double minutes, double seconds, double ms)
	{
		if (!double.IsFinite(hours) || !double.IsFinite(minutes) || !double.IsFinite(seconds) || !double.IsFinite(ms))
		{
			return double.NaN;
		}

		return (Math.Truncate(hours) * 3_600_000) + (Math.Truncate(minutes) * 60_000) + (Math.Truncate(seconds) * 1000) + Math.Truncate(ms);
	}

	public static double MakeDay(double year, double month, double date)
	{
		if (!double.IsFinite(year) || !double.IsFinite(month) || !double.IsFinite(date))
		{
			return double.NaN;
		}

		var y = Math.Truncate(year);
		var m = Math.Truncate(month);
		var ym = y + Math.Floor(m / 12);
		if (Math.Abs(ym) > 400_000)
		{
			return double.NaN;
		}

		var mn = m - (Math.Floor(m / 12) * 12);
		return DaysFromCivil((long)ym, (int)mn + 1, 1) + Math.Truncate(date) - 1;
	}

	public static double MakeDate(double day, double time) =>
		!double.IsFinite(day) || !double.IsFinite(time) ? double.NaN : (day * MsPerDay) + time;

	public static double Day(double time) => Math.Floor(time / MsPerDay);

	public static double TimeWithinDay(double time) => time - (Day(time) * MsPerDay);

	public static double Year(double time) => double.IsNaN(time) ? double.NaN : CivilFromDays((long)Day(time)).Year;

	/// <summary><c>getMonth</c>, from 0.</summary>
	public static double Month(double time) => double.IsNaN(time) ? double.NaN : CivilFromDays((long)Day(time)).Month - 1;

	/// <summary><c>getDate</c>, from 1.</summary>
	public static double Date(double time) => double.IsNaN(time) ? double.NaN : CivilFromDays((long)Day(time)).Date;

	/// <summary><c>getDay</c>, 0 for Sunday.</summary>
	public static double WeekDay(double time)
	{
		if (double.IsNaN(time))
		{
			return double.NaN;
		}

		var day = (Day(time) + 4) % 7;
		return day < 0 ? day + 7 : day;
	}

	public static double Hours(double time) => double.IsNaN(time) ? double.NaN : Math.Floor(TimeWithinDay(time) / 3_600_000);

	public static double Minutes(double time) => double.IsNaN(time) ? double.NaN : Math.Floor(TimeWithinDay(time) / 60_000) % 60;

	public static double Seconds(double time) => double.IsNaN(time) ? double.NaN : Math.Floor(TimeWithinDay(time) / 1000) % 60;

	public static double Milliseconds(double time) => double.IsNaN(time) ? double.NaN : TimeWithinDay(time) % 1000;

	/// <summary><c>setDate</c>.</summary>
	public static double SetDate(double time, double date) =>
		double.IsNaN(time) ? double.NaN : TimeClip(MakeDate(MakeDay(Year(time), Month(time), date), TimeWithinDay(time)));

	/// <summary><c>setMonth</c> with one argument.</summary>
	public static double SetMonth(double time, double month) =>
		double.IsNaN(time) ? double.NaN : TimeClip(MakeDate(MakeDay(Year(time), month, Date(time)), TimeWithinDay(time)));

	/// <summary><c>setFullYear</c> with one argument, which reads an invalid date as the epoch.</summary>
	public static double SetFullYear(double time, double year)
	{
		if (double.IsNaN(time))
		{
			time = 0;
		}

		return TimeClip(MakeDate(MakeDay(year, Month(time), Date(time)), TimeWithinDay(time)));
	}

	/// <summary><c>getFullYear</c> as <c>String</c> writes it.</summary>
	public static string YearText(double time) => JsNumber.ToString(Year(time));

	/// <summary>
	/// JavaScript's <c>Number</c> of a string: the text trimmed of <c>\s</c>, empty as 0, <c>0x</c>, <c>0o</c> and
	/// <c>0b</c> integers, <c>Infinity</c> with a sign and decimal literals, and <see cref="double.NaN"/> otherwise.
	/// </summary>
	public static double ToNumber(ReadOnlySpan<char> text)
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

		text = text[start..end];
		if (text.IsEmpty)
		{
			return 0;
		}

		if (text.Length > 2 && text[0] == '0' && (text[1] | 0x20) is 'x' or 'o' or 'b')
		{
			var radix = (text[1] | 0x20) switch { 'x' => 16, 'o' => 8, _ => 2 };
			double value = 0;
			foreach (var c in text[2..])
			{
				var digit = char.IsAsciiDigit(c) ? c - '0' : char.IsAsciiLetter(c) ? (c | 0x20) - 'a' + 10 : 99;
				if (digit >= radix)
				{
					return double.NaN;
				}

				value = (value * radix) + digit;
			}

			return value;
		}

		var sign = 1.0;
		var body = text;
		if (body[0] is '+' or '-')
		{
			sign = body[0] == '-' ? -1 : 1;
			body = body[1..];
		}

		if (body.SequenceEqual("Infinity"))
		{
			return sign * double.PositiveInfinity;
		}

		return IsDecimalLiteral(body) && double.TryParse(body, NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent, CultureInfo.InvariantCulture, out var number)
			? sign * number
			: double.NaN;
	}

	/// <summary><c>(\d+(\.\d*)?|\.\d+)([eE][+-]?\d+)?</c>, the whole text.</summary>
	private static bool IsDecimalLiteral(ReadOnlySpan<char> text)
	{
		var at = 0;
		var digits = 0;
		while (at < text.Length && char.IsAsciiDigit(text[at]))
		{
			at++;
			digits++;
		}

		if (at < text.Length && text[at] == '.')
		{
			at++;
			while (at < text.Length && char.IsAsciiDigit(text[at]))
			{
				at++;
				digits++;
			}
		}

		if (digits == 0)
		{
			return false;
		}

		if (at < text.Length && (text[at] | 0x20) == 'e')
		{
			at++;
			if (at < text.Length && text[at] is '+' or '-')
			{
				at++;
			}

			var exponent = at;
			while (at < text.Length && char.IsAsciiDigit(text[at]))
			{
				at++;
			}

			if (at == exponent)
			{
				return false;
			}
		}

		return at == text.Length;
	}

	/// <summary>
	/// <c>new Date(text)</c> in V8: the date time string format of ECMAScript first, a date-only form in UTC and a
	/// date-time form in local time, and then V8's legacy parser for what follows the part that format reads.
	/// </summary>
	public static double Parse(ReadOnlySpan<char> text) => new DateStringParser(text).Parse();

	private static long DaysFromCivil(long year, int month, int day)
	{
		year -= month <= 2 ? 1 : 0;
		var era = (year >= 0 ? year : year - 399) / 400;
		var yearOfEra = year - (era * 400);
		var dayOfYear = ((153 * (month + (month > 2 ? -3 : 9))) + 2) / 5 + day - 1;
		var dayOfEra = (yearOfEra * 365) + (yearOfEra / 4) - (yearOfEra / 100) + dayOfYear;
		return (era * 146_097) + dayOfEra - 719_468;
	}

	private static (long Year, int Month, int Date) CivilFromDays(long days)
	{
		days += 719_468;
		var era = (days >= 0 ? days : days - 146_096) / 146_097;
		var dayOfEra = days - (era * 146_097);
		var yearOfEra = (dayOfEra - (dayOfEra / 1460) + (dayOfEra / 36_524) - (dayOfEra / 146_096)) / 365;
		var year = yearOfEra + (era * 400);
		var dayOfYear = dayOfEra - ((365 * yearOfEra) + (yearOfEra / 4) - (yearOfEra / 100));
		var monthPart = ((5 * dayOfYear) + 2) / 153;
		var date = (int)(dayOfYear - (((153 * monthPart) + 2) / 5) + 1);
		var month = (int)(monthPart < 10 ? monthPart + 3 : monthPart - 9);
		return (year + (month <= 2 ? 1 : 0), month, date);
	}

	private enum DateTokenKind : byte
	{
		EndOfInput,
		Invalid,
		Number,
		Symbol,
		WhiteSpace,
		Keyword,
		Unknown,
	}

	private enum KeywordKind : byte
	{
		None,
		MonthName,
		AmPm,
		TimeZoneName,
		TimeSeparator,
	}

	private readonly struct DateToken(DateTokenKind kind, int value = 0, int length = 0, char symbol = '\0', KeywordKind keyword = KeywordKind.None)
	{
		public DateTokenKind Kind { get; } = kind;

		public int Value { get; } = value;

		public int Length { get; } = length;

		public char Symbol { get; } = symbol;

		public KeywordKind Keyword { get; } = keyword;

		public bool IsNumber => Kind == DateTokenKind.Number;

		public bool IsFixedLengthNumber(int length) => Kind == DateTokenKind.Number && Length == length;

		public bool IsSymbol(char symbol) => Kind == DateTokenKind.Symbol && Symbol == symbol;

		public bool IsAsciiSign => Kind == DateTokenKind.Symbol && Symbol is '+' or '-';

		public bool IsKeywordZ => Kind == DateTokenKind.Keyword && Keyword == KeywordKind.TimeZoneName && Length == 1 && Value == 0;

		public bool IsEndOfInput => Kind == DateTokenKind.EndOfInput;
	}

	private const int None = int.MinValue;

	/// <summary>V8's <c>DateParser</c> with its tokenizer and its day, time and time zone composers.</summary>
	private ref struct DateStringParser
	{
		private readonly ReadOnlySpan<char> _text;
		private int _at;
		private DateToken _next;

		private int _dayCount;
		private int _day0;
		private int _day1;
		private int _day2;
		private int _namedMonth;
		private bool _isoDate;

		private int _timeCount;
		private int _time0;
		private int _time1;
		private int _time2;
		private int _time3;
		private int _hourOffset;

		private int _tzSign;
		private int _tzHour;
		private int _tzMinute;

		public DateStringParser(ReadOnlySpan<char> text)
		{
			_text = text;
			_namedMonth = None;
			_hourOffset = None;
			_tzSign = None;
			_tzHour = None;
			_tzMinute = None;
			_next = default;
			_next = Scan();
		}

		private readonly DateToken Peek => _next;

		private DateToken Next()
		{
			var token = _next;
			_next = Scan();
			return token;
		}

		private bool SkipSymbol(char symbol)
		{
			if (_next.IsSymbol(symbol))
			{
				_ = Next();
				return true;
			}

			return false;
		}

		private DateToken Scan()
		{
			var start = _at;
			if (_at >= _text.Length)
			{
				return new DateToken(DateTokenKind.EndOfInput);
			}

			var c = _text[_at];
			if (char.IsAsciiDigit(c))
			{
				while (_at < _text.Length && _text[_at] == '0')
				{
					_at++;
				}

				var value = 0;
				var digits = 0;
				while (_at < _text.Length && char.IsAsciiDigit(_text[_at]))
				{
					if (digits < 9)
					{
						value = (value * 10) + (_text[_at] - '0');
					}

					digits++;
					_at++;
				}

				return new DateToken(DateTokenKind.Number, value, _at - start);
			}

			if (c is ':' or '-' or '+' or '.' or ')')
			{
				_at++;
				return new DateToken(DateTokenKind.Symbol, symbol: c);
			}

			if (c >= 'A' && !PreambleParser.IsSpace(c))
			{
				Span<char> prefix = stackalloc char[3];
				var length = 0;
				while (_at < _text.Length && _text[_at] >= 'A' && !PreambleParser.IsSpace(_text[_at]))
				{
					if (length < 3)
					{
						prefix[length] = (char)(_text[_at] | 0x20);
					}

					length++;
					_at++;
				}

				var (kind, value) = Keyword(prefix, length);
				return new DateToken(DateTokenKind.Keyword, value, length, keyword: kind);
			}

			if (PreambleParser.IsSpace(c))
			{
				while (_at < _text.Length && PreambleParser.IsSpace(_text[_at]))
				{
					_at++;
				}

				return new DateToken(DateTokenKind.WhiteSpace, length: _at - start);
			}

			if (c == '(')
			{
				var depth = 0;
				do
				{
					if (_text[_at] == ')')
					{
						depth--;
					}
					else if (_text[_at] == '(')
					{
						depth++;
					}

					_at++;
				}
				while (depth > 0 && _at < _text.Length);

				return new DateToken(DateTokenKind.Unknown);
			}

			_at++;
			return new DateToken(DateTokenKind.Unknown);
		}

		/// <summary>V8's <c>KeywordTable</c>: a word matches on its first three letters, and only a month name may be longer.</summary>
		private static (KeywordKind Kind, int Value) Keyword(ReadOnlySpan<char> prefix, int length)
		{
			ReadOnlySpan<char> word = prefix[..Math.Min(length, 3)];
			if (length >= 3)
			{
				var month = word switch
				{
					"jan" => 1,
					"feb" => 2,
					"mar" => 3,
					"apr" => 4,
					"may" => 5,
					"jun" => 6,
					"jul" => 7,
					"aug" => 8,
					"sep" => 9,
					"oct" => 10,
					"nov" => 11,
					"dec" => 12,
					_ => 0,
				};
				if (month > 0)
				{
					return (KeywordKind.MonthName, month);
				}
			}

			if (length > 3)
			{
				return (KeywordKind.None, 0);
			}

			return word switch
			{
				"am" => (KeywordKind.AmPm, 0),
				"pm" => (KeywordKind.AmPm, 12),
				"ut" or "utc" or "z" or "gmt" => (KeywordKind.TimeZoneName, 0),
				"cdt" => (KeywordKind.TimeZoneName, -5),
				"cst" => (KeywordKind.TimeZoneName, -6),
				"edt" => (KeywordKind.TimeZoneName, -4),
				"est" => (KeywordKind.TimeZoneName, -5),
				"mdt" => (KeywordKind.TimeZoneName, -6),
				"mst" => (KeywordKind.TimeZoneName, -7),
				"pdt" => (KeywordKind.TimeZoneName, -7),
				"pst" => (KeywordKind.TimeZoneName, -8),
				"t" => (KeywordKind.TimeSeparator, 0),
				_ => (KeywordKind.None, 0),
			};
		}

		public double Parse()
		{
			var token = ParseEs5DateTime();
			if (token.Kind == DateTokenKind.Invalid)
			{
				return double.NaN;
			}

			var hasReadNumber = _dayCount > 0;
			for (; !token.IsEndOfInput; token = Next())
			{
				if (token.IsNumber)
				{
					hasReadNumber = true;
					var n = token.Value;
					if (SkipSymbol(':'))
					{
						if (SkipSymbol(':'))
						{
							if (_timeCount > 0)
							{
								return double.NaN;
							}

							_ = AddTime(n);
							_ = AddTime(0);
						}
						else
						{
							if (!AddTime(n))
							{
								return double.NaN;
							}

							if (Peek.IsSymbol('.'))
							{
								_ = Next();
							}
						}
					}
					else if (SkipSymbol('.') && TimeIsExpecting(n))
					{
						_ = AddTime(n);
						if (!Peek.IsNumber)
						{
							return double.NaN;
						}

						var ms = ReadMilliseconds(Next());
						if (ms < 0)
						{
							return double.NaN;
						}

						_ = AddFinalTime(ms);
					}
					else if (TimeZoneIsExpecting(n))
					{
						_tzMinute = n;
					}
					else if (TimeIsExpecting(n))
					{
						_ = AddFinalTime(n);
						var peek = Peek;
						if (!peek.IsEndOfInput && peek.Kind != DateTokenKind.WhiteSpace && !peek.IsKeywordZ && !peek.IsAsciiSign)
						{
							return double.NaN;
						}
					}
					else
					{
						if (!AddDay(n))
						{
							return double.NaN;
						}

						_ = SkipSymbol('-');
					}
				}
				else if (token.Kind == DateTokenKind.Keyword)
				{
					if (token.Keyword == KeywordKind.AmPm && _timeCount > 0)
					{
						_hourOffset = token.Value;
					}
					else if (token.Keyword == KeywordKind.MonthName)
					{
						_namedMonth = token.Value;
						_ = SkipSymbol('-');
					}
					else if (token.Keyword == KeywordKind.TimeZoneName && hasReadNumber)
					{
						SetTimeZone(token.Value);
					}
					else
					{
						if (hasReadNumber || Peek.IsNumber)
						{
							return double.NaN;
						}
					}
				}
				else if (token.IsAsciiSign && ((_tzHour == 0 && _tzMinute == 0) || _timeCount > 0))
				{
					_tzSign = token.Symbol == '-' ? -1 : 1;
					var n = 0;
					var length = 0;
					if (Peek.IsNumber)
					{
						var number = Next();
						length = number.Length;
						n = number.Value;
					}

					hasReadNumber = true;
					if (Peek.IsSymbol(':'))
					{
						_tzHour = n;
						_tzMinute = None;
					}
					else if (length is 1 or 2)
					{
						_tzHour = n;
						_tzMinute = 0;
					}
					else if (length is 3 or 4)
					{
						_tzHour = n / 100;
						_tzMinute = n % 100;
					}
					else
					{
						return double.NaN;
					}
				}
				else if ((token.IsAsciiSign || token.IsSymbol(')')) && hasReadNumber)
				{
					return double.NaN;
				}
			}

			if (!WriteDay(out var year, out var month, out var day) || !WriteTime(out var hour, out var minute, out var second, out var millisecond)
				|| !WriteTimeZone(out var offset))
			{
				return double.NaN;
			}

			var date = MakeDate(MakeDay(year, month, day), MakeTime(hour, minute, second, millisecond));
			if (!double.IsNaN(offset))
			{
				date -= offset * 1000;
			}

			return TimeClip(date);
		}

		private DateToken ParseEs5DateTime()
		{
			if (Peek.IsAsciiSign)
			{
				var sign = Next();
				if (!Peek.IsFixedLengthNumber(6))
				{
					return sign;
				}

				var year = Next().Value;
				if (sign.Symbol == '-' && year == 0)
				{
					return sign;
				}

				_ = AddDay(sign.Symbol == '-' ? -year : year);
			}
			else if (Peek.IsFixedLengthNumber(4))
			{
				_ = AddDay(Next().Value);
			}
			else
			{
				return Next();
			}

			if (SkipSymbol('-'))
			{
				if (!Peek.IsFixedLengthNumber(2) || !IsMonth(Peek.Value))
				{
					return Next();
				}

				_ = AddDay(Next().Value);
				if (SkipSymbol('-'))
				{
					if (!Peek.IsFixedLengthNumber(2) || !IsDay(Peek.Value))
					{
						return Next();
					}

					_ = AddDay(Next().Value);
				}
			}

			if (!(Peek.Kind == DateTokenKind.Keyword && Peek.Keyword == KeywordKind.TimeSeparator))
			{
				if (!Peek.IsEndOfInput)
				{
					return Next();
				}
			}
			else
			{
				_ = Next();
				if (!Peek.IsFixedLengthNumber(2) || Peek.Value is < 0 or > 24)
				{
					return new DateToken(DateTokenKind.Invalid);
				}

				var hourIs24 = Peek.Value == 24;
				_ = AddTime(Next().Value);
				if (!SkipSymbol(':'))
				{
					return new DateToken(DateTokenKind.Invalid);
				}

				if (!Peek.IsFixedLengthNumber(2) || !IsMinute(Peek.Value) || (hourIs24 && Peek.Value > 0))
				{
					return new DateToken(DateTokenKind.Invalid);
				}

				_ = AddTime(Next().Value);
				if (SkipSymbol(':'))
				{
					if (!Peek.IsFixedLengthNumber(2) || !IsSecond(Peek.Value) || (hourIs24 && Peek.Value > 0))
					{
						return new DateToken(DateTokenKind.Invalid);
					}

					_ = AddTime(Next().Value);
					if (SkipSymbol('.'))
					{
						if (!Peek.IsNumber || (hourIs24 && Peek.Value > 0))
						{
							return new DateToken(DateTokenKind.Invalid);
						}

						_ = AddTime(ReadMilliseconds(Next()));
					}
				}

				if (Peek.IsKeywordZ)
				{
					_ = Next();
					SetTimeZone(0);
				}
				else if (Peek.IsAsciiSign)
				{
					_tzSign = Next().Symbol == '+' ? 1 : -1;
					if (Peek.IsFixedLengthNumber(4))
					{
						var hourMinute = Next().Value;
						if (!IsHour(hourMinute / 100) || !IsMinute(hourMinute % 100))
						{
							return new DateToken(DateTokenKind.Invalid);
						}

						_tzHour = hourMinute / 100;
						_tzMinute = hourMinute % 100;
					}
					else
					{
						if (!Peek.IsFixedLengthNumber(2) || !IsHour(Peek.Value))
						{
							return new DateToken(DateTokenKind.Invalid);
						}

						_tzHour = Next().Value;
						if (!SkipSymbol(':'))
						{
							return new DateToken(DateTokenKind.Invalid);
						}

						if (!Peek.IsFixedLengthNumber(2) || !IsMinute(Peek.Value))
						{
							return new DateToken(DateTokenKind.Invalid);
						}

						_tzMinute = Next().Value;
					}
				}

				if (!Peek.IsEndOfInput)
				{
					return new DateToken(DateTokenKind.Invalid);
				}
			}

			if (_tzSign == None && _timeCount == 0)
			{
				SetTimeZone(0);
			}

			_isoDate = true;
			return new DateToken(DateTokenKind.EndOfInput);
		}

		private static int ReadMilliseconds(DateToken number)
		{
			var length = number.Length;
			var value = number.Value;
			if (length == 1)
			{
				return value * 100;
			}

			if (length == 2)
			{
				return value * 10;
			}

			if (length > 9)
			{
				length = 9;
			}

			while (length > 3)
			{
				value /= 10;
				length--;
			}

			return value;
		}

		private bool AddDay(int n)
		{
			switch (_dayCount)
			{
				case 0:
					_day0 = n;
					break;
				case 1:
					_day1 = n;
					break;
				case 2:
					_day2 = n;
					break;
				default:
					return false;
			}

			_dayCount++;
			return true;
		}

		private bool AddTime(int n)
		{
			switch (_timeCount)
			{
				case 0:
					_time0 = n;
					break;
				case 1:
					_time1 = n;
					break;
				case 2:
					_time2 = n;
					break;
				case 3:
					_time3 = n;
					break;
				default:
					return false;
			}

			_timeCount++;
			return true;
		}

		private bool AddFinalTime(int n)
		{
			if (!AddTime(n))
			{
				return false;
			}

			while (_timeCount < 4)
			{
				_ = AddTime(0);
			}

			return true;
		}

		private readonly bool TimeIsExpecting(int n) =>
			(_timeCount == 1 && IsMinute(n)) || (_timeCount == 2 && IsSecond(n)) || (_timeCount == 3 && IsMillisecond(n));

		private readonly bool TimeZoneIsExpecting(int n) => _tzHour != None && _tzMinute == None && IsMinute(n);

		private void SetTimeZone(int offsetInHours)
		{
			_tzSign = offsetInHours < 0 ? -1 : 1;
			_tzHour = offsetInHours * _tzSign;
			_tzMinute = 0;
		}

		private bool WriteDay(out double year, out double month, out double day)
		{
			year = 0;
			month = 0;
			day = 0;
			if (_dayCount < 1)
			{
				return false;
			}

			while (_dayCount < 3)
			{
				_ = AddDay(1);
			}

			int y;
			int m;
			int d;
			if (_namedMonth == None)
			{
				if (_isoDate || !IsDay(_day0))
				{
					(y, m, d) = (_day0, _day1, _day2);
				}
				else
				{
					(y, m, d) = (_day2, _day0, _day1);
				}
			}
			else
			{
				m = _namedMonth;
				(y, d) = IsDay(_day0) ? (_day1, _day0) : (_day0, _day1);
			}

			if (!_isoDate)
			{
				if (y is >= 0 and <= 49)
				{
					y += 2000;
				}
				else if (y is >= 50 and <= 99)
				{
					y += 1900;
				}
			}

			if (!IsMonth(m) || !IsDay(d))
			{
				return false;
			}

			year = y;
			month = m - 1;
			day = d;
			return true;
		}

		private bool WriteTime(out double hour, out double minute, out double second, out double millisecond)
		{
			while (_timeCount < 4)
			{
				_ = AddTime(0);
			}

			var h = _time0;
			hour = 0;
			minute = _time1;
			second = _time2;
			millisecond = _time3;
			if (_hourOffset != None)
			{
				if (h is < 0 or > 12)
				{
					return false;
				}

				h %= 12;
				h += _hourOffset;
			}

			if (!IsHour(h) || !IsMinute(_time1) || !IsSecond(_time2) || !IsMillisecond(_time3))
			{
				if (h != 24 || _time1 != 0 || _time2 != 0 || _time3 != 0)
				{
					return false;
				}
			}

			hour = h;
			return true;
		}

		private readonly bool WriteTimeZone(out double offset)
		{
			if (_tzSign == None)
			{
				offset = double.NaN;
				return true;
			}

			var hour = _tzHour == None ? 0 : _tzHour;
			var minute = _tzMinute == None ? 0 : _tzMinute;
			var total = ((long)hour * 3600) + ((long)minute * 60);
			if (total > int.MaxValue / 2)
			{
				offset = 0;
				return false;
			}

			offset = _tzSign < 0 ? -total : total;
			return true;
		}

		private static bool IsMonth(int n) => n is >= 1 and <= 12;

		private static bool IsDay(int n) => n is >= 1 and <= 31;

		private static bool IsHour(int n) => n is >= 0 and <= 23;

		private static bool IsMinute(int n) => n is >= 0 and <= 59;

		private static bool IsSecond(int n) => n is >= 0 and <= 59;

		private static bool IsMillisecond(int n) => n is >= 0 and <= 999;
	}
}
