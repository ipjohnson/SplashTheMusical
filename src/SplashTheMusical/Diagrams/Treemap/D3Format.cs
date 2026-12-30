// Upstream: d3-format 3.1.0, src/locale.js, src/formatSpecifier.js, src/formatTypes.js, src/formatDecimal.js,
// src/formatGroup.js, src/formatTrim.js, src/formatRounded.js and src/formatPrefixAuto.js
using System.Globalization;
using System.Numerics;
using System.Text;
using InauguralSwim;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Diagrams.Treemap;

/// <summary>
/// A number format of d3-format 3.1.0's default locale, <c>d3.format(specifier)</c>: thousands <c>,</c> in groups of
/// 3, the currency <c>$</c>, the decimal point <c>.</c> and the minus sign U+2212. The specifier is
/// <c>[[fill]align][sign][symbol][0][width][,][.precision][~][type]</c>.
/// </summary>
/// <remarks>
/// JavaScript's <c>toFixed</c>, <c>toExponential</c> and <c>toPrecision</c>, which the types call, round the exact
/// value of the double and take the larger of two nearest results, so they are computed here on its exact fraction.
/// </remarks>
internal sealed class D3Format
{
	private const char Minus = (char)0x2212;
	private const char Micro = (char)0xB5;
	private const char InfinitySign = (char)0x221E;

	private static readonly string[] Prefixes = BuildPrefixes();

	private static string[] BuildPrefixes() => ["y", "z", "a", "f", "p", "n", Micro.ToString(), "m", "", "k", "M", "G", "T", "P", "E", "Z", "Y"];

	private readonly char _fill;
	private readonly char _align;
	private readonly char _sign;
	private readonly bool _zero;
	private readonly double _width;
	private readonly bool _comma;
	private readonly int _precision;
	private readonly bool _trim;
	private readonly char _type;
	private readonly string _prefix;
	private readonly string _suffix;
	private readonly bool _maybeSuffix;
	private readonly long _maxLength;

	// formatPrefixAuto's module variable, which the "s" type writes and reads. It is undefined until the first call.
	private double _prefixExponent = double.NaN;

	private D3Format(Specifier specifier, long maxLength)
	{
		var fill = specifier.Fill;
		var align = specifier.Align;
		var sign = specifier.Sign;
		var symbol = specifier.Symbol;
		var zero = specifier.Zero;
		var width = specifier.Width;
		var comma = specifier.Comma;
		var precision = specifier.Precision;
		var trim = specifier.Trim;
		var type = specifier.Type;
		if (type == 'n')
		{
			comma = true;
			type = 'g';
		}
		else if (!IsType(type))
		{
			precision ??= 12;
			trim = true;
			type = 'g';
		}

		if (zero || (fill == '0' && align == '='))
		{
			zero = true;
			fill = '0';
			align = '=';
		}

		_prefix = symbol == '$' ? "$" : symbol == '#' && type is 'b' or 'o' or 'x' or 'X' ? "0" + char.ToLowerInvariant(type) : "";
		_suffix = symbol == '$' ? "" : type is '%' or 'p' ? "%" : "";
		_maybeSuffix = type is 'd' or 'e' or 'f' or 'g' or 'p' or 'r' or 's' or '%';
		_precision = precision is not { } given ? 6
			: type is 'g' or 'p' or 'r' or 's' ? (int)Math.Max(1, Math.Min(21, given))
			: (int)Math.Max(0, Math.Min(20, given));
		(_fill, _align, _sign, _zero, _width, _comma, _trim, _type, _maxLength) = (fill, align, sign, zero, width, comma, trim, type, maxLength);
	}

	/// <summary><c>d3.format(specifier)</c>.</summary>
	/// <param name="maxLength">The longest text the format may pad to. A wider <c>width</c> throws when a value is formatted.</param>
	/// <exception cref="MermaidFormatException">The specifier does not match d3's, with d3's message <c>invalid format: </c>.</exception>
	public static D3Format Create(string specifier, long maxLength = int.MaxValue)
	{
		ArgumentNullException.ThrowIfNull(specifier);
		return new D3Format(Specifier.Parse(specifier) ?? throw new MermaidFormatException("invalid format: " + specifier), Math.Min(maxLength, int.MaxValue));
	}

	/// <summary>Formats <paramref name="value"/> as the function <c>d3.format</c> returns does.</summary>
	/// <exception cref="MermaidResourceLimitException">The <c>width</c> pads the text past the longest the format may write.</exception>
	public string Format(double value)
	{
		var valuePrefix = _prefix;
		var valueSuffix = _suffix;
		string text;
		if (_type == 'c')
		{
			valueSuffix = JsNumber.ToString(value) + valueSuffix;
			text = "";
		}
		else
		{
			var negative = value < 0 || (value == 0 && double.IsNegative(value));
			text = double.IsNaN(value) ? "NaN" : FormatType(Math.Abs(value));
			if (_trim)
			{
				text = Trim(text);
			}

			if (negative && JsToNumber(text) == 0 && _sign != '+')
			{
				negative = false;
			}

			valuePrefix = (negative ? (_sign == '(' ? "(" : Minus.ToString()) : _sign is '-' or '(' ? "" : _sign.ToString()) + valuePrefix;
			valueSuffix = (_type == 's' ? PrefixOf(_prefixExponent) : "") + valueSuffix + (negative && _sign == '(' ? ")" : "");
			if (_maybeSuffix)
			{
				for (var i = 0; i < text.Length; i++)
				{
					if (!char.IsAsciiDigit(text[i]))
					{
						valueSuffix = (text[i] == '.' ? "." + text[(i + 1)..] : text[i..]) + valueSuffix;
						text = text[..i];
						break;
					}
				}
			}
		}

		if (_comma && !_zero)
		{
			text = Group(text, double.PositiveInfinity);
		}

		var length = valuePrefix.Length + text.Length + valueSuffix.Length;
		var padding = "";
		if (length < _width)
		{
			var count = _width - length;
			if (count > _maxLength)
			{
				throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxOutputLength), count >= long.MaxValue ? long.MaxValue : (long)count, _maxLength);
			}

			padding = new string(_fill, (int)count);
		}

		if (_comma && _zero)
		{
			text = Group(padding + text, padding.Length > 0 ? _width - valueSuffix.Length : double.PositiveInfinity);
			padding = "";
		}

		switch (_align)
		{
			case '<':
				return valuePrefix + text + valueSuffix + padding;
			case '=':
				return valuePrefix + padding + text + valueSuffix;
			case '^':
				var half = padding.Length >> 1;
				return padding[..half] + valuePrefix + text + valueSuffix + padding[half..];
			default:
				return padding + valuePrefix + text + valueSuffix;
		}
	}

	private static bool IsType(char type) => type is '%' or 'b' or 'c' or 'd' or 'e' or 'f' or 'g' or 'o' or 'p' or 'r' or 's' or 'X' or 'x';

	// prefixes[8 + prefixExponent / 3], which is undefined, and so the text "undefined", outside the list.
	private static string PrefixOf(double exponent)
	{
		var index = 8 + (exponent / 3);
		return index >= 0 && index < Prefixes.Length && index == Math.Floor(index) ? Prefixes[(int)index] : "undefined";
	}

	private string FormatType(double x) => _type switch
	{
		'%' => ToFixed(x * 100, _precision),
		'b' => Radix(JsMath.Round(x), 2),
		'd' => FormatDecimal(x),
		'e' => ToExponential(x, _precision),
		'f' => ToFixed(x, _precision),
		'g' => ToPrecision(x, _precision),
		'o' => Radix(JsMath.Round(x), 8),
		'p' => FormatRounded(x * 100, _precision),
		'r' => FormatRounded(x, _precision),
		's' => FormatPrefixAuto(x, _precision),
		'X' => Radix(JsMath.Round(x), 16).ToUpperInvariant(),
		_ => Radix(JsMath.Round(x), 16),
	};

	/// <summary>formatGroup with grouping [3] and thousands <c>,</c>.</summary>
	private static string Group(string value, double width)
	{
		var i = value.Length;
		var parts = new List<string>();
		var length = 0.0;
		var g = 3.0;
		while (i > 0 && g > 0)
		{
			if (length + g + 1 > width)
			{
				g = Math.Max(1, width - length);
			}

			var start = i - (int)g;
			parts.Add(start < 0 ? value[..i] : value[start..i]);
			i = start;
			length += g + 1;
			if (length > width)
			{
				break;
			}

			g = 3;
		}

		parts.Reverse();
		return string.Join(',', parts);
	}

	/// <summary>formatTrim: drops the insignificant zeros of the fraction, and the point when none is left.</summary>
	private static string Trim(string s)
	{
		int i0 = -1, i1 = 0;
		for (var i = 1; i < s.Length; i++)
		{
			var c = s[i];
			if (c == '.')
			{
				i0 = i1 = i;
			}
			else if (c == '0')
			{
				if (i0 == 0)
				{
					i0 = i;
				}

				i1 = i;
			}
			else
			{
				if (c is < '1' or > '9')
				{
					break;
				}

				if (i0 > 0)
				{
					i0 = 0;
				}
			}
		}

		return i0 > 0 ? s[..i0] + s[(i1 + 1)..] : s;
	}

	/// <summary>formatDecimal: the rounded value without an exponent.</summary>
	private static string FormatDecimal(double x)
	{
		x = JsMath.Round(x);
		if (Math.Abs(x) < 1e21)
		{
			return JsNumber.ToString(x);
		}

		if (double.IsInfinity(x))
		{
			return InfinitySign.ToString();
		}

		// toLocaleString("en") without its commas: the shortest digits, padded with zeros.
		var (digits, exponent) = Shortest(Math.Abs(x));
		return (x < 0 ? "-" : "") + digits + new string('0', exponent + 1 - digits.Length);
	}

	/// <summary>formatDecimalParts: the digits of <c>x.toExponential(p - 1)</c>, or of <c>x.toExponential()</c> when p is 0, and the exponent.</summary>
	private static (string Digits, int Exponent)? DecimalParts(double x, int p)
	{
		if (!double.IsFinite(x))
		{
			return null;
		}

		if (x == 0)
		{
			return (new string('0', Math.Max(1, p)), 0);
		}

		var (digits, exponent) = p > 0 ? Rounded(Math.Abs(x), p) : Shortest(Math.Abs(x));
		return (digits, exponent);
	}

	private static string FormatRounded(double x, int p)
	{
		if (DecimalParts(x, p) is not var (coefficient, exponent))
		{
			return JsNumber.ToString(x);
		}

		return exponent < 0 ? "0." + new string('0', -exponent - 1) + coefficient
			: coefficient.Length > exponent + 1 ? coefficient[..(exponent + 1)] + "." + coefficient[(exponent + 1)..]
			: coefficient + new string('0', exponent - coefficient.Length + 1);
	}

	private string FormatPrefixAuto(double x, int p)
	{
		if (DecimalParts(x, p) is not var (coefficient, exponent))
		{
			return JsNumber.ToString(x);
		}

		_prefixExponent = Math.Max(-8, Math.Min(8, Math.Floor(exponent / 3.0))) * 3;
		var i = exponent - (int)_prefixExponent + 1;
		var n = coefficient.Length;
		return i == n ? coefficient
			: i > n ? coefficient + new string('0', i - n)
			: i > 0 ? coefficient[..i] + "." + coefficient[i..]
			: "0." + new string('0', -i) + DecimalParts(x, Math.Max(0, p + i - 1))!.Value.Digits;
	}

	/// <summary>JavaScript's <c>x.toFixed(digits)</c>.</summary>
	internal static string ToFixed(double x, int digits)
	{
		if (double.IsNaN(x))
		{
			return "NaN";
		}

		if (Math.Abs(x) >= 1e21 || double.IsInfinity(x))
		{
			return JsNumber.ToString(x);
		}

		var sign = x < 0 ? "-" : "";
		var (numerator, denominator) = Exact(Math.Abs(x));
		var n = RoundDivide(numerator * BigInteger.Pow(10, digits), denominator).ToString(CultureInfo.InvariantCulture);
		if (digits == 0)
		{
			return sign + n;
		}

		n = n.PadLeft(digits + 1, '0');
		return sign + n[..^digits] + "." + n[^digits..];
	}

	/// <summary>JavaScript's <c>x.toExponential(digits)</c>.</summary>
	internal static string ToExponential(double x, int digits)
	{
		if (!double.IsFinite(x))
		{
			return JsNumber.ToString(x);
		}

		var sign = x < 0 ? "-" : "";
		var (n, e) = x == 0 ? (new string('0', digits + 1), 0) : Rounded(Math.Abs(x), digits + 1);
		return sign + Exponential(n, e);
	}

	/// <summary>JavaScript's <c>x.toPrecision(precision)</c>.</summary>
	internal static string ToPrecision(double x, int precision)
	{
		if (!double.IsFinite(x))
		{
			return JsNumber.ToString(x);
		}

		var sign = x < 0 ? "-" : "";
		var (n, e) = x == 0 ? (new string('0', precision), 0) : Rounded(Math.Abs(x), precision);
		if (e < -6 || e >= precision)
		{
			return sign + Exponential(n, e);
		}

		return sign + (e == precision - 1 ? n
			: e >= 0 ? n[..(e + 1)] + "." + n[(e + 1)..]
			: "0." + new string('0', -(e + 1)) + n);
	}

	private static string Exponential(string digits, int exponent) =>
		digits[..1] + (digits.Length > 1 ? "." + digits[1..] : "") + "e" + (exponent >= 0 ? "+" : "-") + Math.Abs(exponent).ToString(CultureInfo.InvariantCulture);

	/// <summary>
	/// The <paramref name="count"/> significant digits n and the exponent e, with n × 10^(e - count + 1) the nearest to
	/// <paramref name="x"/>, the larger of two.
	/// </summary>
	private static (string Digits, int Exponent) Rounded(double x, int count)
	{
		var (numerator, denominator) = Exact(x);
		var e = (int)Math.Floor(JsMath.Log10(x));
		var low = BigInteger.Pow(10, count - 1);
		var high = low * 10;
		for (var attempt = 0; attempt < 4; attempt++)
		{
			var shift = count - 1 - e;
			var n = shift >= 0
				? RoundDivide(numerator * BigInteger.Pow(10, shift), denominator)
				: RoundDivide(numerator, denominator * BigInteger.Pow(10, -shift));
			if (n >= high)
			{
				e++;
			}
			else if (n < low)
			{
				e--;
			}
			else
			{
				return (n.ToString(CultureInfo.InvariantCulture), e);
			}
		}

		throw new InvalidOperationException("The exponent of " + JsNumber.ToString(x) + " did not settle.");
	}

	/// <summary>The shortest digits that round-trip, as <c>x.toExponential()</c> gives them, and the exponent.</summary>
	private static (string Digits, int Exponent) Shortest(double x)
	{
		var text = x.ToString("R", CultureInfo.InvariantCulture);
		var exponent = 0;
		var e = text.IndexOfAny(['E', 'e']);
		if (e >= 0)
		{
			exponent = int.Parse(text.AsSpan(e + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
			text = text[..e];
		}

		var point = text.IndexOf('.', StringComparison.Ordinal);
		var whole = point < 0 ? text : text[..point];
		var all = point < 0 ? text : whole + text[(point + 1)..];
		var lead = 0;
		while (lead < all.Length - 1 && all[lead] == '0')
		{
			lead++;
		}

		var digits = all[lead..].TrimEnd('0');
		return (digits.Length == 0 ? "0" : digits, whole.Length - 1 - lead + exponent);
	}

	/// <summary>The exact value of a finite, non-negative double as a fraction.</summary>
	private static (BigInteger Numerator, BigInteger Denominator) Exact(double x)
	{
		var bits = BitConverter.DoubleToInt64Bits(x);
		var exponent = (int)((bits >> 52) & 0x7FF);
		var fraction = bits & 0xF_FFFF_FFFF_FFFF;
		if (exponent == 0)
		{
			exponent = 1;
		}
		else
		{
			fraction |= 1L << 52;
		}

		exponent -= 1075;
		return exponent >= 0 ? (new BigInteger(fraction) << exponent, BigInteger.One) : (new BigInteger(fraction), BigInteger.One << -exponent);
	}

	/// <summary>The integer nearest to numerator / denominator, the larger of two.</summary>
	private static BigInteger RoundDivide(BigInteger numerator, BigInteger denominator)
	{
		var quotient = BigInteger.DivRem(numerator, denominator, out var remainder);
		return remainder * 2 >= denominator ? quotient + 1 : quotient;
	}

	/// <summary><c>Math.round(x).toString(radix)</c> of a non-negative integer.</summary>
	private static string Radix(double x, int radix)
	{
		if (!double.IsFinite(x))
		{
			return JsNumber.ToString(x);
		}

		var (numerator, denominator) = Exact(x);
		var n = numerator / denominator;
		if (n.IsZero)
		{
			return "0";
		}

		var text = new StringBuilder();
		while (!n.IsZero)
		{
			n = BigInteger.DivRem(n, radix, out var digit);
			text.Insert(0, "0123456789abcdef"[(int)digit]);
		}

		return text.ToString();
	}

	/// <summary>JavaScript's unary <c>+</c> on the text a type gives, which is only ever a number, <c>NaN</c> or <c>Infinity</c>.</summary>
	private static double JsToNumber(string text) =>
		double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : double.NaN;

	/// <summary>The fields of <c>formatSpecifier</c>'s regular expression, with d3's defaults.</summary>
	private readonly struct Specifier(char fill, char align, char sign, char symbol, bool zero, double width, bool comma, double? precision,
		bool trim, char type)
	{
		public char Fill { get; } = fill;

		public char Align { get; } = align;

		public char Sign { get; } = sign;

		public char Symbol { get; } = symbol;

		public bool Zero { get; } = zero;

		public double Width { get; } = width;

		public bool Comma { get; } = comma;

		public double? Precision { get; } = precision;

		public bool Trim { get; } = trim;

		public char Type { get; } = type;

		/// <summary>
		/// Reads <c>/^(?:(.)?([&lt;&gt;=^]))?([+\-( ])?([$#])?(0)?(\d+)?(,)?(\.\d+)?(~)?([a-z%])?$/i</c>, or returns
		/// <c>null</c> when it does not match. <c>.</c> is any UTF-16 unit but a line terminator.
		/// </summary>
		public static Specifier? Parse(string s)
		{
			var i = 0;
			char fill = ' ', align = '>', sign = '-', symbol = '\0', type = '\0';
			if (s.Length >= 2 && IsAlign(s[1]) && !IsLineTerminator(s[0]))
			{
				(fill, align, i) = (s[0], s[1], 2);
			}
			else if (s.Length >= 1 && IsAlign(s[0]))
			{
				(align, i) = (s[0], 1);
			}

			if (i < s.Length && s[i] is '+' or '-' or '(' or ' ')
			{
				sign = s[i++];
			}

			if (i < s.Length && s[i] is '$' or '#')
			{
				symbol = s[i++];
			}

			var zero = i < s.Length && s[i] == '0';
			if (zero)
			{
				i++;
			}

			var width = double.NaN;
			var start = i;
			while (i < s.Length && char.IsAsciiDigit(s[i]))
			{
				i++;
			}

			if (i > start)
			{
				width = double.Parse(s.AsSpan(start, i - start), NumberStyles.None, CultureInfo.InvariantCulture);
			}

			var comma = i < s.Length && s[i] == ',';
			if (comma)
			{
				i++;
			}

			double? precision = null;
			if (i + 1 < s.Length && s[i] == '.' && char.IsAsciiDigit(s[i + 1]))
			{
				start = ++i;
				while (i < s.Length && char.IsAsciiDigit(s[i]))
				{
					i++;
				}

				precision = double.Parse(s.AsSpan(start, i - start), NumberStyles.None, CultureInfo.InvariantCulture);
			}

			var trim = i < s.Length && s[i] == '~';
			if (trim)
			{
				i++;
			}

			if (i < s.Length && (char.IsAsciiLetter(s[i]) || s[i] == '%'))
			{
				type = s[i++];
			}

			return i == s.Length ? new Specifier(fill, align, sign, symbol, zero, width, comma, precision, trim, type) : null;
		}

		private static bool IsAlign(char c) => c is '<' or '>' or '=' or '^';

		/// <summary>A JavaScript line terminator, which <c>.</c> does not match.</summary>
		private static bool IsLineTerminator(char c) => c is '\n' or '\r' || c == (char)0x2028 || c == (char)0x2029;
	}
}
