using System.Buffers;
using System.Text;

namespace SplashTheMusical.Parsing;

/// <summary>
/// Decodes Mermaid entity codes and HTML character references. mermaid.js's <c>encodeEntities</c> turns <c>#name;</c>
/// into <c>&amp;name;</c> and <c>#123;</c> into <c>&amp;#123;</c>, and the browser decodes them. HTML writes
/// <c>&amp;name;</c>, <c>&amp;#123;</c> and <c>&amp;#x7B;</c>. A code that is not a known name or a valid code point
/// stays as written.
/// </summary>
internal static class EntityCodes
{
	private const int StackLimit = 256;

	private static readonly SearchValues<char> WordChars =
		SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789_");

	/// <summary>Decodes Mermaid's <c>#name;</c> and <c>#123;</c>.</summary>
	public static string Decode(ReadOnlySpan<char> text) => Decode(text, '#');

	/// <summary>Decodes into <paramref name="destination"/>, which is at least as long as <paramref name="text"/>.</summary>
	/// <returns>The number of characters written.</returns>
	public static int Decode(ReadOnlySpan<char> text, Span<char> destination) => Decode(text, destination, '#');

	/// <summary>
	/// Decodes HTML's <c>&amp;name;</c>, <c>&amp;#123;</c> and <c>&amp;#x7B;</c>. A reference without its
	/// <c>;</c> stays as written.
	/// </summary>
	public static string DecodeHtml(ReadOnlySpan<char> text) => Decode(text, '&');

	/// <inheritdoc cref="Decode(ReadOnlySpan{char}, Span{char})"/>
	public static int DecodeHtml(ReadOnlySpan<char> text, Span<char> destination) => Decode(text, destination, '&');

	private static string Decode(ReadOnlySpan<char> text, char marker)
	{
		if (!text.Contains(marker))
		{
			return text.ToString();
		}

		Span<char> buffer = stackalloc char[StackLimit];
		if (text.Length > StackLimit)
		{
			buffer = new char[text.Length];
		}

		return buffer[..Decode(text, buffer, marker)].ToString();
	}

	private static int Decode(ReadOnlySpan<char> text, Span<char> destination, char marker)
	{
		var written = 0;
		int at;
		while ((at = text.IndexOf(marker)) >= 0)
		{
			text[..at].CopyTo(destination[written..]);
			written += at;
			var rest = text[(at + 1)..];
			var skip = marker == '&' && rest.Length > 0 && rest[0] == '#' ? 1 : 0;
			var nameLength = rest[skip..].IndexOfAnyExcept(WordChars);
			if (nameLength > 0
				&& rest[skip + nameLength] == ';'
				&& TryDecode(rest.Slice(skip, nameLength), marker == '#' || skip == 1, marker == '&', destination[written..], out var decoded))
			{
				written += decoded;
				text = rest[(skip + nameLength + 1)..];
			}
			else
			{
				destination[written++] = marker;
				text = rest;
			}
		}

		text.CopyTo(destination[written..]);
		return written + text.Length;
	}

	/// <param name="numeric">Whether a code point may be written: always in Mermaid's form, and after <c>&amp;#</c> in HTML.</param>
	/// <param name="html">Whether the code is HTML's, where a code point is only numeric and may be hexadecimal after an <c>x</c>.</param>
	private static bool TryDecode(ReadOnlySpan<char> name, bool numeric, bool html, Span<char> destination, out int written)
	{
		written = 0;
		if (numeric && html)
		{
			return name[0] is 'x' or 'X' ? TryCodePoint(name[1..], 16, destination, out written) : TryCodePoint(name, 10, destination, out written);
		}

		if (numeric && char.IsAsciiDigit(name[0]))
		{
			return TryCodePoint(name, 10, destination, out written);
		}

		var c = Named(name);
		if (c == '\0')
		{
			return false;
		}

		destination[0] = c;
		written = 1;
		return true;
	}

	private static bool TryCodePoint(ReadOnlySpan<char> digits, int radix, Span<char> destination, out int written)
	{
		written = 0;
		if (digits.IsEmpty)
		{
			return false;
		}

		var value = 0;
		foreach (var c in digits)
		{
			var digit = c is >= '0' and <= '9' ? c - '0'
				: radix == 16 && c is >= 'a' and <= 'f' ? c - 'a' + 10
				: radix == 16 && c is >= 'A' and <= 'F' ? c - 'A' + 10
				: -1;
			if (digit < 0)
			{
				return false;
			}

			// Past the last code point the value is out of range whatever the digits after.
			value = value > 0x10FFFF ? value : (value * radix) + digit;
		}

		// The browser replaces a code that is out of range, a surrogate or zero with U+FFFD.
		var rune = value != 0 && Rune.IsValid(value) ? new Rune(value) : Rune.ReplacementChar;
		written = rune.EncodeToUtf16(destination);
		return true;
	}

	private static char Named(ReadOnlySpan<char> name) => name switch
	{
		"quot" => '"',
		"amp" => '&',
		"apos" => '\'',
		"lt" => '<',
		"gt" => '>',
		"nbsp" => ' ',
		"num" => '#',
		"semi" => ';',
		"colon" => ':',
		"comma" => ',',
		"period" => '.',
		"excl" => '!',
		"quest" => '?',
		"lpar" => '(',
		"rpar" => ')',
		"lsqb" or "lbrack" => '[',
		"rsqb" or "rbrack" => ']',
		"lcub" or "lbrace" => '{',
		"rcub" or "rbrace" => '}',
		"vert" or "verbar" => '|',
		"bsol" => '\\',
		"sol" => '/',
		"equals" => '=',
		"plus" => '+',
		"ast" => '*',
		"percnt" => '%',
		"dollar" => '$',
		"commat" => '@',
		"grave" => '`',
		"Hat" => '^',
		"lowbar" => '_',
		"copy" => '©',
		"reg" => '®',
		"trade" => '™',
		"deg" => '°',
		"times" => '×',
		"divide" => '÷',
		"middot" => '·',
		"bull" => '•',
		"hellip" => '…',
		"ndash" => '–',
		"mdash" => '—',
		"minus" => '−',
		"larr" => '←',
		"uarr" => '↑',
		"rarr" => '→',
		"darr" => '↓',
		"harr" => '↔',
		"infin" => '∞',
		"hearts" => '♥',
		"spades" => '♠',
		"clubs" => '♣',
		"diams" => '♦',
		"lsquo" => '‘',
		"rsquo" => '’',
		"sbquo" => '‚',
		"ldquo" => '“',
		"rdquo" => '”',
		"bdquo" => '„',
		"laquo" => '«',
		"raquo" => '»',
		"lsaquo" => '‹',
		"rsaquo" => '›',
		"prime" => '′',
		"Prime" => '″',
		"ensp" => ' ',
		"emsp" => ' ',
		"thinsp" => ' ',
		"zwnj" => '‌',
		"zwj" => '‍',
		"shy" => '­',
		"iexcl" => '¡',
		"iquest" => '¿',
		"sect" => '§',
		"para" => '¶',
		"dagger" => '†',
		"Dagger" => '‡',
		"bullet" => '•',
		"cent" => '¢',
		"pound" => '£',
		"yen" => '¥',
		"euro" => '€',
		"curren" => '¤',
		"micro" => 'µ',
		"plusmn" => '±',
		"le" => '≤',
		"ge" => '≥',
		"ne" => '≠',
		"asymp" => '≈',
		"frac12" => '½',
		"frac14" => '¼',
		"frac34" => '¾',
		"sup1" => '¹',
		"sup2" => '²',
		"sup3" => '³',
		"lArr" => '⇐',
		"uArr" => '⇑',
		"rArr" => '⇒',
		"dArr" => '⇓',
		"hArr" => '⇔',
		"crarr" => '↵',
		"check" => '✓',
		"cross" => '✗',
		"star" => '☆',
		"starf" => '★',
		"loz" => '◊',
		_ => '\0',
	};
}
